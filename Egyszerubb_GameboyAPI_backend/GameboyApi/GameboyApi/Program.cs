using GameboyApi.Data;
using GameboyApi.Interfaces;
using GameboyApi.Services;
using GameboyApi.Helpers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Controller-ek hozzáadása
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS Engedélyezése az Angular front-endednek
builder.Services.AddCors();

// 1. AppDbContext és MySQL konfigurációja
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

// 2. Automapper bekapcsolása
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<AutoMapperProfiles>();
});


// 3. DI Kötések (Az Interfészek párosítása a tényleges kóddal)
builder.Services.AddScoped<IGameRepository, GameRepository>();
builder.Services.AddScoped<IGameService, GameService>();

var app = builder.Build();

/* ------------------------------------- */
/*  INNENTŐL A FOLYAMATFUTTATÓ RÉSZ JÖN  */
/* ------------------------------------- */

// CORS bekapcsolása
app.UseCors(x => x.AllowAnyHeader().AllowAnyMethod().WithOrigins("http://localhost:4200"));

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();