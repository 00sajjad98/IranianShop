using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class User : IdentityUser
    {

        public User()
        {
            Articles = new HashSet<Article>();
            ProductComments = new HashSet<ProductComment>();
            Orders = new HashSet<Order>();
            ProductCommentReports = new HashSet<ProductCommentReport>();
            LikeComments = new HashSet<LikeComment>();
        }

        #region Properties

        public bool Hidden { get; set; }
        public DateTime DateOfHiding { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateModified { get; set; }
        public DateTime LastSeen { get; set; }

        public string Image { get; set; }
        #endregion

        #region NavigationProperty

        [InverseProperty(nameof(Article.User))]
        public virtual ICollection<Article> Articles { get; set; }

        [InverseProperty(nameof(ProductComment.User))]
        public virtual ICollection<ProductComment> ProductComments { get; set; }

        [InverseProperty(nameof(Order.User))]
        public virtual ICollection<Order> Orders { get; set; }

        [InverseProperty(nameof(ProductCommentReport.User))]
        public virtual ICollection<ProductCommentReport> ProductCommentReports { get; set; }


        [InverseProperty(nameof(LikeComment.User))]
        public virtual ICollection<LikeComment> LikeComments { get; set; }

        #endregion



    }
}
