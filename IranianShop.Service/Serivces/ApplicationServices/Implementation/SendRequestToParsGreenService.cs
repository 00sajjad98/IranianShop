using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.ApplicationServices.Implementation
{
    public class SendRequestToParsGreenService : ISendRequestToParsGreenService
    {
        public async Task<T> CallPostApi<T>(string apiUrl, object value, string authorizationApiKey) where T : new()
        {
            using (HttpClient client=new HttpClient())
            {
                client.BaseAddress = new Uri(apiUrl);
                client.DefaultRequestHeaders.Accept.Clear();
                client.DefaultRequestHeaders.Add("Authorization", authorizationApiKey);

                string json = JsonConvert.SerializeObject(value);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync(apiUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    string result = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<T>(result);
                }

            }
            return new T();
        }
    }
}
