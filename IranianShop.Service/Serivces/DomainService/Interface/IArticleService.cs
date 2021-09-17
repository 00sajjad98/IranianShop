using IranianShop.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.DomainService.Interface
{
    public interface IArticleService
    {
        Task<List<Article>> GetArticlesByFilterAsync(string startDate = null, string endDate = null);
    }
}
