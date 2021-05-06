using Microsoft.AspNetCore.Mvc;

namespace IranianShop.Presentation.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult NotFoundError()
        {
            return View();
        }
    }
}
