using IranianShop.Domain.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IranianShop.Domain.Entities
{
    public class VisitArticle : BaseEntity
    {
        #region Properties

        [Required]
        public string ArticleId { get; set; }

        [Required]
        [MaxLength(50)]
        public string UserIP { get; set; }

        #endregion
        #region NavigationProperties

        [ForeignKey(nameof(ArticleId))]
        [InverseProperty(nameof(Entities.Article.VisitArticles))]
        public virtual Article Article { get; set; }


        #endregion
    }
}
