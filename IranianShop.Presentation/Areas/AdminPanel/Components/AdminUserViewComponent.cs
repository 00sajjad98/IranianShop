using IranianShop.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Components
{
    public class AdminUserViewComponent : ViewComponent
    {
        private readonly UserManager<User> _userManager;
        public AdminUserViewComponent(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Areas/AdminPanel/Views/ViewComponents/AdminUserViewComponent.cshtml", await _userManager.Users.CountAsync(e => e.Hidden == false));
        }
    }
}
