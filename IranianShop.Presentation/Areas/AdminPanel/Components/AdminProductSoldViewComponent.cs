using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.Factor;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Components
{
    public class AdminProductSoldViewComponent : ViewComponent
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderDetail> _orderDetailRepository;

        public AdminProductSoldViewComponent(IRepository<Order> orderRepository, IRepository<OrderDetail> orderDetailRepository)
        {
            _orderRepository = orderRepository;
            _orderDetailRepository = orderDetailRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            List<LastProductSoldViewModel> models = new List<LastProductSoldViewModel>();
            List<Order> orders = await _orderRepository.GetEntitiesByFilterAsync(e => e.Hidden == false && e.IsFinal == true, f => f.OrderByDescending(e => e.DateCreated), 10, 0, i => i.User, i => i.DiscountCode);
            foreach (var order in orders)
            {
                List<OrderDetail> orderDetails = await _orderDetailRepository.GetEntitiesByConditionAsync(e => e.Hidden == false && e.OrderId == order.Id, null, e => e.Product);
                List<string> productImges = new List<string>();
                foreach (var item in orderDetails)
                {
                    productImges.Add(item.Product.Image);
                }

                models.Add(new LastProductSoldViewModel
                {
                    UserName = order.User.UserName,
                    TotalPrice = (order.TotalPirceAfterDiscount == 0) ? order.TotalPrice : order.TotalPirceAfterDiscount,
                   ProductsImages=productImges
                });
            }

            return View("/Areas/AdminPanel/Views/ViewComponents/AdminProductSoldViewComponent.cshtml", models);
        }
    }
}
