using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Components
{
    public class AdminProductViewComponent : ViewComponent
    {
        private readonly IRepository<Product> _productRepository;
        public AdminProductViewComponent(IRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Areas/AdminPanel/Views/ViewComponents/AdminPorudctViewComponent.cshtml", await _productRepository.CountEntityAsync(e => e.Hidden == false));
        }
    }
}
