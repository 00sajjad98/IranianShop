using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.AuthViewModels;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Enums.Role;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Threading.Tasks;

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
        private readonly IConfiguration _configuration;
        private readonly SignInManager<User> _signInManager;

        public AuthController(IAuthService authService, IAlertService alertService, IUserService userService, ISenderService senderService, IRenderViewService renderViewService, UserManager<User> userManager, IConfiguration configuration, SignInManager<User> signInManager)
        {
            _authService = authService;
            _alertService = alertService;
            _userService = userService;
            _senderService = senderService;
            _renderViewService = renderViewService;
            _userManager = userManager;
            _configuration = configuration;
            _signInManager = signInManager;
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

                    User user = await _authService.RegisterUser(registerViewModel);
                    await _userService.GenerateWalletForThisUser(user);
                    await _userManager.AddToRoleAsync(user, RoleName.User.ToString());

                    string body = await _renderViewService.RenderToStringAsync("_SendEmailForActiveAccountUser", user);
                    _senderService.SendEmail(registerViewModel.Email, "فروشگاه ایرانیان", body);

                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ثبت نام با موفقیت انجام شد. لطفا ایمیل خود را چک کنید");
                    return Redirect("/");
                }

                if (registerViewModel.PhoneNumber is not null)
                {
                    if (_authService.IsPhoneNumber(registerViewModel.PhoneNumber))
                    {
                        if (await _userService.PhoneNumberExistsAsync(registerViewModel.PhoneNumber) == false)
                        {
                            ModelState.AddModelError("Mobile", "این شماره تلفن همراه قبلا مورد استفاده قرار گرفته ");
                            TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "این شماره تلفن همراه قبلا مورد استفاده قرار گرفته ");
                            return View(registerViewModel);
                        }

                        Random randomNumber = new Random();
                        string verificationCode = randomNumber.Next(10000, 99999).ToString();

                        User user = await _authService.RegisterUser(registerViewModel, verificationCode);
                        await _senderService.SendOTPSms(_configuration["ParsGreenConfig:ParsGreenApiUrl"], _configuration["ParsGreenConfig:ParsGreenAPIKey"], registerViewModel.PhoneNumber, verificationCode);
                        await _userManager.AddToRoleAsync(user, RoleName.User.ToString());

                        TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "ثبت نام شما باموفقیت انجام شد");
                        return Redirect("VerificationCode/" + user.Id);

                    }
                    else
                    {
                        TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "شماره تلفن وارد شده صحسح نمی باشد");
                        return View(registerViewModel);
                    }
                }
            }
            else if (registerViewModel.Email is null && registerViewModel.PhoneNumber is null)
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "شما باید ایمیل یا تلفن همراه خود را وارد کنید");
                return View(registerViewModel);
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

            if (user is null || user.EmailConfirmed == true)
            {
                return NotFound();
            }

            user.EmailConfirmed = true;
            IdentityResult result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "حساب کاربری شما با موفقیت فعال شد.میتوانید وارد سایت شوید");
                return RedirectToAction(nameof(Login));
            }
            else
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "لطفا یک بار دیگر تلاش کنید");
                return Redirect("/");
            }

        }

        #endregion

        #region VerificationCode

        [Route("VerificationCode/{userId}")]
        public async Task<IActionResult> VerificationCode(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return NotFound();
            }

            User user = await _userManager.FindByIdAsync(userId);

            if (user is null || user.PhoneNumberConfirmed == true)
            {
                return NotFound();
            }

            ViewBag.userId = userId;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("VerificationCode/{userId}")]

        public async Task<IActionResult> VerificationCode(string userId, string ActiveCode)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return NotFound();
            }

            if (string.IsNullOrEmpty(ActiveCode))
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "لطفا کد را وارد کنید");
                ViewBag.userId = userId;
                return View();
            }

            User user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return NotFound();
            }

            if (user.VerificatoinCode != ActiveCode)
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "کد صحیح نمی باشد");
                ViewBag.userId = userId;
                return View();
            }

            user.PhoneNumberConfirmed = true;

            IdentityResult result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "شماره تلفن شما تایید شد . میتوانید وارد سایت شوید");
                return RedirectToAction(nameof(Login));
            }
            else
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "لطفا یک بار دیگر تلاش کنید");
                ViewBag.userId = userId;
                return View();
            }
        }
        #endregion

        #region Login

        [Route("Login")]
        public IActionResult Login(string? returnUrl)
        {
            if (_signInManager.IsSignedIn(User))
            {
                return Redirect("/");
            }

            if (!string.IsNullOrEmpty(returnUrl))
            {
                ViewBag.returnUrl = returnUrl;
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Login")]
        public async Task<IActionResult> Login(LoginViewModel loginViewModel, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                User user = await _userManager.Users.SingleOrDefaultAsync(e => e.Email == loginViewModel.Email || e.PhoneNumber == loginViewModel.Mobile);
                if (user is null)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "کاربری با این مشخصات یافت نشد");
                    if (!string.IsNullOrEmpty(returnUrl))
                    {
                        ViewBag.returnUrl = returnUrl;
                    }
                    return View(loginViewModel);
                }
                Microsoft.AspNetCore.Identity.SignInResult checkPassword = await _signInManager.CheckPasswordSignInAsync(user, loginViewModel.Password, false);

                if (!checkPassword.Succeeded)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "کاربری با این مشخصات یافت نشد");
                    if (!string.IsNullOrEmpty(returnUrl))
                    {
                        ViewBag.returnUrl = returnUrl;
                    }
                    return View(loginViewModel);
                }
                Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.PasswordSignInAsync("00sajjad98", loginViewModel.Password, loginViewModel.RememberMe, false);

                if (result.IsNotAllowed)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "سیستم اجازه ورود به سایت را به شما نداد");
                    if (!string.IsNullOrEmpty(returnUrl))
                    {
                        ViewBag.returnUrl = returnUrl;
                    }
                    return View(loginViewModel);
                }
                if (result.Succeeded)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", $"{user.UserName} عزیز! خوش آمدید");
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        return Redirect("/");
                    }
                }
            }

            else if (loginViewModel.Mobile is null && loginViewModel.Email is null)
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "شما باید ایمیل یا تلفن همراه خود را وارد کنید");
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    ViewBag.returnUrl = returnUrl;
                }
                return View(loginViewModel);
            }

            if (!string.IsNullOrEmpty(returnUrl))
            {
                ViewBag.returnUrl = returnUrl;
            }
            return View(loginViewModel);
        }
        #endregion

        #region SignOut

        [Route("SignOut")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignOut()
        {
            if (_signInManager.IsSignedIn(User))
            {
                await _signInManager.SignOutAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "شما با موفقیت از حساب کاربری خود خارج شدید");
            }
            return Redirect("/");
        }

        #endregion

    }
}
