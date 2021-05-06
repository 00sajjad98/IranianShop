using IranianShop.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class LikeComment : BaseEntity
    {
        #region Properties

        [Display(Name = "کاربر")]
        public string UserId { get; set; }


        [Display(Name = "کامنت ")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string CommentId { get; set; }


        [Display(Name = "این نظر را پسندید؟")]
        public bool UserLikeThisComment { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(UserId))]
        [InverseProperty(nameof(Entities.User.LikeComments))]
        public virtual User User { get; set; }


        [ForeignKey(nameof(CommentId))]
        [InverseProperty(nameof(Entities.ProductComment.LikeComments))]
        public virtual ProductComment ProductComment { get; set; }

        #endregion
    }
}
