using IranianShop.Service.Serivces.DomainService.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.DomainService.Implementation
{
    public class TodayDiscountService : ITodayDiscountService
    {
        public double CalculatePriceAfterDiscount(byte percentageDiscount, double productPrice)
        {
            return productPrice - ((productPrice * percentageDiscount) / 100);
        }
    }
}
