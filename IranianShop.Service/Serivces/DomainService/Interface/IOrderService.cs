using IranianShop.Domain.ViewModels.Factor;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.DomainService.Interface
{
    public interface IOrderService
    {
        Task<List<LastProductSoldViewModel>> lastProductsSoldAsync(int take, int skip);
    }
}
