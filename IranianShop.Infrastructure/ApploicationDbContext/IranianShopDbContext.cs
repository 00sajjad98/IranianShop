using IranianShop.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IranianShop.Infrastructure.ApploicationDbContext
{
    public class IranianShopDbContext : IdentityDbContext<User, Role, string>
    {
        public IranianShopDbContext(DbContextOptions<IranianShopDbContext> options) : base(options)
        {
        }

        #region DbSets

        public virtual DbSet<AboutUs> AboutUs { get; set; }
        public virtual DbSet<Article> Articles { get; set; }
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<ContactUs> ContactUs { get; set; }
        public virtual DbSet<DiscountCode> DiscountCodes { get; set; }
        public virtual DbSet<Group> Groups { get; set; }
        public virtual DbSet<NewProduct> NewProducts { get; set; }
        public virtual DbSet<Order> Orders { get; set; }
        public virtual DbSet<OrderDetail> OrderDetails { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<ProductComment> ProductComments { get; set; }
        public virtual DbSet<ProductGallery> ProductGalleries { get; set; }
        public virtual DbSet<Slider> Sliders { get; set; }
        public virtual DbSet<Subgroup> Subgroups { get; set; }
        public virtual DbSet<TodayDiscount> TodayDiscounts { get; set; }
        public virtual DbSet<ProductCommentReport> ProductCommentReports { get; set; }
        public virtual DbSet<LikeComment> LikeComments { get; set; }
        public virtual DbSet<Wallet> Wallets { get; set; }
        public virtual DbSet<WalletDetail> WalletDetails { get; set; }
        public virtual DbSet<Brand> Brands { get; set; }
        public virtual DbSet<PrivateFilter> PrivateFilters { get; set; }
        public virtual DbSet<Feature> Features { get; set; }
        public virtual DbSet<ProductFeature> ProductFeatures { get; set; }
        public virtual DbSet<FeatureGroup> FeatureGroups { get; set; }
        public virtual DbSet<UserDiscountCode> UsersDiscountCodes { get; set; }
        public virtual DbSet<VisitArticle> VisitArticles { get; set; }


        #endregion

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
    }
}
