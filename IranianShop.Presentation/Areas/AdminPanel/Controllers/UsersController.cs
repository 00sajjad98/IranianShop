using IranianShop.Domain.Entities;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using IranianShop.Service.Enums.Images;
using IranianShop.Service.Serivces.DomainService.Interface;
using IranianShop.Domain.ViewModels.User;
using AutoMapper;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class UsersController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly IImageService _imageService;
        private readonly IAlertService _alertService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public UsersController(UserManager<User> userManager, IImageService imageService, IAlertService alertService, IUserService userService,IMapper mapper)
        {
            _userManager = userManager;
            _imageService = imageService;
            _alertService = alertService;
            _userService = userService;
            _mapper = mapper;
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
        public async Task<IActionResult> Create(UserOnAdminViewModel viewModel, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                User user = _mapper.Map<User>(viewModel);

                if (Image is not null)
                {
                    if (_imageService.CheckContentImage(Image))
                    {
                        user.Image = _imageService.GenerateImageNameWithFormat(Image);
                        string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Users, user.Image);
                        string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.Users, "");
                        await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                        _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);
                    }
                    else
                    {
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس مورد قبول سیستم واقع نشد");
                        return View(viewModel);
                    }
                }
                else
                {
                    user.Image = "AnonymouseUser.png";
                }

                if (!await _userService.EmailExistsAsync(user.Email))
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "ایمیل وارد شده در سیستم موجود است");
                    ModelState.AddModelError("Email", "این ایمیل قبلا در سایت ثبت نام کرده است");
                    return View(viewModel);
                }

                if (!await _userService.PhoneNumberExistsAsync(user.PhoneNumber))
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "شماره تلفن همراه وارد شده در سیستم موجود است");
                    ModelState.AddModelError("PhoneNumber", "این شماره تلفن همراه قبلا در سایت ثبت نام کرده است");
                    return View(viewModel);
                }

                if (!await _userService.UserNameExistsAsync(user.UserName))
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "نام کاربری وارد شده در سیستم موجود است");
                    ModelState.AddModelError("UserName", "این نام کاربری قبلا در سایت ثبت نام کرده است");
                    return View(viewModel);
                }

                user.DateCreated = DateTime.Now;
                user.DateModified = DateTime.Now;
                user.DateOfHiding = DateTime.Now;
                user.Hidden = false;

                await _userService.GenerateWalletForThisUser(user);

                IdentityResult result = await _userManager.CreateAsync(user, viewModel.Password);
                if (result.Succeeded)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "مشکلی در ارسال اطلاعات به پایگاه داده به وجود آمد");
                    return View(viewModel);
                }


            }
            return View(viewModel);
        }

        #endregion
    }
}
