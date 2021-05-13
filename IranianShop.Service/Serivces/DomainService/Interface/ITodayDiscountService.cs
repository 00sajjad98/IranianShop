namespace IranianShop.Service.Serivces.DomainService.Interface
{
    public interface ITodayDiscountService
    {
        double CalculatePriceAfterDiscount(byte percentageDiscount, double productPrice);
    }
}
