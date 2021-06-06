using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

        public async Task<List<Product>> GetProductsByFiltersAsync(string productName = null, int minPrice = 0, int maxPrice = 0, string startDateFrom = null, string endDate = null,List<string> groups=null, List<string> subgroups = null)
        {
            IQueryable<Product> query = _productRepository.GetEntitiesQueryable();

            query = query.Where(e => e.Hidden == false);

            if (!string.IsNullOrEmpty(productName))
            {
                query = query.Where(e => EF.Functions.Like(e.ProductName, "%" + productName + "%"));
            }

            if (minPrice > 0)
            {
                query = query.Where(e => e.Price >= minPrice);
            }

            if (maxPrice > 0)
            {
                query = query.Where(e => e.Price <= maxPrice);
            }

            if (!string.IsNullOrEmpty(startDateFrom))
            {
                query = query.Where(e => e.DateCreated >= Convert.ToDateTime(startDateFrom));
            }

            if (!string.IsNullOrEmpty(endDate))
            {
                query = query.Where(e => e.DateCreated <= Convert.ToDateTime(endDate));
            }

            if(groups is not null && groups.Any())
            {
                query = query.Include(e => e.Subgroup).Where(p => groups.Any(g => g == p.Subgroup.GroupId)).Select(p => p);
            }

            if (subgroups is not null && subgroups.Any())
            {
                query = query.Include(e => e.Subgroup).Where(p => subgroups.Any(s => s == p.SubgroupId)).Select(p => p);
            }

            return await query.OrderByDescending(e => e.DateCreated).ToListAsync();
        }
    }
}
