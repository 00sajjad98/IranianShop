using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.DomainService.Interface
{
    public interface ITodayDiscountService
    {
        double CalculatePriceAfterDiscount(byte percentageDiscount,double productPrice);
    }
}
