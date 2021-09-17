using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IranianShop.Presentation.Areas.UserPanel.Controllers
{
    [Area("UserPanel")]
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IAlertService _alertService;
        public HomeController(IAlertService alertService)
        {
            _alertService = alertService;
        }

        public IActionResult Index()
        {
            TempData["alert"] = _alertService.ShowAlert(AlertType.sweetAlert, AlertActionType.info, $"{User.Identity.Name} عزیز !", "این بخش به زودی به سایت اضافه خواهد شد");
            return Redirect("/");
        }
    }
}
