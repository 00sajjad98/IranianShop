using IranianShop.Domain.GoogleReCAPTCHA;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.ApplicationServices.Implementation
{

    public class GoogleReCAPTCHAService : IGoogleReCAPTCHAService
    {
        private ReCAPTCHASetting _settings;

        public GoogleReCAPTCHAService(IOptions<ReCAPTCHASetting> options)
        {
            _settings = options.Value;
        }

        public async Task<GoogleReCAPTCHAResponse> ReCAPTCHAVerification(string token)
        {
            GoogleReCAPTCHAData data = new GoogleReCAPTCHAData
            {
                Response = token,
                Secret = _settings.ReCAPTCHA_Secret_Key
            };

            HttpClient httpClient = new HttpClient();

            string response = await httpClient.GetStringAsync($"https://www.google.com/recaptcha/api/siteverify?secret={data.Secret}&response={data.Response}");
            GoogleReCAPTCHAResponse captchaResponse = JsonConvert.DeserializeObject<GoogleReCAPTCHAResponse>(response);

            return captchaResponse;

        }

    }
}
