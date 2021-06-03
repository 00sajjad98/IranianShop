using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Components.Home
{
    public class ArticleViewComponent : ViewComponent
    {
        private readonly IRepository<Article> _articleRepository;
        public ArticleViewComponent(IRepository<Article> articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Views/ViewComponents/Home/ArticleViewComponent.cshtml", await _articleRepository.GetEntitiesByFilterAsync(e => e.Hidden == false, or => or.OrderByDescending(f => f.DateCreated), 4, 0, e => e.User));
        }
    }
}
