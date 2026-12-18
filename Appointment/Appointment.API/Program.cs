using System.Text;
using System.Text.Json.Serialization;
using Appointment.API.Infrastructure;
using Appointment.API.Models;
using Appointment.Service;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;

// Veritabanı ve servis katmanı
builder.Services.AddDatabase(configuration);
builder.Services.AddServiceLayer();
builder.Services.Configure<AppointmentOptions>(configuration.GetSection(AppointmentOptions.SectionName));
builder.Services.Configure<ExternalAuthOptions>(configuration.GetSection(ExternalAuthOptions.SectionName));
builder.Services.Configure<ShareOptions>(configuration.GetSection(ShareOptions.SectionName));
builder.Services.AddHttpClient();
builder.Services.AddSingleton<Appointment.Service.Interfaces.IExternalTokenValidator, ExternalTokenValidator>();
builder.Services.Configure<EmailOptions>(configuration.GetSection(EmailOptions.SectionName));
builder.Services.AddSingleton<Appointment.Service.Interfaces.IEmailSender, SmtpEmailSender>();
builder.Services.Configure<PushOptions>(configuration.GetSection(PushOptions.SectionName));
builder.Services.AddSingleton<IPushSender, ExpoPushSender>();

// Anlık bildirimler
builder.Services.AddSingleton<NotificationDispatcher>();
builder.Services.AddSingleton<Appointment.Service.Interfaces.INotificationPublisher>(sp => sp.GetRequiredService<NotificationDispatcher>());
builder.Services.AddHostedService(sp => sp.GetRequiredService<NotificationDispatcher>());
builder.Services.AddSignalR().AddJsonProtocol(options =>
{
    options.PayloadSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    options.PayloadSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
});

// JWT
var jwtSection = configuration.GetSection(JwtOptions.SectionName);
builder.Services.Configure<JwtOptions>(jwtSection);
var jwt = jwtSection.Get<JwtOptions>() ?? new JwtOptions();
if (string.IsNullOrWhiteSpace(jwt.Key) || jwt.Key.Length < 32)
    throw new InvalidOperationException("Jwt:Key en az 32 karakter olmalıdır (ortam değişkeni: Jwt__Key).");

builder.Services.AddSingleton<ITokenService, TokenService>();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1),
            NameClaimType = System.Security.Claims.ClaimTypes.Name,
            RoleClaimType = System.Security.Claims.ClaimTypes.Role
        };
        options.Events = new JwtBearerEvents
        {
            // WebSocket bağlantısında Authorization başlığı gönderilemez; SignalR token'ı adres satırında iletir.
            OnMessageReceived = context =>
            {
                if (context.HttpContext.Request.Path.StartsWithSegments(NotificationHub.Path))
                    context.Token = context.Request.Query["access_token"].FirstOrDefault() ?? context.Token;
                return Task.CompletedTask;
            },
            // Token'daki mod hesaba hâlâ ait mi: ekipten çıkarılan çalışan ya da silinen işletme, token'ın süresi dolmadan da içeri alınmaz.
            // Tek hesaba geçişten önce verilmiş (hesap bilgisi olmayan) token'lar da geçersizdir; kullanıcı yeniden giriş yapar.
            OnTokenValidated = async context =>
            {
                var user = context.Principal!;
                var auth = context.HttpContext.RequestServices.GetRequiredService<Appointment.Service.Interfaces.IAuthService>();
                if (!int.TryParse(user.FindFirst(ClaimsPrincipalExtensions.AccountClaim)?.Value, out var accountId)
                    || !int.TryParse(user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var id)
                    || !await auth.IsModeValidAsync(accountId, user.GetRole(), id))
                    context.Fail("Oturum geçersiz.");
            },
            OnChallenge = async context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(ServiceResponse<object>.Fail("Oturum açmanız gerekiyor."));
            },
            OnForbidden = async context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                await context.Response.WriteAsJsonAsync(ServiceResponse<object>.Fail("Bu işlem için yetkiniz yok."));
            }
        };
    });
builder.Services.AddAuthorization();

// Mobil uygulama ve web istemcileri için CORS
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
{
    var origins = configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
    if (origins.Length == 0 || origins.Contains("*"))
        policy.AllowAnyOrigin();
    else
        policy.WithOrigins(origins);
    policy.AllowAnyHeader().AllowAnyMethod();
}));

builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.Converters.Add(new FlexibleTimeOnlyConverter());
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        // Model doğrulama hataları da ServiceResponse zarfında dönsün.
        options.InvalidModelStateResponseFactory = context =>
        {
            // Gövde JSON'u okunamadığında anahtarlar "$.alan" biçiminde gelir ve framework ayrıca
            // İngilizce bir "request field is required" hatası ekler. Bunlar anlaşılır tek mesaja çevrilir.
            var failed = context.ModelState.Where(e => e.Value?.Errors.Count > 0).ToList();
            var jsonErrors = failed.Where(e => e.Key.StartsWith('$')).ToList();
            var errors = jsonErrors.Count > 0
                ? jsonErrors.ToDictionary(
                    e => JsonFieldName(e.Key),
                    e => new[] { $"'{JsonFieldName(e.Key)}' alanının biçimi geçersiz." })
                : failed.ToDictionary(
                    e => string.IsNullOrEmpty(e.Key) ? "request" : char.ToLowerInvariant(e.Key[0]) + e.Key[1..],
                    e => e.Value!.Errors.Select(x => string.IsNullOrEmpty(x.ErrorMessage) ? "Geçersiz değer." : x.ErrorMessage).ToArray());
            var first = errors.Values.SelectMany(v => v).FirstOrDefault() ?? "Geçersiz istek.";
            return new BadRequestObjectResult(ServiceResponse<object>.Fail(first, errors));
        };
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Appointment API", Version = "v1" });
    c.MapType<TimeOnly>(() => new OpenApiSchema { Type = "string", Example = new Microsoft.OpenApi.Any.OpenApiString("09:30:00") });
    c.MapType<DateOnly>(() => new OpenApiSchema { Type = "string", Format = "date" });
    var bearer = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Login yanıtındaki token'ı girin.",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };
    c.AddSecurityDefinition("Bearer", bearer);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement { [bearer] = Array.Empty<string>() });
    var xml = Path.Combine(AppContext.BaseDirectory, "Appointment.API.xml");
    if (File.Exists(xml)) c.IncludeXmlComments(xml);
});

var app = builder.Build();

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment() || configuration.GetValue("Swagger:Enabled", false))
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Appointment API v1"));
}

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<NotificationHub>(NotificationHub.Path, options => options.CloseOnAuthenticationExpiration = true);
app.MapGet("/health", () => Results.Ok(new { status = "ok" })).ExcludeFromDescription();

await app.InitializeDatabaseAsync();
app.Run();

// "$.startHour" → "startHour", "$[0].endHour" → "endHour", "$" → "request"
static string JsonFieldName(string key)
{
    var name = key[(key.LastIndexOf('.') + 1)..].TrimStart('$');
    var bracket = name.IndexOf('[');
    if (bracket >= 0) name = name[..bracket];
    return name.Length == 0 ? "request" : name;
}

// WebApplicationFactory ile entegrasyon testleri için
public partial class Program { }
