using IranianShop.Domain.Common;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class Order : BaseEntity
    {
        public Order()
        {
            OrderDetails = new HashSet<OrderDetail>();
        }

        #region Properties

        [Display(Name = "کاربر")]
        public string UserId { get; set; }

        [Display(Name = "کد تخفیف")]
        public string DiscountCodeId { get; set; }


        [Display(Name = "جمع کل")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public double TotalPrice { get; set; }


        [Display(Name = "جمع کل پس از تخفیف")]
        public double TotalPirceAfterDiscount { get; set; }

        [Display(Name = "از کد تخفیف استفاده شده؟")]
        public bool UseDiscountCode { get; set; }


        [Display(Name = "نهایی شده")]
        public bool IsFinal { get; set; }

        #endregion

        #region NavigationProperties

        [InverseProperty(nameof(OrderDetail.Order))]
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }


        [ForeignKey(nameof(UserId))]
        [InverseProperty(nameof(Entities.User.Orders))]
        public virtual User User { get; set; }


        [ForeignKey(nameof(DiscountCodeId))]
        [InverseProperty(nameof(Entities.DiscountCode.Orders))]
        public virtual DiscountCode DiscountCode { get; set; }

        #endregion
    }
}
