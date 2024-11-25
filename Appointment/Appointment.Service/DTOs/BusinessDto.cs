using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Service.DTOs
{
    public class BusinessDto
    {
        public int No { get; set; }
        public string Name { get; set; }
        public int BusinessSector { get; set; }
        public string Mail { get; set; }
        public string PhoneCountryCode { get; set; }
        public string PhoneNumber { get; set; }
        public string AuthorisedName { get; set; }
        public string Password { get; set; }
        public List<BusinessServiceDTO> BusinessServices { get; set; }
        public BusinessInfoDTO BusinessInfo { get; set; }
        public BusinessSectorDTO BusinessSectors { get; set; }
        public BusinessWorkDateHourDTO BusinessWorkDateHour { get; set; }
    }
    public class BusinessServiceDTO 
    {
        public string Name { get; set; }//Başlık
        public string Description { get; set; }//Açıklama
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public int Order { get; set; }//Randevu Sayfasında görünecek sıra
    }
    public class BusinessInfoDTO 
    {
        public string Address { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string Country { get; set; }
        public string PostalCode { get; set; }
        public string Notes { get; set; }
        public string Company { get; set; }
        public string CompanyPhone { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }
        public string LogoPath { get; set; }
    }
    public class BusinessSectorDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
    }
    public class BusinessWorkDateHourDTO 
    {
        public int BusinessId { get; set; }
        public string Monday { get; set; }
        public TimeSpan MondayStartHour { get; set; }
        public TimeSpan MondayEndHour { get; set; }
        public bool MondayActive { get; set; }
        public string Tuesday { get; set; }
        public TimeSpan TuesdayStartHour { get; set; }
        public TimeSpan TuesdayEndHour { get; set; }
        public bool TuesdayActive { get; set; }
        public string Wednesday { get; set; }
        public TimeSpan WednesdayStartHour { get; set; }
        public TimeSpan WednesdayEndHour { get; set; }
        public bool WednesdayActive { get; set; }
        public string Thursday { get; set; }
        public TimeSpan ThursdayStartHour { get; set; }
        public TimeSpan ThursdayEndHour { get; set; }
        public bool ThursdayActive { get; set; }
        public string Friday { get; set; }
        public TimeSpan FridayStartHour { get; set; }
        public TimeSpan FridayEndHour { get; set; }
        public bool FridayActive { get; set; }
        public string Saturday { get; set; }
        public TimeSpan SaturdayStartHour { get; set; }
        public TimeSpan SaturdayEndHour { get; set; }
        public bool SaturdayActive { get; set; }
        public string Sunday { get; set; }
        public TimeSpan SundayStartHour { get; set; }
        public TimeSpan SundayEndHour { get; set; }
        public bool SundayActive { get; set; }
    }
    public class CreateBusinessDto
    {
        public string Name { get; set; }
        public string Sector { get; set; }
    }
    public class UpdateBusinessDto
    {
        public string Name { get; set; }
        public string Sector { get; set; }
    }
}
