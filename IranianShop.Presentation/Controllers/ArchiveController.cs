using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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


        public ArchiveController(IRepository<Product> productRepository,IRepository<Category> categoryRepository,IRepository<Group> groupRepository,IRepository<Subgroup> subgroupRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _groupRepository = groupRepository;
            _subgroupRepository = subgroupRepository;
        }



        [Route("Archive")]
        public async Task<IActionResult> Index()
        {
            ViewData["categories"] =await _categoryRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, null);
            ViewData["groups"] = await _groupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, f => f.Category);
            ViewData["subgroups"] = await _subgroupRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, i => i.Group);
            return View(model:await _productRepository.GetEntitiesByConditionAsync(e=>e.Hidden==false,or=>or.OrderByDescending(e=>e.DateCreated)));
        }
    }
}
