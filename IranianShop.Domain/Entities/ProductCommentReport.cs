using IranianShop.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class ProductCommentReport : BaseEntity
    {
        #region Properties

        [Display(Name = "کامنت ثبت شده")]
        public string CommentId { get; set; }


        [Display(Name = "کاربر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string UserId { get; set; }


        [Display(Name = "علت گزارش دادن")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string ReasonForReporting { get; set; }

        #endregion

        #region NavigationProeprties

        [ForeignKey(nameof(UserId))]
        [InverseProperty(nameof(Entities.User.ProductCommentReports))]
        public virtual User User { get; set; }


        [ForeignKey(nameof(CommentId))]
        [InverseProperty(nameof(Entities.ProductComment.ProductCommentReports))]
        public virtual ProductComment ProductComment { get; set; }

        #endregion

    }
}
