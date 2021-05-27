using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.Factor;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Components
{
    public class AdminProductSoldViewComponent : ViewComponent
    {
        private readonly IOrderService _orderService;
        public AdminProductSoldViewComponent(IOrderService orderService)
        {
            _orderService = orderService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<LastProductSoldViewModel> models = await _orderService.lastProductsSoldAsync(10, 0);
            return View("/Areas/AdminPanel/Views/ViewComponents/AdminProductSoldViewComponent.cshtml", (models is not null) ? models : new List<LastProductSoldViewModel>());
        }
    }
}
