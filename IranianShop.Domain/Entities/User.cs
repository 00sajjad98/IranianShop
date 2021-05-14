using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class User : IdentityUser
    {

        public User()
        {
            Articles = new HashSet<Article>();
            ProductComments = new HashSet<ProductComment>();
            Orders = new HashSet<Order>();
            ProductCommentReports = new HashSet<ProductCommentReport>();
            LikeComments = new HashSet<LikeComment>();
        }

        #region Properties

        [Display(Name = "تاریخ ایجاد")]
        public DateTime DateCreated { get; set; }


        [Display(Name = "تاریخ تغییر")]
        public DateTime DateModified { get; set; }


        [Display(Name = "مخفی شود")]
        public bool Hidden { get; set; }


        [Display(Name = "تاریخ پنهان شدن")]
        public DateTime? DateOfHiding { get; set; }



        [Display(Name = "آخرین بازدید از سایت")]
        public DateTime LastSeen { get; set; }



        [Display(Name = "تصویر کاربر")]
        public string Image { get; set; }



        [Display(Name = "کیف پول کاربر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string WalletId { get; set; }



        [Display(Name = "ایمیل")]
        [EmailAddress(ErrorMessage = "ایمیل وارد شده معتبر نمی باشد")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public override string Email { get => base.Email; set => base.Email = value; }



        [Display(Name = "تلفن همراه")]
        //[StringLength(maximumLength:11,MinimumLength =11,ErrorMessage ="شماره تلفن 11 رقم باید باشد")]
        //[Phone(ErrorMessage ="شماره تلفن وارد شده معتبر نمی باشد")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public override string PhoneNumber { get => base.PhoneNumber; set => base.PhoneNumber = value; }



        [Display(Name = "نام کاربری")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public override string UserName { get => base.UserName; set => base.UserName = value; }



        [Display(Name = "ایمیل تایید شده ؟")]
        public override bool EmailConfirmed { get => base.EmailConfirmed; set => base.EmailConfirmed = value; }



        [Display(Name = "تلفن همراه تایید شده؟")]
        public override bool PhoneNumberConfirmed { get => base.PhoneNumberConfirmed; set => base.PhoneNumberConfirmed = value; }


        #endregion

        #region NavigationProperty

        [InverseProperty(nameof(Article.User))]
        public virtual ICollection<Article> Articles { get; set; }

        [InverseProperty(nameof(ProductComment.User))]
        public virtual ICollection<ProductComment> ProductComments { get; set; }

        [InverseProperty(nameof(Order.User))]
        public virtual ICollection<Order> Orders { get; set; }

        [InverseProperty(nameof(ProductCommentReport.User))]
        public virtual ICollection<ProductCommentReport> ProductCommentReports { get; set; }


        [InverseProperty(nameof(LikeComment.User))]
        public virtual ICollection<LikeComment> LikeComments { get; set; }


        [ForeignKey(nameof(WalletId))]
        [InverseProperty(nameof(Entities.Wallet.User))]
        public virtual Wallet Wallet { get; set; }

        #endregion



    }
}
