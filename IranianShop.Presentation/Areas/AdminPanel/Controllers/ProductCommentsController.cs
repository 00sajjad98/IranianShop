using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.ApploicationDbContext;
using IranianShop.Infrastructure.Infrastructure.Interface;
using Microsoft.AspNetCore.Identity;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using IranianShop.Service.Enums.Alert;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class ProductCommentsController : Controller
    {
        private readonly IRepository<ProductComment> _productCommentRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly UserManager<User> _userManager;
        private readonly IAlertService _alertService;
        public ProductCommentsController(IRepository<ProductComment> productCommentRepository, IRepository<Product> productRepository, UserManager<User> userManager, IAlertService alertService)
        {
            _productCommentRepository = productCommentRepository;
            _productRepository = productRepository;
            _userManager = userManager;
            _alertService = alertService;
        }

        #region ListProductComments

        public async Task<IActionResult> Index()
        {
            return View(await _productCommentRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, f => f.Product, f => f.User, f => f.Reply));
        }

        #endregion

        #region DetailProductComment

        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ProductComment productComment = await _productCommentRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == id, f => f.User, f => f.Product, f => f.Reply);
            if (productComment == null)
            {
                return NotFound();
            }

            return View(productComment);
        }

        #endregion

        #region CreateComment

        public async Task<IActionResult> Create()
        {
            ViewData["ProductId"] = new SelectList(await _productRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "ProductName");
            ViewData["ReplyTo"] = new SelectList(await _productCommentRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "User.UserName");
            ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync(), "Id", "UserName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,UserId,Comment,Rate,UserRecommendation,ReplyTo,Id,DateCreated,DateModified,Hidden,DateOfHiding")] ProductComment productComment)
        {
            if (ModelState.IsValid)
            {
                await _productCommentRepository.InsertEntityAsync(productComment);
                await _productCommentRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(await _productRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "ProductName", productComment.ProductId);
            ViewData["ReplyTo"] = new SelectList(await _productCommentRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "Comment", productComment.ReplyTo);
            ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e=>e.Hidden==false).ToListAsync(), "Id", "UserName", productComment.UserId);
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return View(productComment);
        }

        #endregion

        #region EditComment

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ProductComment productComment = await _productCommentRepository.GetEntityByConditionAsync(i => i.Id == id && i.Hidden == false, f => f.Reply, f => f.Product, f => f.User);
            if (productComment == null)
            {
                return NotFound();
            }
            ViewData["ProductId"] = new SelectList(await _productRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "ProductName", productComment.ProductId);
            ViewData["ReplyTo"] = new SelectList(await _productCommentRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "User.UserName", productComment.ReplyTo);
            ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e=>e.Hidden==false).ToListAsync(), "Id", "UserName", productComment.UserId);
            return View(productComment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("ProductId,UserId,Comment,Rate,UserRecommendation,ReplyTo,Id,DateCreated,DateModified,Hidden,DateOfHiding")] ProductComment productComment)
        {
            if (id != productComment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _productCommentRepository.UpdateEntity(productComment);
                    await _productCommentRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await ProductCommentExists(productComment.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ProductId"] = new SelectList(await _productRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "ProductName", productComment.ProductId);
            ViewData["ReplyTo"] = new SelectList(await _productCommentRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "Comment", productComment.ReplyTo);
            ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync(), "Id", "UserName", productComment.UserId);
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return View(productComment);
        }

        #endregion

        #region DeleteComment

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ProductComment productComment = await _productCommentRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false, f => f.Reply, f => f.Product, f => f.User);
            if (productComment == null)
            {
                return NotFound();
            }

            return PartialView(productComment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _productCommentRepository.DeleteEntityByIdAsync(id);
            await _productCommentRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region CommentExists

        private async Task<bool> ProductCommentExists(string id)
        {
            return await _productCommentRepository.EntityExistsAsync(e => e.Id == id && e.Hidden == false);
        }
      
        #endregion
    }
}
