using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using IranianShop.Service.Enums.Alert;

namespace IranianShop.Presentation.Controllers
{
    [Authorize]
    public class CartController : Controller
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderDetail> _orderDetailRepository;
        private readonly UserManager<User> _userManager;
        private readonly IOrderService _orderService;
        private readonly IRepository<DiscountCode> _discountCodeRepository;
        private readonly IAlertService _alertService;
        private readonly IRepository<UserDiscountCode> _userDiscountCode;

        public CartController(IRepository<Order> orderRepository, IRepository<OrderDetail> orderDetailRepository, UserManager<User> userManager, IOrderService orderService, IRepository<DiscountCode> discountCodeRepository, IAlertService alertService, IRepository<UserDiscountCode> userDiscountCode)
        {
            _orderDetailRepository = orderDetailRepository;
            _orderRepository = orderRepository;
            _userManager = userManager;
            _orderService = orderService;
            _discountCodeRepository = discountCodeRepository;
            _alertService = alertService;
            _userDiscountCode = userDiscountCode;
        }

        public async Task<IActionResult> Index(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return NotFound();
            }

            User user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return NotFound();
            }

            if (User.FindFirst(ClaimTypes.NameIdentifier).Value != user.Id)
            {
                return NotFound();
            }

            Order order = await _orderRepository.GetEntityByConditionAsync(e => e.UserId == userId && e.Hidden == false && e.IsFinal == false, i => i.User);

            if (order is null)
            {
                order = new Order()
                {
                    UserId = userId,
                    IsFinal = false,
                };
                await _orderRepository.InsertEntityAsync(order);
                await _orderRepository.SaveChangeAsync();
                return View(null);
            }
            else
            {
                List<OrderDetail> orderDetails = await _orderDetailRepository.GetEntitiesByConditionAsync(e => e.Hidden == false && e.OrderId == order.Id, or => or.OrderByDescending(e => e.DateCreated), i => i.Product, i => i.Order);
                ViewData["orderId"] = order.Id;
                return View(orderDetails);
            }

        }

        public async Task<IActionResult> ConfirmCart(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
            {
                return NotFound();
            }

            Order order = await _orderRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == orderId, i => i.User, i => i.DiscountCode);

            if (order is null)
            {
                return NotFound();
            }

            List<OrderDetail> orderDetails = await _orderDetailRepository.GetEntitiesByConditionAsync(e => e.Hidden == false && e.OrderId == order.Id, null, i => i.Order);
            order.TotalPrice = _orderService.CalculateTotalPrice(orderDetails);

            _orderRepository.UpdateEntity(order);
            await _orderRepository.SaveChangeAsync();

            return View(order);
        }

        public IActionResult DeleteProductFromCart(string orderDetailId, string orderId, string userId)
        {
            _orderDetailRepository.DeleteEntityByCondition(e => e.Id == orderDetailId && e.OrderId == orderId);
            _orderDetailRepository.SaveChange();
            return Redirect("/Cart?userId=" + userId);
        }

        public async Task<bool> EnableDiscountCode(string discountcodeName, string orderId)
        {
            DiscountCode discountCode = await _discountCodeRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.IsActive == true && e.DiscountCodeName == discountcodeName);
            if (discountCode is not null)
            {
                UserDiscountCode userDiscountCode = await _userDiscountCode.GetEntityByConditionAsync(e => e.Hidden == false && e.DiscountCodeId == discountCode.Id && e.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier));

                if (userDiscountCode is null)
                {
                    Order order = await _orderRepository.GetEntityByIdAsync(orderId);
                    order.UseDiscountCode = true;
                    order.DiscountCodeId = discountCode.Id;
                    order.TotalPirceAfterDiscount = order.TotalPrice - ((order.TotalPrice * discountCode.DiscountAmount) / 100);
                    _orderRepository.UpdateEntity(order);
                    await _orderRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "کد تخفیف شما با موفقیت ثبت شد");
                    return true;
                }
                else
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "شما قبلا از این کد تخفیف استفاده کرده اید");
                    return false;
                }
            }
            else
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "کد تخفیفی یافت نشد");
                return false;
            }
        }
    }
}
