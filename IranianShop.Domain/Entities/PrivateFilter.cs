using IranianShop.Domain.Common;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class PrivateFilter : BaseEntity
    {
        #region Properties

        [Display(Name = "نام گروه")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string GroupId { get; set; }


        [Display(Name = "عنوان")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string Title { get; set; }


        [Display(Name = "مقادیر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string Value { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(GroupId))]
        [InverseProperty(nameof(Entities.Group.PrivateFilters))]
        public virtual Group Group { get; set; }

        #endregion
    }
}
