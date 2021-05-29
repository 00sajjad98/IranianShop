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
    public class GroupsController : Controller
    {
        private readonly IRepository<Group> _groupRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IAlertService _alertService;
        public GroupsController(IRepository<Group> groupRepository, IRepository<Category> categoryRepository, IAlertService alertService)
        {
            _groupRepository = groupRepository;
            _categoryRepository = categoryRepository;
            _alertService = alertService;
        }

        #region ListGroups

        public async Task<IActionResult> Index()
        {
            return View(await _groupRepository.GetEntitiesByConditionAsync(expression: e => e.Hidden == false, includes: c => c.Category));
        }

        #endregion

        #region CreateGroup

        public async Task<IActionResult> Create()
        {
            ViewData["CategoryId"] = new SelectList(await _categoryRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "CategoryName");
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryId,GroupName,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Group group)
        {
            if (ModelState.IsValid)
            {
                await _groupRepository.InsertEntityAsync(group);
                await _groupRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                return RedirectToAction(nameof(Index));
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region EditGroup

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Group group = await _groupRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false, e => e.Category);
            if (group == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(await _categoryRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "CategoryName", group.CategoryId);
            return PartialView(group);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("CategoryId,GroupName,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Group group)
        {
            if (id != group.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _groupRepository.UpdateEntity(group);
                    await _groupRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await GroupExistsAsync(group.Id))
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

        #region DeleteGroup

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Group group = await _groupRepository.GetEntityByConditionAsync(i => i.Id == id && i.Hidden == false, f => f.Category);
            if (group == null)
            {
                return NotFound();
            }

            return PartialView(group);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _groupRepository.DeleteEntityByIdAsync(id);
            await _groupRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region GropuExists
        private async Task<bool> GroupExistsAsync(string id)
        {
            return await _groupRepository.EntityExistsAsync(i => i.Id == id && i.Hidden == false);
        }

        public async Task<IActionResult> VerifyGroupName(string groupName)
        {
            if (!string.IsNullOrEmpty(groupName))
            {
                if (await _groupRepository.EntityExistsAsync(e => e.GroupName.ToLower() == groupName.Trim().ToLower() && e.Hidden == false))
                {
                    return Json("این نام گروه قبلا مورد استفاده قرار گرفته است");
                }
                return Json(true);
            }
            return Json(false);
        }
        #endregion
    }
}
