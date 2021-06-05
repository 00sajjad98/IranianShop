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

    public class ProductsController : Controller
    {

        private readonly IRepository<Product> _productRepository;
        private readonly IImageService _imageService;
        private readonly IAlertService _alertService;
        private readonly IShortLinkService _shortLinkService;
        private readonly IRepository<Brand> _brandRepository;
        private readonly IRepository<Subgroup> _subgroupRepository;

        public ProductsController(IRepository<Product> productRepository, IImageService imageService, IAlertService alertService, IShortLinkService shortLinkService, IRepository<Brand> brandRepository, IRepository<Subgroup> subgropuRepository)
        {
            _productRepository = productRepository;
            _imageService = imageService;
            _alertService = alertService;
            _shortLinkService = shortLinkService;
            _brandRepository = brandRepository;
            _subgroupRepository = subgropuRepository;
        }

        #region ListProducts

        public async Task<IActionResult> Index()
        {
            return View(await _productRepository.GetEntitiesByConditionAsync(p => p.Hidden == false, null, f => f.Subgroup, f => f.Brand));
        }

        #endregion

        #region DetailProduct

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            Product product = await _productRepository.GetEntityByConditionAsync(i => i.Hidden == false && i.Id == id);

            if (product is null)
            {
                return NotFound();
            }

            return View(product);
        }

        #endregion

        #region CreateProduct

        public async Task<IActionResult> Create()
        {
            ViewData["BrandId"] = new SelectList(await _brandRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "BrandName");
            ViewData["SubgroupId"] = new SelectList(await _subgroupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "SubgroupName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BrandId,SubgroupId,ProductName,ShortDescription,FurtherInformation,StarRate,Image,Count,ShortLink,Price,AltImage,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Product product, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image is not null)
                {
                    if (_imageService.CheckContentImage(Image))
                    {
                        product.Image = _imageService.GenerateImageNameWithFormat(Image);
                        string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Products, product.Image);
                        string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.Products, "");
                        await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                        _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);

                        product.ShortLink = ShortLink();
                        product.ProductName = product.ProductName.Trim();
                        await _productRepository.InsertEntityAsync(product);
                        await _productRepository.SaveChangeAsync();


                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس توسط سیستم پذیرفته نشد");
                        ViewData["BrandId"] = new SelectList(await _brandRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "BrandName", product.BrandId);
                        ViewData["SubgroupId"] = new SelectList(await _subgroupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "SubgroupName", product.SubgroupId);
                        return View(product);
                    }
                }
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس نمی تواند خالی باشد");
                ViewData["BrandId"] = new SelectList(await _brandRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "BrandName", product.BrandId);
                ViewData["SubgroupId"] = new SelectList(await _subgroupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "SubgroupName", product.SubgroupId);
                return View(product);
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "علت شکست خالی بودن برخی از ورودی ها گزارش شده است");
            ViewData["BrandId"] = new SelectList(await _brandRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "BrandName", product.BrandId);
            ViewData["SubgroupId"] = new SelectList(await _subgroupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "SubgroupName", product.SubgroupId);
            return View(product);
        }

        #endregion

        #region EditProduct

        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            Product product = await _productRepository.GetEntityByConditionAsync(i => i.Id == id && i.Hidden == false, f => f.Brand, f => f.Subgroup);

            if (product is null)
            {
                return NotFound();
            }
            ViewData["BrandId"] = new SelectList(await _brandRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "BrandName", product.BrandId);
            ViewData["SubgroupId"] = new SelectList(await _subgroupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "SubgroupName", product.SubgroupId);

            return View(product);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("BrandId,SubgroupId,ProductName,ShortDescription,FurtherInformation,StarRate,Image,Count,ShortLink,Price,AltImage,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Product product, IFormFile Image)
        {
            if (id != product.Id)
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
                            _imageService.DeletePhoto(PhotoType.MainPhoto, ImageDirectoryName.Products, product.Image);
                            _imageService.DeletePhoto(PhotoType.ThumbnailPhoto, ImageDirectoryName.Products, product.Image);

                            product.Image = _imageService.GenerateImageNameWithFormat(Image);
                            string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Products, product.Image);
                            string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.Products, "");

                            await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                            _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);

                        }
                    }
                    _productRepository.UpdateEntity(product);
                    await _productRepository.SaveChangeAsync();

                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await ProductExistsAsync(product.Id))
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

            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "علت شکست خالی بودن برخی از ورودی ها گزارش شده است");
            ViewData["BrandId"] = new SelectList(await _brandRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "BrandName", product.BrandId);
            ViewData["SubgroupId"] = new SelectList(await _subgroupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "SubgroupName", product.SubgroupId);
            return View(product);
        }

        #endregion

        #region DeleteProduct

        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            Product product = await _productRepository.GetEntityByConditionAsync(i => i.Id == id && i.Hidden == false);

            if (product is null)
            {
                return NotFound();
            }

            return PartialView(product);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> ConfirmDelete(string id)
        {
            await _productRepository.DeleteEntityByIdAsync(id);
            await _productRepository.SaveChangeAsync();

            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region ProductExists

        public async Task<bool> ProductExistsAsync(string id)
        {
            return await _productRepository.EntityExistsAsync(i => i.Id == id && i.Hidden == false);
        }

        public async Task<IActionResult> VerifyProductName(string productName)
        {
            if (!string.IsNullOrEmpty(productName))
            {
                if (await _productRepository.EntityExistsAsync(e => e.ProductName.ToLower() == productName.Trim().ToLower() && e.Hidden == false))
                {
                    return Json("این محصول قبلا در سیستم ثبت شده است");
                }
                return Json(true);
            }
            return Json(false);
        }

        #endregion

        #region GenerateShortLink

        public string ShortLink()
        {
            string key = _shortLinkService.GenerateShortKey();
            while (_productRepository.EntityExists(e => e.ShortLink == key))
            {
                key = _shortLinkService.GenerateShortKey();
            }

            return key;
        }

        #endregion
    }
}
