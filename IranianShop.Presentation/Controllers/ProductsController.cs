using IranianShop.Domain.Entities;
using IranianShop.Domain.GoogleReCAPTCHA;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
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
        private readonly IRepository<ProductCommentReport> _productCommentReportRepository;
        private readonly UserManager<User> _userManager;
        private readonly IRepository<LikeComment> _likeCommentRepository;


        public ProductsController(IRepository<Product> productRepository, IRepository<TodayDiscount> todayDiscountRepository, IAlertService alertService, IRepository<ProductComment> productCommentRepository, IRepository<Order> orderRepository, IRepository<OrderDetail> orderDetailRepository, IOrderService orderService, IRepository<ProductCommentReport> productCommentReportRepository, UserManager<User> userManager, IRepository<LikeComment> likeCommentRepository)
        {
            _productRepository = productRepository;
            _todayDiscountRepository = todayDiscountRepository;
            _alertService = alertService;
            _productCommentRepository = productCommentRepository;
            _orderRepository = orderRepository;
            _orderDetailRepository = orderDetailRepository;
            _orderService = orderService;
            _productCommentReportRepository = productCommentReportRepository;
            _userManager = userManager;
            _likeCommentRepository = likeCommentRepository;

        }


        [Route("Product/{id}")]
        public async Task<IActionResult> Index(string id)
        {
            if (string.IsNullOrEmpty(id))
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

            return Redirect($"/Product/{product.Id}");
        }

        [HttpPost]
        public async Task<IActionResult> CreateProductComment(ProductComment productComment, string productName)
        {
            if (ModelState.IsValid)
            {

                await _productCommentRepository.InsertEntityAsync(productComment);
                await _productCommentRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "نظر شما با موفقیت ثبت شد");
                return Redirect($"/Product/{productComment.ProductId}");
            }
            else
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "لطفا مقادیر خواسته شده را کامل پر کنید");
                return Redirect($"/Product/{productComment.ProductId}#pills-tab");
            }
        }

        [Authorize]
        public async Task<IActionResult> AddProductToCart(string productId, int productCount)
        {
            if (string.IsNullOrEmpty(productId))
            {
                return NotFound();
            }

            if (productCount < 1)
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.info, "کاربر گرامی", "لطفا تعداد محصول درخواستی خود را افزایش دهید");
                return Redirect("/");
            }

            Product product = await _productRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == productId);

            if (product is null)
            {
                return NotFound();
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            Order order = await _orderRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.IsFinal == false && e.UserId == userId);

            if (order is not null)
            {
                OrderDetail orderDetail = await _orderDetailRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.OrderId == order.Id && e.ProductId == productId);

                if (orderDetail is not null)
                {
                    orderDetail.Count += productCount;
                    orderDetail.TotalPrice = productCount * orderDetail.Price;
                    if (orderDetail.DiscountAmount != 0)
                    {
                        orderDetail.TotalPriceAfterDiscount = orderDetail.TotalPrice - ((orderDetail.TotalPriceAfterDiscount * orderDetail.DiscountAmount) / 100);
                    }
                    _orderDetailRepository.UpdateEntity(orderDetail);
                }
                else
                {
                    TodayDiscount todayDiscount = await _todayDiscountRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.IsActive == true && e.ProductId == productId);
                    int totalPrice = productCount * product.Price;

                    if (todayDiscount is not null)
                    {
                        orderDetail = new OrderDetail
                        {
                            ProductId = productId,
                            Count = productCount,
                            OrderId = order.Id,
                            Price = product.Price,
                            PriceAfterDiscount = todayDiscount.PriceAfterDiscount,
                            DiscountAmount = todayDiscount.DiscountAmount,
                            TotalPrice = totalPrice,
                            TotalPriceAfterDiscount = totalPrice - ((totalPrice * todayDiscount.DiscountAmount) / 100)
                        };

                    }
                    else
                    {
                        orderDetail = new OrderDetail
                        {
                            ProductId = productId,
                            Count = productCount,
                            OrderId = order.Id,
                            Price = product.Price,
                            TotalPrice = totalPrice,
                        };
                    }
                    await _orderDetailRepository.InsertEntityAsync(orderDetail);
                }
            }

            else
            {
                order = new Order
                {
                    IsFinal = false,
                    UserId = userId,
                };
                await _orderRepository.InsertEntityAsync(order);


                TodayDiscount todayDiscount = await _todayDiscountRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.IsActive == true && e.ProductId == productId);

                int totalPrice = productCount * product.Price;
                OrderDetail orderDetail;

                if (todayDiscount is not null)
                {
                    orderDetail = new OrderDetail
                    {
                        ProductId = productId,
                        Count = productCount,
                        OrderId = order.Id,
                        Price = product.Price,
                        PriceAfterDiscount = todayDiscount.PriceAfterDiscount,
                        DiscountAmount = todayDiscount.DiscountAmount,
                        TotalPrice = totalPrice,
                        TotalPriceAfterDiscount = totalPrice - ((totalPrice * todayDiscount.DiscountAmount) / 100)
                    };
                }
                else
                {
                    orderDetail = new OrderDetail
                    {
                        ProductId = productId,
                        Count = productCount,
                        OrderId = order.Id,
                        Price = product.Price,
                        TotalPrice = totalPrice,
                    };
                }
                await _orderDetailRepository.InsertEntityAsync(orderDetail);
            }

            await _orderDetailRepository.SaveChangeAsync();


            List<OrderDetail> orderDetails = await _orderDetailRepository.GetEntitiesByConditionAsync(e => e.Hidden == false && e.OrderId == order.Id);
            order.TotalPrice = _orderService.CalculateTotalPrice(orderDetails);
            _orderRepository.UpdateEntity(order);
            await _orderRepository.SaveChangeAsync();

            TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "محصول با موفقیت به سبد خرید شما اضافه شد");
            return Redirect($"/Cart/Index?userId=" + User.FindFirstValue(ClaimTypes.NameIdentifier));
        }

        public async Task<IActionResult> ReportComment(string userId, string commentId)
        {

            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(commentId))
            {
                return NotFound();
            }

            User user = await _userManager.Users.SingleOrDefaultAsync(e => e.Hidden == false && e.Id == userId);

            if (user is null)
            {
                return NotFound();
            }

            ProductComment comment = await _productCommentRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == commentId);

            if (comment is null)
            {
                return NotFound();
            }

            ProductCommentReport productCommentReport = await _productCommentReportRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.UserId == userId && e.CommentId == commentId);

            if (productCommentReport is not null)
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", $"{user.UserName} عزیز! شما قبلا این نظر را گزارش داده اید");
                return Redirect("/");
            }

            ProductCommentReport report = new ProductCommentReport
            {
                CommentId = commentId,
                UserId = userId,
                DateCreated = DateTime.Now,
                DateModified = DateTime.Now,
                Hidden = false,
            };

            await _productCommentReportRepository.InsertEntityAsync(report);
            await _productCommentReportRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", $"{user.UserName} عزیز! گزارش شما ثبت شد");
            return Redirect("/");
        }

        public async Task<IActionResult> LikeOrDisLikeComment(string userId, string commentId, bool like)
        {
            if (string.IsNullOrEmpty(userId) && string.IsNullOrEmpty(commentId))
            {
                return NotFound();
            }

            User user = await _userManager.FindByIdAsync(userId);
            if (user is null)
            {
                return NotFound();
            }

            ProductComment comment = await _productCommentRepository.GetEntityByConditionAsync(e => e.Id == commentId && e.Hidden == false);
            if (comment is null)
            {
                return NotFound();
            }

            LikeComment likeComment = await _likeCommentRepository.GetEntityByConditionAsync(e => e.UserId == userId && e.CommentId == commentId);
            if (likeComment is not null)
            {
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "شما قبلا درباره این نظر، نظر خود را ثبت کرده اید");
                return Redirect("/");
            }

            likeComment = new LikeComment
            {
                CommentId = commentId,
                UserId = userId,
                UserLikeThisComment = like,
            };

            await _likeCommentRepository.InsertEntityAsync(likeComment);
            await _likeCommentRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات با موفقیت انجام شد");
            return Redirect("/");
        }
    }
}
