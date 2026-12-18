using Appointment.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Appointment.API.Infrastructure
{
    public static class DatabaseExtensions
    {
        /// <summary>
        /// Database:Provider = "SqlServer" (varsayılan) veya "Sqlite" (kurulumsuz hızlı deneme için).
        /// </summary>
        public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration configuration)
        {
            var provider = configuration["Database:Provider"] ?? "SqlServer";
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection tanımlı değil.");

            services.AddDbContext<AppDbContext>(options =>
            {
                if (provider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
                    options.UseSqlite(connectionString);
                else
                    options.UseSqlServer(connectionString, sql =>
                        sql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)
                           .EnableRetryOnFailure());
            });
            return services;
        }

        /// <summary>Database:MigrateOnStartup true ise SQL Server migration'larını uygular (Sqlite'ta şemayı oluşturur, eski dosyadaki eksikleri tamamlar).</summary>
        public static async Task InitializeDatabaseAsync(this WebApplication app)
        {
            if (!app.Configuration.GetValue("Database:MigrateOnStartup", false)) return;

            using var scope = app.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            if (db.Database.IsSqlServer())
                await db.Database.MigrateAsync();
            else if (!await db.Database.EnsureCreatedAsync())
                await SqliteSchemaUpdater.UpdateAsync(db, app.Logger);

            var moved = await Appointment.Service.Implementations.AccountUnifier.RunAsync(db);
            if (moved > 0) app.Logger.LogWarning("Tek hesaba geçiş: {Count} eski giriş kaydı kullanıcı hesaplarına taşındı.", moved);
        }
    }
}
