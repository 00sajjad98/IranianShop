using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]

    public class FactorsController : Controller
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderDetail> _orderDetailRepository;

        public FactorsController(IRepository<Order> orderRepository, IRepository<OrderDetail> orderDetailRepository)
        {
            _orderRepository = orderRepository;
            _orderDetailRepository = orderDetailRepository;
        }

        #region List
        public async Task<IActionResult> Index()
        {
            return View(await _orderRepository.GetEntitiesByConditionAsync(e => e.Hidden == false && e.IsFinal == true, or => or.OrderBy(f => f.DateCreated), f => f.User, f => f.DiscountCode));
        }
        #endregion

        #region Detail

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            List<OrderDetail> orderDetails = await _orderDetailRepository.GetEntitiesByConditionAsync(e => e.Hidden == false && e.OrderId == id, null, e => e.Product, e => e.Order);

            if (orderDetails is null)
            {
                return NotFound();
            }

            return View(orderDetails);
        }

        #endregion
    }
}
