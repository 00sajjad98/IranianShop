using IranianShop.Domain.Common;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class Group : BaseEntity
    {

        public Group()
        {
            Subgroups = new HashSet<Subgroup>();
        }

        #region Properties

        [Display(Name = "دسته بندی")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string CategoryId { get; set; }


        [Display(Name = "نام گروه")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string GroupName { get; set; }


        [Display(Name = "تصویر")]
        [MaxLength(100, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string GroupImage { get; set; }


        [Display(Name = "درباره تصویر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        public string AltImage { get; set; }

        #endregion


        #region NavigationProperties

        [ForeignKey(nameof(CategoryId))]
        [InverseProperty(nameof(Entities.Category.Groups))]
        public virtual Category Category { get; set; }


        [InverseProperty(nameof(Subgroup.Group))]
        public virtual ICollection<Subgroup> Subgroups { get; set; }

        #endregion
    }
}
