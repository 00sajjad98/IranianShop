using IranianShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.DomainService.Interface
{
    public interface IUserService
    {
        Task<bool> UserNameExistsAsync(string userName);
        Task<bool> EmailExistsAsync(string email);
        Task<bool> PhoneNumberExistsAsync(string phoneNumber);
        Task GenerateWalletForThisUser(User user);
        Task AddWalletToUser(User user, string walletId);
    }
}
