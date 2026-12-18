namespace Appointment.Core.Common
{
    /// <summary>Bildirimin konusu; uygulama ikonu ve dokununca açılacak ekranı buna göre seçer.</summary>
    public enum NotificationType
    {
        General = 0,
        /// <summary>Müşteri randevu aldı, işletmenin onayı bekleniyor.</summary>
        AppointmentRequested = 1,
        AppointmentApproved = 2,
        AppointmentCancelled = 3,
        /// <summary>İşletmenin müşterilerine gönderdiği toplu duyuru.</summary>
        Announcement = 4,
        /// <summary>Bir işletme kullanıcıyı ekibine davet etti; kullanıcı Davetler ekranında yanıtlar.</summary>
        EmployeeInvite = 5
    }
}
