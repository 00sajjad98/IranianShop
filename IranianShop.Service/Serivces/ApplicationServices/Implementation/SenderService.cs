using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using System.Net;
using System.Net.Mail;

namespace IranianShop.Service.Serivces.ApplicationServices.Implementation
{
    public class SenderService : ISenderService
    {
        public void SendEmail(string To, string Subject, string Body)
        {
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress("Shabgardetanha0098@gmail.com");
                mail.To.Add(To);
                mail.Subject = "فروشگاه ایرانیان";
                mail.Body =Body;
                mail.IsBodyHtml = true;

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential("Shabgardetanha0098@gmail.com", "computer1382engineer");
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }
        }

        public void SendSms()
        {
            throw new System.NotImplementedException();
        }
    }
}
