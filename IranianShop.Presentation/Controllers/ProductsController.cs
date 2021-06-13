using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<TodayDiscount> _todayDiscountRepository;
        private readonly IRepository<ProductComment> _productCommentRepository;
        private readonly IAlertService _alertService;
        public ProductsController(IRepository<Product> productRepository, IRepository<TodayDiscount> todayDiscountRepository, IAlertService alertService, IRepository<ProductComment> productCommentRepository)
        {
            _productRepository = productRepository;
            _todayDiscountRepository = todayDiscountRepository;
            _alertService = alertService;
            _productCommentRepository = productCommentRepository;
        }


        [Route("Product/{id}/{productName}")]
        public async Task<IActionResult> Index(string id, string productName)
        {
            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(productName))
            {
                return NotFound();
            }
            Product product = await _productRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == id, i => i.Subgroup, i => i.Subgroup.Group, i => i.Subgroup.Group.Category, i => i.Brand);

            if (product is null)
            {
                return NotFound();
            }

            TodayDiscount todayDiscount = await _todayDiscountRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.IsActive == true && e.ProductId == product.Id, f => f.Product);

            if (todayDiscount is not null)
            {
                ViewData["todayDiscount"] = todayDiscount;
            }


            return View(product);
        }


        [Route("p/{key}")]
        public async Task<IActionResult> ShortLink(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return NotFound();
            }

            Product product = await _productRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.ShortLink == key);

            if (product is null)
            {
                return NotFound();
            }

            return Redirect($"/Product/{product.Id}/{product.ProductName.Replace(" ", "-")}");
        }


        [HttpPost]
        public async Task<IActionResult> CreateProductComment(ProductComment productComment, string productName)
        {
            if (ModelState.IsValid)
            {
                await _productCommentRepository.InsertEntityAsync(productComment);
                await _productCommentRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "نظر شما با موفقیت ثبت شد");
                return Redirect($"/Product/{productComment.ProductId}/{productName.Replace(" ", "-")}");
            }
            else
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "لطفا مقادیر خواسته شده را کامل پر کنید");
                return Redirect($"/Product/{productComment.ProductId}/{productName.Replace(" ", "-")}#pills-tab");
            }
        }
    }
}
