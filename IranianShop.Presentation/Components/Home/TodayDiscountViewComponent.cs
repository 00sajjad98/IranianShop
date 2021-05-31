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

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Views/ViewComponents/Home/TodayDiscountViewComponent.cshtml", await _todayDiscountRepository.GetEntitiesByFilterAsync(e => e.Hidden == false && e.IsActive == true, or => or.OrderByDescending(e => e.DateCreated), includes: i => i.Product));
        }
    }
}
