using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Controllers
{
    public class ArticleController : Controller
    {
        private readonly IRepository<Article> _articleRepository;
        public ArticleController(IRepository<Article> articleRepository)
        {
            _articleRepository = articleRepository;
        }


        [Route("Article/{articleId}/{articleName}")]
        public async Task<IActionResult> Index(string articleId, string articleName)
        {
            if (string.IsNullOrEmpty(articleId) || string.IsNullOrEmpty(articleName))
            {
                return NotFound();
            }

            Article article = await _articleRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == articleId, i => i.User);

            if (article is null)
            {
                return NotFound();
            }

            return View(article);
        }


        [Route("Articles")]
        public async Task<IActionResult> ArchiveArticles(string datePublished = null)
        {
            return Ok();


        }
    }
}
