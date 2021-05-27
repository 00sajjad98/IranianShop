using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Enums.Images;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]

    public class ProductGalleriesController : Controller
    {
        private readonly IRepository<ProductGallery> _productGalleryRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IImageService _imageService;
        private readonly IAlertService _alertService;

        public ProductGalleriesController(IRepository<ProductGallery> productGalleryRepository, IRepository<Product> productRepository, IImageService imageService, IAlertService alertService)
        {
            _productGalleryRepository = productGalleryRepository;
            _productRepository = productRepository;
            _imageService = imageService;
            _alertService = alertService;
        }

        #region ListPictures

        public async Task<IActionResult> Index()
        {
            return View(await _productGalleryRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, f => f.Product));
        }

        #endregion

        #region CreatePicture

        public async Task<IActionResult> Create()
        {
            ViewData["ProductId"] = new SelectList(await _productRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "ProductName");
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,Image,AltImage,Id,DateCreated,DateModified,Hidden,DateOfHiding")] ProductGallery productGallery, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image is not null)
                {
                    if (_imageService.CheckContentImage(Image))
                    {
                        productGallery.Image = _imageService.GenerateImageNameWithFormat(Image);
                        string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.ProductGalleries, productGallery.Image);
                        string thumbnailPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.ProductGalleries, "");

                        await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                        _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPath);


                        await _productGalleryRepository.InsertEntityAsync(productGallery);
                        await _productGalleryRepository.SaveChangeAsync();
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

        #region EditPicture

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ProductGallery productGallery = await _productGalleryRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false, f => f.Product);
            if (productGallery == null)
            {
                return NotFound();
            }
            ViewData["ProductId"] = new SelectList(await _productRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "ProductName", productGallery.ProductId);
            return PartialView(productGallery);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("ProductId,Image,AltImage,Id,DateCreated,DateModified,Hidden,DateOfHiding")] ProductGallery productGallery, IFormFile Image)
        {
            if (id != productGallery.Id)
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
                            _imageService.DeletePhoto(PhotoType.MainPhoto, ImageDirectoryName.ProductGalleries, productGallery.Image);
                            _imageService.DeletePhoto(PhotoType.ThumbnailPhoto, ImageDirectoryName.ProductGalleries, productGallery.Image);

                            productGallery.Image = _imageService.GenerateImageNameWithFormat(Image);
                            string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.ProductGalleries, productGallery.Image);
                            string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.ProductGalleries, "");

                            await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                            _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);
                        }
                        else
                        {
                            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس توسط سیستم پذیرفته نشد");
                            return RedirectToAction(nameof(Index));
                        }
                    }

                    _productGalleryRepository.UpdateEntity(productGallery);
                    await _productGalleryRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await ProductGalleryExistsAsync(productGallery.Id))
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

        #region DeletePicture

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ProductGallery productGallery = await _productGalleryRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false, f => f.Product);
            if (productGallery == null)
            {
                return NotFound();
            }

            return PartialView(productGallery);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _productGalleryRepository.DeleteEntityByIdAsync(id);
            await _productGalleryRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region ExistsPicture

        private async Task<bool> ProductGalleryExistsAsync(string id)
        {
            return await _productGalleryRepository.EntityExistsAsync(i => i.Id == id && i.Hidden == false);
        }

        #endregion
    }
}
