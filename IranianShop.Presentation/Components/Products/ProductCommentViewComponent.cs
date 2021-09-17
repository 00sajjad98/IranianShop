using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Components.Products
{
    public class ProductCommentViewComponent : ViewComponent
    {
        private readonly IRepository<ProductComment> _productCommentRepository;
        public ProductCommentViewComponent(IRepository<ProductComment> productCommentRepository)
        {
            _productCommentRepository = productCommentRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync(string productId)
        {
            return View("/Views/ViewComponents/Products/ProductCommentViewComponent.cshtml", await _productCommentRepository.GetEntitiesByConditionAsync(e => e.Hidden == false && e.ProductId == productId, null, f => f.Product, f => f.User, f => f.Reply));
        }

    }
}
