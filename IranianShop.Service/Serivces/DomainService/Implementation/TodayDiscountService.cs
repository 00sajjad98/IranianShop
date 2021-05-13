using IranianShop.Service.Serivces.DomainService.Interface;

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
