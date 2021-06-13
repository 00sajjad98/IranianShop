using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.Product;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]

    public class ProductFeaturesController : Controller
    {
        private readonly IRepository<ProductFeature> _productFeatureRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Feature> _featureRepository;
        private readonly IRepository<FeatureGroup> _featureGroupRepository;
        private readonly IAlertService _alertService;
        public ProductFeaturesController(IRepository<ProductFeature> productFeatureRepository, IRepository<Product> productRepository, IRepository<Feature> featureRepository, IAlertService alertService, IRepository<FeatureGroup> featureGroupRepository)
        {
            _featureRepository = featureRepository;
            _productFeatureRepository = productFeatureRepository;
            _featureGroupRepository = featureGroupRepository;
            _productRepository = productRepository;
            _alertService = alertService;
        }

        #region ListProductFeature

        public async Task<IActionResult> Index()
        {
            return View(await _productFeatureRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, f => f.Feature, f => f.Product));
        }

        #endregion

        #region CreateProductFeature

        public async Task<IActionResult> Create()
        {
            //ViewData["FeatureId"] = new SelectList(await _featureRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "FeatureTitle");
            ViewData["ProductId"] = new SelectList(await _productRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "ProductName");
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,FeatureId,Value,Id,DateCreated,DateModified,Hidden,DateOfHiding")] ProductFeature productFeature)
        {
            if (ModelState.IsValid)
            {
                if (await _featureGroupRepository.EntityExistsAsync(i => i.FeatureId == productFeature.FeatureId && i.Hidden == false))
                {
                    string groupIdFromProduct = _productRepository.GetEntityByCondition(e => e.Hidden == false && e.Id == productFeature.ProductId, f => f.Subgroup.Group, f => f.Subgroup).Subgroup.Group.Id;
                    FeatureGroup featureGroups = _featureGroupRepository.GetEntityByCondition(e => e.FeatureId == productFeature.FeatureId && e.GroupId == groupIdFromProduct && e.Hidden == false);
                    if (featureGroups is null)
                    {
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "این ویژگی مناسب این محصول نمی باشد");
                        return RedirectToAction(nameof(Index));
                    }
                }

                if (await _productFeatureRepository.EntityExistsAsync(e => e.ProductId == productFeature.ProductId && e.FeatureId == productFeature.FeatureId && e.Hidden == false))
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "این ویژگی قبلا برای این محصول ثبت شده است");
                    return RedirectToAction(nameof(Index));
                }

                await _productFeatureRepository.InsertEntityAsync(productFeature);
                await _productFeatureRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                return RedirectToAction(nameof(Index));
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region EditProductFeature

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ProductFeature productfeature = await _productFeatureRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == id, f => f.Feature, f => f.Product);
            if (productfeature == null)
            {
                return NotFound();
            }
            ViewData["FeatureId"] = new SelectList(await _featureRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "FeatureTitle", productfeature.FeatureId);
            ViewData["ProductId"] = new SelectList(await _productRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "ProductName", productfeature.ProductId);
            return PartialView(productfeature);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("productid,featureid,value,id,datecreated,datemodified,hidden,dateofhiding")] ProductFeature productFeature)
        {
            if (id != productFeature.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (await _featureGroupRepository.EntityExistsAsync(i => i.FeatureId == productFeature.FeatureId && i.Hidden == false))
                    {
                        string groupIdFromProduct = _productRepository.GetEntityByCondition(e => e.Hidden == false && e.Id == productFeature.ProductId, f => f.Subgroup.Group, f => f.Subgroup).Subgroup.Group.Id;
                        FeatureGroup featureGroups = _featureGroupRepository.GetEntityByCondition(e => e.FeatureId == productFeature.FeatureId && e.GroupId == groupIdFromProduct && e.Hidden == false);
                        if (featureGroups is null)
                        {
                            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "این ویژگی مناسب این محصول نمی باشد");
                            return RedirectToAction(nameof(Index));
                        }
                    }
                    _productFeatureRepository.UpdateEntity(productFeature);
                    await _productFeatureRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await ProductFeatureExistsAsync(productFeature.Id))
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

        #region DeleteProductFeature

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ProductFeature productfeature = await _productFeatureRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false, f => f.Feature, f => f.Product);
            if (productfeature == null)
            {
                return NotFound();
            }

            return PartialView(productfeature);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _productFeatureRepository.DeleteEntityByIdAsync(id);
            await _productFeatureRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region ProductFeatureExists

        private async Task<bool> ProductFeatureExistsAsync(string id)
        {
            return await _productFeatureRepository.EntityExistsAsync(i => i.Id == id && i.Hidden == false);
        }
        #endregion

        public async Task<List<ProductFeatureOnAdminViewModel>> GetProductFeatures(string productId)
        {
            List<ProductFeatureOnAdminViewModel> models = new List<ProductFeatureOnAdminViewModel>();
            Product product = await _productRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == productId, o => o.Subgroup);
            List<FeatureGroup> featureGroups = await _featureGroupRepository.GetEntitiesByConditionAsync(f => f.Hidden == false);
            List<Feature> Features = await _featureRepository.GetEntitiesByConditionAsync(e => e.Hidden == false);
            List<Feature> publicFeatures = Features.Where(e => !featureGroups.Any(f => f.FeatureId == e.Id) || featureGroups.Any(e => e.GroupId == product.Subgroup.GroupId)).Select(e => e).ToList();

            foreach (var item in publicFeatures)
            {
                models.Add(new ProductFeatureOnAdminViewModel
                {
                    FeatureId = item.Id,
                    FeatureTitle = item.FeatureTitle
                });
            }

            List<ProductFeature> productFeatures = await _productFeatureRepository.GetEntitiesByConditionAsync(f => f.Hidden == false && f.ProductId == productId, null, i => i.Product, i => i.Feature);
            foreach (var item in productFeatures)
            {
                models.Add(new ProductFeatureOnAdminViewModel
                {
                    FeatureId = item.FeatureId,
                    FeatureTitle = item.Feature.FeatureTitle
                });
            }

            return models.Distinct().ToList();
        }
    }
}
