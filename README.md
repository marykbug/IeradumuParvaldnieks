# Ieradumu pārvaldnieks

**Ieradumu pārvaldnieks** ir `.NET 10` vidē izstrādāta lietotņu sistēma personīgo ieradumu plānošanai, izpildes uzskaitei un datu sinhronizācijai starp vairākām ierīcēm.

Risinājums balstās uz klientu–servera arhitektūru, kur centrālo loģiku un datu glabāšanu nodrošina **ASP.NET Core Web API** ar **SQL Server LocalDB** datubāzi, savukārt lietotāja saskarni veido divi neatkarīgi klienti — **Blazor Web** lietotne un **.NET MAUI** lietotne Windows videi. Abi klienti ir veidoti pēc *offline-first* principa: darbu var turpināt arī bez aktīva savienojuma ar serveri, bet visas izmaiņas tiek saglabātas lokāli un automātiski nosūtītas uz API, tiklīdz savienojums atjaunojas.

---

## Klientu un komponentu pārskats

| Komponents | Tehnoloģija | Datu un sesijas glabāšana | Galvenā loma |
| :--- | :--- | :--- | :--- |
| **Backend API** | ASP.NET Core Web API | SQL Server LocalDB (`IeradumuParvaldnieksDb`) | Autentifikācija, datu izolācija, REST galapunkti |
| **Web klients** | Blazor Web | `IndexedDB` (dati), `localStorage` (JWT) | Pārlūkprogrammas saskarne ar bezsaistes kešatmiņu |
| **Desktop klients** | .NET MAUI (Windows) | Lokālie `.json` faili, `SecureStorage` (JWT) | Darbvirsmas lietotne ar šifrētu sesijas glabātuvi |

---

## Galvenā funkcionalitāte

### 1. Lietotāju pārvaldība un datu drošība
Sistēma atbalsta vairākus lietotājus, un katra konta dati ir pilnībā izolēti gan servera, gan klienta lokālās glabāšanas līmenī.

* **Konta darbības:** Reģistrācija (lietotājvārdam jābūt unikālam, parolei — vismaz 6 rakstzīmes garai), pieslēgšanās, saglabātās sesijas automātiska atjaunošana un izrakstīšanās.
* **Paroļu aizsardzība:** Paroles datubāzē netiek glabātas atklātā tekstā — pirms saglabāšanas tās tiek apstrādātas ar `PasswordHasher`.
* **JWT autorizācija:** Pēc veiksmīgas autentifikācijas API izsniedz JWT (*JSON Web Token*) marķieri, kuru klients pievieno katram pieprasījumam galvenē `Authorization: Bearer <JWT>`. Visi ieradumu API galapunkti ir aizsargāti; neautentificēti pieprasījumi saņem statusu `401 Unauthorized`.
* **Datu izolācija:** Serveris lietotāja identitāti vienmēr nolasa no JWT `NameIdentifier` lauka, nevis no klienta sūtītajiem parametriem. Katram ieradumam datubāzē ir piesaistīts `LietotajsID`, un jebkura darbība pārbauda tā piederību. Zināt cita lietotāja ieraduma ID nepietiek, lai tam piekļūtu ar tiešu API pieprasījumu.

### 2. Ieradumu pārvaldība
* **Izveide un rediģēšana:** Norāda nosaukumu, aprakstu, sākuma datumu un atkārtošanās biežumu (*katru dienu*, *katru nedēļu*, *katru mēnesi* vai *katru gadu*). Izvēloties nedēļas režīmu, jāatzīmē vismaz viena nedēļas diena. Pēc jebkuras rediģēšanas automātiski atjaunojas pēdējo izmaiņu laiks.
* **Detaļu apskate:** Attēlo pamatinformāciju, statusu, izveides un pēdējās rediģēšanas laiku, kā arī norādi par to, vai ieradums ir jāizpilda šodien un vai tas jau ir izdarīts.
* **Izpildes atzīmēšana un validācija:** Ieradumu var atzīmēt kā izpildītu konkrētā datumā, saglabājot izpildes vēsturi. Sistēma pārbauda atbilstību grafikam — piemēram, ja nedēļas ieradums ieplānots tikai pirmdienās un trešdienās, to nevar atzīmēt kā izpildītu otrdienā.
* **Arhivēšana:** Neaktuālus ieradumus var pārvietot uz arhīvu. Tie pazūd no aktīvo uzdevumu saraksta, taču paliek sistēmā un jebkurā brīdī ir atjaunojami.

---

## Bezsaistes režīms un sinhronizācija

Gan Blazor Web, gan .NET MAUI klientā ir iebūvēts vienots sinhronizācijas mehānisms darbībai nestabila tīkla savienojuma apstākļos.

### Lokālā datu nodalīšana
* **Blazor Web:** Galvenajā lapā tiek attēlots pieslēgtā lietotāja vārds, un neautentificēti lietotāji nevar piekļūt pārvaldības lapām. Visi `IndexedDB` ieraksti tiek filtrēti pēc lietotāja ID, tāpēc vienā pārlūkprogrammā strādājošu dažādu lietotāju dati nepārklājas un sinhronizācijas laikā netiek pārrakstīti.
* **.NET MAUI:** JWT marķieris, tā derīguma termiņš, lietotāja ID un lietotājvārds tiek glabāti `SecureStorage`. Ja sesija beigusies, lietotājs tiek novirzīts uz pieslēgšanās skatu. Ieradumi un gaidošās izmaiņas tiek saglabātas atsevišķos failos katram lietotājam:
  * `ieradumi_<lietotaja-id>.json`
  * `pendingchanges_<lietotaja-id>.json`

> **Piezīme:** `.NET MAUI` lietotne šajā projektā ir konfigurēta darbam ar *Windows Machine* mērķi — projekta demonstrācijai fiziska Android vai iOS ierīce nav nepieciešama.

### Sinhronizācijas darbības secība
Ja API nav sasniedzams, lietotāja darbība (izveide, rediģēšana, izpildes atzīme, arhivēšana vai atjaunošana) tiek izpildīta lokāli un pievienota gaidošo izmaiņu rindai. Kad savienojums ar API atjaunojas:

1. Gaidošās izmaiņas tiek sakārtotas hronoloģiskā secībā pēc to izveides laika.
2. Izmaiņas secīgi tiek nosūtītas uz serveri, un veiksmīgi apstrādātie ieraksti tiek dzēsti no rindas.
3. No API tiek lejupielādēta aktuālā lietotāja ieradumu versija.
4. Lokālā krātuve tiek atjaunināta atbilstoši servera stāvoklim.

---

## Arhitektūra un datubāze

Servera dati tiek glabāti SQL Server LocalDB instancē `(localdb)\MSSQLLocalDB` datubāzē `IeradumuParvaldnieksDb`. Datubāzes struktūras pārvaldībai tiek izmantots Entity Framework Core — API palaišanas laikā automātiski izpildās nepieciešamās migrācijas, tādēļ manuāla komandas `Update-Database` palaišana nav nepieciešama.

### Solution struktūra

```text
IeradumuParvaldnieks
├── IeradumuParvaldnieksKlases         # Domēna modeļi un pamata biznesa loģika
├── IeradumuParvaldnieksDataModels     # DTO modeļi datu apmaiņai
├── IeradumuParvaldnieksApplication    # Lietojumprogrammas servisi
├── IeradumuParvaldnieksInfrastructure # EF Core, DbContext, repozitoriji un migrācijas
├── IeradumuParvaldnieksAPI            # ASP.NET Core Web API un JWT autentifikācija
├── IeradumuParvaldnieksWeb            # Blazor Web lietotne
├── IeradumuParvaldnieksMAUI           # .NET MAUI Windows lietotne
└── IeradumuParvaldnieksTestData       # Testa dati
```

### Autentifikācijas un datu plūsma

```text
Lietotājs (Web vai MAUI)
   │
   ▼  POST /api/auth/login
ASP.NET Core API ──► Pārbauda lietotājvārdu un paroles hash ──► Izveido JWT
   │
   ▼  Klients saglabā tokenu (localStorage / SecureStorage)
Aizsargāts pieprasījums: Authorization: Bearer <JWT>
   │
   ▼
API nosaka lietotāja ID no JWT ──► Atgriež tikai konkrētā lietotāja datus
```

```text
[Blazor Web]                               [.NET MAUI]
     │                                          │
     ▼                                          ▼
WebIeradumuStorageService                  JSONIeradumuStorageService
     │                                          │
     ▼                                          ▼
IndexedDB                                  Lokālie JSON faili
     ▲                                          ▲
     │ (WebIeradumuSyncService)                 │ (IeradumuSyncService)
     └────────────────────┬─────────────────────┘
                          ▼
                 APIIeradumuService
                          │
                          ▼  HTTP/REST
                 ASP.NET Core Web API
                          │
                          ▼
               Application & Infrastructure
                          │
                          ▼
                 SQL Server LocalDB
```

---

## Tehnoloģiju kopums

* **Valodas un platforma:** `.NET 10`, `C#`, `XAML`, `JavaScript`, `JSON`
* **Backend un datubāze:** `ASP.NET Core Web API`, `Entity Framework Core`, `SQL Server LocalDB`
* **Frontend un lokālā glabāšana:** `Blazor`, `.NET MAUI`, `IndexedDB`, `localStorage`, `SecureStorage`
* **Drošība un protokoli:** `HTTP/REST`, `JWT`, `PasswordHasher`

---

## Projekta palaišana un lietošana

### Prasības
* **Visual Studio** ar `.NET 10` atbalstu un instalētu **.NET MAUI** darba slodzi (*workload*)
* **SQL Server LocalDB**
* **Windows** vide `.NET MAUI` klienta palaišanai

### Palaišanas konfigurācija
Solution ir konfigurēts vairāku projektu vienlaicīgai palaišanai (*Multiple Startup Projects*):
1. `IeradumuParvaldnieksAPI`
2. `IeradumuParvaldnieksWeb`
3. `IeradumuParvaldnieksMAUI`

Izstrādes vidē API izmanto adresi `http://localhost:5118/`, uz kuru ir konfigurēti abi klienti.

### Lietošanas un datu izolācijas piemērs
1. Palaiž API un izvēlēto klientu (Web vai MAUI).
2. Reģistrācijas skatā izveido lietotāju `lietotajs1` un pieslēdzas sistēmai.
3. Izveido jaunu ieradumu **Sporta zāle**, norāda atkārtošanās grafiku un atzīmē tā izpildi.
4. Pēc nepieciešamības ieradumu rediģē, arhivē vai atjauno no arhīva. Ja ar to pašu kontu pieslēdzas otrā klientā, abi klienti strādā ar vieniem un tiem pašiem servera datiem.
5. Izrakstās no sistēmas un reģistrē otru lietotāju `lietotajs2` — lietotājs `lietotajs2` ieradumu **Sporta zāle** neredz un nevar tam piekļūt, to rediģēt, arhivēt vai atzīmēt kā izpildītu nedz saskarnē, nedz ar tiešu API pieprasījumu.
