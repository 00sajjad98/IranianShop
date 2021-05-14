using IranianShop.Domain.Common;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class Wallet : BaseEntity
    {
        public Wallet()
        {
            WalletDetails = new HashSet<WalletDetail>();
        }

        #region Properties

        [Display(Name = "کاربر")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string UserId { get; set; }


        [Display(Name = "موجودی کیف پول")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public double WalletBalance { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(UserId))]
        [InverseProperty(nameof(Entities.User.Wallet))]
        public virtual User User { get; set; }

        [InverseProperty(nameof(WalletDetail.Wallet))]
        public virtual ICollection<WalletDetail> WalletDetails { get; set; }

        #endregion
    }
}
