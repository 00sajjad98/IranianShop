using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Components.Products
{
    public class ProductFeatureViewComponent : ViewComponent
    {
        private readonly IRepository<ProductFeature> _productFeatureRepository;

        public ProductFeatureViewComponent(IRepository<ProductFeature> productFeatureRepository)
        {
            _productFeatureRepository = productFeatureRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync(string productId)
        {
            return View("/Views/ViewComponents/Products/ProductFeatrueViewComponent.cshtml", await _productFeatureRepository.GetEntitiesByConditionAsync(e => e.Hidden == false && e.ProductId == productId, or => or.OrderBy(f => f.DateCreated), i => i.Product, i => i.Feature));
        }
    }
}
