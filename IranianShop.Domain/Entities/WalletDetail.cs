using IranianShop.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class WalletDetail : BaseEntity
    {
        #region Properties

        [Display(Name = "کیف پول")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public string WalletId { get; set; }

        [Display(Name = "آیا پول کسر شده؟")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public bool HasMoneyDeducted { get; set; }

        [Display(Name = "مقدار پول")]
        [Required(ErrorMessage = "{0} نمی تواند خالی باشد")]
        public double Amount { get; set; }

        #endregion

        #region NavigationProperties

        [ForeignKey(nameof(WalletId))]
        [InverseProperty(nameof(Entities.Wallet.WalletDetails))]
        public virtual Wallet Wallet { get; set; }
        #endregion
    }
}
