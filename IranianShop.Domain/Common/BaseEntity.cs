using System;
using System.ComponentModel.DataAnnotations;

namespace IranianShop.Domain.Common
{
    public class BaseEntity
    {
        [Key]
        public string Id { get; set; }

        [Display(Name = "تاریخ ایجاد")]
        public DateTime DateCreated { get; set; }

        [Display(Name = "تاریخ تغییر")]
        public DateTime DateModified { get; set; }

        [Display(Name = "مخفی شود")]
        public bool Hidden { get; set; }

        [Display(Name = "تاریخ پنهان شدن")]
        public DateTime? DateOfHiding { get; set; }
    }
}
