using IranianShop.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace IranianShop.Domain.Entities
{
    public class ContactUs : BaseEntity
    {
        #region Properties

        [Display(Name = "ایمیل")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [EmailAddress(ErrorMessage = "ایمیل وارد شده معتبر نمی باشد")]
        public string Email { get; set; }


        [Display(Name = "نام و نام خانوادگی")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(300, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string FullName { get; set; }


        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(300, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string Title { get; set; }


        [Display(Name = "نظر شما")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string Comment { get; set; }


        #endregion
    }
}
