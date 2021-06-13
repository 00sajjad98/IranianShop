using IranianShop.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.DomainService.Interface
{
    public interface IProductService
    {
        Task<List<Product>> GetProductsByFiltersAsync(string productName = null, int minPrice = 0, int maxPrice = 0, string startDateFrom = null, string endDate = null, List<string> categories = null, List<string> groups = null, List<string> subgroups = null);
    }
}
