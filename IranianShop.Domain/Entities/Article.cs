using IranianShop.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class Article : BaseEntity
    {
        public Article()
        {
            VisitArticles = new HashSet<VisitArticle>();
        }

        #region Properties

        [Display(Name = "کاربر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string UserId { get; set; }


        [Display(Name = "نام مقاله")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Remote("VerifyArticleName", "Articles", "AdminPanel")]
        public string ArticleName { get; set; }


        [Display(Name = "تصویر")]
        [MaxLength(100, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string Image { get; set; }


        [Display(Name = "درباره تصویر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]

        public string AltImage { get; set; }


        [Display(Name = "توضیح مختصر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string ShortDescription { get; set; }


        [Display(Name = "محتوا")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string Content { get; set; }

        [Display(Name = "تعداد بازدید کنندگان")]
        public int CountVisit { get; set; }
        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(UserId))]
        [InverseProperty(nameof(Entities.User.Articles))]
        public virtual User User { get; set; }


        [InverseProperty(nameof(VisitArticle.Article))]
        public virtual ICollection<VisitArticle> VisitArticles { get; set; }

        #endregion
    }
}
