# Gummiankshopen: Blazor-sidan

En tunn Blazor Server-sida ovanpå domänkoden i [`duckshop_tdd`](../duckshop_tdd/). Sidan räknar ingenting själv: den frågar `Cart`, `ShippingCalculator` och `DiscountCalculator`, som är testade.

## Kör

Du behöver .NET 10 SDK.

```bash
cd DuckShop.Web
dotnet run --urls http://localhost:5180   # i utvecklingsläge: ASPNETCORE_ENVIRONMENT=Development
```

Öppna http://localhost:5180. Filtrera på material, klicka på en bild för att zooma, lägg ankor i vagnen, prova kupongen `JULANKA10` (10 procent, minst 200 kr, till och med 31 december 2026) och se portot ändras med vikten.

## Varför `AddScoped<Cart>()`?

I Blazor Server är en *scope* en besökares anslutning. Med `AddScoped` får varje besökare en egen kundvagn. Hade vagnen varit `static` eller `AddSingleton` hade alla besökare delat samma vagn. Det är samma fälla som singleton-lektionen (lektion 11) visar i testerna.

## Status

Det här är en slice, inte en färdig butik: sortiment och kuponger är hårdkodade i `Catalog.cs`, det finns ingen kassa och ingen databas. Webbsidan har inga egna tester. Logiken ligger i `DuckShop`, som har 29.

Bilderna i `wwwroot/img` är genererade med skolans `bildgen.py` (register i `bilder.json`).
