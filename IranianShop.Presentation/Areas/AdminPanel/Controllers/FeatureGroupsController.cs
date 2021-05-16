using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.ApploicationDbContext;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using IranianShop.Service.Enums.Alert;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class FeatureGroupsController : Controller
    {
        private readonly IRepository<FeatureGroup> _featureGroupRepository;
        private readonly IRepository<Feature> _featureRepository;
        private readonly IRepository<Group> _groupRepository;
        private readonly IAlertService _alertService;

        public FeatureGroupsController(IRepository<FeatureGroup> featureGroupRepository, IRepository<Feature> featureRepository, IRepository<Group> groupRepository, IAlertService alertService)
        {
            _featureGroupRepository = featureGroupRepository;
            _featureRepository = featureRepository;
            _groupRepository = groupRepository;
            _alertService = alertService;
        }


        #region List

        public async Task<IActionResult> Index()
        {
            return View(await _featureGroupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, f => f.Group, f => f.Feature));
        }
        #endregion

        #region Create

        public async Task<IActionResult> Create()
        {
            ViewData["FeatureId"] = new SelectList(await _featureRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "FeatureTitle");
            ViewData["GroupId"] = new SelectList(await _groupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "GroupName");
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FeatureId,GroupId,Id,DateCreated,DateModified,Hidden,DateOfHiding")] FeatureGroup featureGroup)
        {
            if (ModelState.IsValid)
            {
                await _featureGroupRepository.InsertEntityAsync(featureGroup);
                await _featureGroupRepository.SaveChangeAsync();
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

            FeatureGroup featureGroup = await _featureGroupRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false);
            if (featureGroup == null)
            {
                return NotFound();
            }
            ViewData["FeatureId"] = new SelectList(await _featureRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "FeatureTitle", featureGroup.FeatureId);
            ViewData["GroupId"] = new SelectList(await _groupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "GroupName", featureGroup.GroupId);
            return PartialView(featureGroup);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("FeatureId,GroupId,Id,DateCreated,DateModified,Hidden,DateOfHiding")] FeatureGroup featureGroup)
        {
            if (id != featureGroup.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _featureGroupRepository.UpdateEntity(featureGroup);
                    await _featureGroupRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await FeatureGroupExistsAsync(featureGroup.Id))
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

            FeatureGroup featureGroup = await _featureGroupRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false);
            if (featureGroup == null)
            {
                return NotFound();
            }

            return PartialView(featureGroup);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _featureGroupRepository.DeleteEntityByIdAsync(id);
            await _featureGroupRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Exists

        private async Task<bool> FeatureGroupExistsAsync(string id)
        {
            return await _featureGroupRepository.EntityExistsAsync(i => i.Id == id && i.Hidden == false);
        }
      
        #endregion
    }
}
