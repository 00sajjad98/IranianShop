using IranianShop.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class Subgroup : BaseEntity
    {
        public Subgroup()
        {
            Products = new HashSet<Product>();
        }

        #region Properties

        [Display(Name = "گروه")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string GroupId { get; set; }

        [Display(Name = "نام زیرگروه")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [MaxLength(200, ErrorMessage = "شما بیش از حد مجاز کاراکتر وارد کرده اید")]
        [Remote("VerifySubgroupName", "Subgroups", "AdminPanel")]
        public string SubgroupName { get; set; }

        #endregion
        #region NavigationProperties

        [ForeignKey(nameof(GroupId))]
        [InverseProperty(nameof(Entities.Group.Subgroups))]
        public virtual Group Group { get; set; }


        [InverseProperty(nameof(Product.Subgroup))]
        public virtual ICollection<Product> Products { get; set; }

        #endregion
    }
}
