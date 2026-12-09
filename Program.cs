using AlquilerGestion.Components;
using AlquilerGestion.data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Deja SOLO esta línea (elimina builder.Services.AddDbContext<BD>):
builder.Services.AddDbContextFactory<BD>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("GestionCuartosConexion")));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
