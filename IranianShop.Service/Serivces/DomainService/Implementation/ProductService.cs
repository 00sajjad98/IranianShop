using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Serivces.DomainService.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.DomainService.Implementation
{
    public class ProductService : IProductService
    {
        private readonly IRepository<Product> _productRepository;
        public ProductService(IRepository<Product> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<List<Product>> GetProductsByFiltersAsync(string productName = null, int minPrice = 0, int maxPrice = 0, string startDateFrom = null, string endDate = null, List<string> categories = null, List<string> groups = null, List<string> subgroups = null)
        {
            List<Product> query = _productRepository.GetEntitiesByCondition(e => e.Hidden == false, null, e => e.Subgroup, e => e.Subgroup.Group);
            List<Product> result = new List<Product>();

            if (minPrice > 0)
            {
                result.AddRange(query.Where(e => e.Price >= minPrice).ToList());
            }

            if (maxPrice > 0)
            {
                result.AddRange(query.Where(e => e.Price <= maxPrice).ToList());
            }

            if (!string.IsNullOrEmpty(startDateFrom))
            {
                result.AddRange(query.Where(e => e.DateCreated >= Convert.ToDateTime(startDateFrom)).ToList());
            }

            if (!string.IsNullOrEmpty(endDate))
            {
                result.AddRange(query.Where(e => e.DateCreated <= Convert.ToDateTime(endDate)).ToList());
            }

            if (categories is not null && categories.Any())
            {
                result.AddRange(query.Where(e => categories.Any(f => f == e.Subgroup.Group.CategoryId)).Select(p => p).ToList());
            }

            if (groups is not null && groups.Any())
            {
                result.AddRange(query.Where(p => groups.Any(g => g == p.Subgroup.GroupId)).Select(p => p).ToList());
            }

            if (subgroups is not null && subgroups.Any())
            {
                result.AddRange(query.Where(p => subgroups.Any(s => s == p.SubgroupId)).Select(p => p).ToList());
            }

            if (!string.IsNullOrEmpty(productName))
            {
                result.AddRange(query.Where(e => e.ProductName.Contains(productName)).ToList());
                return result.Distinct().OrderByDescending(e => e.DateCreated).ToList();
            }

            if (productName == null && minPrice == 0 && maxPrice == 0 && startDateFrom == null && endDate == null && categories.Any() == false && groups.Any() == false && subgroups.Any() == false)
            {
                result.AddRange(query.ToList());
            }



            return result.Distinct().OrderByDescending(e => e.DateCreated).ToList();
        }
    }
}
