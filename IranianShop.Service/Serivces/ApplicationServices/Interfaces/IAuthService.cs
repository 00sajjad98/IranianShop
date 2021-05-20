using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.AuthViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.ApplicationServices.Interfaces
{
    public interface IAuthService
    {
        Task<User> RegisterWithEmail(RegisterViewModel registerViewModel);
        Task RegisterWithMobile(RegisterViewModel registerViewModel);

        bool IsPhoneNumber(String number);
        bool IsDigitPhoneNumber(string phonenumber);


    }
}
