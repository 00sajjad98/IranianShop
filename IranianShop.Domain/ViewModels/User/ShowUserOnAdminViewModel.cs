using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace IranianShop.Domain.ViewModels.User
{
    public class ShowUserOnAdminViewModel
    {
        public string Id { get; set; }

        [Display(Name = "نام کاربری")]
        public string UserName { get; set; }

        [Display(Name = "ایمیل")]
        public string Email { get; set; }

        [Display(Name = "تلفن همراه")]
        public string PhoneNumber { get; set; }

        [Display(Name = "نقش های کاربر")]
        public List<string> Roles { get; set; }

        [Display(Name = "تاریخ ثبت نام")]
        public DateTime DateCreated { get; set; }

        [Display(Name = "تایید ایمیل")]
        public bool EmailConfirm { get; set; }

        [Display(Name = "تایید تلفن همراه")]
        public bool PhoneNumberConfirm { get; set; }
    }
}
