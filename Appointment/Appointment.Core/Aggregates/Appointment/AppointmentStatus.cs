namespace Appointment.Core.Aggregates.Appointment
{
    public enum AppointmentStatus
    {
        Pending = 0,   // Onay bekliyor
        Approved = 1,  // Onaylandı
        Cancelled = 2, // İptal edildi
        Completed = 3  // Tamamlandı
    }
}
