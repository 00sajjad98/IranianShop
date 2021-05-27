using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]

    public class OrdersController : Controller
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<DiscountCode> _discountCodeRepository;
        private readonly UserManager<User> _userManager;
        private readonly IAlertService _alertService;

        public OrdersController(IRepository<Order> orderRepository, IRepository<DiscountCode> discountCodeRepository, UserManager<User> userManager, IAlertService alertService)
        {
            _orderRepository = orderRepository;
            _discountCodeRepository = discountCodeRepository;
            _userManager = userManager;
            _alertService = alertService;
        }


        #region ListOrders

        public async Task<IActionResult> Index()
        {
            return View(await _orderRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, f => f.User, f => f.DiscountCode));
        }

        #endregion

        #region DetailOrder

        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Order order = await _orderRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false, f => f.User, f => f.DiscountCode);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        #endregion

        #region DeleteOrder

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Order order = await _orderRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false, f => f.User, f => f.DiscountCode);

            if (order == null)
            {
                return NotFound();
            }

            return PartialView(order);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _orderRepository.DeleteEntityByIdAsync(id);
            await _orderRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
