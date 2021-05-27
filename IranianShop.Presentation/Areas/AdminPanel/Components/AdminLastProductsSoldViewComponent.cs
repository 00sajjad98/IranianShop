using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Components
{
    public class AdminLastProductsSoldViewComponent : ViewComponent
    {
        private readonly IRepository<OrderDetail> _orderDetailRepository;
        public AdminLastProductsSoldViewComponent(IRepository<OrderDetail> orderDetailRepository)
        {
            _orderDetailRepository = orderDetailRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Areas/AdminPanel/Views/ViewComponents/AdminLastProductsSoldViewComponent.cshtml", await _orderDetailRepository.GetEntitiesByFilterAsync(e => e.Hidden == false, or => or.OrderByDescending(e => e.DateCreated), 10, 0, f => f.Product, f => f.Order, f => f.Order.User, f => f.Order.DiscountCode));
        }
    }
}
