using IranianShop.Domain.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class UserDiscountCode : BaseEntity
    {
        #region Properties

        public string UserId { get; set; }
        public string DiscountCodeId { get; set; }

        #endregion


        #region NavigationProperties

        [ForeignKey(nameof(UserId))]
        [InverseProperty(nameof(Entities.User.UserDiscountCodes))]
        public virtual User User { get; set; }


        [ForeignKey(nameof(DiscountCodeId))]
        [InverseProperty(nameof(Entities.DiscountCode.UserDiscountCodes))]
        public virtual DiscountCode DiscountCode { get; set; }

        #endregion

    }
}
