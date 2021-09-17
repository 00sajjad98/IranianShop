using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Controllers
{
    public class ArticleController : Controller
    {
        private readonly IRepository<Article> _articleRepository;
        private readonly IArticleService _articleService;
        private readonly IRepository<VisitArticle> _visitArticleRepository;

        public ArticleController(IRepository<Article> articleRepository, IArticleService articleService, IRepository<VisitArticle> visitArticleRepository)
        {
            _articleRepository = articleRepository;
            _articleService = articleService;
            _visitArticleRepository = visitArticleRepository;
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

            string userIP = Request.HttpContext.Connection.RemoteIpAddress.ToString();

            if (await _visitArticleRepository.EntityExistsAsync(e => e.UserIP == userIP && e.ArticleId == articleId) == false)
            {
                VisitArticle visit = new VisitArticle
                {
                    ArticleId = articleId,
                    UserIP = userIP
                };
                await _visitArticleRepository.InsertEntityAsync(visit);
                article.CountVisit += 1;
                _articleRepository.UpdateEntity(article);
                await _articleRepository.SaveChangeAsync();
            }

            return View(article);
        }


        [Route("Articles")]
        public async Task<IActionResult> ArchiveArticles(string startDate = null, string endDate = null)
        {
            ViewData["startDate"] = startDate;
            ViewData["endDate"] = endDate;

            List<Article> articles = await _articleService.GetArticlesByFilterAsync(startDate, endDate);
            return View(articles);
        }
    }
}
