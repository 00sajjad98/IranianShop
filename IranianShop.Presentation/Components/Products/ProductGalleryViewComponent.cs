using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Components.Products
{
    public class ProductGalleryViewComponent : ViewComponent
    {
        private readonly IRepository<ProductGallery> _productGalleryRepository;
        public ProductGalleryViewComponent(IRepository<ProductGallery> productGalleryRepository)
        {
            _productGalleryRepository = productGalleryRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync(string productId)
        {
            return View("/Views/ViewComponents/Products/ProductGalleryViewComponent.cshtml", await _productGalleryRepository.GetEntitiesByConditionAsync(e => e.Hidden == false && e.ProductId == productId, or => or.OrderByDescending(e => e.DateCreated), i => i.Product));
        }
    }
}
