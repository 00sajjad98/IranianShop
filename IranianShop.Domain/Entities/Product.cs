using IranianShop.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class Product : BaseEntity
    {

        public Product()
        {
            ProductGalleries = new HashSet<ProductGallery>();
            ProductComments = new HashSet<ProductComment>();
            NewProducts = new HashSet<NewProduct>();
            TodayDiscounts = new HashSet<TodayDiscount>();
            ProductFeatures = new HashSet<ProductFeature>();
        }

        #region Properties

        [Display(Name = "نام محصول")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(300, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Remote("VerifyProductName", "Products", "AdminPanel")]
        public string ProductName { get; set; }


        [Display(Name = "توضیح مختصر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(300, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string ShortDescription { get; set; }


        [Display(Name = "توضیحات تکمیلی")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string FurtherInformation { get; set; }


        [Display(Name = "امتیاز")]
        public double StarRate { get; set; }


        [Display(Name = "تصویر")]
        [MaxLength(150, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string Image { get; set; }


        [Display(Name = "تعداد")]
        public int Count { get; set; }


        [Display(Name = "لینک کوتاه")]
        [MaxLength(50, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string ShortLink { get; set; }


        [Display(Name = "قیمت")]
        public double Price { get; set; }


        [Display(Name = "درباره عکس")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]

        public string AltImage { get; set; }


        [Display(Name = "نام برند")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string BrandId { get; set; }


        [Display(Name = "نام زیر گروه")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string SubgroupId { get; set; }

        #endregion

        #region NavigationProperties

        [InverseProperty(nameof(ProductGallery.Product))]
        public virtual ICollection<ProductGallery> ProductGalleries { get; set; }

        [InverseProperty(nameof(ProductComment.Product))]
        public virtual ICollection<ProductComment> ProductComments { get; set; }

        [InverseProperty(nameof(OrderDetail.Product))]
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

        [InverseProperty(nameof(NewProduct.Product))]
        public virtual ICollection<NewProduct> NewProducts { get; set; }

        [InverseProperty(nameof(TodayDiscount.Product))]
        public virtual ICollection<TodayDiscount> TodayDiscounts { get; set; }

        [InverseProperty(nameof(ProductFeature.Product))]
        public virtual ICollection<ProductFeature> ProductFeatures { get; set; }


        [ForeignKey(nameof(BrandId))]
        [InverseProperty(nameof(Entities.Brand.Products))]
        public virtual Brand Brand { get; set; }


        [ForeignKey(nameof(SubgroupId))]
        [InverseProperty(nameof(Entities.Subgroup.Products))]
        public virtual Subgroup Subgroup { get; set; }

        #endregion
    }
}
