using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Serivces.DomainService.Interface;
using System.Collections.Generic;
using System.Linq;

namespace IranianShop.Service.Serivces.DomainService.Implementation
{
    public class TodayDiscountService : ITodayDiscountService
    {
        private readonly IRepository<TodayDiscount> _todayDiscountRepository;
        public TodayDiscountService(IRepository<TodayDiscount> todayDiscountRepository)
        {
            _todayDiscountRepository = todayDiscountRepository;
        }

        public int CalculatePriceAfterDiscount(byte percentageDiscount, int productPrice)
        {
            return productPrice - ((productPrice * percentageDiscount) / 100);
        }

        public bool TheseProductsAreInTheTodayDiscount(List<string> productId)
        {
            IQueryable<TodayDiscount> query = _todayDiscountRepository.GetEntitiesQueryable();
            query = query.Where(e => productId.Any(f => f == e.ProductId) && e.Hidden == false && e.IsActive == true).Select(p => p);
            List<TodayDiscount> todayDiscounts = query.Distinct().ToList();

            if (todayDiscounts is not null && todayDiscounts.Any())
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
