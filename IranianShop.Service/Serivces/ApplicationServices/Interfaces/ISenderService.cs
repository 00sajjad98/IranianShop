using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.ApplicationServices.Interfaces
{
    public interface ISenderService
    {
        void SendEmail(string To, string Subject, string Body);

        void SendSms();
    }
}
