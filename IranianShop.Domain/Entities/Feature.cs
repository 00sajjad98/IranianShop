using IranianShop.Domain.Common;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class Feature : BaseEntity
    {
        public Feature()
        {
            ProductFeatures = new HashSet<ProductFeature>();
        }

        #region Properties
        [Display(Name = "عنوان ویژگی")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string FeatureTitle { get; set; }

        [Display(Name = "گروه")]
        public string GroupId { get; set; }
        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(GroupId))]
        [InverseProperty(nameof(Entities.Group.Features))]
        public virtual Group Group { get; set; }


        [InverseProperty(nameof(ProductFeature.Feature))]
        public virtual ICollection<ProductFeature> ProductFeatures { get; set; }

        #endregion
    }
}
