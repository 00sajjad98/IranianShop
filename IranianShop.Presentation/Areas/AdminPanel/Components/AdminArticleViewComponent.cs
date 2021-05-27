using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Components
{
    public class AdminArticleViewComponent : ViewComponent
    {
        private readonly IRepository<Article> _articleRepository;
        public AdminArticleViewComponent(IRepository<Article> articleRepository)
        {
            _articleRepository = articleRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Areas/AdminPanel/Views/ViewComponents/AdminArticleViewComponent.cshtml", await _articleRepository.CountEntityAsync(e => e.Hidden == false));
        }
    }
}
