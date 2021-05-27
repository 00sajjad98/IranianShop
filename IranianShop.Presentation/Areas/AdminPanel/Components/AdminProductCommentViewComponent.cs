using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Components
{
    public class AdminProductCommentViewComponent : ViewComponent
    {
        private readonly IRepository<ProductComment> _productCommentRepository;
        public AdminProductCommentViewComponent(IRepository<ProductComment> productCommentRepository)
        {
            _productCommentRepository = productCommentRepository;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("/Areas/AdminPanel/Views/ViewComponents/AdminProductCommentViewComponent.cshtml", await _productCommentRepository.CountEntityAsync(e=>e.Hidden==false));
        }
    }
}
