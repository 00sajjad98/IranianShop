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

    public class ProductCommentReportsController : Controller
    {
        private readonly IRepository<ProductCommentReport> _productCommentReportRepository;
        private readonly IRepository<ProductComment> _productCommentRepository;
        private readonly UserManager<User> _userManager;
        private readonly IAlertService _alertService;

        public ProductCommentReportsController(IRepository<ProductCommentReport> productCommentReportRepository, IRepository<ProductComment> productCommentRepository, UserManager<User> userManager, IAlertService alertService)
        {
            _productCommentReportRepository = productCommentReportRepository;
            _productCommentRepository = productCommentRepository;
            _userManager = userManager;
            _alertService = alertService;
        }

        #region ListReports

        public async Task<IActionResult> Index()
        {
            return View(await _productCommentReportRepository.GetEntitiesByConditionAsync(e => e.Hidden == false, null, f => f.ProductComment, f => f.User));
        }

        #endregion

        #region CreateReport

        public async Task<IActionResult> Create()
        {
            ViewData["CommentId"] = new SelectList(await _productCommentRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "Comment");
            ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync(), "Id", "UserName");
            return PartialView();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CommentId,UserId,ReasonForReporting,Id,DateCreated,DateModified,Hidden,DateOfHiding")] ProductCommentReport productCommentReport)
        {
            if (ModelState.IsValid)
            {
                await _productCommentReportRepository.InsertEntityAsync(productCommentReport);
                await _productCommentReportRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات افزودن با موفقیت انجام شد");
                return RedirectToAction(nameof(Index));
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region EditReport

        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productCommentReport = await _productCommentReportRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == id, f => f.ProductComment, f => f.User);
            if (productCommentReport == null)
            {
                return NotFound();
            }
            ViewData["CommentId"] = new SelectList(await _productCommentRepository.GetEntitiesByConditionAsync(e => e.Hidden == false), "Id", "Comment", productCommentReport.CommentId);
            ViewData["UserId"] = new SelectList(await _userManager.Users.Where(e => e.Hidden == false).ToListAsync(), "Id", "UserName", productCommentReport.UserId);
            return PartialView(productCommentReport);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("CommentId,UserId,ReasonForReporting,Id,DateCreated,DateModified,Hidden,DateOfHiding")] ProductCommentReport productCommentReport)
        {
            if (id != productCommentReport.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _productCommentReportRepository.UpdateEntity(productCommentReport);
                    await _productCommentReportRepository.SaveChangeAsync();
                    TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات ویرایش با موفقیت انجام شد");

                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await ProductCommentReportExistsAsync(productCommentReport.Id))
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

        #region DeleteReport

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productCommentReport = await _productCommentReportRepository.GetEntityByConditionAsync(e => e.Hidden == false && e.Id == id, f => f.ProductComment, f => f.User);
            if (productCommentReport == null)
            {
                return NotFound();
            }

            return PartialView(productCommentReport);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _productCommentReportRepository.DeleteEntityByIdAsync(id);
            await _productCommentReportRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region ReportEixist

        private async Task<bool> ProductCommentReportExistsAsync(string id)
        {
            return await _productCommentReportRepository.EntityExistsAsync(i => i.Id == id && i.Hidden == false);
        }
        #endregion
    }
}
