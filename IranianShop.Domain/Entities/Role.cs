using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;

namespace IranianShop.Domain.Entities
{
    public class Role : IdentityRole<string>
    {
        #region Properties

        [Display(Name = "نام نقش")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        [Remote("VerifyRoleName", "Roles", "AdminPanel")]
        public override string Name { get => base.Name; set => base.Name = value; }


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
