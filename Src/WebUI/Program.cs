using Microsoft.OpenApi.Models;
using TaskManagement.Application.Common.Interfaces;
using TaskManagement.Infrastructure.Persistence;
using TaskManagement.Infrastructure.Security;
using Task_Management.Persistence.Data;
using Task_Management.Application.Interfaces;
using AutoMapper;
using MediatR;
using Task_Management.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// ✅ 1️⃣ CORS setup
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularClient", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// ✅ 2️⃣ Controllers
builder.Services.AddControllers();

// ✅ 3️⃣ Swagger configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Task Management API (Clean Architecture)",
        Version = "v1",
        Description = "An ASP.NET Core Web API using CQRS, MediatR, and AutoMapper."
    });
});

// ✅ 4️⃣ Application Layer — MediatR & AutoMapper
builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(IUserRepository).Assembly);
});
builder.Services.AddAutoMapper(typeof(IUserRepository).Assembly);

// ✅ 5️⃣ Infrastructure & Persistence dependencies
builder.Services.AddSingleton<DbHelper>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>(); // ✅ ADD THIS LINE
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

// ✅ 6️⃣ Build the app
var app = builder.Build();

// ✅ 7️⃣ Swagger middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Task Management API v1");
    });
}

// ✅ 8️⃣ Global middleware pipeline
app.UseCors("AllowAngularClient");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();