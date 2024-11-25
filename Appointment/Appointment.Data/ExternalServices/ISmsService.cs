using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appointment.Data.ExternalServices
{
    public interface ISmsService
    {
        Task SendSmsAsync(string phoneNumber, string message);
    }
    public class SmsService : ISmsService
    {
        public async Task SendSmsAsync(string phoneNumber, string message)
        {
            // Harici SMS API'si entegrasyonu
            await Task.CompletedTask;
        }
    }
}
