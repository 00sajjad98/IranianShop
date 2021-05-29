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

    public class SubgroupsController : Controller
    {
        private readonly IRepository<Group> _groupRepository;
        private readonly IRepository<Subgroup> _subgroupRepository;
        private readonly IAlertService _alertService;


        public SubgroupsController(IRepository<Group> groupRepository, IRepository<Subgroup> subgroupRepository, IAlertService alertService)
        {
            _groupRepository = groupRepository;
            _subgroupRepository = subgroupRepository;
            _alertService = alertService;
        }

        #region ListSubgroups

        public async Task<IActionResult> Index()
        {
            return View(await _subgroupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, includes: i => i.Group));
        }

        #endregion

        #region CreateSubgroup

        public async Task<IActionResult> Create()
        {
            ViewData["GroupId"] = new SelectList(await _groupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "GroupName");
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GroupId,SubgroupName,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Subgroup subgroup)
        {
            if (ModelState.IsValid)
            {
                await _subgroupRepository.InsertEntityAsync(subgroup);
                await _subgroupRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                return RedirectToAction(nameof(Index));
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region EditSubgroup

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Subgroup subgroup = await _subgroupRepository.GetEntityByConditionAsync(i => i.Id == id && i.Hidden == false, e => e.Group);
            if (subgroup == null)
            {
                return NotFound();
            }
            ViewData["GroupId"] = new SelectList(await _groupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "GroupName", subgroup.GroupId);
            return PartialView(subgroup);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("GroupId,SubgroupName,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Subgroup subgroup)
        {
            if (id != subgroup.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _subgroupRepository.UpdateEntity(subgroup);
                    await _subgroupRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await SubgroupExistsAsync(subgroup.Id))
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

        #region DeleteSubgroup

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Subgroup subgroup = await _subgroupRepository.GetEntityByConditionAsync(expression: e => e.Id == id && e.Hidden == false, includes: e => e.Group);
            if (subgroup == null)
            {
                return NotFound();
            }

            return PartialView(subgroup);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _subgroupRepository.DeleteEntityByIdAsync(id);
            await _subgroupRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region SubgroupExists
        private async Task<bool> SubgroupExistsAsync(string id)
        {
            return await _subgroupRepository.EntityExistsAsync(e => e.Id == id && e.Hidden == false);
        }

        public async Task<IActionResult> VerifySubgroupName(string subgroupName)
        {
            if (!string.IsNullOrEmpty(subgroupName))
            {
                if (await _subgroupRepository.EntityExistsAsync(e => e.SubgroupName.ToLower() == subgroupName.Trim().ToLower() && e.Hidden == false))
                {
                    return Json("این نام زیر گروه قبلا مورد استفاده قرار گرفته است");
                }
                return Json(true);
            }
            return Json(false);
        }
        #endregion
    }
}
