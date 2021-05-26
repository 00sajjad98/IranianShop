using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Componnets.Home
{
    public class SliderViewComponent : ViewComponent
    {
        private readonly IRepository<Slider> _sliderRepository;
        public SliderViewComponent(IRepository<Slider> sliderRepository)
        {
            _sliderRepository = sliderRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Views/ViewComponents/Home/SliderViewComponent.cshtml", await _sliderRepository.GetEntitiesByConditionAsync(e=>e.Hidden==false&&e.IsActive==true));
        }
    }
}
