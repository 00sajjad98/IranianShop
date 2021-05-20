using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.DomainService.Implementation
{
    public class UserService : IUserService
    {
        private readonly UserManager<User> _userManager;
        private readonly IRepository<Wallet> _walletRepository;
        public UserService(UserManager<User> userManager, IRepository<Wallet> walletRepository)
        {
            _userManager = userManager;
            _walletRepository = walletRepository;
        }

        public async Task AddWalletToUser(User user,string walletId)
        {
            user.WalletId = walletId;
            await _userManager.UpdateAsync(user);
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            User user = await _userManager.FindByEmailAsync(email);
            if (user is not null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public async Task GenerateWalletForThisUser(User user)
        {
            Wallet wallet = new Wallet
            {
                UserId =user.Id,
                WalletBalance = 0
            };
            await _walletRepository.InsertEntityAsync(wallet);
            await AddWalletToUser(user,wallet.Id);
        }

        public async Task<bool> PhoneNumberExistsAsync(string phoneNumber)
        {
            User user = await _userManager.Users.SingleOrDefaultAsync(e => e.PhoneNumber == phoneNumber);
            if (user is not null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        public async Task<bool> UserNameExistsAsync(string userName)
        {
            User user = await _userManager.FindByNameAsync(userName);
            if (user is not null)
            {
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
