using System.ComponentModel.DataAnnotations;

namespace IranianShop.Domain.ViewModels.AuthViewModels
{
    public class ChangePasswordViewModel
    {
        public string UserId { get; set; }

        [Display(Name = "کلمه عبور")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(100, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [MinLength(5, ErrorMessage = "شما باید حداقل 5 کاراکتر وارد کنید ")]
        [DataType(DataType.Password)]
        public string Password { get; set; }


        [Display(Name = "تکرار کلمه عبور")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(100, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [MinLength(5, ErrorMessage = "شما باید حداقل 5 کاراکتر وارد کنید ")]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "کلمه های عبور مغایرت دارند")]
        public string ConfirmPassword { get; set; }
    }
}
