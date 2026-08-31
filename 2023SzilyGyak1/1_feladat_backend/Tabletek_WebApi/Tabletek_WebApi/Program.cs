using Tabletek_WebApi.Interfaces;
using Tabletek_WebApi.Data;
using Tabletek_WebApi.Service;
using Microsoft.EntityFrameworkCore;
using Tabletek_WebApi.Helpers;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options => { options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)); });
builder.Services.AddAutoMapper(cfg => { cfg.AddProfile<AutoMapperProfiles>(); });
builder.Services.AddScoped<ITabletRepository, TabletRepository>();
builder.Services.AddScoped<ITabletService, TabletService>();

var app = builder.Build();
app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:4200"));
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseAuthorization();
app.MapControllers();
app.Run();