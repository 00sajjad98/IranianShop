using AutoMapper;
using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.AuthViewModels;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.ApplicationServices.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;

        public AuthService(UserManager<User> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        public bool IsDigitPhoneNumber(string phonenumber)
        {
            foreach (char c in phonenumber)
            {
                if (c < '0' || c > '9')
                {
                    return false;
                }
            }
            return true;
        }

        public bool IsPhoneNumber(string number)
        {
            return number[0] == '0' && number[1] == '9' && number.Length == 11 && IsDigitPhoneNumber(number);
        }

        public async Task<User> RegisterUser(RegisterViewModel registerViewModel)
        {
            User user = _mapper.Map<User>(registerViewModel);
            user.UserName = user.UserName.Trim().ToLower();
            user.DateCreated = DateTime.Now;
            user.DateModified = DateTime.Now;
            user.Hidden = false;
            await _userManager.CreateAsync(user, registerViewModel.Password);
            return user;
        }

        public async Task<User> RegisterUser(RegisterViewModel registerViewModel, string verificationCode)
        {
            User user = _mapper.Map<User>(registerViewModel);
            user.UserName = user.UserName.Trim().ToLower();
            user.VerificatoinCode = verificationCode;
            user.DateCreated = DateTime.Now;
            user.DateModified = DateTime.Now;
            user.Hidden = false;
            await _userManager.CreateAsync(user, registerViewModel.Password);
            return user;
        }
    }
}
