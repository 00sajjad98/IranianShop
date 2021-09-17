using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Controllers
{
    public class ArchiveController : Controller
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Category> _categoryRepository;
        private readonly IRepository<Group> _groupRepository;
        private readonly IRepository<Subgroup> _subgroupRepository;
        private readonly IProductService _productService;
        private readonly IRepository<PrivateFilter> _privateFilterRepository;

        public ArchiveController(IRepository<Product> productRepository, IRepository<Category> categoryRepository, IRepository<Group> groupRepository, IRepository<Subgroup> subgroupRepository, IProductService productService, IRepository<PrivateFilter> privateFilterRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _groupRepository = groupRepository;
            _subgroupRepository = subgroupRepository;
            _productService = productService;
            _privateFilterRepository = privateFilterRepository;
        }



        [Route("Archive")]
        public async Task<IActionResult> Index(int pageId = 1, string productName = null, int minPrice = 0, int maxPrice = 0, string startDateFrom = null, string endDate = null, List<string> categories = null, List<string> groups = null, List<string> subgroups = null, List<string> privateFilters = null)
        {
            ViewData["categoryNames"] = await _categoryRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, null);
            ViewData["groupNames"] = await _groupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, f => f.Category);
            ViewData["subgroupNames"] = await _subgroupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, i => i.Group);

            ViewBag.productName = productName;
            ViewBag.minPrice = minPrice;
            ViewBag.maxPrice = maxPrice;
            ViewBag.startDateFrom = startDateFrom;
            ViewBag.endDate = endDate;
            ViewBag.categories = categories;
            ViewBag.groups = groups;
            ViewBag.subgroups = subgroups;

            int take = 1;
            int skip = (pageId - 1) * take;

            List<Product> products = await _productService.GetProductsByFiltersAsync(productName, minPrice, maxPrice, startDateFrom, endDate, categories, groups, subgroups);

            var countPages = (products.Count < take) ? 0 : products.Count / take;
            countPages = (products.Count % take != 0) ? countPages + 1 : countPages;
            ViewBag.pagginationCount = countPages;
            products = products.Skip(skip).Take(take).ToList();


            if (groups is not null && groups.Any())
            {
                TempData["privateFilters"] = await _privateFilterRepository.GetEntitiesByConditionAsync(e => e.Hidden == false && groups.Any(f => f == e.GroupId));
            }

            return View(model: products);
        }


        public async Task<string> AutoCompleteTextBox(string term)
        {
            List<Product> products = await _productRepository.GetEntitiesByConditionAsync(e => EF.Functions.Like(e.ProductName, "%" + term + "%") && e.Hidden == false);
            return JsonConvert.SerializeObject(products);
        }
    }
}
