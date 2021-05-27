using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Components
{
    public class AdminSliderViewComponent : ViewComponent
    {
        private readonly IRepository<Slider> _sliderRepository;
        public AdminSliderViewComponent(IRepository<Slider> sliderRepository)
        {
            _sliderRepository = sliderRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Areas/AdminPanel/Views/ViewComponents/AdminSliderViewComponent.cshtml", await _sliderRepository.CountEntityAsync(e => e.Hidden == false && e.IsActive == true));
        }
    }
}
