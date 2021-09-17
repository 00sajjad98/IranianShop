using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace IranianShop.Presentation.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IConfiguration _configuration;
        private readonly ISenderService _senderService;


        public HomeController(ILogger<HomeController> logger, IConfiguration configuration, ISenderService senderService)
        {
            _logger = logger;
            _configuration = configuration;
            _senderService = senderService;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
