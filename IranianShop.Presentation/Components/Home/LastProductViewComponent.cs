using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Components.Home
{
    public class LastProductViewComponent : ViewComponent
    {
        private readonly IRepository<Product> _productRepository;
        public LastProductViewComponent(IRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Views/ViewComponents/Home/LastProductViewComponent.cshtml", await _productRepository.GetEntitiesByFilterAsync(e => e.Hidden == false, or => or.OrderByDescending(e => e.DateCreated), 19, 0, null));
        }
    }
}
