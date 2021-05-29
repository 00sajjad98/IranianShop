using IranianShop.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class Brand : BaseEntity
    {
        public Brand()
        {
            Products = new HashSet<Product>();
        }


        #region Properties

        [Display(Name = "نام برند")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Remote("VerifyBrandName", "Brands", "AdminPanel")]
        public string BrandName { get; set; }


        [Display(Name = "عکس")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string Image { get; set; }


        [Display(Name = "درباره تصویر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string AltImage { get; set; }


        #endregion

        #region NavigationProperties

        [InverseProperty(nameof(Product.Brand))]
        public virtual ICollection<Product> Products { get; set; }


        #endregion
    }
}
