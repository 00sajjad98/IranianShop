using System.ComponentModel.DataAnnotations;

namespace IranianShop.Domain.ViewModels.ContactUs
{
    public class ContactUsViewModel
    {
        [Display(Name = "نام و نام خانوادگی")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(250, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string FullName { get; set; }

        [Display(Name = "ایمیل")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(400, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [EmailAddress(ErrorMessage = "ایمیل وارد شده معتبر نمی باشد")]
        public string Email { get; set; }

        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(250, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string Title { get; set; }

        [Display(Name = "نظر شما ")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(1000, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string Comment { get; set; }

        public string GoogleReCAPTCHAToken { get; set; }

    }
}
