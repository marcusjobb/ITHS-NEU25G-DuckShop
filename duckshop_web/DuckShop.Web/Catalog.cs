using DuckShop;

namespace DuckShop.Web;

/// <summary>Sortimentet och de kuponger som finns. Hårdkodat i den här slicen, en riktig butik hämtar det från en databas.</summary>
public sealed class Catalog
{
    public const string Rubber = "Gummi";
    public const string Tyre = "Däckgummi";
    public const string Glass = "Glas";
    public const string Silver = "Silver";
    public const string Chrome = "Krom";
    public const string Copper = "Koppar";

    public IReadOnlyList<string> Materials { get; } = [Rubber, Tyre, Glass, Silver, Chrome, Copper];

    public IReadOnlyList<CatalogItem> Items { get; } =
    [
        // Klassiker i gummi
        new(new("Klassisk gul anka", 49m, 120), Rubber, "img/klassisk.png"),
        new(new("Piratanka", 89m, 150), Rubber, "img/pirat.png"),
        new(new("Gigantanka (lätt skadad)", 349m, 1800), Rubber, "img/gigant.png"),
        new(new("Sällsynt tomteanka 1987", 1200m, 300), Rubber, "img/tomte.png"),

        // Teman i gummi
        new(new("Clownanka", 79m, 130), Rubber, "img/clown.png"),
        new(new("Djävulsanka", 99m, 140), Rubber, "img/djavul.png"),
        new(new("Kodaranka (rubber duck debugging)", 149m, 160), Rubber, "img/kodare.png"),
        new(new("Skurkanka i lila kostym", 199m, 150), Rubber, "img/skurk.png"),
        new(new("Spökanka (ond och hemsökt)", 249m, 170), Rubber, "img/spok.png"),

        // Återvunnet däckgummi
        new(new("Däckanka (återvunnet bildäck)", 139m, 450), Tyre, "img/dack.png"),
        new(new("Däckdjävul", 189m, 460), Tyre, "img/dackdjavul.png"),

        // Glas
        new(new("Glasanka (handblåst)", 399m, 700), Glass, "img/glas.png"),
        new(new("Glasclown", 449m, 720), Glass, "img/glasclown.png"),

        // Silver
        new(new("Silveranka (sterling)", 1490m, 900), Silver, "img/silver.png"),
        new(new("Silverdjävul", 1690m, 920), Silver, "img/silverdjavul.png"),

        // Krom
        new(new("Kromanka (spegelblank)", 599m, 800), Chrome, "img/krom.png"),
        new(new("Kromkodare", 699m, 820), Chrome, "img/kromcoder.png"),

        // Koppar
        new(new("Kopparanka (patinerad)", 449m, 850), Copper, "img/koppar.png"),
        new(new("Kopparskurk", 549m, 870), Copper, "img/kopparskurk.png")
    ];

    public IReadOnlyList<Coupon> Coupons { get; } =
    [
        new("JULANKA10", 10, 200m, new DateOnly(2026, 12, 31))
    ];
}
