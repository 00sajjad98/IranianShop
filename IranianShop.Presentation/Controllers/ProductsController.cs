using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Controllers
{
    public class ProductsController : Controller
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<TodayDiscount> _todayDiscountRepository;
        private readonly IRepository<ProductComment> _productCommentRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IAlertService _alertService;
        private readonly IRepository<OrderDetail> _orderDetailRepository;
        private readonly IOrderService _orderService;
        public ProductsController(IRepository<Product> productRepository, IRepository<TodayDiscount> todayDiscountRepository, IAlertService alertService, IRepository<ProductComment> productCommentRepository, IRepository<Order> orderRepository, IRepository<OrderDetail> orderDetailRepository, IOrderService orderService)
        {
            _productRepository = productRepository;
            _todayDiscountRepository = todayDiscountRepository;
            _alertService = alertService;
            _productCommentRepository = productCommentRepository;
            _orderRepository = orderRepository;
            _orderDetailRepository = orderDetailRepository;
            _orderService = orderService;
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

        [Authorize]
        public async Task<IActionResult> AddProductToCart(string productId, int productCount)
        {
            if (string.IsNullOrEmpty(productId))
            {
                return NotFound();
            }

            Product product = await _productRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == productId);
            if (product is null)
            {
                return NotFound();
            }

            Order order = await _orderRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.IsFinal == false && e.UserId == User.FindFirstValue(ClaimTypes.NameIdentifier), i => i.User);
            if (order is not null)
            {
                OrderDetail orderDetail = new OrderDetail
                {
                    Count = productCount,
                    ProductId = productId,
                    OrderId = order.Id,
                    Price = product.Price
                };
                await _orderDetailRepository.InsertEntityAsync(orderDetail);
                await _orderDetailRepository.SaveChangeAsync();
            }
            else
            {
                order = new Order
                {
                    UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                };

                OrderDetail orderDetail = new OrderDetail
                {
                    Count = productCount,
                    ProductId = productId,
                    OrderId = order.Id,
                    Price = product.Price
                };
                await _orderRepository.InsertEntityAsync(order);
                await _orderDetailRepository.InsertEntityAsync(orderDetail);
                await _orderRepository.SaveChangeAsync();
            }
            List<OrderDetail> orderDetails = await _orderDetailRepository.GetEntitiesByConditionAsync(e => e.Hidden == false && e.OrderId == order.Id);
            order.TotalPrice = _orderService.CalculateTotalPrice(orderDetails);
            return Redirect("/Cart/Index?userId=" + User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

    }
}
