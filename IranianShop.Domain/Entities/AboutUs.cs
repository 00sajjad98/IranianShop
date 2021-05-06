using IranianShop.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace IranianShop.Domain.Entities
{
    public class AboutUs : BaseEntity
    {
        [Display(Name = "متن درباره ما")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string Content { get; set; }
    }
}
