# IeradumuParvaldnieks
Ieradumu pārvaldnieks ir .NET 10 vidē izstrādāta sistēma personīgo ieradumu plānošanai, izpildes uzskaitei un datu sinhronizācijai starp vairākām ierīcēm.

Risinājums balstās uz klientu–servera arhitektūru, kurā centrālo loģiku un datu glabāšanu nodrošina ASP.NET Core Web API ar SQL Server LocalDB datubāzi, savukārt lietotāja saskarni veido divi neatkarīgi klienti — Blazor Web lietotne un .NET MAUI lietotne Windows videi. Abi klienti ir veidoti pēc offline-first principa: lietotājs var turpināt darbu arī tad, ja savienojums ar serveri ir pārtrūcis, bet visas veiktās izmaiņas tiek saglabātas lokāli un automātiski nosūtītas uz API, tiklīdz savienojums atjaunojas.

## Lietotāju pārvaldība un datu drošība
Sistēma atbalsta vairākus lietotājus, un katrs konts ir pilnībā izolēts gan servera, gan klienta pusē. Lietotājs var reģistrēt jaunu kontu (lietotājvārdam jābūt unikālam, bet parolei — vismaz 6 rakstzīmes garai), pieslēgties sistēmai, saglabāt aktīvo sesiju un izrakstīties.

Paroles datubāzē nekad netiek glabātas atklātā tekstā — pirms saglabāšanas tās tiek apstrādātas ar PasswordHasher. Veiksmīgas autentifikācijas gadījumā API izsniedz JWT (JSON Web Token) marķieri, kuru klients pievieno katram turpmākajam pieprasījumam galvenē Authorization: Bearer <JWT>.

Visi ieradumu API galapunkti ir aizsargāti ar autorizāciju; neautentificēti pieprasījumi saņem statusu 401 Unauthorized. Serveris lietotāja identitāti vienmēr nolasa no JWT NameIdentifier lauka, nevis no klienta sūtītajiem parametriem. Katram ieradumam datubāzē ir piesaistīts LietotajsID, un jebkura darbība (apskate, rediģēšana, arhivēšana vai izpildes atzīmēšana) vispirms pārbauda piederību konkrētajam lietotājam. Pat zinot cita lietotāja ieraduma ID, tam nav iespējams piekļūt ar tiešu API pieprasījumu.

## Ieradumu pārvaldības funkcionalitāte
Lietotājs sistēmā var veikt pilnu ieradumu dzīves cikla pārvaldību:

Izveide un rediģēšana: Veidojot ieradumu, norāda nosaukumu, aprakstu, sākuma datumu un atkārtošanās biežumu (katru dienu, nedēļu, mēnesi vai gadu). Izvēloties nedēļas režīmu, jāatzīmē vismaz viena konkrēta nedēļas diena. Visus šos parametrus vēlāk var rediģēt, un pēc saglabāšanas automātiski atjaunojas pēdējo izmaiņu laiks.

Detaļu apskate: Katram ieradumam ir pieejams detalizēts skats ar pamatinformāciju, statusu, izveides un rediģēšanas laiku, kā arī norādi par to, vai uzdevums ir jāizpilda šodien un vai tas jau ir izdarīts.

Izpildes uzskaite un grafika validācija: Ieradumu var atzīmēt kā izpildītu konkrētā datumā, un šie dati veido izpildes vēsturi. Sistēma pārbauda atbilstību grafikam — piemēram, ja ieradums ieplānots tikai pirmdienās un trešdienās, to nebūs iespējams atzīmēt kā izpildītu otrdienā.

Arhivēšana: Neaktuālus ieradumus var pārvietot uz arhīvu. Tie pazūd no ikdienas aktīvo uzdevumu saraksta, taču paliek datubāzē un jebkurā brīdī ir atjaunojami.

## Klientu lietotnes un bezsaistes režīms
Gan Web, gan MAUI klients nodrošina vienādu pamatfunkcionalitāti: reģistrāciju, pieslēgšanos ar sesijas saglabāšanu, aktīvo un arhivēto ieradumu pārvaldību, izpildes atzīmēšanu un sinhronizāciju ar serveri. Atšķiras tikai lokālās glabāšanas mehānismi katrā platformā.

### Blazor Web lietotne
Web saskarne galvenajā lapā attēlo pieslēgtā lietotāja vārdu un liedz neautentificētiem apmeklētājiem atvērt pārvaldības skatus. Autentifikācijas dati un JWT marķieris tiek glabāti pārlūkprogrammas localStorage, savukārt paši ieradumi un vēl nenosūtīto izmaiņu rinda — pārlūkprogrammas IndexedDB datubāzē.

Ja iepriekš saglabātais JWT marķieris joprojām ir derīgs, lietotni var atvērt un izmantot arī bez interneta vai API savienojuma. Visi IndexedDB ieraksti tiek filtrēti pēc lietotāja ID, tāpēc vienā pārlūkprogrammā strādājošu dažādu lietotāju dati nepārklājas un sinhronizācijas laikā netiek pārrakstīti.

## .NET MAUI lietotne (Windows)
Darbvirsmas klients ir konfigurēts darbam ar Windows Machine mērķi (demonstrācijai nav nepieciešama fiziska Android vai iOS ierīce). Sesijas informāciju — JWT marķieri, tā derīguma termiņu, lietotāja ID un lietotājvārdu — lietotne glabā šifrētā veidā, izmantojot SecureStorage. Pārstartējot programmu, derīga sesija tiek atjaunota automātiski, bet beigušās sesijas gadījumā lietotājs tiek novirzīts uz pieslēgšanās skatu.

## Lokālie ieradumi un gaidošās izmaiņas tiek saglabātas atsevišķos JSON failos katram lietotājam:

ieradumi_<lietotaja-id>.json

pendingchanges_<lietotaja-id>.json

Šāda failu dalīšana novērš situāciju, ka viena lietotāja lokālie dati kļūst redzami citam kontam tajā pašā datorā.

## Datu sinhronizācijas mehānisms
Abos klientos ir iebūvēts vienots sinhronizācijas algoritms darbībai nestabila savienojuma apstākļos.

Kad API nav sasniedzams, lietotāja darbība (izveide, rediģēšana, izpildes atzīme, arhivēšana vai atjaunošana) tiek nekavējoties piemērota lokālajiem datiem un pievienota gaidošo izmaiņu rindai. Tiklīdz savienojums ar serveri atjaunojas, sinhronizācijas serviss veic šādas darbības:

Sakārto gaidošās izmaiņas hronoloģiskā secībā pēc to izveides laika.

Secīgi nosūta tās uz API un dzēš veiksmīgi apstrādātos ierakstus no rindas.

Lejupielādē aktuālo datu stāvokli no servera un atjaunina lokālo kešatmiņu.

Izmantojot vienu un to pašu kontu gan pārlūkprogrammā, gan Windows lietotnē, abi klienti strādā ar kopīgu servera datubāzi.

## Arhitektūra un datubāze
Servera puse ir veidota ar ASP.NET Core Web API, un dati tiek glabāti SQL Server LocalDB instancē (localdb)\MSSQLLocalDB datubāzē ar nosaukumu IeradumuParvaldnieksDb. Datubāzes shēmas pārvaldībai tiek izmantots Entity Framework Core — palaižot API projektu, visas nepieciešamās migrācijas izpildās automātiski, tāpēc manuāla komandas Update-Database palaišana nav nepieciešama.

IeradumuParvaldnieks
├── IeradumuParvaldnieksKlases         # Domēna modeļi un pamata biznesa loģika
├── IeradumuParvaldnieksDataModels     # DTO modeļi datu apmaiņai starp slāņiem
├── IeradumuParvaldnieksApplication    # Lietojumprogrammas servisi
├── IeradumuParvaldnieksInfrastructure # EF Core DbContext, repozitoriji un migrācijas
├── IeradumuParvaldnieksAPI            # ASP.NET Core Web API kontrolieri un JWT konfigurācija
├── IeradumuParvaldnieksWeb            # Blazor Web klienta lietotne
├── IeradumuParvaldnieksMAUI           # .NET MAUI Windows klienta lietotne
└── IeradumuParvaldnieksTestData       # Sākotnējie testa dati

## Datu plūsmas shēmas
### Autentifikācija:

Lietotājs (Web vai MAUI)
   │
   ▼  POST /api/auth/login
ASP.NET Core API ──► Pārbauda lietotājvārdu un paroles hash ──► Izveido JWT
   │
   ▼  Klients saglabā tokenu (localStorage / SecureStorage)
Turpmākie pieprasījumi: Authorization: Bearer <JWT>
   │
   ▼
API nolasa lietotāja ID no JWT ──► Atgriež tikai šī lietotāja datus

### Datu apstrāde klientos:

[Blazor Web]                               [NET MAUI]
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
                 
## Izmantotās tehnoloģijas

Platforma un valodas: .NET 10, C#, XAML, JavaScript, JSON.

Serveris un dati: ASP.NET Core Web API, Entity Framework Core, SQL Server LocalDB.

Klienti un lokālā krātuve: Blazor, .NET MAUI, IndexedDB, SecureStorage.

Drošība un komunikācija: HTTP/REST, JWT autentifikācija, PasswordHasher.

## Projekta palaišana un lietošana
Lai darbinātu risinājumu lokāli, nepieciešama Windows vide, SQL Server LocalDB un Visual Studio ar instalētu .NET 10 un .NET MAUI darba slodzi (workload).

Solution ir konfigurēts vairāku projektu vienlaicīgai palaišanai (Multiple Startup Projects): IeradumuParvaldnieksAPI, IeradumuParvaldnieksWeb un IeradumuParvaldnieksMAUI. Izstrādes vidē API darbojas adresē http://localhost:5118/, uz kuru pēc noklusējuma ir konfigurēti abi klienti.

## Tipisks lietošanas scenārijs:

1. Palaiž API un izvēlēto klienta lietotni.

2. Reģistrācijas skatā izveido kontu (piemēram, lietotajs1) un pieslēdzas sistēmai.

3. Izveido jaunu ieradumu (piemēram, "Sporta zāle"), norāda atkārtošanās grafiku un atzīmē izpildi.

4. Nepieciešamības gadījumā ieradumu rediģē, pārvieto uz arhīvu vai atjauno no tā.

5. Izrakstās no sistēmas. Ja izveido otru kontu (lietotajs2), ieradums "Sporta zāle" tam nebūs redzams, rediģējams vai pieejams caur API.
