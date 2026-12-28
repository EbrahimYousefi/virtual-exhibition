using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Agrin2.Config.AutoMapper;
using Agrin2.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using VirtualExhibition.Core.Services.Blog;
using VirtualExhibition.Core.Services.Commudity;
using VirtualExhibition.Core.Services.Setting;
using VirtualExhibition.Data;
using VirtualExhibition.Infrastructure.Services.Blog;
using VirtualExhibition.Infrastructure.Services.Commudity;
using VirtualExhibition.Infrastructure.Services.Setting;
using VirtualExhibition.UI.Extensions;
using VirtualExhibition.UI.Helper.DateTimes;
using VirtualExhibition.UI.Helper.Documents;
using VirtualExhibition.UI.Helper.Email;
using VirtualExhibition.UI.Helper.Entity;
using VirtualExhibition.UI.Helper.View;
using VirtualExhibition.UI.ViewModel.Core;

namespace VirtualExhibition.UI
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
            var fileSizeValue = 802428800;

            services.Configure<FormOptions>(x => x.ValueCountLimit = fileSizeValue);
            services.Configure<FormOptions>(x => x.ValueLengthLimit = fileSizeValue);

            services.AddDbContext<VirtualExhibitionContext>
                (options =>
                {
                    options.UseSqlServer(Configuration.GetConnectionString("VirtualExhibitionConnectionString"),
                        option =>
                        {
                            option.EnableRetryOnFailure();
                        });
                });

            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();

            services.Configure<CookiePolicyOptions>(options =>
            {
                options.CheckConsentNeeded = context => true;
                options.MinimumSameSitePolicy = SameSiteMode.Strict;
            });

            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_3_0);
            services.Configure<AppSettings>(Configuration);
            services.AddTransient<DbContext>(provider =>
            {
                return provider.GetService<VirtualExhibitionContext>();
            });

            services.AddScoped<IUrlHelper>(x =>
            {
                var actionContext = x.GetService<IActionContextAccessor>().ActionContext;
                return new UrlHelper(actionContext);
            });

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();

            services.AddTransient<IUnitOfWork, UnitOfWork>();

            services.AddTransient<INewsService, NewsService>();

            services.AddTransient<IExhibitionService, ExhibitionService>();
            services.AddTransient<IPaymentSevice, PaymentSevice>();
            services.AddTransient<IPlanService, PlanService>();
            services.AddTransient<ICompanyService, CompanyService>();
            services.AddTransient<IHallService, HallService>();
            services.AddTransient<IHallOptionService, HallOptionService>();
            services.AddTransient<IPlanHallService, PlanHallService>();
            services.AddTransient<IJobOpportunityService, JobOpportunityService>();
            services.AddTransient<IJobOpportunityRequestService, JobOpportunityRequestService>();

            services.AddTransient<IUserService, UserService>();
            services.AddTransient<IDocumentService, DocumentService>();

            services.AddTransient<IDocumentHelper, DocumentHelper>();
            services.AddTransient<IEmailSender, EmailSender>();
            services.AddTransient<IViewRenderServices, ViewRenderServices>();
            services.AddTransient<IEntityHelper, EntityHelper>();
            services.AddTransient<ConvertDate>();

            services.AddMvc(options => { options.UseHtmlEncodeModelBinding(); });

            AutoMapperConfig.Configure("VirtualExhibition.UI");
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.Use(async (ctx, next) =>
            {
                await next();

                if (ctx.Response.StatusCode == 404 && !ctx.Response.HasStarted)
                {
                    string originalPath = ctx.Request.Path.Value;
                    ctx.Items["originalPath"] = originalPath;
                    ctx.Request.Path = "/error/404";
                    await next();
                }
            });

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }
            app.UseHttpsRedirection();

            app.UseStaticFiles(new StaticFileOptions
            {
                OnPrepareResponse = ctx =>
                {
                    ctx.Context.Response.Headers.Append("Cache-Control", "public,max-age=2592000");
                    ctx.Context.Response.Headers.Append("Expires", DateTime.UtcNow.AddDays(30).ToString("R", CultureInfo.InvariantCulture));
                }
            });

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "areas",
                    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                endpoints.MapControllerRoute(
                    name: "newsList",
                    pattern: "آرشیو-اخبار/{page}",
                    defaults: new { controller = "News", action = "List" });

                endpoints.MapControllerRoute(
                    name: "newsDetails",
                    pattern: "{title}/{newsCode}/اخبار",
                    defaults: new { controller = "News", action = "Details" });

                endpoints.MapControllerRoute(
                    name: "exhibitionList",
                    pattern: "رویداد-ها",
                    defaults: new { controller = "Exhibition", action = "List" });

                endpoints.MapControllerRoute(
                    name: "exhibitionDetails",
                    pattern: "{title}/{exhibitionCode}/رویداد",
                    defaults: new { controller = "Exhibition", action = "Details" });

                endpoints.MapControllerRoute(
                    name: "showPlan",
                    pattern: "{title}/{code}/غرفه",
                    defaults: new { controller = "Exhibition", action = "ShowPlan" });

                endpoints.MapControllerRoute(
                    name: "showHall",
                    pattern: "{hallCode}/سالن",
                    defaults: new { controller = "Exhibition", action = "ShowHall" });

                endpoints.MapControllerRoute(
                    name: "showPlanWithoutCompany",
                    pattern: "{planCode}/غرفه",
                    defaults: new { controller = "Exhibition", action = "ShowPlanWithoutCompany" });

                endpoints.MapControllerRoute(
                    name: "agreement",
                    pattern: "{exhibitionCode}/تفاهم-نامه",
                    defaults: new { controller = "Account", action = "Agreement" });

                endpoints.MapControllerRoute(
                    name: "agreement",
                    pattern: "{exhibitionCode}/ثبت-نام-رویداد",
                    defaults: new { controller = "Account", action = "Register" });

                endpoints.MapControllerRoute(
                    name: "ErrorRoute",
                    pattern: "error/404",
                    defaults: new { controller = "Home", action = "NotFoundPage" });

                endpoints.MapControllerRoute(
                    name: "StartTourRoute",
                    pattern: "شروع-تور",
                    defaults: new { controller = "Home", action = "StartTour" });

                endpoints.MapControllerRoute(
                    name: "EnterExhibitionRoute",
                    pattern: "ورودی-نمایشگاه",
                    defaults: new { controller = "Home", action = "EnterExhibition" });

                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
            });
        }
    }
}
