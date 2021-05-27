using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    [Authorize(Policy = "OwnerRoleAndAdminRole")]

    public class ContactUsController : Controller
    {
        private readonly IRepository<ContactUs> _contactUsRepository;
        private readonly IAlertService _alertService;

        public ContactUsController(IRepository<ContactUs> contactUsRepository, IAlertService alertService)
        {
            _contactUsRepository = contactUsRepository;
            _alertService = alertService;
        }

        #region ListContactus

        public async Task<IActionResult> Index()
        {
            return View(await _contactUsRepository.GetEntitiesByConditionAsync(e => e.Hidden == false));
        }

        #endregion

        #region ContactUsDetail

        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ContactUs contactUs = await _contactUsRepository.GetEntityByConditionAsync(i => i.Id == id && i.Hidden == false);
            if (contactUs == null)
            {
                return NotFound();
            }

            return View(contactUs);
        }

        #endregion

        #region DeleteContactUs

        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            ContactUs contactUs = await _contactUsRepository.GetEntityByConditionAsync(i => i.Id == id && i.Hidden == false);
            if (contactUs == null)
            {
                return NotFound();
            }

            return PartialView(contactUs);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _contactUsRepository.DeleteEntityByIdAsync(id);
            await _contactUsRepository.SaveChangeAsync();
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.success, "پیغام موفقیت آمیز", "عملیات حذف با موفقیت انجام شد");
            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}
