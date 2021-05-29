using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Enums.Images;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]
    public class ArticlesController : Controller
    {
        private readonly IRepository<Article> _articleRepository;
        private readonly UserManager<User> _userManager;
        private readonly IImageService _imageService;
        private readonly IAlertService _alertService;

        public ArticlesController(IRepository<Article> articleRepository, UserManager<User> userManager, IImageService imageService, IAlertService alertService)
        {
            _articleRepository = articleRepository;
            _userManager = userManager;
            _imageService = imageService;
            _alertService = alertService;
        }

        #region ListArticles

        public async Task<IActionResult> Index()
        {
            return View(await _articleRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null));
        }

        #endregion

        #region DetailArticle

        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Article article = await _articleRepository.GetEntityByConditionAsync(f => f.Id == id && f.Hidden == false, includes: e => e.User);

            if (article == null)
            {
                return NotFound();
            }

            return View(article);
        }

        #endregion

        #region CreateArticle

        public async Task<IActionResult> Create()
        {
            ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync(), "Id", "UserName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserId,ArticleName,Image,AltImage,ShortDescription,Content,CountVisit,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Article article, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image is not null)
                {
                    if (_imageService.CheckContentImage(Image))
                    {
                        article.Image = _imageService.GenerateImageNameWithFormat(Image);

                        string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Articles, article.Image);
                        string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.Articles, "");

                        await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                        _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);

                        await _articleRepository.InsertEntityAsync(article);
                        await _articleRepository.SaveChangeAsync();

                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس توسط سیستم پذیرفته نشد");
                        ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync(), "Id", "UserName", article.UserId);
                        return View(article);
                    }
                }
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس نمی تواند خالی باشد");
                ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync(), "Id", "UserName", article.UserId);
                return View(article);
            }

            ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync(), "Id", "UserName", article.UserId);
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "علت شکست خالی بودن برخی از ورودی ها گزارش شده است");
            return View(article);
        }

        #endregion

        #region EditArticle

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Article article = await _articleRepository.GetEntityByConditionAsync(f => f.Id == id && f.Hidden == false, e => e.User);
            if (article == null)
            {
                return NotFound();
            }
            ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync(), "Id", "UserName", article.UserId);
            return View(article);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("UserId,ArticleName,Image,AltImage,ShortDescription,Content,CountVisit,Id,DateCreated,DateModified,Hidden,DateOfHiding")] Article article, IFormFile Image)
        {
            if (id != article.Id)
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
                            _imageService.DeletePhoto(PhotoType.MainPhoto, ImageDirectoryName.Articles, article.Image);
                            _imageService.DeletePhoto(PhotoType.ThumbnailPhoto, ImageDirectoryName.Articles, article.Image);

                            article.Image = _imageService.GenerateImageNameWithFormat(Image);
                            string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Articles, article.Image);
                            string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.Articles, "");

                            await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                            _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);
                        }
                        else
                        {
                            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس توسط سیستم پذیرفته نشد");
                            ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync(), "Id", "UserName", article.UserId);
                            return View(article);
                        }
                    }

                    _articleRepository.UpdateEntity(article);
                    await _articleRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await ArticleExistsAsync(article.Id))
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
            ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync(), "Id", "UserName", article.UserId);
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "علت شکست خالی بودن برخی از ورودی ها گزارش شده است");
            return View(article);
        }

        #endregion

        #region DeleteArticle

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            Article article = await _articleRepository.GetEntityByConditionAsync(i => i.Hidden == false && i.Id == id, e => e.User);
            if (article == null)
            {
                return NotFound();
            }

            return PartialView(article);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _articleRepository.DeleteEntityByIdAsync(id);
            await _articleRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region ArticleExists
        private async Task<bool> ArticleExistsAsync(string id)
        {
            return await _articleRepository.EntityExistsAsync(i => i.Id == id && i.Hidden == false);
        }

        public async Task<IActionResult> VerifyArticleName(string articleName)
        {
            if (!string.IsNullOrEmpty(articleName))
            {
                if (await _articleRepository.EntityExistsAsync(e => e.ArticleName.ToLower() == articleName.Trim().ToLower() && e.Hidden == false))
                {
                    return Json("این نام مقاله قبلا مورد استفاده قرار گرفته است");
                }
                return Json(true);
            }
            return Json(false);
        }
        #endregion
    }
}
