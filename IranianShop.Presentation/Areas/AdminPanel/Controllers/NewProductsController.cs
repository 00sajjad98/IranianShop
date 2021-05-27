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

    public class NewProductsController : Controller
    {
        private readonly IRepository<NewProduct> _newProductRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IImageService _imageService;
        private readonly IAlertService _alertService;
        public NewProductsController(IRepository<NewProduct> newProductRepository, IRepository<Product> productRepository, IImageService imageService, IAlertService alertService)
        {
            _newProductRepository = newProductRepository;
            _productRepository = productRepository;
            _imageService = imageService;
            _alertService = alertService;
        }

        #region List

        public async Task<IActionResult> Index()
        {
            return View(await _newProductRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, e => e.Product));
        }

        #endregion

        #region Create

        public async Task<IActionResult> Create()
        {
            ViewData["ProductId"] = new SelectList(await _productRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "ProductName");
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,Image,AltImage,IsActive,Id,DateCreated,DateModified,Hidden,DateOfHiding")] NewProduct newProduct, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image is not null)
                {
                    if (_imageService.CheckContentImage(Image))
                    {
                        newProduct.Image = _imageService.GenerateImageNameWithFormat(Image);
                        string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.NewProducts, newProduct.Image);
                        string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.NewProducts, "");

                        await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                        _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);

                        await _newProductRepository.InsertEntityAsync(newProduct);
                        await _newProductRepository.SaveChangeAsync();
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                        return RedirectToAction(nameof(Index));
                    }
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس توسط سیستم پذیرفته نشد");
                    return RedirectToAction(nameof(Index));
                }
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس نمی تواند خالی باشد");
                return RedirectToAction(nameof(Index));
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمیتوانند خالی باشند");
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

            NewProduct newProduct = await _newProductRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false, f => f.Product);
            if (newProduct == null)
            {
                return NotFound();
            }
            ViewData["ProductId"] = new SelectList(await _productRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "ProductName", newProduct.ProductId);
            return PartialView(newProduct);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("ProductId,Image,AltImage,IsActive,Id,DateCreated,DateModified,Hidden,DateOfHiding")] NewProduct newProduct, IFormFile Image)
        {
            if (id != newProduct.Id)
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
                            _imageService.DeletePhoto(PhotoType.MainPhoto, ImageDirectoryName.NewProducts, newProduct.Image);
                            _imageService.DeletePhoto(PhotoType.ThumbnailPhoto, ImageDirectoryName.NewProducts, newProduct.Image);

                            newProduct.Image = _imageService.GenerateImageNameWithFormat(Image);
                            string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.NewProducts, newProduct.Image);
                            string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.NewProducts, "");
                            await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                            _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);
                        }
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس توسط سیستم پذیرفته نشد");
                        return RedirectToAction(nameof(Index));
                    }
                    _newProductRepository.UpdateEntity(newProduct);
                    await _newProductRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await NewProductExistsAsync(newProduct.Id))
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
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمیتوانند خالی باشند");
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

            NewProduct newProduct = await _newProductRepository.GetEntityByConditionAsync(i => i.Id == id && i.Hidden == false, f => f.Product);
            if (newProduct == null)
            {
                return NotFound();
            }

            return PartialView(newProduct);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _newProductRepository.DeleteEntityByIdAsync(id);
            await _newProductRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region NewProductExists

        private async Task<bool> NewProductExistsAsync(string id)
        {
            return await _newProductRepository.EntityExistsAsync(i => i.Id == id && i.Hidden == false);

        }
        #endregion
    }
}
