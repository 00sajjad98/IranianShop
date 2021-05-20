using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.ApplicationServices.Interfaces
{
    public interface ISendRequestToParsGreenService
    {
        Task<T> CallPostApi<T>(string apiUrl, object value, string authorizationApiKey) where T : new();
    }
}
