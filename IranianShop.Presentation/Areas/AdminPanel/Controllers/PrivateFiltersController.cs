using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]

    public class PrivateFiltersController : Controller
    {
        private readonly IRepository<PrivateFilter> _filterRepository;
        private readonly IRepository<Group> _groupRepository;
        private readonly IAlertService _alertService;

        public PrivateFiltersController(IRepository<PrivateFilter> filterRepository, IAlertService alertService, IRepository<Group> groupRepository)
        {
            _filterRepository = filterRepository;
            _alertService = alertService;
            _groupRepository = groupRepository;
        }

        #region List

        public async Task<IActionResult> Index()
        {
            return View(await _filterRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, includes: e => e.Group));
        }

        #endregion

        #region Create

        public async Task<IActionResult> Create()
        {
            ViewData["GroupId"] = new SelectList(await _groupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "GroupName");
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GroupId,Title,Value,Id,DateCreated,DateModified,Hidden,DateOfHiding")] PrivateFilter privateFilter)
        {
            if (ModelState.IsValid)
            {
                if (await _filterRepository.EntityExistsAsync(e => e.Title.ToLower() == privateFilter.Title.Trim().ToLower() && e.Hidden == false && e.GroupId == privateFilter.GroupId))
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "این عنوان برای همین گروه موجود است");
                    return RedirectToAction(nameof(Index));
                }

                await _filterRepository.InsertEntityAsync(privateFilter);
                await _filterRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                return RedirectToAction(nameof(Index));
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از مقادیر نمی توانند خالی باشند");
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

            PrivateFilter privateFilter = await _filterRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == id, g => g.Group);

            if (privateFilter == null)
            {
                return NotFound();
            }

            ViewData["GroupId"] = new SelectList(await _groupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "GroupName", privateFilter.GroupId);
            return PartialView(privateFilter);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("GroupId,Title,Value,Id,DateCreated,DateModified,Hidden,DateOfHiding")] PrivateFilter privateFilter)
        {
            if (id != privateFilter.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _filterRepository.UpdateEntity(privateFilter);
                    await _filterRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await PrivateFilterExistsAsync(privateFilter.Id))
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
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از مقادیر نمی توانند خالی باشند");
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

            PrivateFilter privateFilter = await _filterRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == id, g => g.Group);
            if (privateFilter == null)
            {
                return NotFound();
            }

            return PartialView(privateFilter);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _filterRepository.DeleteEntityByIdAsync(id);
            await _filterRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Exists
        private async Task<bool> PrivateFilterExistsAsync(string id)
        {
            return await _filterRepository.EntityExistsAsync(i => i.Id == id && i.Hidden == false);
        }

        #endregion
    }
}
