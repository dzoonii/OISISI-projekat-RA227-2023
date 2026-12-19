# Sajam knjiga

Projektni zadatak iz predmeta Osnove informacionih sistema i softverskog inženjerstva (2025/2026).
Informacioni sistem uprave sajma knjiga: desktop aplikacija (C#, .NET 8) za referenta sajma.

## Tim
| Član tima | Indeks |
|---|---|
| Nikola Rogonjić | RA227/2023 |
| (upisati drugog člana tima) | |

## Podela posla
| Domaći | Nikola Rogonjić | Drugi član tima |
|---|---|---|
| 1 (model, serijalizacija, 8.1-8.4) | (upisati) | (upisati) |
| 2 (WPF, 8.5-8.11) | (upisati) | (upisati) |

(Specifikacija: prvi student radi `#posetilac`, `#kupovina`, `#izdavac`, drugi `#autor`, `#knjiga`, `#adresa`.)

## Struktura rešenja (`SajamKnjiga.sln`)
- `SajamKnjiga.Core` - zajednički sloj, bez korisničkog interfejsa
  - `Models` - Posetilac, Autor, Knjiga, Kupovina, Izdavač, Adresa i enum `StatusPosetioca` (R / V)
  - `DAO/JsonDao.cs` - generički DAO: serijalizacija i deserijalizacija u JSON fajl (po jedan fajl po entitetu)
  - `Services/SajamService.cs` - poslovna pravila (provere, referencijalne zavisnosti, šef izdavača sa 5+ godina iskustva)
  - `Utils` - `PoslovnaGreskaException` i tekstualna pretraga (`Pretraga`)
- `SajamKnjiga.ConsoleClient` - konzolna aplikacija (prvi domaći: funkcionalnosti 8.1-8.4)
- `SajamKnjiga.WpfClient` - WPF aplikacija po MVC šablonu (drugi domaći: funkcionalnosti 8.5-8.11)
  - `Views` - prozori i dijalozi (XAML)
  - `Controllers` - veza između prozora i servisa

U fajlovima se čuvaju samo ID-evi veza (npr. `AdresaId`, `AutoriIds`). Liste objekata u modelima
(npr. `Posetilac.Kupovine`, `Knjiga.Kupci`, `Autor.Knjige`) se ne upisuju u fajl (`[JsonIgnore]`),
nego ih `SajamService` popunjava posle učitavanja i posle svake izmene.

## Podaci
Podaci se čuvaju u folderu `Podaci` pored izvršnog fajla (npr. `bin\Debug\net8.0\Podaci`).
Učitavaju se pri pokretanju, a upisuju posle svake izmene i pri zatvaranju aplikacije.
Putanje se grade pomoću `Path.DirectorySeparatorChar`.

## Pokretanje
Otvoriti `SajamKnjiga.sln` u Visual Studio-u (Windows). Za pokretanje izabrati startup projekat
`SajamKnjiga.WpfClient` (GUI) ili `SajamKnjiga.ConsoleClient` (konzola) i pritisnuti Ctrl+F5.

Konzolna aplikacija iz terminala: `dotnet run --project SajamKnjiga.ConsoleClient`
(WPF projekat se može pokrenuti samo na Windows-u).

## Funkcionalnosti drugog domaćeg (WPF)
- Glavni prozor: 3/4 ekrana, centriran, menu bar, toolbar, tabovi Posetioci / Autori / Knjige, status bar
- Menu bar: File (New, Save, Open, Close), Edit (Edit, Delete), Help (About), sa ikonicama
- Toolbar: dodavanje, izmena, brisanje, polje i dugme za pretragu, sa ikonicama i tooltip-ovima
- Status bar: datum, vreme, naziv aplikacije, naziv otvorenog taba
- Dodavanje i izmena posetilaca, autora i knjiga u modalnim dijalozima (dugme "Potvrdi" je aktivno samo kad su sva polja validna)
- Brisanje uz potvrdu, uz poštovanje referencijalnih zavisnosti
- File > Open > Izdavači: prozor za upravljanje izdavačima
