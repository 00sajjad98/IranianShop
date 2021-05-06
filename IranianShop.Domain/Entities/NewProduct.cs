using IranianShop.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class NewProduct : BaseEntity
    {
        #region Properties

        [Display(Name = "محصول")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string ProductId { get; set; }


        [Display(Name = "تصویر")]
        [MaxLength(100, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string Image { get; set; }


        [Display(Name = "درباره عکس")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string AltImage { get; set; }


        [Display(Name = "فعال است")]
        public bool IsActive { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(Entities.Product.NewProducts))]
        public virtual Product Product { get; set; }


        #endregion
    }
}
