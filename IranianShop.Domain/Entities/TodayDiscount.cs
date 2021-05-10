using IranianShop.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class TodayDiscount : BaseEntity
    {
        #region Properties

        [Display(Name = "محصول")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string ProductId { get; set; }

        [Display(Name = "مقدار تخفیف")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public byte DiscountAmount { get; set; }


        [Display(Name = "قیمت محصول پس از تخفیف")]
        public double PriceAfterDiscount { get; set; }

        [Display(Name = "فعال است")]
        public bool IsActive { get; set; }

        #endregion
        #region NavigationProperties

        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(Entities.Product.TodayDiscounts))]
        public virtual Product Product { get; set; }
        #endregion
    }
}
