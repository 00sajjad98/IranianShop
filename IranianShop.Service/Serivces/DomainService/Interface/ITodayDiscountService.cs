using System.Collections.Generic;

namespace IranianShop.Service.Serivces.DomainService.Interface
{
    public interface ITodayDiscountService
    {
        int CalculatePriceAfterDiscount(byte percentageDiscount, int productPrice);
        bool TheseProductsAreInTheTodayDiscount(List<string> productId);
    }
}
