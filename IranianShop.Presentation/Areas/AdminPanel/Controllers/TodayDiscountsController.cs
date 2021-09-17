using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]

    public class TodayDiscountsController : Controller
    {

        private readonly IRepository<TodayDiscount> _todayDiscountRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IAlertService _alertService;
        private readonly ITodayDiscountService _todayDiscountService;

        public TodayDiscountsController(IRepository<TodayDiscount> todayDiscountRepository, IRepository<Product> productRepository, IAlertService alertService, ITodayDiscountService todayDiscountService)
        {
            _todayDiscountRepository = todayDiscountRepository;
            _productRepository = productRepository;
            _alertService = alertService;
            _todayDiscountService = todayDiscountService;
        }

        #region ListProducts

        public async Task<IActionResult> Index()
        {
            return View(await _todayDiscountRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, f => f.Product));
        }

        #endregion

        #region AddProductToTodayDiscount

        public async Task<IActionResult> Create()
        {
            List<TodayDiscount> todayDiscounts = _todayDiscountRepository.GetEntitiesByCondition(null, null, f => f.Product);
            List<Product> products = await _productRepository.GetEntitiesByConditionAsync(e => e.Hidden == false);
            List<Product> models = new List<Product>();
            models.AddRange(products);
            foreach (var item in products)
            {
                if (todayDiscounts.Any(e => e.ProductId == item.Id && e.Hidden == false))
                {
                    var s = models.Single(e => e.Id == item.Id);
                    models.Remove(s);
                }
            }
            ViewData["ProductId"] = new SelectList(models, "Id", "ProductName");
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,DiscountAmount,PriceAfterDiscount,IsActive,Id,DateCreated,DateModified,Hidden,DateOfHiding")] TodayDiscount todayDiscount)
        {
            if (ModelState.IsValid)
            {
                Product product = await _productRepository.GetEntityByIdAsync(todayDiscount.ProductId);
                todayDiscount.PriceAfterDiscount = _todayDiscountService.CalculatePriceAfterDiscount(todayDiscount.DiscountAmount, product.Price);

                await _todayDiscountRepository.InsertEntityAsync(todayDiscount);
                await _todayDiscountRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                return RedirectToAction(nameof(Index));
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Edit

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            TodayDiscount todayDiscount = await _todayDiscountRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false, f => f.Product);
            if (todayDiscount == null)
            {
                return NotFound();
            }
            ViewData["ProductId"] = new SelectList(await _productRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "ProductName", todayDiscount.ProductId);
            return PartialView(todayDiscount);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("ProductId,DiscountAmount,PriceAfterDiscount,IsActive,Id,DateCreated,DateModified,Hidden,DateOfHiding")] TodayDiscount todayDiscount, string Price, byte PrevDiscountAmount)
        {
            if (id != todayDiscount.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (PrevDiscountAmount != todayDiscount.DiscountAmount)
                    {
                        todayDiscount.PriceAfterDiscount = _todayDiscountService.CalculatePriceAfterDiscount(todayDiscount.DiscountAmount, Convert.ToInt32(Price));
                    }

                    _todayDiscountRepository.UpdateEntity(todayDiscount);
                    await _todayDiscountRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await TodayDiscountExistsAsync(todayDiscount.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            TodayDiscount todayDiscount = await _todayDiscountRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false, f => f.Product);
            if (todayDiscount == null)
            {
                return NotFound();
            }

            return PartialView(todayDiscount);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _todayDiscountRepository.DeleteEntityByIdAsync(id);
            await _todayDiscountRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Exists

        private async Task<bool> TodayDiscountExistsAsync(string id)
        {
            return await _todayDiscountRepository.EntityExistsAsync(i => i.Id == id && i.Hidden == false);
        }

        #endregion
    }
}
