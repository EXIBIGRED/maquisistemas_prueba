using Microsoft.EntityFrameworkCore;
using FluentValidation;
using MediatR;
using ProductoAPI.Application.Validators;
using ProductoAPI.Domain.Interfaces;
using ProductoAPI.Infrastructure.Data;
using ProductoAPI.Infrastructure.Repositories;
using ProductoAPI.Infrastructure.Services;
using ProductoAPI.Infrastructure.Logging;
using ProductoAPI.Presentation.Middleware;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configurar Serilog para logging
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/app-.txt",
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

builder.Host.UseSerilog();

// Agregar servicios
builder.Services.AddControllers();

// OpenAPI / Swagger
builder.Services.AddSwaggerGen();

// Entity Framework
builder.Services.AddDbContext<ProductoDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") 
        ?? "Data Source=productos.db"));

// Inyección de dependencias
builder.Services.AddScoped<IProductoRepository, ProductoRepository>();
builder.Services.AddScoped<IProductoStatusCache, ProductoStatusCacheService>();
builder.Services.AddScoped<IDiscountService, DiscountService>();
builder.Services.AddSingleton<RequestLoggingService>();

// Validadores
builder.Services.AddScoped<CreateProductoRequestValidator>();
builder.Services.AddScoped<UpdateProductoRequestValidator>();
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductoRequestValidator>();

// MediatR - Mediator Pattern
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));

// Agregar handler de MediatR desde Application
var appAssembly = AppDomain.CurrentDomain.GetAssemblies()
    .FirstOrDefault(a => a.GetName().Name == "ProductoAPI.Application");
if (appAssembly != null)
{
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(appAssembly));
}

// Caché
builder.Services.AddMemoryCache();

// HttpClient
builder.Services.AddHttpClient<IDiscountService, DiscountService>();

// CORS (Opcional, ajustar según sea necesario)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Aplicar migraciones automáticamente
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ProductoDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "ProductoAPI V1");
        c.RoutePrefix = string.Empty; // Serve Swagger UI at app root in development
    });
}

// Middleware personalizado para logging
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.MapControllers();

app.Run();
