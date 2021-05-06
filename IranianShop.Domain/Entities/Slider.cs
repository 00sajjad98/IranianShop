using IranianShop.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace IranianShop.Domain.Entities
{
    public class Slider : BaseEntity
    {
        #region Properties

        [Display(Name = "تصویر")]
        [MaxLength(100, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string Image { get; set; }

        [Display(Name = "درباره تصویر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string AltImage { get; set; }


        [Display(Name = "فعال است")]
        public bool IsActive { get; set; }
        #endregion
    }
}
