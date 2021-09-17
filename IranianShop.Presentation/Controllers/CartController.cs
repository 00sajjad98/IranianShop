using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.Cart;
using IranianShop.Domain.ViewModels.DiscountCode;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using ZarinpalSandbox;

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
        private readonly IConfiguration _configuration;
        private readonly IRepository<Wallet> _walletRepository;
        private readonly ITodayDiscountService _todayDiscountService;
        private readonly ISenderService _senderService;

        public CartController(IRepository<Order> orderRepository, IRepository<OrderDetail> orderDetailRepository, UserManager<User> userManager, IOrderService orderService, IRepository<DiscountCode> discountCodeRepository, IAlertService alertService, IRepository<UserDiscountCode> userDiscountCode, IConfiguration configuration, IRepository<Wallet> walletRepository, ITodayDiscountService todayDiscountService, ISenderService senderService)
        {
            _orderDetailRepository = orderDetailRepository;
            _orderRepository = orderRepository;
            _userManager = userManager;
            _orderService = orderService;
            _discountCodeRepository = discountCodeRepository;
            _alertService = alertService;
            _userDiscountCode = userDiscountCode;
            _configuration = configuration;
            _walletRepository = walletRepository;
            _todayDiscountService = todayDiscountService;
            _senderService = senderService;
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
                ViewData["TotalPrice"] = _orderService.CalculateTotalPrice(orderDetails);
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
            _orderRepository.SaveChange();
            return View(order);
        }

        public IActionResult WayOfPayment(WayOfPaymentViewModel model)
        {
            switch (model.Payment)
            {
                case "wallet":
                    return Redirect("/Cart/PaymentFromWallet?orderId=" + model.OrderId);

                case "onlinePayment":
                    return Redirect("/Cart/Payment?orderId=" + model.OrderId);

                default:
                    return Redirect("/");
            }
        }

        public async Task<IActionResult> PaymentFromWallet(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
            {
                return NotFound();
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            Wallet userWallet = await _walletRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.UserId == userId);
            Order order = await _orderRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.IsFinal == false && e.UserId == userId);

            int toatalPrice = (order.TotalPirceAfterDiscount != 0) ? order.TotalPirceAfterDiscount : order.TotalPrice;

            if (userWallet.WalletBalance >= toatalPrice)
            {
                userWallet.WalletBalance -= toatalPrice;
                order.IsFinal = true;

                _walletRepository.UpdateEntity(userWallet);
                _orderRepository.UpdateEntity(order);
                await _orderRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "کاربر گرامی !", "عملیات پرداخت با موفقیت انجام شد");
                return Redirect("/");
            }
            else
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "کاربر گرامی !", "موجودی کیف پول شما کافی نمی باشد");
                return Redirect("/Cart/Index?userId=" + userId);
            }
        }

        public IActionResult DeleteProductFromCart(string orderDetailId, string orderId, string userId)
        {
            _orderDetailRepository.DeleteEntityByCondition(e => e.Id == orderDetailId && e.OrderId == orderId);
            _orderDetailRepository.SaveChange();
            Order order = _orderRepository.GetEntityByCondition(o => o.Id == orderId && o.Hidden == false && o.UserId == userId);
            order.TotalPrice = _orderService.CalculateTotalPrice(_orderDetailRepository.GetEntitiesByCondition(e => e.OrderId == orderId && e.Hidden == false));
            _orderRepository.UpdateEntity(order);
            _orderRepository.SaveChange();
            return Redirect("/Cart?userId=" + userId);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EnableDiscountCode(ActivationDiscountCodeViewModel model)
        {
            List<OrderDetail> orderDetails = await _orderDetailRepository.GetEntitiesByConditionAsync(e => e.Hidden == false && e.OrderId == model.OrderId, null, i => i.Product);

            if (_todayDiscountService.TheseProductsAreInTheTodayDiscount(orderDetails.Select(f => f.ProductId).ToList()))
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.info, "کاربر گرامی !", "کالاهایی که در تخفیفات امروز قرار دارند نمی توانند کد تخفیف بگیرند");
                return Redirect("/Cart/ConfirmCart?orderId=" + model.OrderId);
            }

            DiscountCode code = await _discountCodeRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.IsActive == true && e.DiscountCodeName.ToLower() == model.DiscountCodeName.ToLower());

            if (code is null)
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "کاربر گرامی !", "چنین کد تخفیفی یافت نشد");
                return Redirect("/Cart/ConfirmCart?orderId=" + model.OrderId);
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            UserDiscountCode userDiscountCode = await _userDiscountCode.GetEntityByConditionAsync(e => e.Hidden == false && e.UserId == userId && e.DiscountCodeId == code.Id);

            if (userDiscountCode is not null)
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "جناب زرنگ !", "فقط یکبار می تونی از کد تخفیف استفاده کنی");
                return Redirect("/Cart/ConfirmCart?orderId=" + model.OrderId);
            }

            Order order = await _orderRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.IsFinal == false && e.Id == model.OrderId);

            order.DiscountCodeId = code.Id;
            order.TotalPirceAfterDiscount = order.TotalPrice - ((order.TotalPrice * code.DiscountAmount) / 100);
            _orderRepository.UpdateEntity(order);

            await _userDiscountCode.InsertEntityAsync(new UserDiscountCode
            {
                UserId = userId,
                DiscountCodeId = code.Id
            });

            await _orderRepository.SaveChangeAsync();

            TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "کاربر گرامی !", "کد تخفیف شما با موفقیت اعمال شد");
            return Redirect("/Cart/ConfirmCart?orderId=" + model.OrderId);
        }

        public async Task<IActionResult> Payment(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
            {
                return NotFound();
            }

            Order order = await _orderRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.IsFinal == false && e.Id == orderId && e.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier));

            if (order is null)
            {
                return NotFound();
            }

            int amount = (order.TotalPirceAfterDiscount != 0) ? order.TotalPirceAfterDiscount : order.TotalPrice;

            Payment payment = new Payment(amount);

            var result = payment.PaymentRequest($"پرداخت فاکتور {order.Id}", "https://localhost:44354/Cart/ConfirmPayment?orderId=" + order.Id).Result;

            if (result.Status == 100)
            {
                return Redirect("https://sandbox.zarinpal.com/pg/StartPay/" + result.Authority);
            }

            TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.info, "کاربر گرامی", "مشکلی در درگاه پرداخت به وجود آمده است لطفا لحظاتی دیگر اقدام به پرداخت کنید");
            return Redirect("/");

        }

        public async Task<IActionResult> ConfirmPayment(string orderId)
        {
            if (string.IsNullOrEmpty(orderId))
            {
                return NotFound();
            }

            if (HttpContext.Request.Query["Status"] != "" && HttpContext.Request.Query["Status"].ToString().ToLower() == "ok" && HttpContext.Request.Query["Authority"] != "")
            {
                string authority = HttpContext.Request.Query["Authority"].ToString();
                Order order = await _orderRepository.GetEntityByIdAsync(orderId);

                int amount = (order.TotalPirceAfterDiscount != 0) ? order.TotalPirceAfterDiscount : order.TotalPrice;

                Payment payment = new Payment(amount);

                var result = payment.Verification(authority).Result;

                if (result.Status == 100)
                {
                    order.IsFinal = true;
                    _orderRepository.UpdateEntity(order);
                    await _orderRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "کاربر گرامی", "پرداخت شما با موفقیت انجام شد");
                    await SendSmsForSuccessPayment(order.UserId, result.RefId.ToString(), amount);
                    return Redirect("/");
                }
                else
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "کاربر گرامی", "  تراکنش شما موفقیت آمیز نبــود ");
                    return Redirect("/");
                }
            }

            if (HttpContext.Request.Query["Status"] != "" && HttpContext.Request.Query["Status"].ToString().ToLower() == "nok" && HttpContext.Request.Query["Authority"] != "")
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "کاربر گرامی", "تراکنش شما لغو شد");
                return Redirect("/");
            }

            return NotFound();
        }


        private async Task SendSmsForSuccessPayment(string userId, string refId, int AmountPaid)
        {
            User user = await _userManager.FindByIdAsync(userId);

            if (!string.IsNullOrEmpty(user.PhoneNumber))
            {
                string[] phoneNumbers = new string[] { user.PhoneNumber.ToString() };
                string api = _configuration["ParsGreenConfig:ParsGreenSendDesiredSmsApiUrl"];
                string auth = _configuration["ParsGreenConfig:ParsGreenAPIKey"];
                await _senderService.SendDesiredSms(api, auth, phoneNumbers, $"پرداخت شما با موفقیت انجام شد \n شماره پیگیری شما : {refId} \n مبلغ پرداختی شما : { AmountPaid.ToString("#,0") } \n فروشگاه ایرانیان");
            }
        }
    }
}
