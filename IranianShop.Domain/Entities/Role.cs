using Microsoft.AspNetCore.Identity;
using System;
using System.ComponentModel.DataAnnotations;

namespace IranianShop.Domain.Entities
{
    public class Role : IdentityRole<string>
    {
        #region Properties

        [Display(Name = "تاریخ ایجاد")]
        [Required]
        public DateTime DateCreated { get; set; }

        [Display(Name = "تاریخ تغییر")]
        [Required]
        public DateTime DateModified { get; set; }

        [Display(Name = "مخفی شود")]
        public bool Hidden { get; set; }

        [Display(Name = "تاریخ پنهان شدن")]
        public DateTime DateOfHiding { get; set; }


        #endregion
    }
}
