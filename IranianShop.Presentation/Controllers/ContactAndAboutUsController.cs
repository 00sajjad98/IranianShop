using AutoMapper;
using IranianShop.Domain.Entities;
using IranianShop.Domain.GoogleReCAPTCHA;
using IranianShop.Domain.ViewModels.ContactUs;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.Enums.Alert;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace IranianShop.Presentation.Controllers
{
    public class ContactAndAboutUsController : Controller
    {
        private readonly IRepository<ContactUs> _contactUsRepository;
        private readonly IAlertService _alertService;
        private readonly IMapper _mapper;
        private readonly ISenderService _senderService;
        private readonly IRenderViewService _renderViewService;
        private readonly IGoogleReCAPTCHAService _googleReCAPTCHAService;

        public ContactAndAboutUsController(IRepository<ContactUs> contactUsRepository, IAlertService alertService, IMapper mapper, ISenderService senderService, IRenderViewService renderViewService, IGoogleReCAPTCHAService googleReCAPTCHAService)
        {
            _contactUsRepository = contactUsRepository;
            _alertService = alertService;
            _mapper = mapper;
            _senderService = senderService;
            _renderViewService = renderViewService;
            _googleReCAPTCHAService = googleReCAPTCHAService;
        }

        #region ContactUs

        [Route("ContactUs")]
        public IActionResult ContactUs()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("ContactUs")]
        public async Task<IActionResult> ContactUs(ContactUsViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                GoogleReCAPTCHAResponse googleResponse = await _googleReCAPTCHAService.ReCAPTCHAVerification(viewModel.GoogleReCAPTCHAToken);

                if (!googleResponse.Success && googleResponse.Score <= 0.5)
                {
                    TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "متاسفانه شما توسط گوگل تایید نشده اید");
                    return View(viewModel);
                }

                ContactUs contactus = _mapper.Map<ContactUs>(viewModel);
                await _contactUsRepository.InsertEntityAsync(contactus);
                await _contactUsRepository.SaveChangeAsync();
                TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.success, "پیغام موفقیت آمیز", "نظر شما با موفقیت در سیستم ثبت شد");
                string body = await _renderViewService.RenderToStringAsync("_SendEmailForReceivedUserComment", viewModel);
                _senderService.SendEmail(viewModel.Email, "نظر شما ثبت شد", body);
                return Redirect("/");
            }
            TempData["alert"] = _alertService.ShowAlert(AlertType.toastr, AlertActionType.error, "پیغام شکست عملیات", "برخی از ورودی ها نمی توانند خالی باشند");
            return View(viewModel);
        }

        #endregion

        #region AboutUs

        [Route("AboutUs")]
        public IActionResult AboutUs()
        {
            return View();
        }
        #endregion
    }
}
