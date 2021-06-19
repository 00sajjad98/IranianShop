using IranianShop.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class DiscountCode : BaseEntity
    {

        public DiscountCode()
        {
            Orders = new HashSet<Order>();
            UserDiscountCodes = new HashSet<UserDiscountCode>();
        }

        #region Properties


        [Display(Name = "نام کد تخفیف")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Remote("VerifyDiscountCodeName", "DiscountCodes", "AdminPanel")]
        public string DiscountCodeName { get; set; }


        [Display(Name = "مقدار تخفیف")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public int DiscountAmount { get; set; }


        [Display(Name = "فعال است")]
        public bool IsActive { get; set; }
        #endregion

        #region NavigationProperties

        [InverseProperty(nameof(Order.DiscountCode))]
        public virtual ICollection<Order> Orders { get; set; }

        [InverseProperty(nameof(UserDiscountCode.DiscountCode))]
        public virtual ICollection<UserDiscountCode> UserDiscountCodes { get; set; }

        #endregion
    }
}
