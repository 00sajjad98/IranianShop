using IranianShop.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class OrderDetail : BaseEntity
    {
        #region Properties

        [Display(Name = "شماره فاکتور")]
        public string OrderId { get; set; }


        [Display(Name = "نام محصول")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string ProductId { get; set; }


        [Display(Name = "تعداد")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public int Count { get; set; }


        [Display(Name = "قیمت")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public int Price { get; set; }

        [Display(Name = "قیمت کل")]
        public int TotalPrice { get; set; }

        [Display(Name = "مقدار تخفیف")]
        public int DiscountAmount { get; set; }

        [Display(Name = "قیمت محصول پس از تخفیف")]
        public int PriceAfterDiscount { get; set; }

        [Display(Name = "قیمت کل پس از تخفیف")]
        public int TotalPriceAfterDiscount { get; set; }
        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(OrderId))]
        [InverseProperty(nameof(Entities.Order.OrderDetails))]
        public virtual Order Order { get; set; }


        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(Entities.Product.OrderDetails))]
        public virtual Product Product { get; set; }


        #endregion
    }
}
