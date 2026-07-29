using Microsoft.EntityFrameworkCore;
using PatientStatus.Infrastructure;
using PatientStatus.Repo;
using PatientStatus.Repo.Models;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAngular", policy =>
            {
                policy.WithOrigins(
                    "http://localhost:4200",   // Angular
                    "http://localhost:5092",   // HTTP endpoint that redirects
                    "https://localhost:7191"   // HTTPS endpoint you actually hit
                )
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
            });
        });

        builder.Services.AddControllers();

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddDbContext<PatientDbContext>(options =>
            options.UseSqlServer(builder.Configuration.GetConnectionString("PatientStatus")));

        builder.Services.AddScoped<IPatientStatusRepository, PatientStatusRepository>();
        builder.Services.AddScoped<IPatientStatusService, PatientStatusService>();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            app.MapOpenApi();
        }

        app.UseCors("AllowAngular");   // CORS FIRST
        app.UseHttpsRedirection();     // THEN redirect -- I'll never get that hour back on CORS ERROR!
        app.UseAuthorization();
        app.MapControllers();
        app.Run();
    }
}
