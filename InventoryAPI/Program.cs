using InventoryAPI.Data;
using InventoryAPI.ErrorHandling;
using InventoryAPI.Repo.ProductRepo;
using InventoryAPI.Repo.StockRepo;
using InventoryAPI.Repo.VariantMasterRepo;
using InventoryAPI.Repo.VariantRepo;
using InventoryAPI.Services.ProductService;
using InventoryAPI.Services.StockRepo;
using InventoryAPI.Services.VariantMasterService;
using InventoryAPI.Services.VariantService;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Inventory API",
        Version = "v1",
        Description = "REST API for Inventory & Stock Management"
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);
});
builder.Services.AddDbContext<ApiDbContext>(options=>options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IProductRepo,ProductRepo>();
builder.Services.AddScoped<IProductService,ProductService>();
builder.Services.AddScoped<IVariantRepo, VariantRepo>();
builder.Services.AddScoped<IVariantService, VariantService>();
builder.Services.AddScoped<IVariantMasterService, VariantMasterService>();
builder.Services.AddScoped<IVariantMasterRepo, VariantMasterRepo>();
builder.Services.AddScoped<IStockRepo, StockRepo>();
builder.Services.AddScoped<IStockService, StockService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
        policy.WithOrigins(builder.Configuration["BlazorAppUrl"]!) // blazor app URL setting --> appsettings
              .AllowAnyHeader()
              .AllowAnyMethod());
});


var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();

app.UseCors("AllowBlazor");

app.UseAuthorization();

app.MapControllers();

// below code is for running and migration on start up and creating tables automatically
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApiDbContext>();
    db.Database.Migrate();
}

app.Run();
