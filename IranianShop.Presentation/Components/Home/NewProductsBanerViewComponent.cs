using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Components.Home
{
    public class NewProductsBanerViewComponent : ViewComponent
    {
        private readonly IRepository<NewProduct> _newProductBanerRepository;
        public NewProductsBanerViewComponent(IRepository<NewProduct> newProductBanerRepository)
        {
            _newProductBanerRepository = newProductBanerRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Views/ViewComponents/Home/NewProductsBanerViewComponent.cshtml", await _newProductBanerRepository.GetEntitiesByFilterAsync(e => e.IsActive == true && e.Hidden == false, or => or.OrderByDescending(e => e.DateCreated), 2, 0, e => e.Product));
        }
    }
}
