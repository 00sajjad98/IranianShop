using IranianShop.Domain.Entities;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IranianShop.Service.Enums.Alert;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class UsersController : Controller
    {

        private readonly UserManager<User> _userManager;
        private readonly IImageService _imageService;
        private readonly IAlertService _alertService;

        public UsersController(UserManager<User> userManager, IImageService imageService, IAlertService alertService)
        {
            _userManager = userManager;
            _imageService = imageService;
            _alertService = alertService;
        }

        #region ListUsers
        public async Task<IActionResult> Index()
        {
            return View(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync());
        }
        #endregion

        #region CreateUser

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(User user,string password ,IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (Image is not null)
                {
                    if (_imageService.CheckContentImage(Image))
                    {

                    }
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس مورد قبول سیستم واقع نشد");
                    return View(user);
                }

                user.DateCreated = DateTime.Now;
                user.DateModified = DateTime.Now;
                user.LastSeen = DateTime.Now;
                user.DateOfHiding = DateTime.Now;
                user.Hidden = false;

                IdentityResult result = await _userManager.CreateAsync(user,password);
                if (result.Succeeded)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "مشکلی در ارسال اطلاعات به پایگاه داده به وجود آمد");
                    return View(user);
                }


            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return View(user);
        }

        #endregion
    }
}
