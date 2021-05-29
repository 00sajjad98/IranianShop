using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]

    public class FeaturesController : Controller
    {
        private readonly IRepository<Feature> _featureRepository;
        private readonly IRepository<Group> _groupRepository;
        private readonly IAlertService _alertService;

        public FeaturesController(IRepository<Feature> featureRepository, IRepository<Group> groupRepository, IAlertService alertService)
        {
            _featureRepository = featureRepository;
            _groupRepository = groupRepository;
            _alertService = alertService;
        }


        #region ListFeatures

        public async Task<IActionResult> Index()
        {
            return View(await _featureRepository.GetEntitiesByConditionAsync(e => e.Hidden == false));
        }

        #endregion

        #region CreateFeature

        public IActionResult Create()
        {
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FeatureTitle,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Feature feature)
        {
            if (ModelState.IsValid)
            {
                await _featureRepository.InsertEntityAsync(feature);
                await _featureRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                return RedirectToAction(nameof(Index));
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region EditFeature

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Feature feature = await _featureRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false);
            if (feature == null)
            {
                return NotFound();
            }
            return PartialView(feature);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("FeatureTitle,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Feature feature)
        {
            if (id != feature.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _featureRepository.UpdateEntity(feature);
                    await _featureRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await FeatureExistsAsync(feature.Id))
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

        #region DeleteFeature

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Feature feature = await _featureRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == id);
            if (feature == null)
            {
                return NotFound();
            }

            return PartialView(feature);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _featureRepository.DeleteEntityByIdAsync(id);
            await _featureRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region FeatureExists
        private async Task<bool> FeatureExistsAsync(string id)
        {
            return await _featureRepository.EntityExistsAsync(i => i.Id == id && i.Hidden == false);
        }

        public async Task<IActionResult> VerifyFeatureName(string featureName)
        {
            if (!string.IsNullOrEmpty(featureName))
            {
                if (await _featureRepository.EntityExistsAsync(e => e.FeatureTitle.ToLower() == featureName.Trim().ToLower() && e.Hidden == false))
                {
                    return Json("این عنوان ویژگی قبلا مورد استفاده قرار گرفته است");
                }
                return Json(true);
            }
            return Json(false);
        }
        #endregion
    }
}
