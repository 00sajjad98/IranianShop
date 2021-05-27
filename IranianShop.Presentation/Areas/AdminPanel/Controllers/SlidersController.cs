using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Enums.Images;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]

    public class SlidersController : Controller
    {
        private readonly IRepository<Slider> _sliderRepository;
        private readonly IImageService _imageService;
        private readonly IAlertService _alertService;
        public SlidersController(IRepository<Slider> sliderRepository, IImageService imageService, IAlertService alertService)
        {
            _sliderRepository = sliderRepository;
            _imageService = imageService;
            _alertService = alertService;
        }

        #region ListImagesInSlider

        public async Task<IActionResult> Index()
        {
            return View(await _sliderRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, or => or.OrderByDescending(e => e.DateCreated)));
        }

        #endregion

        #region Create

        public IActionResult Create()
        {
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Image,AltImage,IsActive,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Slider slider, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image is not null)
                {
                    if (_imageService.CheckContentImage(Image))
                    {
                        slider.Image = _imageService.GenerateImageNameWithFormat(Image);
                        string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Sliders, slider.Image);
                        string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.Sliders, "");

                        await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                        _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);


                        await _sliderRepository.InsertEntityAsync(slider);
                        await _sliderRepository.SaveChangeAsync();
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                        return RedirectToAction(nameof(Index));
                    }
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس مورد تایید سیستم واقع نشد");
                    return RedirectToAction(nameof(Index));
                }
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس نمی تواند خالی باشد");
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

            Slider slider = await _sliderRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false);
            if (slider == null)
            {
                return NotFound();
            }
            return PartialView(slider);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Image,AltImage,IsActive,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Slider slider, IFormFile Image)
        {
            if (id != slider.Id)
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
                            _imageService.DeletePhoto(PhotoType.MainPhoto, ImageDirectoryName.Sliders, slider.Image);
                            _imageService.DeletePhoto(PhotoType.ThumbnailPhoto, ImageDirectoryName.Sliders, slider.Image);

                            slider.Image = _imageService.GenerateImageNameWithFormat(Image);
                            string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Sliders, slider.Image);
                            string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.Sliders, "");

                            await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                            _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);
                        }
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس مورد تایید سیستم واقع نشد");
                        return RedirectToAction(nameof(Index));
                    }

                    _sliderRepository.UpdateEntity(slider);
                    await _sliderRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await SliderExistsAsync(slider.Id))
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

            Slider slider = await _sliderRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == id);
            if (slider == null)
            {
                return NotFound();
            }

            return PartialView(slider);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _sliderRepository.DeleteEntityByIdAsync(id);
            await _sliderRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Exists

        private async Task<bool> SliderExistsAsync(string id)
        {
            return await _sliderRepository.EntityExistsAsync(e => e.Id == id && e.Hidden == false);
        }

        #endregion
    }
}
