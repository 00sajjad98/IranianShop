using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.DomainService.Implementation
{
    public class ArticleService : IArticleService
    {
        private readonly IRepository<Article> _articleRepository;
        public ArticleService(IRepository<Article> articleRepository)
        {
            _articleRepository = articleRepository;
        }
        public async Task<List<Article>> GetArticlesByFilterAsync(string startDate = null, string endDate = null)
        {
            IQueryable<Article> query = _articleRepository.GetEntitiesQueryable();

            query = query.Where(e => e.Hidden == false);

            if (!string.IsNullOrEmpty(startDate))
            {
                query = query.Where(e => e.DateCreated >= Convert.ToDateTime(startDate));
            }

            if (!string.IsNullOrEmpty(endDate))
            {
                query = query.Where(e => e.DateCreated <= Convert.ToDateTime(endDate));
            }

            return await query.Distinct().ToListAsync();
        }
    }
}
