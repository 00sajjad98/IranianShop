using Microsoft.AspNetCore.Mvc;

namespace IranianShop.Presentation.Controllers
{
    public class ErrorController : Controller
    {
        [Route("NotFound")]
        public IActionResult NotFoundError()
        {
            return View();
        }
    }
}
