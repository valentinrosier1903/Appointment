using System.Text.Json;
using Appointment.API.Models;
using Appointment.Service.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Appointment.API.Infrastructure
{
    /// <summary>Servis katmanı hatalarını uygun HTTP koduna ve ServiceResponse zarfına çevirir.</summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context, IOptions<JsonOptions> jsonOptions)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex) when (!context.Response.HasStarted)
            {
                var (status, message) = ex switch
                {
                    NotFoundException => (StatusCodes.Status404NotFound, ex.Message),
                    BusinessRuleException => (StatusCodes.Status400BadRequest, ex.Message),
                    ConflictException => (StatusCodes.Status409Conflict, ex.Message),
                    ForbiddenException => (StatusCodes.Status403Forbidden, ex.Message),
                    NotConfiguredException => (StatusCodes.Status501NotImplemented, ex.Message),
                    InvalidCredentialsException => (StatusCodes.Status401Unauthorized, ex.Message),
                    UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "Oturum açmanız gerekiyor."),
                    _ => (StatusCodes.Status500InternalServerError, "Beklenmeyen bir hata oluştu.")
                };

                if (status == StatusCodes.Status500InternalServerError)
                    _logger.LogError(ex, "İşlenmeyen hata: {Path}", context.Request.Path);

                context.Response.StatusCode = status;
                context.Response.ContentType = "application/json; charset=utf-8";
                await JsonSerializer.SerializeAsync(context.Response.Body,
                    ServiceResponse<object>.Fail(message), jsonOptions.Value.JsonSerializerOptions);
            }
        }
    }
}
