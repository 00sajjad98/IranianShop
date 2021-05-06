using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using System;

namespace IranianShop.Service.Serivces.ApplicationServices.Implementatino
{
    public class ShortLinkService : IShortLinkService
    {
        public string GenerateShortKey()
        {
            return Guid.NewGuid().ToString().Replace("-", "").Substring(0, 5);
        }
    }
}
