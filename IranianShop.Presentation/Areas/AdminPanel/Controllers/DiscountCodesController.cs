using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IranianShop.Service.Enums.Alert;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class DiscountCodesController : Controller
    {
        private readonly IRepository<DiscountCode> _discountCodeRepository;
        private readonly IAlertService _alertService;
        public DiscountCodesController(IRepository<DiscountCode> discountCodeRepository, IAlertService alertService)
        {
            _discountCodeRepository = discountCodeRepository;
            _alertService = alertService;
        }

        #region ListDiscountCodes

        public async Task<IActionResult> Index()
        {
            return View(await _discountCodeRepository.GetEntitiesByConditionAsync(e => e.Hidden == false));
        }

        #endregion

        #region CreateDiscountCode

        public IActionResult Create()
        {
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DiscountCodeName,DiscountAmount,IsActive,Id,DateCreated,DateModified,Hidden,DateOfHiding")] DiscountCode discountCode)
        {
            if (ModelState.IsValid)
            {
                await _discountCodeRepository.InsertEntityAsync(discountCode);
                await _discountCodeRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");

                return RedirectToAction(nameof(Index));
            }

            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region EditDiscountCode

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var discountCode = await _discountCodeRepository.GetEntityByIdAsync(id);
            if (discountCode == null)
            {
                return NotFound();
            }
            return PartialView(discountCode);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("DiscountCodeName,DiscountAmount,IsActive,Id,DateCreated,DateModified,Hidden,DateOfHiding")] DiscountCode discountCode)
        {
            if (id != discountCode.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _discountCodeRepository.UpdateEntity(discountCode);
                    await _discountCodeRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await DiscountCodeExistsAsync(discountCode.Id))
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

        #region DeleteDiscountCode

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var discountCode = await _discountCodeRepository.GetEntityByIdAsync(id);
            if (discountCode == null)
            {
                return NotFound();
            }

            return PartialView(discountCode);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var discountCode = await _discountCodeRepository.GetEntityByIdAsync(id);
            _discountCodeRepository.DeleteEntity(discountCode);
            await _discountCodeRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region DiscountCodeExists

        private async Task<bool> DiscountCodeExistsAsync(string id)
        {
            return await _discountCodeRepository.EntityExistsAsync(i => i.Id == id);
        }

        #endregion

    }
}
