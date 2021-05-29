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

    public class CategoriesController : Controller
    {
        private readonly IRepository<Category> _categoryRepository;
        private readonly IImageService _imageService;
        private readonly IAlertService _alertService;

        public CategoriesController(IRepository<Category> categoryRepository, IImageService imageService, IAlertService alertService)
        {
            _categoryRepository = categoryRepository;
            _imageService = imageService;
            _alertService = alertService;
        }

        #region ListCategories

        public async Task<IActionResult> Index()
        {
            return View(await _categoryRepository.GetEntitiesByConditionAsync(e => e.Hidden == false));
        }

        #endregion

        #region CreateCateroy

        public IActionResult Create()
        {
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CategoryName,CategoryImage,AltImage,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Category category, IFormFile CategoryImage)
        {
            if (ModelState.IsValid)
            {
                if (CategoryImage is not null)
                {
                    if (_imageService.CheckContentImage(CategoryImage))
                    {
                        category.CategoryImage = _imageService.GenerateImageNameWithFormat(CategoryImage);

                        string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Categories, category.CategoryImage);
                        string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.Categories, "");

                        await _imageService.CreateMainImageAsync(mainPhotoPath, CategoryImage);
                        _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);

                        await _categoryRepository.InsertEntityAsync(category);
                        await _categoryRepository.SaveChangeAsync();

                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس مورد قبول سیستم نیست");
                        return RedirectToAction(nameof(Index));
                    }
                }
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس نمی تواند خالی باشد");
                return RedirectToAction(nameof(Index));
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region EditCategory

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Category category = await _categoryRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == id);
            if (category == null)
            {
                return NotFound();
            }
            return PartialView(category);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("CategoryName,CategoryImage,AltImage,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Category category, IFormFile CategoryImage)
        {
            if (id != category.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {

                    if (CategoryImage is not null)
                    {
                        if (_imageService.CheckContentImage(CategoryImage))
                        {
                            _imageService.DeletePhoto(PhotoType.MainPhoto, ImageDirectoryName.Categories, category.CategoryImage);
                            _imageService.DeletePhoto(PhotoType.ThumbnailPhoto, ImageDirectoryName.Categories, category.CategoryImage);

                            category.CategoryImage = _imageService.GenerateImageNameWithFormat(CategoryImage);
                            string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Categories, category.CategoryImage);
                            string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.Categories, "");

                            await _imageService.CreateMainImageAsync(mainPhotoPath, CategoryImage);
                            _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);
                        }
                        else
                        {
                            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس مورد قبول سیستم نیست");
                            return RedirectToAction(nameof(Index));
                        }
                    }

                    _categoryRepository.UpdateEntity(category);
                    await _categoryRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await CategoryExistsAsync(category.Id))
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

        #region DeleteCategory

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Category category = await _categoryRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == id);
            if (category == null)
            {
                return NotFound();
            }

            return PartialView(category);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _categoryRepository.DeleteEntityByIdAsync(id);
            await _categoryRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region CategoryExists
        private async Task<bool> CategoryExistsAsync(string id)
        {
            return await _categoryRepository.EntityExistsAsync(i => i.Id == id && i.Hidden == false);
        }

        public async Task<IActionResult> VerifyCategoryName(string categoryName)
        {
            if (!string.IsNullOrEmpty(categoryName))
            {
                if (await _categoryRepository.EntityExistsAsync(e => e.CategoryName.ToLower() == categoryName.Trim().ToLower() && e.Hidden == false))
                {
                    return Json("این نام دسته بندی قبلا مورد استفاده قرار گرفته است");
                }
                return Json(true);
            }
            return Json(false);
        }

        #endregion
    }
}
