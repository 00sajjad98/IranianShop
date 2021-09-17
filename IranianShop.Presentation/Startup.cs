using IranianShop.Domain.Entities;
using IranianShop.Domain.GoogleReCAPTCHA;
using IranianShop.Infrastructure.ApploicationDbContext;
using IranianShop.Infrastructure.Infrastructure.Implementation;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.AutoMapper;
using IranianShop.Service.Enums.Role;
using IranianShop.Service.Serivces.ApplicationServices.Implementation;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using IranianShop.Service.Serivces.DomainService.Implementation;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using WebMarkupMin.AspNetCore5;

namespace IranianShop.Presentation
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();

            services.AddAuthorization(option =>
            {
                option.AddPolicy("OwnerRole", policy => policy.RequireRole(RoleName.Owner.ToString()));
                option.AddPolicy("AdminRole", policy => policy.RequireRole(RoleName.Admin.ToString()));
                option.AddPolicy("UserRole", policy => policy.RequireRole(RoleName.User.ToString()));
                option.AddPolicy("OwnerRoleAndAdminRole", policy => policy.RequireRole(RoleName.Owner.ToString(), RoleName.Admin.ToString()));
                option.AddPolicy("OwnerRoleAndUserRole", policy => policy.RequireRole(RoleName.Owner.ToString(), RoleName.User.ToString()));
            });

            #region DependencyInjection

            services.AddDbContext<IranianShopDbContext>(options =>
            {
                options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddIdentity<User, Role>(option =>
            {
                option.Password.RequireDigit = false;
                option.Password.RequireLowercase = false;
                option.Password.RequireUppercase = false;
                option.Password.RequireNonAlphanumeric = false;
            }).AddEntityFrameworkStores<IranianShopDbContext>().AddDefaultTokenProviders();

            services.AddAutoMapper(options =>
            {
                options.AddProfile<AutoMapperProfile>();
            });

            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped<IImageService, ImageService>();
            services.AddScoped<IAlertService, AlertService>();
            services.AddScoped<IShortLinkService, ShortLinkService>();
            services.AddScoped<ITodayDiscountService, TodayDiscountService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ISenderService, SenderService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRenderViewService, RenderViewService>();
            services.AddScoped<ISendRequestToParsGreenService, SendRequestToParsGreenService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IArticleService, ArticleService>();
            services.AddScoped<IGoogleReCAPTCHAService, GoogleReCAPTCHAService>();
            services.Configure<ReCAPTCHASetting>(Configuration.GetSection("GoogleReCAPTCHA"));
            services.AddWebMarkupMin(option =>
            {
                option.AllowCompressionInDevelopmentEnvironment = true;
                option.AllowMinificationInDevelopmentEnvironment = true;
            }).AddHtmlMinification().AddHttpCompression().AddXhtmlMinification().AddXmlMinification();

            #endregion

            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.HttpOnly = false;
                options.LoginPath = "/Login";
                options.AccessDeniedPath = "/NotFound";
                options.ExpireTimeSpan = TimeSpan.FromDays(365);
                options.LogoutPath = "/SignOut";
            });
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/NotFound");
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseWebMarkupMin();
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }

    }
}
