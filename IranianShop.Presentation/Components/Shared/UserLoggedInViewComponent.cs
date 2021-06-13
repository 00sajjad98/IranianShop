using AutoMapper;
using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.User;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Components.Shared
{
    public class UserLoggedInViewComponent : ViewComponent
    {
        private readonly UserManager<User> _userManager;
        private readonly IMapper _mapper;
        public UserLoggedInViewComponent(UserManager<User> userManager, IMapper mapper)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync(ClaimsPrincipal user)
        {
            User findedUser = await _userManager.GetUserAsync(user);

            UserLoggedInViewModel userLoggedIn = _mapper.Map<UserLoggedInViewModel>(findedUser);

            return View("/Views/ViewComponents/Shared/UserLoggedInViewComponent.cshtml", userLoggedIn);
        }
    }
}
