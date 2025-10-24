using Api.Data;
using Api.Services;
using Api.Sevices;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Connessione al DB (verifica il nome della key in appsettings.json)
var strConnection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(strConnection)
);

// CORS: registra una policy di esempio
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Registrazione servizi
builder.Services.AddScoped<IClientiService, ClientiService>();
builder.Services.AddScoped<ClientiService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseHttpsRedirection();

// Routing prima di UseCors/UseAuthorization
app.UseRouting();

// Applica la policy CORS registrata
app.UseCors();

// Authorization (se serve)
app.UseAuthorization();

app.MapControllers();

app.Run();