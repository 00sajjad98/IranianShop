using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]

    public class LikeCommentsController : Controller
    {
        private readonly IRepository<LikeComment> _likeCommentRepository;
        private readonly IRepository<ProductComment> _productCommentRepository;
        private readonly UserManager<User> _userManager;
        private readonly IAlertService _alertService;

        public LikeCommentsController(IRepository<LikeComment> likeCommentRepository, IRepository<ProductComment> productCommentRepository, UserManager<User> userManager, IAlertService alertService)
        {
            _likeCommentRepository = likeCommentRepository;
            _productCommentRepository = productCommentRepository;
            _userManager = userManager;
            _alertService = alertService;
        }

        #region ListLikes

        public async Task<IActionResult> Index()
        {
            return View(await _likeCommentRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, f => f.User, f => f.ProductComment));
        }

        #endregion

        #region CreateLike

        public async Task<IActionResult> Create()
        {
            ViewData["CommentId"] = new SelectList(await _productCommentRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "User.UserName");
            ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync(), "Id", "UserName");
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UserId,CommentId,UserLikeThisComment,Id,DateCreated,DateModified,Hidden,DateOfHiding")] LikeComment likeComment)
        {
            if (ModelState.IsValid)
            {
                await _likeCommentRepository.InsertEntityAsync(likeComment);
                await _likeCommentRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                return RedirectToAction(nameof(Index));
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region EditLike

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            LikeComment likeComment = await _likeCommentRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false);
            if (likeComment == null)
            {
                return NotFound();
            }
            ViewData["CommentId"] = new SelectList(await _productCommentRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "User.UserName", likeComment.CommentId);
            ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync(), "Id", "UserName", likeComment.UserId);
            return PartialView(likeComment);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("UserId,CommentId,UserLikeThisComment,Id,DateCreated,DateModified,Hidden,DateOfHiding")] LikeComment likeComment)
        {
            if (id != likeComment.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _likeCommentRepository.UpdateEntity(likeComment);
                    await _likeCommentRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await LikeCommentExistsAsync(likeComment.Id))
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
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region DeleteLike

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            LikeComment likeComment = await _likeCommentRepository.GetEntityByConditionAsync(e => e.Id == id && e.Hidden == false, f => f.User, f => f.ProductComment);
            if (likeComment == null)
            {
                return NotFound();
            }

            return PartialView(likeComment);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _likeCommentRepository.DeleteEntityByIdAsync(id);
            await _likeCommentRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region LikeExists

        private async Task<bool> LikeCommentExistsAsync(string id)
        {
            return await _likeCommentRepository.EntityExistsAsync(d => d.Id == id && d.Hidden == false);
        }
        #endregion
    }
}
