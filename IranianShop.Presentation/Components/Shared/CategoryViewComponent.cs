using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Components.Shared
{
    public class CategoryViewComponent:ViewComponent
    {
        private readonly IRepository<Category> _categoryRepository;
        public CategoryViewComponent(IRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Views/ViewComponents/Shared/CategoryViewComponent.cshtml", await _categoryRepository.GetEntitiesAsync());
        }
    }
}
