using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Controllers
{
    public class VerifiyValidationsController : Controller
    {
        private readonly UserManager<User> _userManager;

        public VerifiyValidationsController(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> VerifyEmail(string email)
        {
            if (await _userManager.Users.SingleOrDefaultAsync(e => e.NormalizedEmail == email.ToUpper()) is not null)
            {
                return Json($"ایمیل {email} قبلا مورد استفاده قرار گرفته است");
            }
            return Json(true);
        }

        public async Task<IActionResult> VerifyPhoneNumber(string phoneNumber)
        {
            if (await _userManager.Users.SingleOrDefaultAsync(e => e.PhoneNumber == phoneNumber) is not null)
            {
                return Json($"شماره تلفن {phoneNumber} قبلا مورد استفاده قرار گرفته است");
            }
            return Json(true);
        }

        public async Task<IActionResult> VerifyUserName(string userName)
        {
            if (await _userManager.Users.SingleOrDefaultAsync(e => e.NormalizedUserName == userName.ToUpper()) is not null)
            {
                return Json($"نام کاربری {userName} قبلا مورد استفاده قرار گرفته است");
            }
            return Json(true);
        }
    }
}
