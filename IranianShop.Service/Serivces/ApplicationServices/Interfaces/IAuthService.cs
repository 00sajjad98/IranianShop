using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.AuthViewModels;
using System;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.ApplicationServices.Interfaces
{
    public interface IAuthService
    {
        Task<User> RegisterUser(RegisterViewModel registerViewModel);
        Task<User> RegisterUser(RegisterViewModel registerViewModel, string verificationCode);


        bool IsPhoneNumber(String number);
        bool IsDigitPhoneNumber(string phonenumber);


    }
}
