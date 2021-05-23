using IranianShop.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class ProductFeature : BaseEntity
    {
        #region Properties

        [Display(Name = "محصول")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string ProductId { get; set; }

        [Display(Name = "ویژگی")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string FeatureId { get; set; }

        [Display(Name = "مقدار")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string Value { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(ProductId))]
        [InverseProperty(nameof(Entities.Product.ProductFeatures))]
        public virtual Product Product { get; set; }


        [ForeignKey(nameof(FeatureId))]
        [InverseProperty(nameof(Entities.Feature.ProductFeatures))]
        public virtual Feature Feature { get; set; }

        #endregion

    }
}
