using DuckShop;
using DuckShop.Web;
using DuckShop.Web.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Kundvagnen är scoped: i Blazor Server är det en per besökare (per krets).
// En static eller singleton-vagn hade delats av ALLA besökare (lektion 11).
builder.Services.AddScoped<Cart>();
builder.Services.AddSingleton<Catalog>();
builder.Services.AddSingleton<ShippingCalculator>();
builder.Services.AddSingleton<DiscountCalculator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
