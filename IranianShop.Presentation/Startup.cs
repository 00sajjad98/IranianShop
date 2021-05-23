using IranianShop.Domain.Entities;
using IranianShop.Infrastructure.ApploicationDbContext;
using IranianShop.Infrastructure.Infrastructure.Implementation;
using IranianShop.Infrastructure.Infrastructure.Interface;
using IranianShop.Service.AutoMapper;
using IranianShop.Service.Serivces.ApplicationServices.Implementation;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using IranianShop.Service.Serivces.DomainService.Implementation;
using IranianShop.Service.Serivces.DomainService.Interface;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;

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
            #region DependencyInjection

            services.AddDbContext<IranianShopDbContext>(options =>
            {
                options.UseSqlServer(Configuration["ConnectionStrings:DefaultConnection"]);
            });

            services.AddIdentity<User, Role>(option =>
            {
                option.Password.RequireDigit = false;
                option.Password.RequireLowercase = false;
                option.Password.RequireUppercase = false;
                option.Password.RequireNonAlphanumeric = false;
                option.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromDays(365);
            }).AddEntityFrameworkStores<IranianShopDbContext>().AddDefaultTokenProviders();

            services.AddAuthentication(config=>
            {
                config.RequireAuthenticatedSignIn = true;
            });

            services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.HttpOnly = false;
                options.LoginPath = "/Login";
                options.ExpireTimeSpan=TimeSpan.FromDays(365);
            });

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

            #endregion
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                //app.UseHsts();
            }
            app.UseStatusCodePagesWithReExecute("/Error/NotFoundError");
            //app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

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
