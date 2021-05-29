using IranianShop.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class Category : BaseEntity
    {

        public Category()
        {
            Groups = new HashSet<Group>();
        }

        #region Properties

        [Display(Name = "نام دسته بندی")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Remote("VerifyCategoryName", "Categories", "AdminPanel")]
        public string CategoryName { get; set; }


        [Display(Name = "تصویر")]
        [MaxLength(100, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]

        public string CategoryImage { get; set; }


        [Display(Name = "درباره تصویر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]

        public string AltImage { get; set; }

        #endregion

        #region NavigationProperties

        [InverseProperty(nameof(Group.Category))]
        public virtual ICollection<Group> Groups { get; set; }


        #endregion

    }
}
