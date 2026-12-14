namespace Appointment.Service.Exceptions
{
    /// <summary>Kayıt bulunamadı (HTTP 404).</summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }
}
