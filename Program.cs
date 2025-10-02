using LicenseServer.Libs;
using LicenseServer.Repositories;
using LicenseServer.Services;
using LicenseServer.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDB"));
var expectedApiKey = builder.Configuration["API_KEY"] ?? "default_api_key";
builder.Services.AddSingleton<MongoConnection>();
builder.Services.AddSingleton<MongoConnection>();
builder.Services.AddScoped<ILicenseRepository, LicenseRepository>();
builder.Services.AddScoped<ILicenseService, LicenseService>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseMiddleware<AuthMiddleware>();
app.UseHttpsRedirection();
app.UseRouting();
app.MapControllers();

app.MapGet("/", () => "RavenureLabs License Server is running.");

app.Run();