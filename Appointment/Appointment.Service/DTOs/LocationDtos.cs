namespace Appointment.Service.DTOs
{
    public class CityDto
    {
        public int PlateCode { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<string> Districts { get; set; } = new();
    }
}
