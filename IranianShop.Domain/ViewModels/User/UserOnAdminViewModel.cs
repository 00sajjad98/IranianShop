using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace IranianShop.Domain.ViewModels.User
{
    public class UserOnAdminViewModel
    {
        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(150, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Remote("VerifyUserName", "VerifiyValidations", null)]
        public string UserName { get; set; }


        [Display(Name = "عکس")]
        [MaxLength(150, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string Image { get; set; }


        [Display(Name = "ایمیل")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(150, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [EmailAddress(ErrorMessage = "ایمیل وارد شده معتبر نمی باشد")]
        [Remote("VerifyEmail", "VerifiyValidations", null)]
        public string Email { get; set; }


        [Display(Name = "ایمیل تایید شده؟")]
        public bool EmailConfirmed { get; set; }


        [Display(Name = "شماره تلفن همراه")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(11, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [MinLength(11, ErrorMessage = "شما کمتر از حد مجاز کاراکتر وارد کرده اید")]
        [Phone(ErrorMessage = "شماره تلفن وارد شده معتبر نیست")]
        [Remote("VerifyPhoneNumber", "VerifiyValidations", null)]
        public string PhoneNumber { get; set; }


        [Display(Name = "شماره تلفن همراه تایید شده؟")]
        public bool PhoneNumberConfirmed { get; set; }


        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MinLength(5, ErrorMessage = "شما کمتر از حد مجاز کاراکتر وارد کرده اید")]
        [MaxLength(150, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [DataType(DataType.Password)]
        public string Password { get; set; }


        [Display(Name = "تکرار کلمه عبور")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(150, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [MinLength(5, ErrorMessage = "شما کمتر از حد مجاز کاراکتر وارد کرده اید")]
        [DataType(DataType.Password)]
        [System.ComponentModel.DataAnnotations.Compare(nameof(Password), ErrorMessage = "کلمه های عبور وارد شده مغایرت دارند")]
        public string ConfirmPassword { get; set; }

    }
}
