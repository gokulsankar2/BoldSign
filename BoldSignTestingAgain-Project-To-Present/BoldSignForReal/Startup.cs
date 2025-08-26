using BoldSign.Api;

namespace BoldSignForReal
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
            var apiClient = new ApiClient();
            apiClient.ApiKey = "OTU4MWNhMDgtY2MyYS00OTYyLWJkM2QtN2FiZTM1YzcxOGY1";
            services.AddSingleton(apiClient);
            services.AddSingleton(new DocumentClient());
            services.AddSingleton(new TemplateClient());
            services.AddRazorPages();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.Map("/readiness_probe", (readiness) =>
            {
                readiness.Run(
                    async context =>
                    {
                        await context.Response.WriteAsync("Success").ConfigureAwait(false);
                    });
            });
            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseStaticFiles();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapRazorPages();
            });
        }
    }
}
