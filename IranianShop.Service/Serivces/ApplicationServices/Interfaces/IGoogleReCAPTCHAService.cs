using IranianShop.Domain.GoogleReCAPTCHA;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.ApplicationServices.Interfaces
{
    public interface IGoogleReCAPTCHAService
    {
        Task<GoogleReCAPTCHAResponse> ReCAPTCHAVerification(string token);
    }
}
