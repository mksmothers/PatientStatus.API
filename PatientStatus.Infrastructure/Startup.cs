using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using PatientStatus.Infrastructure;   
using PatientStatus.Repo;
using PatientStatus.Repo.Models;



namespace PatientStatus.Api
{
    public class Startup
    {
        public IConfiguration Configuration { get; }

        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            // DbContext
            services.AddDbContext<PatientDbContext>(options =>
                options.UseSqlServer(
                    Configuration.GetConnectionString("PatientStatus")
                )
            );

            // Repository
            services.AddScoped<IPatientStatusRepository, PatientStatusRepository>();

            // Middle-tier service
            services.AddScoped<IPatientStatusService, PatientStatusService>();

            // Controllers
            services.AddControllers();
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
