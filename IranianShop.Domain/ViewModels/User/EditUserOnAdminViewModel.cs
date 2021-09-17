using System.ComponentModel.DataAnnotations;

namespace IranianShop.Domain.ViewModels.User
{
    public class EditUserOnAdminViewModel
    {
        public string Id { get; set; }


        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(150, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string UserName { get; set; }


        [Display(Name = "عکس")]
        [MaxLength(150, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string Image { get; set; }


        [Display(Name = "ایمیل")]
        [MaxLength(150, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [EmailAddress(ErrorMessage = "ایمیل وارد شده معتبر نمی باشد")]
        public string Email { get; set; }


        [Display(Name = "شماره تلفن همراه")]
        [MaxLength(11, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [MinLength(11, ErrorMessage = "شما کمتر از حد مجاز کاراکتر وارد کرده اید")]
        [Phone(ErrorMessage = "شماره تلفن وارد شده معتبر نیست")]
        public string PhoneNumber { get; set; }


        [Display(Name = "ایمیل تایید شده؟")]
        public bool EmailConfirmed { get; set; }


        [Display(Name = "شماره تلفن همراه تایید شده؟")]
        public bool PhoneNumberConfirmed { get; set; }
    }
}
