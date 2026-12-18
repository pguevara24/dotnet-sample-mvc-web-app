using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SamplePeteService;
using SamplePeteService.EntityModels;
using SamplePeteWeb;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

bool UseInMemoryDatabase = builder.Configuration.GetSection("PeteSampleAppSettings:UseInMemoryDatabase").Value != null && bool.Parse(builder.Configuration.GetSection("PeteSampleAppSettings:UseInMemoryDatabase").Value);

if (UseInMemoryDatabase)
{
    builder.Services.AddDbContext<Context>(config => config.UseInMemoryDatabase("MemoryBaseDataBase"));
}
else
{
    builder.Services.AddDbContext<Context>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("PETESAMPLEAPPCONNECTION")));
}

builder.Services.AddServices();

builder.Services.AddControllersWithViews();

// Add services to the container.
builder.Services.AddRazorPages();

WebApplication app = builder.Build();

if (builder.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseHttpsRedirection();

/*
 Seed the application with a some sample Projects
 */
if (builder.Configuration.GetSection("PeteSampleAppSettings:SeedSampleProjects").Value != null && bool.Parse(builder.Configuration.GetSection("PeteSampleAppSettings:SeedSampleProjects").Value))
{
    await SeedInMemoryDatabase();
}

if (builder.Configuration.GetSection("PeteSampleAppSettings:SeedSampleEmployees").Value != null && bool.Parse(builder.Configuration.GetSection("PeteSampleAppSettings:SeedSampleEmployees").Value))
{
    await SeedEmployees();
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();

async Task SeedInMemoryDatabase()
{
    string seedDataPath = Path.Combine(AppContext.BaseDirectory, "SeedData", "projects.json");
    await using FileStream seedDataStream = File.OpenRead(seedDataPath);
    List<TblProject> projects = await JsonSerializer.DeserializeAsync<List<TblProject>>(seedDataStream)
        ?? throw new InvalidDataException($"Project seed data in '{seedDataPath}' is empty or invalid.");

    using IServiceScope scope = app.Services.CreateScope();
    IProjectService projectService = scope.ServiceProvider.GetRequiredService<IProjectService>();

    foreach (TblProject project in projects)
    {
        await projectService.CreateProjectAsync(project).ConfigureAwait(false);
    }
}

async Task SeedEmployees()
{
    string seedDataPath = Path.Combine(AppContext.BaseDirectory, "SeedData", "employees.json");
    await using FileStream seedDataStream = File.OpenRead(seedDataPath);
    List<TblEmployeeInfo> employees = await JsonSerializer.DeserializeAsync<List<TblEmployeeInfo>>(seedDataStream)
        ?? throw new InvalidDataException($"Employee seed data in '{seedDataPath}' is empty or invalid.");

    using IServiceScope scope = app.Services.CreateScope();
    IEmployeeService employeeService = scope.ServiceProvider.GetRequiredService<IEmployeeService>();

    foreach (TblEmployeeInfo employee in employees)
    {
        await employeeService.CreateEmployeeAsync(employee).ConfigureAwait(false);
    }
}

namespace SamplePeteWeb
{
    public static class SamplePeteWebAppServiceCollection
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<IEmployeeService, EmployeeService>();

            return services;
        }
    }
}