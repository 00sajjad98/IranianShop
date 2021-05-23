using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace IranianShop.Domain.ViewModels.AuthViewModels
{
    public class RegisterViewModel
    {
        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(100, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Remote("VerifyUserName", "VerifiyValidations")]
        public string UserName { get; set; }


        [Display(Name = "ایمیل")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [EmailAddress(ErrorMessage = "ایمیل وارد شده معتبر نمی باشد")]
        [Remote("VerifyEmail", "VerifiyValidations")]
        public string Email { get; set; }


        [Display(Name = "شماره تلفن")]
        [MaxLength(11, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [MinLength(11, ErrorMessage = "شما کم تر از حد مجاز کاراکتر وارد کرده اید ")]
        [Phone(ErrorMessage = "تلفن همراه وارد شده معتبر نمی باشد")]
        [Remote("VerifyPhoneNumber", "VerifiyValidations")]
        public string PhoneNumber { get; set; }


        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [MinLength(5, ErrorMessage = "شما باید حداقل 5 کاراکتر وارد کنید ")]
        [DataType(DataType.Password)]
        public string Password { get; set; }


        [Display(Name = "تکرار کلمه عبور")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [MinLength(5, ErrorMessage = "شما باید حداقل 5 کاراکتر وارد کنید ")]
        [DataType(DataType.Password)]
        [System.ComponentModel.DataAnnotations.Compare(nameof(Password), ErrorMessage = "کلمه های عبور وارد شده مغایرت دارند")]
        public string ConfirmPassword { get; set; }
    }
}
