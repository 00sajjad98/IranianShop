using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Views.Home
{
    public class AdminBrandViewComponent : ViewComponent
    {
        private readonly IRepository<Brand> _brandRepository;
        public AdminBrandViewComponent(IRepository<Brand> brandRepository)
        {
            _brandRepository = brandRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Areas/AdminPanel/Views/ViewComponents/AdminBrandViewComponent.cshtml", await _brandRepository.CountEntityAsync(e => e.Hidden == false));
        }
    }
}
