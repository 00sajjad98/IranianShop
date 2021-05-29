using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Enums.Images;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]

    public class BrandsController : Controller
    {

        private readonly IRepository<Brand> _brandRepository;
        private readonly IImageService _imageService;
        private readonly IAlertService _alertService;

        public BrandsController(IRepository<Brand> brandRepository, IImageService imageService, IAlertService alertService)
        {
            _brandRepository = brandRepository;
            _imageService = imageService;
            _alertService = alertService;
        }

        #region ListBrands

        public async Task<IActionResult> Index()
        {
            return View(await _brandRepository.GetEntitiesByConditionAsync(e => e.Hidden == false));
        }

        #endregion

        #region CreateBrand

        public IActionResult Create()
        {
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BrandName,Image,AltImage,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Brand brand, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image is not null)
                {
                    if (_imageService.CheckContentImage(Image))
                    {

                        brand.Image = _imageService.GenerateImageNameWithFormat(Image);
                        string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Brands, brand.Image);
                        string ThumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.Brands, "");
                        await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                        _imageService.CreateThumbnailImage(mainPhotoPath, ThumbnailPhotoPath);

                        await _brandRepository.InsertEntityAsync(brand);
                        await _brandRepository.SaveChangeAsync();
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                        return RedirectToAction(nameof(Index));
                    }
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس توسط سیستم پذیرفته نشد");
                    return RedirectToAction(nameof(Index));
                }
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس نمی تواند خالی باشد");
                return RedirectToAction(nameof(Index));
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region EditBrand

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Brand brand = await _brandRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == id);
            if (brand == null)
            {
                return NotFound();
            }
            return PartialView(brand);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("BrandName,Image,AltImage,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Brand brand, IFormFile Image)
        {
            if (id != brand.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (Image is not null)
                    {
                        if (_imageService.CheckContentImage(Image))
                        {
                            _imageService.DeletePhoto(PhotoType.MainPhoto, ImageDirectoryName.Brands, brand.Image);
                            _imageService.DeletePhoto(PhotoType.ThumbnailPhoto, ImageDirectoryName.Brands, brand.Image);

                            brand.Image = _imageService.GenerateImageNameWithFormat(Image);
                            string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Brands, brand.Image);
                            string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.Brands, "");
                            await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                            _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);
                        }
                        else
                        {
                            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس توسط سیستم پذیرفته نشد");
                            return RedirectToAction(nameof(Index));
                        }
                    }

                    _brandRepository.UpdateEntity(brand);
                    await _brandRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await BrandExistsAsync(brand.Id))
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

        #region DeleteBrand

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Brand brand = await _brandRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == id);
            if (brand == null)
            {
                return NotFound();
            }

            return PartialView(brand);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _brandRepository.DeleteEntityByIdAsync(id);
            await _brandRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region BrandExist
        private async Task<bool> BrandExistsAsync(string id)
        {
            return await _brandRepository.EntityExistsAsync(i => i.Id == id && i.Hidden == false);
        }
     
        public async Task<IActionResult> VerifyBrandName(string brandName)
        {
            if (!string.IsNullOrEmpty(brandName))
            {
                if(await _brandRepository.EntityExistsAsync(e => e.BrandName.ToLower() == brandName.Trim().ToLower() && e.Hidden == false))
                {
                    return Json("این نام برند قبلا مورد استفاده قرار گرفته است");
                }
                return Json(true);
            }
            return Json(false);
        }
        #endregion
    }
}
