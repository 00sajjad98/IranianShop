using IranianShop.Domain.ViewModels.AuthViewModels;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.DomainService.Interface;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IranianShop.Presentation.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthService _authService;
        private readonly IAlertService _alertService;
        private readonly IUserService _userService;
        private readonly ISenderService _senderService;
        private readonly IRenderViewService _renderViewService;
        private readonly UserManager<User> _userManager;

        public AuthController(IAuthService authService, IAlertService alertService, IUserService userService, ISenderService senderService, IRenderViewService renderViewService, UserManager<User> userManager)
        {
            _authService = authService;
            _alertService = alertService;
            _userService = userService;
            _senderService = senderService;
            _renderViewService = renderViewService;
            _userManager = userManager;
        }



        #region Register


        [Route("/Register")]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("/Register")]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {
            if (ModelState.IsValid)
            {
                if (registerViewModel.Email is null && registerViewModel.Mobile is null)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "شما باید ایمیل یا تلفن همراه خود را وارد کنید");
                    return View(registerViewModel);
                }

                registerViewModel.UserName = registerViewModel.UserName.Trim().ToLower();
                if (await _userService.UserNameExistsAsync(registerViewModel.UserName) == false)
                {
                    ModelState.AddModelError("UserName", "این نام کاربری قبلا مورد استفاده قرار گرفته ");
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "این نام کاربری قبلا مورد استفاده قرار گرفته ");
                    return View(registerViewModel);
                }


                if (registerViewModel.Email is not null)
                {
                    registerViewModel.Email = registerViewModel.Email.Trim().ToLower();
                    if (await _userService.EmailExistsAsync(registerViewModel.Email) == false)
                    {
                        ModelState.AddModelError("Email", "این ایمیل قبلا مورد استفاده قرار گرفته ");
                        TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "این ایمیل قبلا مورد استفاده قرار گرفته ");
                        return View(registerViewModel);
                    }
                    User user = await _authService.RegisterWithEmail(registerViewModel);
                    await _userService.GenerateWalletForThisUser(user);
                    string body = await _renderViewService.RenderToStringAsync("_SendEmailForActiveAccountUser", user);
                    _senderService.SendEmail(registerViewModel.Email, "فروشگاه ایرانیان", body);
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ثبت نام با موفقیت انجام شد. لطفا ایمیل خود را چک کنید");
                    return Redirect("/");
                }

                if (registerViewModel.Mobile is not null)
                {
                    if (_authService.IsPhoneNumber(registerViewModel.Mobile))
                    {
                        if (await _userService.PhoneNumberExistsAsync(registerViewModel.Mobile) == false)
                        {
                            ModelState.AddModelError("Mobile", "این شماره تلفن همراه قبلا مورد استفاده قرار گرفته ");
                            TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "این شماره تلفن همراه قبلا مورد استفاده قرار گرفته ");
                            return View(registerViewModel);
                        }
                    }
                    else
                    {
                        TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "شماره تلفن وارد شده صحسح نمی باشد");
                        return View(registerViewModel);
                    }
                }


            }
            return View(registerViewModel);
        }

        #endregion

        #region ActiveAccountWithEmail

        [Route("ActiveAccount/{SecurityStamp}/{ConcurrencyStamp}")]
        public async Task<IActionResult> ActiveAccount(string SecurityStamp, string ConcurrencyStamp)
        {
            if (string.IsNullOrEmpty(SecurityStamp) || string.IsNullOrEmpty(ConcurrencyStamp))
            {
                return NotFound();
            }

            User user = await _userManager.Users.SingleOrDefaultAsync(e => e.SecurityStamp == SecurityStamp && e.ConcurrencyStamp == ConcurrencyStamp);

            if (user is null)
            {
                return NotFound();
            }

            user.EmailConfirmed = true;
            IdentityResult result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "حساب کاربری شما با موفقیت فعال شد.میتوانید وارد سایت شوید");
                return RedirectToAction("Login");
            }
            else
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "لطفا یک بار دیگر تلاش کنید");
                return Redirect("/");
            }

        }

        #endregion
    }
}
