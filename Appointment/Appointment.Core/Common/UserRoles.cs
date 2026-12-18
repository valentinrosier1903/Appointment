namespace Appointment.Core.Common
{
    public static class UserRoles
    {
        public const string Business = "Business";
        public const string Customer = "Customer";
        /// <summary>Daveti kabul etmiş çalışan.</summary>
        public const string Employee = "Employee";
        public static readonly string[] All = { Business, Employee, Customer };
    }
}
