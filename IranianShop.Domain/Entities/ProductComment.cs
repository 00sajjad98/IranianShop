using IranianShop.Domain.Common;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class ProductComment : BaseEntity
    {
        public ProductComment()
        {
            InverseReply = new HashSet<ProductComment>();
            ProductCommentReports = new HashSet<ProductCommentReport>();
            LikeComments = new HashSet<LikeComment>();
        }

        #region Properties

        [Display(Name = "محصول")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string ProductId { get; set; }


        [Display(Name = "کاربر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string UserId { get; set; }


        [Display(Name = "نظر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string Comment { get; set; }


        [Display(Name = "امتیاز")]
        [Range(0, 5)]
        public byte Rate { get; set; }


        [Display(Name = "توصیه کاربر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public byte UserRecommendation { get; set; }


        [Display(Name = "پاسخ داده شد به")]
        public string ReplyTo { get; set; }

        #endregion

        #region NavigationProperty
        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(Entities.Product.ProductComments))]
        public virtual Product Product { get; set; }


        [ForeignKey(nameof(UserId))]
        [InverseProperty(nameof(Entities.User.ProductComments))]
        public virtual User User { get; set; }

        [ForeignKey(nameof(ReplyTo))]
        [InverseProperty(nameof(InverseReply))]
        public virtual ProductComment Reply { get; set; }

        [InverseProperty(nameof(Reply))]
        public virtual ICollection<ProductComment> InverseReply { get; set; }


        [InverseProperty(nameof(ProductCommentReport.ProductComment))]
        public virtual ICollection<ProductCommentReport> ProductCommentReports { get; set; }


        [InverseProperty(nameof(LikeComment.ProductComment))]
        public virtual ICollection<LikeComment> LikeComments { get; set; }
        #endregion
    }
}
