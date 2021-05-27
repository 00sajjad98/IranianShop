using IranianShop.Domain.ViewModels.Factor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.DomainService.Interface
{
    public interface IOrderService
    {
        Task<List<LastProductSoldViewModel>> lastProductsSoldAsync(int take, int skip);
    }
}
