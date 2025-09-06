using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace DotNetCoreFundamentals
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
        }

        #region ConfigureServices
        //ConfigureServices
        public void ConfigureProductionServices(IServiceCollection services)
        {

        }
        public void ConfigureDevelopmentServices(IServiceCollection services)
        {

        }
        public void ConfigureStagingServices(IServiceCollection services)
        {

        }

        #endregion

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

            //var applicationUrl = Configuration.GetValue(typeof(string), "ApplicationUrl");
            var applicationUrl = Configuration.GetValue<string>("Application");

            var host = Configuration.GetSection("SiteInfo")["host"];
            var port = Configuration.GetSection("SiteInfo")["port"];

            #region Custom Middleware
            //Custom Middleware
            app.UseCustomLogger();

            #endregion

            #region MapWhen
            //MapWhen
            app.MapWhen(context => context.Request.Query.ContainsKey("branch"), builder =>
            {
                builder.Run(async Context =>
                {
                    var branch = Context.Request.Query["breanch"];
                    await Context.Response.WriteAsync($"this is branch : {branch}");
                });
            });

            #endregion

            #region UseWhen
            //UseWhen
            app.UseWhen(context => context.Request.Query.ContainsKey("title"), builder =>
            {
                builder.Run(async context =>
                {
                    var title = context.Request.Query["title"];
                    await context.Response.WriteAsync($"this is a title : {title}");
                });

            });
            //موارد بالا درواقع همون موارد پایین هستند با این تفاوت که درصورت برقراری شرط ها انجام میشوند

            #endregion

            #region Map
            //Map
            app.Map("/job", appBuilder =>
            {
                //وقتی مپ داریم باید از اپ بیلدر جدید استفاده کنیم 
                //app.Map("/work", appBuilder =>
                //{

                //});


                appBuilder.Map("/work", Builder =>
                {
                    Builder.Run(async Context =>
                    {
                        await Context.Response.WriteAsync($"your name is ");
                    });
                });
                appBuilder.Use((async (Context, next) =>
                {
                    var name = Context.Request.Query["name"];
                    if (!string.IsNullOrWhiteSpace(name))
                        Context.Items.Add("name", name);
                    await next.Invoke();

                }));

                appBuilder.Run(async context =>
                {
                    var name = context.Items["name"];
                    await context.Response.WriteAsync($"my name is:{name}");
                });
            });

            #endregion

            #region Use
            //Use
            app.Use(async (Context, next) =>
            {
                Context.Items.Add("name", "Ali");
                await next.Invoke();
            });

            app.Use(async (Context, next) =>
            {
                var id = Context.Request.Query["id"];
                await Context.Response.WriteAsync(" this is a use middleware ");
            });

            #endregion

            #region Run
            //Run
            app.Run(async Context =>
            {
                //Context.Items.TryGetValue("name",out var name);
                var name = Context.Items["name"];


                await Context.Response.WriteAsync("Run Executed successfully");
            });


            //هیجوقت اجرا نمیشه
            //app.Run(async Context =>
            //{
            //    Context.Response.WriteAsync("secound Run Executed successfuly");
            //} );

            #endregion

            #region Environment
            //Environment

            //var environmentName = env.EnvironmentName;
            //if (env.IsDevelopment())
            //{
            //    app.UseCustomLogger();
            //}
            //else
            //{
            //    app.Run(async context =>
            //    {
            //        await context.Response.WriteAsync(environmentName);
            //    });
            //}


            ////Environment
            //var environmentName = env.EnvironmentName;
            //if (env.IsEnvironment("Testing"))
            //{
            //    app.UseCustomLogger();
            //}
            //else
            //{
            //    app.Run(async context =>
            //    {
            //        await context.Response.WriteAsync(environmentName);
            //    });
            //}

            #endregion

            #region Defult MiddleWares

            //if (env.IsDevelopment())
            //{
            //    app.UseDeveloperExceptionPage();
            //}
            //else
            //{
            //    app.UseExceptionHandler("/Home/Error");
            //    app.UseHsts();
            //}
            //app.UseHttpsRedirection();
            //app.UseStaticFiles();

            //app.UseRouting();

            //app.UseAuthorization();

            //app.UseEndpoints(endpoints =>
            //{
            //    endpoints.MapControllerRoute(
            //        name: "default",
            //        pattern: "{controller=Home}/{action=Index}/{id?}");
            //});

            #endregion

        }

        #region Configure
        //Configure
        public void configureProduction(IApplicationBuilder app)
        {
            app.Run(async context =>
            {
                await context.Response.WriteAsync("this is Production");
            });
        }
        public void configureDevelopment(IApplicationBuilder app)
        {
            app.Run(async context =>
            {
                await context.Response.WriteAsync("this is Development");
            });
        }
        public void configureStaging(IApplicationBuilder app)
        {
            app.Run(async context =>
            {
                await context.Response.WriteAsync("this is Staging");
            });
        }

        #endregion
       


    }
}
