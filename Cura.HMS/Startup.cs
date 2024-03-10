using Cura.HMS.Models;
using Cura.HMS.Models.Context;
using CuraHMS.DAL.Interface;
using CuraHMS.DAL.Repository;
using CuraHMS.DAL.UoW;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Rotativa.AspNetCore;
using System.Collections.Generic;
namespace Cura.HMS
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.Configure<CookiePolicyOptions>(options =>
            {
                // This lambda determines whether user consent for non-essential cookies is needed for a given request.
                options.CheckConsentNeeded = context => false;
                options.MinimumSameSitePolicy = SameSiteMode.None;
            });

            //newly added 11/11/2020
            services.AddDistributedMemoryCache();
            services.AddSession();   

            services.AddMvc(config =>
                {
                var policy = new AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();
                    config.Filters.Add(new AuthorizeFilter(policy));
            }).SetCompatibilityVersion(CompatibilityVersion.Version_2_1);

            services.AddDbContext<Models.Context.CuraDbContext>(item => 
            item.UseSqlServer(Configuration.GetConnectionString("myconn")));

            services.AddDbContext<CuraDbContext>(options => 
            options.UseSqlServer(Configuration.GetConnectionString("myconn")));

            services.AddDbContext<CuraDbContext>(options =>
            options.UseSqlServer(Configuration.GetConnectionString("myconn"), builder => builder.UseRowNumberForPaging()));            
            services.AddScoped(typeof(IComplexTypeRepository<>), typeof(ComplexTypeRepository<>));
            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            services.AddScoped(typeof(IDapperUnitOfWork<>), typeof(UnitOfWork<>));

            services.AddScoped<IConnectionFactory>(s => new ConnectionFactory(GetConnectionStrings(Configuration)));
            services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                options.Password.RequireDigit = false;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.Password.RequireLowercase = false;
            }).AddEntityFrameworkStores<CuraDbContext>()
            .AddDefaultTokenProviders();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
        {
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
            app.UseStaticFiles();
            app.UseCookiePolicy();
            app.UseSession();
            

            app.UseAuthentication();

            app.UseMvc(routes =>
            {
                routes.MapRoute(
                    name: "default",
                    template: "{controller=Account}/{action=LogIn}/{id?}");  
                    //template: "{controller=DataListItem}/{action=DataListItem}/{id?}"); 
            });
            RotativaConfiguration.Setup(env);
        }
        private Dictionary<string, string> GetConnectionStrings(IConfiguration configuration)
        {
            Dictionary<string, string> connectionStrings = new Dictionary<string, string>
            {
                { "myconn",
                    configuration
                    .GetConnectionString("myconn")
                }
            };

            return connectionStrings;
        }
    }
}
