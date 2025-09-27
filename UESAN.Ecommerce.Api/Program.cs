using Microsoft.EntityFrameworkCore;
using UESAN.Ecommerce.CORE.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var _configuration = builder.Configuration;
var connetioString = _configuration.GetConnectionString("DevConnection");

builder.Services.AddDbContext<StoreDbContext>(
    options => options.UseSqlServer(connetioString));

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
