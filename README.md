# DuckShop: webbshop för begagnade gummiankor

Exempelkod till Clean Code och testbar kod (ITHS NEU25G). Samma shop, tre steg.

| Mapp | Vad | Lektion |
|------|-----|---------|
| [`duckshop_tdd`](duckshop_tdd/) | Kundvagn, porto och rabattkuponger. Enhetstester och TDD. | 8 och 9 |
| [`duckshop_monster`](duckshop_monster/) | Kassa, order och lager. Repository, Unit of Work, test doubles, Factory och Singleton. | 10 och 11 |
| [`duckshop_web`](duckshop_web/) | Blazor-sidan. Tunn: den visar bara det som `duckshop_tdd` räknar ut. | |

## Kom igång

Du behöver .NET 10 SDK.

```bash
git clone https://github.com/marcusjobb/ITHS-NEU25G-DuckShop.git
cd ITHS-NEU25G-DuckShop

# Köra testerna
cd duckshop_tdd && dotnet test
cd ../duckshop_monster && dotnet test

# Starta webbshopen
cd ../duckshop_web/DuckShop.Web && dotnet run
```

Webbsidan använder koden i `duckshop_tdd`, så klona hela repot och inte bara en mapp.

Börja i `duckshop_tdd`: läs testerna först, sedan koden.
