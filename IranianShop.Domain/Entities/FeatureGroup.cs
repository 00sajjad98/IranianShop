using IranianShop.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class FeatureGroup : BaseEntity
    {
        #region Properties

        [Display(Name = "ویژگی")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string FeatureId { get; set; }

        [Display(Name = "گروه")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string GroupId { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(GroupId))]
        [InverseProperty(nameof(Entities.Group.FeatureGroups))]
        public virtual Group Group { get; set; }


        [ForeignKey(nameof(FeatureId))]
        [InverseProperty(nameof(Entities.Feature.FeatureGroups))]
        public virtual Feature Feature { get; set; }

        #endregion
    }
}
