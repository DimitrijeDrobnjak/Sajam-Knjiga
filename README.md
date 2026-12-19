# Sajam knjiga

OISISI 2026/2027 – informacioni sistem uprave sajma knjiga (C#, WPF, MVC)

## Tim

| | Ime i prezime | Indeks |
|---|---|---|
| Student 1 | Dimitrije Drobnjak | RA119/2024 |
| Student 2 | Bogdan Ilijev | RA186/2024 |

## Struktura rešenja

```
SajamKnjiga.slnx
  Core           - modeli, interfejsi, DAO, servisi (poslovna pravila), pomoćne klase
  ConsoleClient  - konzolna aplikacija (View klase za unos i ispis u konzoli)
  WpfClient      - WPF aplikacija (Controllers, Views, glavni prozor)
  Data           - CSV fajlovi sa podacima (separator ';')
```

WPF deo prati MVC: **Model** su modeli i servisi iz `Core`, **View** su prozori i
kontrole iz `WpfClient/Views` (i `MainWindow`), a **Controller** su klase iz
`WpfClient/Controllers`. Prozori ne pozivaju servise direktno, već kontrolere; kontroler
posle svake promene okine događaj `PodaciPromenjeni`, na koji se prozori prijavljuju da
osveže svoje tabele.

## Pokretanje

Otvoriti `SajamKnjiga.slnx` u Visual Studio-u.

- **Grafička aplikacija:** postaviti `WpfClient` kao Startup Project i pokrenuti (F5).
- **Konzolna aplikacija:** postaviti `ConsoleClient` kao Startup Project i pokrenuti (F5).

Podaci se čitaju iz foldera `Data` pored `.slnx` fajla. Upisuju se posle svake izmene,
na File > Save i pri zatvaranju aplikacije.

## Format datoteka

Jedan red = jedan entitet, polja razdvojena sa `;`. Znaci `\`, `;` i novi red u tekstu
se upisuju sa prefiksom `\`. Veze ka drugim entitetima se upisuju kao Id-jevi, a liste
Id-jeva odvojene zarezom (npr. `1,4,7`). Datumi su u formatu `yyyy-MM-dd`.

Datoteke: `posetioci.csv`, `kupovine.csv`, `izdavaci.csv`, `adrese.csv`, `autori.csv`, `knjige.csv`.

U memoriji modeli ne čuvaju Id-jeve, već cele objekte (npr. `Knjiga.Autori` je
`List<Autor>`, `Kupovina.Posetilac` je `Posetilac`). Pri učitavanju svaki DAO napravi
objekte koji imaju samo Id, a `Povezivanje.PoveziSve` ih zatim zameni pravim objektima.

## Raspodela posla

### Student 1 – Dimitrije Drobnjak (#posetilac, #kupovina, #izdavac)

**Prvi domaći (model, serijalizacija, 8.1–8.4)**
- Pokretanje projekta: Git repozitorijum, povezivanje sa GitHub-om, kreiranje solution-a (Core, ConsoleClient, WpfClient)
- Modeli: Posetilac (sa statusom i listom želja), Kupovina (ocena, komentar, datum), Izdavač (sa šefom)
- Veze između entiteta preko objekata umesto Id-jeva (svi modeli) i klasa `Povezivanje`
- Interfejsi i DAO sloj: IEntity, ICsvRecord, IDao, generički CsvDao<T>, PosetilacDao, KupovinaDao, IzdavacDao
- Pomoćne klase: CsvFile, CsvConvert, DataPaths, Validator, ValidacijaException
- Servisi: PosetilacService, KupovinaService, IzdavacService (validacija, jedinstvenost, referencijalni integritet,
  prosečna ocena posetioca, veza knjiga–izdavač)
- Konzola: PosetilacView, KupovinaView, IzdavacView, ConsoleInput, ConsoleTable, glavni meni
- Funkcionalnosti 8.1–8.4 (dodavanje, izmena, brisanje, prikaz) za posetioce, kupovine i izdavače

**Grafička aplikacija**
- Kontroleri: PosetilacController, KupovinaController, IzdavacController, KnjigaController, AutorController;
  učitavanje i čuvanje podataka u `App.xaml.cs`
- #menu_bar – meniji File/Edit/Help sa ikonicama i prečicama (`Komande.cs`)
- #status_bar – datum, vreme, naziv aplikacije, naziv otvorenog taba
- #prikaz_posetilaca – tabela posetilaca (`PosetiociView`)
- #dodavanje_posetioca, #izmena_posetioca – dijalozi sa validacijom (`PosetilacForma`, `DodavanjePosetiocaDialog`, `IzmenaPosetiocaDialog`)
- #brisanje_posetioca – brisanje uz potvrdu
- #dodavanje_knjige, #izmena_knjige – dijalozi sa validacijom (`KnjigaForma`, `DodavanjeKnjigeDialog`, `IzmenaKnjigeDialog`)
- #pretraga_posetilaca, #sortiranje_posetilaca – pretraga (1–3 reči), sortiranje klikom na zaglavlje, paginacija po 16
- #prikaz_kupljenih_knjiga, #ponistavanje_kupovine – tab Kupljene (prosečna ocena, ukupna potrošnja)
- #dodavanje_knjige_na_listu_zelja – tab Želje, dugme Dodaj (`DodavanjeNaListuZeljaDialog`)
- #knjige_autora, #dodavanje_knjige_autoru, #uklanjanje_knjige_sa_autora – tab Knjige u dijalogu Izmena autora
- #postavljanje_sefa_izdavaca – prozor Izdavači (`IzdavaciWindow`)
- #autor_posetioci – `AutorPosetiociWindow`
- #posetilac_uslov_knjiga – `PoredjenjeKnjigaWindow`
- Zajedničke kontrole: `PotvrdaDialog`, `PosetiociRezultatView`
- Osnovne verzije tabela knjiga (`KnjigeView`) i autora (`AutoriView`), dijaloga Izmena autora i tabele
  liste želja, da bi gornje funkcionalnosti mogle da se koriste; dopunjuje ih Student 2

### Student 2 – Bogdan Ilijev (#autor, #knjiga, #adresa)

**Prvi domaći (model, serijalizacija, 8.1–8.4)**
- Modeli: Autor (podaci o autoru i godine iskustva), Knjiga (ISBN, žanr, cena, izdavač), Adresa (ulica, broj, grad, država)
- DAO sloj: AutorDao, KnjigaDao, AdresaDao
- Servisi: AutorService, KnjigaService, AdresaService (validacija podataka, jedinstvenost i provera postojanja povezanih entiteta)
- Konzola: AutorView, KnjigaView, AdresaView
- Funkcionalnosti 8.1–8.4 (dodavanje, izmena, brisanje i prikaz) za autore, knjige i adrese

**Grafička aplikacija**
- (dopisuje Student 2)

### Zajedničko
- #lokalizacija – srpski i engleski jezik
