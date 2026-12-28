using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SamplePeteService;
using SamplePeteService.EntityModels;
using SamplePeteService.Interfaces;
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
    await SeedProjects();
}

if (builder.Configuration.GetSection("PeteSampleAppSettings:SeedSamplePositions").Value != null && bool.Parse(builder.Configuration.GetSection("PeteSampleAppSettings:SeedSamplePositions").Value))
{
    await SeedPositions();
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

async Task SeedProjects()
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

async Task SeedPositions()
{
    string seedDataPath = Path.Combine(AppContext.BaseDirectory, "SeedData", "positions.json");
    await using FileStream seedDataStream = File.OpenRead(seedDataPath);
    List<LutPosition> positions = await JsonSerializer.DeserializeAsync<List<LutPosition>>(seedDataStream)
        ?? throw new InvalidDataException($"Position seed data in '{seedDataPath}' is empty or invalid.");

    using IServiceScope scope = app.Services.CreateScope();
    IPositionService positionService = scope.ServiceProvider.GetRequiredService<IPositionService>();

    foreach (LutPosition position in positions)
    {
        await positionService.CreatePositionAsync(position).ConfigureAwait(false);
    }
}

async Task SeedEmployees()
{
    string seedDataPath = Path.Combine(AppContext.BaseDirectory, "SeedData", "employees.json");
    await using FileStream seedDataStream = File.OpenRead(seedDataPath);
    List<EmployeeSeedData> employees = await JsonSerializer.DeserializeAsync<List<EmployeeSeedData>>(seedDataStream)
        ?? throw new InvalidDataException($"Employee seed data in '{seedDataPath}' is empty or invalid.");

    using IServiceScope scope = app.Services.CreateScope();
    IEmployeeService employeeService = scope.ServiceProvider.GetRequiredService<IEmployeeService>();
    IPositionService positionService = scope.ServiceProvider.GetRequiredService<IPositionService>();
    List<LutPosition> positions = await positionService.GetPositionsAsync().ConfigureAwait(false);
    Dictionary<string, string> positionIds = positions
        .GroupBy(position => position.Position, StringComparer.OrdinalIgnoreCase)
        .ToDictionary(group => group.Key, group => group.First().PositionId, StringComparer.OrdinalIgnoreCase);

    foreach (EmployeeSeedData employeeSeedData in employees)
    {
        if (!positionIds.TryGetValue(employeeSeedData.PositionTitle, out string positionId))
        {
            throw new InvalidDataException($"No seeded position matches '{employeeSeedData.PositionTitle}' in '{seedDataPath}'.");
        }

        TblEmployeeInfo employee = new()
        {
            FirstName = employeeSeedData.FirstName,
            LastName = employeeSeedData.LastName,
            PositionID = positionId,
            DateHired = employeeSeedData.DateHired
        };

        await employeeService.CreateEmployeeAsync(employee).ConfigureAwait(false);
    }
}

namespace SamplePeteWeb
{
    public sealed class EmployeeSeedData
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PositionTitle { get; set; }
        public DateTime DateHired { get; set; }
    }

    public static class SamplePeteWebAppServiceCollection
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IPositionService, PositionService>();

            return services;
        }
    }
}
