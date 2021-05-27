using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Components
{
    public class AdminTodayDiscountViewComponent : ViewComponent
    {
        private readonly IRepository<TodayDiscount> _todayDiscountRepository;
        public AdminTodayDiscountViewComponent(IRepository<TodayDiscount> todayDiscountRepository)
        {
            _todayDiscountRepository = todayDiscountRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Areas/AdminPanel/Views/ViewComponents/AdminTodayDiscountViewComponent.cshtml", await _todayDiscountRepository.CountEntityAsync(e => e.Hidden == false && e.IsActive == true));
        }
    }
}
