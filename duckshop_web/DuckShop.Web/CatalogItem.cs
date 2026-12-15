using DuckShop;

namespace DuckShop.Web;

/// <summary>En rad i butiken: domänens produkt plus det som bara webbsidan bryr sig om (material och bild).</summary>
public sealed record CatalogItem(Product Product, string Material, string Image);
