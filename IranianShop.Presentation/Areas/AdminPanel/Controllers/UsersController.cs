using AutoMapper;
using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.Role;
using IranianShop.Domain.ViewModels.User;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Enums.Images;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]
    public class UsersController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly IAlertService _alertService;
        private readonly IImageService _imageService;
        private readonly IConfiguration _configuration;
        private readonly IMapper _mapper;

        public UsersController(UserManager<User> userManager, RoleManager<Role> roleManager, IAlertService alertService, IImageService imageService, IConfiguration configuration, IMapper mapper)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _alertService = alertService;
            _imageService = imageService;
            _configuration = configuration;
            _mapper = mapper;
        }

        #region IndexPage

        public async Task<IActionResult> Index()
        {
            List<User> users = await _userManager.Users.Where(e => e.Hidden == false).ToListAsync();
            List<Role> roles = await _roleManager.Roles.Where(e => e.Hidden == false).ToListAsync();
            List<ShowUserOnAdminViewModel> viewModels = new List<ShowUserOnAdminViewModel>();

            foreach (var item in users)
            {
                viewModels.Add(new ShowUserOnAdminViewModel
                {
                    Id = item.Id,
                    DateCreated = item.DateCreated,
                    Email = item.Email,
                    EmailConfirm = item.EmailConfirmed,
                    PhoneNumber = item.PhoneNumber,
                    PhoneNumberConfirm = item.PhoneNumberConfirmed,
                    UserName = item.UserName,
                    Roles = (List<string>)_userManager.GetRolesAsync(item).Result
                });
            }

            return View(viewModels);
        }

        #endregion

        #region Create

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateUserOnAdminViewModel viewModel, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (!Regex.IsMatch(viewModel.UserName, "^[a-zA-Z0-9]"))
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "نام کاربری حتما باید انگلیسی باشد");
                    return View(viewModel);
                }


                User user = await _userManager.FindByNameAsync(viewModel.UserName.Trim().ToLower());

                if (user is not null)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "این نام کاربری قبلا مورد استفاده قرار گرفته است");
                    return View(viewModel);
                }

                if (string.IsNullOrEmpty(viewModel.Email) && string.IsNullOrEmpty(viewModel.PhoneNumber))
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "شما باید تلفن همراه یا ایمیل را وارد کنید");
                    return View(viewModel);
                }

                if (!string.IsNullOrEmpty(viewModel.Email))
                {
                    user = await _userManager.FindByEmailAsync(viewModel.Email.Trim().ToLower());
                    if (user is not null)
                    {
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "ایمیل وارد شده قبلا مورد استفاده قرار گرفته است");
                        return View(viewModel);
                    }
                }

                if (!string.IsNullOrEmpty(viewModel.PhoneNumber))
                {
                    user = await _userManager.Users.SingleOrDefaultAsync(e => e.PhoneNumber == viewModel.PhoneNumber);
                    if (user is not null)
                    {
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "شماره تلفن وارد شده قبلا مورد استفاده قرار گرفته است");
                        return View(viewModel);
                    }
                }

                if (Image is null)
                {
                    viewModel.Image = _configuration["DefaultUserPhoto"];
                }
                else
                {
                    viewModel.Image = _imageService.GenerateImageNameWithFormat(Image);
                    string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Users, viewModel.Image);
                    string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.Users, "");

                    await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                    _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);
                }

                user = _mapper.Map<User>(viewModel);
                user.DateCreated = DateTime.Now;
                user.DateModified = DateTime.Now;
                user.Hidden = false;
                IdentityResult result = await _userManager.CreateAsync(user);

                if (result.Succeeded)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "متاسفانه اطلاعات در پایگاه داده ثبت نشد");
                    return View(viewModel);
                }

            }
            return View(viewModel);
        }

        #endregion

        #region Edit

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

            EditUserOnAdminViewModel viewModel = _mapper.Map<EditUserOnAdminViewModel>(user);

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditUserOnAdminViewModel viewModel, IFormFile Image)
        {
            if (ModelState.IsValid)
            {
                if (!Regex.IsMatch(viewModel.UserName, "^[a-zA-Z0-9]"))
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "نام کاربری حتما باید انگلیسی باشد");
                    return View(viewModel);
                }

                if (string.IsNullOrEmpty(viewModel.Email) && string.IsNullOrEmpty(viewModel.PhoneNumber))
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "شما باید تلفن همراه یا ایمیل را وارد کنید");
                    return View(viewModel);
                }

                User user = await _userManager.FindByIdAsync(viewModel.Id);

                if (user is null)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "کاربری یافت نشد");
                    return View(viewModel);
                }

                List<User> users = await _userManager.Users.Where(u => u.UserName == viewModel.UserName || u.Email == viewModel.Email || u.PhoneNumber == viewModel.PhoneNumber && u.Id != viewModel.Id).ToListAsync();

                if (users is not null && users.Any())
                {
                    foreach (var item in users)
                    {
                        if (item.Id != viewModel.Id)
                        {
                            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "اطلاعاتی که شما وارد کردید با کاربر دیگری مشابه است");
                            return View(viewModel);
                        }
                    }
                }

                user.UserName = viewModel.UserName;
                user.Email = viewModel.Email;
                user.EmailConfirmed = viewModel.EmailConfirmed;
                user.PhoneNumber = viewModel.PhoneNumber;
                user.PhoneNumberConfirmed = viewModel.PhoneNumberConfirmed;
                user.DateModified = DateTime.Now;

                if (Image is not null)
                {
                    if (user.Image != _configuration["DefaultUserPhoto"])
                    {
                        _imageService.DeletePhoto(PhotoType.MainPhoto, ImageDirectoryName.Users, user.Image);
                        _imageService.DeletePhoto(PhotoType.ThumbnailPhoto, ImageDirectoryName.Users, user.Image);

                        user.Image = _imageService.GenerateImageNameWithFormat(Image);
                        string mainPhotoPath = _imageService.PhotoPath(PhotoType.MainPhoto, ImageDirectoryName.Users, user.Image);
                        string thumbnailPhotoPath = _imageService.PhotoPath(PhotoType.ThumbnailPhoto, ImageDirectoryName.Users, "");

                        await _imageService.CreateMainImageAsync(mainPhotoPath, Image);
                        _imageService.CreateThumbnailImage(mainPhotoPath, thumbnailPhotoPath);

                    }
                }

                IdentityResult result = await _userManager.UpdateAsync(user);

                if (result.Succeeded)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش  با موفقیت انجام شد");
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "مشکلی در ویرایش اطلاعات به وجود آمده است");
                    return RedirectToAction(nameof(Index));
                }

            }
            return View(viewModel);
        }


        #endregion

        #region Delete

        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            User user = await _userManager.FindByIdAsync(id);

            if (user is null)
            {
                return NotFound();
            }

            DeleteUserOnAdminViewModel viewModel = _mapper.Map<DeleteUserOnAdminViewModel>(user);

            return PartialView(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName(nameof(Delete))]
        public async Task<IActionResult> ConfirmDelete(DeleteUserOnAdminViewModel viewModel)
        {
            User user = await _userManager.FindByIdAsync(viewModel.Id);
            user.Hidden = true;
            user.DateOfHiding = DateTime.Now;
            IdentityResult result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف  با موفقیت انجام شد");
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "مشکلی در حذف کاربر به وجود آمده است");
                return RedirectToAction(nameof(Index));
            }
        }

        #endregion

        #region AddTole

        public async Task<IActionResult> AddRole(string id)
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

            List<Role> roles = await _roleManager.Roles.ToListAsync();
            List<AddRoleToUserViewModel> addRoleToUserViewModels = new List<AddRoleToUserViewModel>();

            foreach (var item in roles)
            {
                addRoleToUserViewModels.Add(new AddRoleToUserViewModel
                {
                    RoleId = item.Id,
                    RoleName = item.Name,
                    IsInRole = await _userManager.IsInRoleAsync(user, item.Name)
                });
            }

            ViewData["userId"] = id;

            return PartialView(addRoleToUserViewModels);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddRole(List<string> roleNames, string userId)
        {
            if (roleNames is not null && roleNames.Any())
            {
                User user = await _userManager.FindByIdAsync(userId);
                List<string> currentRoles = (List<string>)await _userManager.GetRolesAsync(user);

                List<string> addRoles = roleNames.Where(f => !currentRoles.Any(e => e == f)).Select(e => e).ToList();
                List<string> deleteRoles = currentRoles.Where(f => !roleNames.Any(e => e == f)).Select(e => e).ToList();
                await _userManager.RemoveFromRolesAsync(user, deleteRoles);
                await _userManager.AddToRolesAsync(user, addRoles);
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
                return RedirectToAction(nameof(Index));
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "عملیات با شکست مواجه شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
