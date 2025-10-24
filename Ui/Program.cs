using Ui.Components;
using Ui.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped(sp => new System.Net.Http.HttpClient
{
    // Imposta BaseAddress verso la tua API; modifica se necessario
    BaseAddress = new Uri("https://localhost:3001/")
});

builder.Services.AddSingleton<ClientiStateService>();

// Registra antiforgery
builder.Services.AddAntiforgery();

// Add services to the container.
builder.Services.AddRazorComponents();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

// Routing deve essere impostato prima del middleware antiforgery
app.UseRouting();

// Se usi autenticazione/authorization, chiamale qui:
// app.UseAuthentication();
// app.UseAuthorization();

// Inserisci il middleware antiforgery prima del mapping degli endpoint
app.UseAntiforgery();

// Mappa i componenti (MapRazorComponents registra gli endpoint)
app.MapRazorComponents<App>();

app.Run();