using IranianShop.Domain.Common;
using Microsoft.AspNetCore.Mvc;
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
            FeatureGroups = new HashSet<FeatureGroup>();
        }

        #region Properties

        [Display(Name = "عنوان ویژگی")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [Remote("VerifyFeatureName", "Features", "AdminPanel")]
        public string FeatureTitle { get; set; }

        #endregion

        #region NavigationProperties

        [InverseProperty(nameof(ProductFeature.Feature))]
        public virtual ICollection<ProductFeature> ProductFeatures { get; set; }


        [InverseProperty(nameof(FeatureGroup.Feature))]
        public virtual ICollection<FeatureGroup> FeatureGroups { get; set; }

        #endregion
    }
}
