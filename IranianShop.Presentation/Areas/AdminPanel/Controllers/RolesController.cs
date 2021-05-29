using IranianShop.Domain.Entities;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]

    public class RolesController : Controller
    {
        private readonly RoleManager<Role> _roleManager;
        private readonly IAlertService _alertService;

        public RolesController(RoleManager<Role> roleManager, IAlertService alertService)
        {
            _roleManager = roleManager;
            _alertService = alertService;
        }

        #region ListRoles

        public async Task<IActionResult> Index()
        {
            return View(await _roleManager.Roles.Where(e => e.Hidden == false).ToListAsync());
        }

        #endregion

        #region CreateRole

        public IActionResult Create()
        {
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DateCreated,DateModified,Hidden,DateOfHiding,Id,Name,NormalizedName,ConcurrencyStamp")] Role role)
        {
            if (ModelState.IsValid)
            {
                role.DateCreated = DateTime.Now;
                role.DateModified = DateTime.Now;
                role.Hidden = false;
                role.Id = Guid.NewGuid().ToString();

                IdentityResult result = await _roleManager.CreateAsync(role);

                if (result.Succeeded)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عملیات افزودن با شکست مواجه شد");
                    return RedirectToAction(nameof(Index));
                }
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region EditRole

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Role role = await _roleManager.Roles.SingleOrDefaultAsync(e => e.Hidden == false && e.Id == id);
            if (role == null)
            {
                return NotFound();
            }
            return PartialView(role);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("DateCreated,DateModified,Hidden,DateOfHiding,Id,Name,NormalizedName,ConcurrencyStamp")] Role role)
        {
            if (id != role.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    role.DateModified = DateTime.Now;
                    IdentityResult result = await _roleManager.UpdateAsync(role);
                    if (result.Succeeded)
                    {
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
                    }
                    else
                    {
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عملیات ویرایش با شکست مواجه شد");
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await RoleExistsAsync(role.Id))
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

        #region DeleteRole

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Role role = await _roleManager.Roles.SingleOrDefaultAsync(e => e.Hidden == false && e.Id == id);
            if (role == null)
            {
                return NotFound();
            }

            return PartialView(role);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            Role role = await _roleManager.FindByIdAsync(id);

            role.Hidden = true;
            role.DateOfHiding = DateTime.Now;

            IdentityResult result = await _roleManager.UpdateAsync(role);
            if (result.Succeeded)
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            }
            else
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عملیات حذف با شکست مواجه شد");
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region RoleExists

        private async Task<bool> RoleExistsAsync(string id)
        {
            Role role = await _roleManager.Roles.SingleOrDefaultAsync(e => e.Hidden == false && e.Id == id);
            if (role is not null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<IActionResult> VerifyRoleName(string roleName)
        {
            if (!string.IsNullOrEmpty(roleName))
            {
                if (await _roleManager.Roles.SingleOrDefaultAsync(e => e.Name.ToLower() == roleName.Trim().ToLower() && e.Hidden == false) is not null)
                {
                    return Json("این نقش کاربر قبلا مورد استفاده قرار گرفته است");
                }
                return Json(true);
            }
            return Json(false);
        }
        #endregion
    }
}
