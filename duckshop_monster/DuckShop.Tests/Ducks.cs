namespace DuckShop.Tests;

/// <summary>Testdata: sortimentet. Samma ankor överallt, så att testerna går att läsa.</summary>
internal static class Ducks
{
    public static readonly Product Classic = new("Klassisk gul anka", 49m, 120);
    public static readonly Product Pirate = new("Piratanka", 89m, 150);
    public static readonly Product Giant = new("Gigantanka (lätt skadad)", 349m, 1800);
    public static readonly Product RareSanta = new("Sällsynt tomteanka 1987", 1200m, 300);
}
