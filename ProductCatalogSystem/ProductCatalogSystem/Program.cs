using Microsoft.EntityFrameworkCore;
using ProductCatalogSystem.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options
        .UseSqlServer(
            builder.Configuration.GetConnectionString(
                "DefaultConnection"))
        .EnableSensitiveDataLogging()
        .LogTo(
            Console.WriteLine,
            LogLevel.Information);
});

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.MapControllers();

app.Run();