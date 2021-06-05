using AutoMapper;
using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.User;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Enums.Images;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]

    public class UsersController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly IImageService _imageService;
        private readonly IAlertService _alertService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly RoleManager<Role> _roleManager;

        public UsersController(UserManager<User> userManager, IImageService imageService, IAlertService alertService, IUserService userService, IMapper mapper, IConfiguration configuration, RoleManager<Role> roleManager)
        {
            _userManager = userManager;
            _imageService = imageService;
            _alertService = alertService;
            _userService = userService;
            _mapper = mapper;
            _configuration = configuration;
            _roleManager = roleManager;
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
                    user.Image = _configuration["DefaultUserPhoto"];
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

        #region EditUser

        public async Task<IActionResult> Edit(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return NotFound();
            }

            User user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return NotFound();
            }
            UserOnAdminViewModel viewModel = _mapper.Map<UserOnAdminViewModel>(user);
            ViewBag.UserId = user.Id;
            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string userId, UserOnAdminViewModel viewModel, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                User user = await _userManager.Users.SingleOrDefaultAsync(u => u.Id == userId);
                if (user is not null)
                {

                    if (Image is not null)
                    {
                        if (_imageService.CheckContentImage(Image))
                        {
                            if (viewModel.Image != _configuration["DefaultUserPhoto"])
                            {
                                _imageService.DeletePhoto(PhotoType.MainPhoto, ImageDirectoryName.Users, user.Image);
                                _imageService.DeletePhoto(PhotoType.ThumbnailPhoto, ImageDirectoryName.Users, user.Image);
                            }

                            user.Image = _imageService.GenerateImageNameWithFormat(Image);

                            string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Users, user.Image);
                            string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Users, "");

                            await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                            _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);
                        }
                        else
                        {
                            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عکس مورد قبول سیستم واقع نشد");
                            ViewBag.UserId = userId;
                            return View(viewModel);
                        }
                    }
                    user = _mapper.Map<User>(viewModel);
                    user.Id = userId;

                    IdentityResult result = await _userManager.UpdateAsync(user);
                    if (result.Succeeded)
                    {
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "مشکلی در ارسال اطلاعات به پایگاه داده به وجود آمد");
                        return View(viewModel);
                    }
                }
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "کاربری یافت نشد");
                return View(viewModel);
            }
            ViewBag.UserId = userId;
            return View(viewModel);
        }
        #endregion

        #region AddUserToRole

        public async Task<IActionResult> AddUserToRoles(string id)
        {
            // id means userId
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            User user = await _userManager.FindByIdAsync(id);

            if (user is null)
            {
                return NotFound();
            }
            ViewData["userId"] = user.Id;
            ViewData["uesrRoles"] = await _userManager.GetRolesAsync(user);
            List<Role> roles = await _roleManager.Roles.ToListAsync();
            return PartialView(roles);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUserToRoles(string userId, List<string> roleName)
        {
            if (ModelState.IsValid)
            {
                User user = await _userManager.FindByIdAsync(userId);

                if (user is not null)
                {
                    List<string> userRoles = (List<string>)await _userManager.GetRolesAsync(user);
                    //  var res = userRoles.Where(e => roleName.Any(f => f != e.ToUpper()));
                    var s = userRoles.Find(e => e.StartsWith("U"));

                    //   await _userManager.RemoveFromRolesAsync(user, userRoles.Where(e => roleName.Any(f => f == e.ToUpper())));
                    //  await _userManager.AddToRolesAsync(user, roleName.Where(e => userRoles.Any(f => f == e)));

                    foreach (var role in roleName)
                    {
                    }

                }
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region UserExist

        public async Task<IActionResult> VerifyUserName(string userName)
        {
            if (!string.IsNullOrEmpty(userName))
            {
                if (await _userManager.Users.SingleOrDefaultAsync(e => e.UserName.ToLower() == userName.Trim().ToLower() && e.Hidden == false) is not null)
                {
                    return Json("این نام کاربری قبلا مورد استفاده قرار گرفته است");
                }
                return Json(true);
            }
            return Json(false);
        }
        #endregion
    }
}
