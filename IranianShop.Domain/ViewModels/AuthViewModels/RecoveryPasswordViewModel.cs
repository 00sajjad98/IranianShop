using System.ComponentModel.DataAnnotations;

namespace IranianShop.Domain.ViewModels.AuthViewModels
{
    public class RecoveryPasswordViewModel
    {
        [Display(Name = "ایمیل")]
        public string Email { get; set; }

        [Display(Name = "تلفن همراه")]
        public string PhoneNumber { get; set; }
    }
}
