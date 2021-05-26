using IranianShop.Domain.SmsModels;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.ApplicationServices.Implementation
{
    public class SenderService : ISenderService
    {
        private readonly ISendRequestToParsGreenService _sendRequest;
        public SenderService(ISendRequestToParsGreenService sendRequest)
        {
            _sendRequest = sendRequest;
        }

        public void SendEmail(string To, string Subject, string Body)
        {
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress("Shabgardetanha0098@gmail.com");
                mail.To.Add(To);
                mail.Subject = "فروشگاه ایرانیان";
                mail.Body = Body;
                mail.IsBodyHtml = true;

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential("Shabgardetanha0098@gmail.com", "computer1382engineer");
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }
        }

        public async Task SendOTPSms(string apiUrl, string authorizationApiKey, string phoneNumber, string smsCode)
        {
            OTPRequest request = new OTPRequest
            {
                AddName = false,
                Mobile = phoneNumber,
                SmsCode = smsCode,
                TemplateId = 1
            };

            await _sendRequest.CallPostApi<OTPResponse>(apiUrl, request, authorizationApiKey);
        }
    }
}
