using IranianShop.Domain.Entities;
using IranianShop.Domain.ViewModels.Factor;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Serivces.DomainService.Interface;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.DomainService.Implementation
{
    public class OrderService : IOrderService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderDetail> _orderDetailRepository;
        public OrderService(IRepository<Order> orderRepository, IRepository<OrderDetail> orderDetailRepository)
        {
            _orderRepository = orderRepository;
            _orderDetailRepository = orderDetailRepository;
        }

        public int CalculateTotalPrice(List<OrderDetail> orderDetails)
        {
            int totalPrice = 0;
            foreach (var item in orderDetails)
            {
                totalPrice += (item.TotalPriceAfterDiscount != 0) ? item.TotalPriceAfterDiscount : item.TotalPrice;
            }
            return totalPrice;
        }

        public async Task<List<LastProductSoldViewModel>> lastProductsSoldAsync(int take, int skip)
        {
            List<LastProductSoldViewModel> models = new List<LastProductSoldViewModel>();

            List<Order> orders = await _orderRepository.GetEntitiesByFilterAsync(e => e.Hidden == false && e.IsFinal == true, f => f.OrderByDescending(e => e.DateCreated), take, skip, i => i.User, i => i.DiscountCode);
            if (orders is not null)
            {
                foreach (var order in orders)
                {
                    List<OrderDetail> orderDetails = await _orderDetailRepository.GetEntitiesByConditionAsync(e => e.Hidden == false && e.OrderId == order.Id, null, e => e.Product);
                    List<string> productImges = new List<string>();

                    foreach (var item in orderDetails)
                    {
                        productImges.Add(item.Product.Image);
                    }

                    models.Add(new LastProductSoldViewModel
                    {
                        UserName = order.User.UserName,
                        TotalPrice = (order.TotalPirceAfterDiscount == 0) ? order.TotalPrice : order.TotalPirceAfterDiscount,
                        ProductsImages = productImges,
                        UserImage = order.User.Image
                    });
                }
                return models;
            }
            return null;
        }
    }
}
