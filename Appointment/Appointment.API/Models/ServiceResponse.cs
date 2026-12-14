namespace Appointment.API.Models
{
    /// <summary>Tüm endpoint'lerin döndüğü ortak zarf.</summary>
    public class ServiceResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        /// <summary>Doğrulama hatalarında alan bazlı mesajlar.</summary>
        public Dictionary<string, string[]>? Errors { get; set; }

        public static ServiceResponse<T> Ok(T data, string? message = null) =>
            new() { Success = true, Data = data, Message = message };

        public static ServiceResponse<T> Fail(string message, Dictionary<string, string[]>? errors = null) =>
            new() { Success = false, Message = message, Errors = errors };
    }
}
