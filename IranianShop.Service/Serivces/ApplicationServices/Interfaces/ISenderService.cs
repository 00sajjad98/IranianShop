using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.ApplicationServices.Interfaces
{
    public interface ISenderService
    {
        void SendEmail(string To, string Subject, string Body);

        Task SendOTPSms(string apiUrl, string authorizationApiKey, string phoneNumber, string smsCode);

        Task SendDesiredSms(string apiUrl, string authorizationKey, string[] mobilephone, string messageBody);
    }
}
