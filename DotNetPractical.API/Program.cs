using DotNetPractical.API.Filters;
using DotNetPractical.API.Middleware;
using DotNetPractical.Repository;
using DotNetPractical.Repository.Interfaces;
using DotNetPractical.Repository.Repositories;
using DotNetPractical.Services.Interfaces;
using DotNetPractical.Services.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(options =>
{
    options.Filters.Add<CustomExceptionFilter>();
});

// Register swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Task API",
        Version = "v1",
        Description = "A simple example ASP.NET Core Web API with Repository Pattern",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Hitesh Prajapati",
            Email = "your@email.com"
        }
    });
});

builder.Services.AddDbContext<DotNetPracticalDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddTransient<IWorkTaskRepository, WorkTaskRepository>();
builder.Services.AddTransient<IWorkTaskService, WorkTaskService>();

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
