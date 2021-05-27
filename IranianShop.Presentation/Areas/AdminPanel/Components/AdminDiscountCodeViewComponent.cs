using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Components
{
    public class AdminDiscountCodeViewComponent:ViewComponent
    {
        private readonly IRepository<DiscountCode> _discountCodeRepository;
        public AdminDiscountCodeViewComponent(IRepository<DiscountCode> discountCodeRepository)
        {
            _discountCodeRepository = discountCodeRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Areas/AdminPanel/Views/ViewComponents/AdminDiscountCodeViewComponent.cshtml", await _discountCodeRepository.CountEntityAsync(e => e.Hidden == false && e.IsActive == true));
        }
    }
}
