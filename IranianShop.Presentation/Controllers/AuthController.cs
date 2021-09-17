using IranianShop.Domain.Entities;
using IranianShop.Domain.GoogleReCAPTCHA;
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
using System.Text.RegularExpressions;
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
        private readonly IGoogleReCAPTCHAService _googleReCAPTCHAService;

        public AuthController(IAuthService authService, IAlertService alertService, IUserService userService, ISenderService senderService, IRenderViewService renderViewService, UserManager<User> userManager, IConfiguration configuration, SignInManager<User> signInManager, IGoogleReCAPTCHAService googleReCAPTCHAService)
        {
            _authService = authService;
            _alertService = alertService;
            _userService = userService;
            _senderService = senderService;
            _renderViewService = renderViewService;
            _userManager = userManager;
            _configuration = configuration;
            _signInManager = signInManager;
            _googleReCAPTCHAService = googleReCAPTCHAService;
        }

        #region Register

        [Route("Register")]
        public IActionResult Register()
        {
            if (User.Identity.IsAuthenticated)
            {
                return NotFound();
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Register")]
        public async Task<IActionResult> Register(RegisterViewModel registerViewModel)
        {
            if (ModelState.IsValid)
            {
                if (!Regex.IsMatch(registerViewModel.UserName, "^[a-zA-Z0-9]"))
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "دیوث", " نام کاربری رو انگلیسی وارد کن");
                    return View(registerViewModel);
                }

                registerViewModel.UserName = registerViewModel.UserName.Trim();

                if (registerViewModel.Email is not null)
                {
                    registerViewModel.Email = registerViewModel.Email.Trim().ToLower();

                    User user = await _authService.RegisterUser(registerViewModel);
                    user.Image = _configuration["DefaultUserPhoto"];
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

                        Random randomNumber = new Random();
                        string verificationCode = randomNumber.Next(10000, 99999).ToString();
                        User user = await _authService.RegisterUser(registerViewModel, verificationCode);
                        user.Image = _configuration["DefaultUserPhoto"];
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

                if (registerViewModel.Email is null && registerViewModel.PhoneNumber is null)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "شما باید ایمیل یا تلفن همراه خود را وارد کنید");
                    return View(registerViewModel);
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

            if (User.Identity.IsAuthenticated)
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
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.info, "کاربر گرامی !", "لطفا وارد سایت شوید");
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
                GoogleReCAPTCHAResponse googleResponse = await _googleReCAPTCHAService.ReCAPTCHAVerification(loginViewModel.GoogleReCAPTCHAToken);

                if (!googleResponse.Success && googleResponse.Score <= 0.5)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "متاسفانه شما توسط گوگل تایید نشده اید");
                    return View(loginViewModel);
                }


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
                Microsoft.AspNetCore.Identity.SignInResult result = await _signInManager.PasswordSignInAsync(user.UserName, loginViewModel.Password, true, false);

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

        #region RecoveryPassword

        [Route("RecoveryPassword")]
        public IActionResult RecoveryPassword()
        {
            if (User.Identity.IsAuthenticated)
            {
                return NotFound();
            }
            return View();
        }

        [Route("RecoveryPassword")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RecoveryPassword(RecoveryPasswordViewModel viewModel)
        {
            if (string.IsNullOrEmpty(viewModel.Email) && string.IsNullOrEmpty(viewModel.PhoneNumber))
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "شما باید ایمیل یا تلفن همراه خود را وارد کنید");
                return View();
            }

            if (!string.IsNullOrEmpty(viewModel.Email))
            {
                User user = await _userManager.FindByEmailAsync(viewModel.Email.ToLower().Trim());

                if (user is null)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "اطلاعات وارد شده صحیح نمی باشند");
                    return View(viewModel);
                }

                string body = await _renderViewService.RenderToStringAsync("_SendEmailForRecoveryPassword", user);
                _senderService.SendEmail(viewModel.Email, "بازیابی کلمه عبور", body);
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد. لطفا ایمیل خود را چک کنید");
                return Redirect("/");
            }
            else
            {
                User user = await _userManager.Users.SingleOrDefaultAsync(e => e.PhoneNumber == viewModel.PhoneNumber.Trim());
                if (user is null)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "اطلاعات وارد شده صحیح نمی باشند");
                    return View(viewModel);
                }


                bool isPhoneNumber = _authService.IsPhoneNumber(viewModel.PhoneNumber);
                if (isPhoneNumber)
                {
                    Random random = new Random();
                    int activationCode = random.Next(10000, 99999);
                    await _senderService.SendOTPSms(_configuration["ParsGreenConfig:ParsGreenApiUrl"], _configuration["ParsGreenConfig:ParsGreenAPIKey"], viewModel.PhoneNumber, activationCode.ToString());
                    user.VerificatoinCode = activationCode.ToString();
                    await _userManager.UpdateAsync(user);
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
                    return Redirect("VerifySmsCode/" + user.Id);
                }
                else
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "شماره تلفن وارد شده صحیح نمی باشد");
                    return View(viewModel);
                }
            }
        }


        [Route("VerifySmsCode/{userId}")]
        public async Task<IActionResult> VerifySmsCode(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return NotFound();
            }

            if (User.Identity.IsAuthenticated)
            {
                return NotFound();
            }

            User user = await _userManager.FindByIdAsync(userId);

            if (user is null || user.PhoneNumberConfirmed == false)
            {
                return NotFound();
            }

            ViewBag.userId = userId;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("VerifySmsCode/{userId}")]

        public async Task<IActionResult> VerifySmsCode(string userId, string ActiveCode)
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

            TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "شماره تلفن شما تایید شد . میتوانید کلمه عبور خود را تغییر دهید");
            return Redirect("/Auth/NewPassword?userId=" + userId);
        }


        [Route("ConfirmEmailAddress/{userId}/{SecurityStamp}")]
        public async Task<IActionResult> ConfirmEmailAddress(string userId, string SecurityStamp)
        {
            if (User.Identity.IsAuthenticated)
            {
                return NotFound();
            }

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(SecurityStamp))
            {
                return NotFound();
            }

            User user = await _userManager.Users.SingleOrDefaultAsync(e => e.Id == userId && e.SecurityStamp == SecurityStamp);

            if (user is null)
            {
                return NotFound();
            }

            user.SecurityStamp = Guid.NewGuid().ToString();
            await _userManager.UpdateAsync(user);
            return Redirect("/Auth/NewPassword?userId=" + userId);

        }

        #endregion

        #region ChangePassword

        public async Task<IActionResult> NewPassword(string userId)
        {
            if (string.IsNullOrEmpty(userId))
            {
                return NotFound();
            }

            if (User.Identity.IsAuthenticated)
            {
                return NotFound();
            }

            User user = await _userManager.FindByIdAsync(userId);

            if (user is null)
            {
                return NotFound();
            }

            ChangePasswordViewModel viewModel = new ChangePasswordViewModel();
            viewModel.UserId = userId;

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public async Task<IActionResult> NewPassword(ChangePasswordViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                User user = await _userManager.FindByIdAsync(viewModel.UserId);
                if (user is null)
                {
                    return NotFound();
                }
                await _userManager.RemovePasswordAsync(user);
                await _userManager.AddPasswordAsync(user, viewModel.Password);
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
                return RedirectToAction(nameof(Login));
            }
            return View(viewModel);
        }


        #endregion
    }
}
