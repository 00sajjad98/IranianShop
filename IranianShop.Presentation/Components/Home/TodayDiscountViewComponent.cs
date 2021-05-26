using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Components.Home
{
    public class TodayDiscountViewComponent : ViewComponent
    {
        private readonly IRepository<TodayDiscount> _todayDiscountRepository;
        public TodayDiscountViewComponent(IRepository<TodayDiscount> todayDiscountRepository)
        {
            _todayDiscountRepository = todayDiscountRepository;
        }



        public IViewComponentResult Invoke()
        {
            IEnumerable<TodayDiscount> entities = _todayDiscountRepository.GetEntitiesByCondition(e => e.Hidden == false && e.IsActive == true, or => or.OrderByDescending(e => e.DateCreated), f => f.Product);
            return View("", entities.Take(13).ToList());
        }
    }
}
