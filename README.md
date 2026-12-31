# Personal Cybersecurity Academy

Persoonlijk leertraject van .NET developer naar Application Security / DevSecOps / Cloud Security Engineer (Azure), met Microsoft-certificeringen als ruggengraat.

**Status:** De app is klaar tot en met fase 4 (dashboard, catalogus, quizzen, labs, code-opdrachten, skill tree, logging). Het **leerplan is op 2026-12-31 volledig herwerkt** na een audit: 177 sessies over ongeveer 24 maanden, met volledige dekking van de officiële examendoelstellingen.
**Laatst bijgewerkt:** 2026-12-31

## Waar staat wat

| Bestand | Doel |
|---|---|
| `docs/01-analyse-architectuur.md` | Vereisten, architectuurvoorstel, domeinmodel, integratiematrix per platform |
| `docs/02-implementatieplan.md` | Fase 2 t/m 6 in kleine, testbare stappen |
| `docs/leertraject.md` | De fasen, de volgorde en waarom; planning van ongeveer 24 maanden bij 5 u/week |
| `docs/exam-mapping.md` | Officiële examendoelstellingen per examen, gekoppeld aan sessies |
| `docs/labs-en-licenties.md` | Welke testomgeving je wanneer nodig hebt, wat geld kost en welk alternatief er is |
| `docs/kwaliteitscontrole.md` | Controle van het herwerkte plan en de resterende aandachtspunten |
| `docs/wijzigingen-herwerking.md` | Wat er is veranderd tegenover het oorspronkelijke plan, en waarom |
| `docs/audit-leerplan-2026-12-31.md` | De audit die tot de herwerking leidde |
| `docs/certificeringen.md` | Actuele Microsoft-examens, volgorde, status |
| `docs/beslissingen/` | Genomen beslissingen (Blazor, .NET 10, SQLite, enz.) |
| `docs/aandachtspunten.md` | Dingen die we niet mogen vergeten: werkcode, betaalde cursussen, examens inplannen |
| `agenda.md` | Alle studiesessies: wat te doen per sessie. Jij plant zelf en vult datums in |
| `logboek/` | Wat je wanneer deed (per maand) |
| `resultaten/` | Scores van quizzen, labs, proefexamens |
| `werkpunten.md` | Zwakke punten en wat je eraan doet |
| `src/`, `tests/` | Code van de Academy (.NET 10, Blazor) en tests |
| `.github/workflows/ci.yml` | Bouwt, test en scant op kwetsbare pakketten bij elke push |

## Begin hier

1. Lees `docs/leertraject.md` voor de grote lijn en de onderbouwing van de volgorde.
2. Lees `docs/labs-en-licenties.md` **voor je aan M4 begint**: daar staat welke testomgeving je nodig hebt en wat geld kost.
3. Start met S01 in `agenda.md`.

## Werkwijze

1. Je doet een sessie uit `agenda.md` en vult de datum in.
2. Je zegt mij kort wat je deed en hoe het ging ("S07 klaar, 3/5 SQLi-labs, UNION-aanvallen nog moeilijk").
3. Ik werk logboek, resultaten, werkpunten en agenda bij en pas de volgende sessies aan als nodig.
4. Bij elke sessie-update controleer ik `docs/aandachtspunten.md` en meld ik als een 🔔-moment aan de beurt is. Dat is er in twee soorten: **Signaal** (er is een beslissing te nemen) en **Bijwerken** (het plan moet aangevuld worden met de actuele studiegids en met inhoud in de app). De volledige lijst staat in `docs/aandachtspunten.md`.

## Afspraken

De werkafspraken (onder andere: na elke sessie stelt Claude de vragen via een formulier) staan in [docs/afspraken.md](docs/afspraken.md).

## Regels

- Offensieve oefeningen alleen in labs van de platformen of in een lokale, geïsoleerde testomgeving.
- Geen auteursrechtelijk beschermde cursusinhoud kopiëren: alleen links, eigen samenvattingen en eigen oefeningen.
- Interne badges en platformcertificaten zijn nooit officiële Microsoft-certificaten.

## De Academy starten (lokaal)

Vereist: .NET 10 SDK.

```
git pull
dotnet run --project src/CyberAcademy.Web --launch-profile http
```

Open daarna http://localhost:5080. De database (`academy.db`, SQLite) wordt naast de uitvoering aangemaakt en staat niet in Git.
Verwijder `academy.db` als het schema in een nieuwe versie verandert; migraties volgen zodra het schema stabiel is.

Tests: `dotnet test CyberAcademy.slnx`.

## Wat de MVP kan (fase 3)

- **Dashboard** met level, XP, weekstreak, voortgang per module, skills, certificeringsvoortgang, recente prestaties, aanbevolen stap en weekdoel.
- **Catalogus** van externe opleidingen met filter, link naar de originele site en handmatige voortgang (Start, Markeer als voltooid).
- **Oefeningen**: drie quizzen (Fundamentals, Web security, Secure C#). Antwoorden en uitleg zie je pas na het insturen.
- **Agenda**: alleen-lezen weergave van `agenda.md`.
- **XP**: gevalideerd werk (quiz) telt volledig, handmatig afgevinkte externe cursussen leveren 25%. XP wordt afgeleid van de voortgang, dus terugzetten kost XP en afvinken herhalen levert niets op.

## Labs en hints (fase 4, eerste deel)

- **VulnerableShop** (`labs/VulnerableShop`): een bewust kwetsbare webwinkel voor lokale oefening, met twee SQL-injectielabs. Alleen bereikbaar via `127.0.0.1`, draait in Docker met beperkte rechten en een in-memory database. Start en regels: `labs/VulnerableShop/README.md`.
- **Challenge-pagina** (menu Oefeningen, kaart "Lab"): scenario, opdracht, hints en vlag insturen. De catalogus bevat alleen de hash van de vlag.
- **Hints**: ze gaan van vaag naar concreet en kosten 10% van de XP per hint (maximaal 50%). Na voltooiing zijn hints gratis.
- Start de testapp met `docker compose -f labs/VulnerableShop/docker-compose.yml up --build` en open http://localhost:8081.

## Code-opdrachten (fase 4.3)

- Map `labs/CodeLabs`: drie kwetsbare C#-fragmenten (SQL injection, wachtwoordopslag, path traversal). Jij herstelt de code in je eigen IDE.
- Controle met `dotnet test` in `labs/CodeLabs`: rode tests betekenen dat de kwetsbaarheid er nog is. Als alles groen is, staat je vlag in `labs/CodeLabs/vlaggen/` en dien je die in via de Academy (Oefeningen).
- `dotnet test CyberAcademy.slnx` draait deze opdrachten bewust **niet** mee, zodat die gewone testrun groen blijft. Uitleg staat in `labs/CodeLabs/README.md`.

## Skill tree (fase 4.5)

- Pagina **Skills**: skills in niveaus, met voorkennis. Het is adviserend: niets wordt geblokkeerd.
- Per skill geef je zelf aan hoe goed je hem kent (nog niets, basis, redelijk, sterk). Het dashboard gebruikt dat voor de aanbeveling: binnen de eerste module met openstaande stappen kiest het de stap bij de skill die je het laagst inschatte en waarvan de voorkennis in orde is.
- Je bestaande `academy.db` hoeft niet verwijderd te worden: de nieuwe tabel voor de zelfbeoordeling wordt bij het starten automatisch aangemaakt.

## Quizzen

Zes eigen quizzen: Fundamentals, Fundamentals 2, Web Application Security, Web Application Security 2, Secure C# en Secure C# 2. Alle vragen zijn zelf geschreven.

## Logging

- De app logt met Serilog naar de console en naar `logs/academy-<datum>.log`, **één bestand per dag**. De map `logs/` staat naast de plek waar je `dotnet run` start en staat in `.gitignore`.
- Er worden maximaal **25 logbestanden** bewaard. Serilog verwijdert het oudste bestand automatisch zodra er een 26e bijkomt; je hoeft zelf niets op te ruimen.
- Het logniveau stel je in via `src/CyberAcademy.Web/appsettings.json` (sectie `Serilog`). Bestandsnaam, dagritme en het maximum van 25 bestanden staan in `src/CyberAcademy.Web/LoggingDefaults.cs`; een andere map kan via de instelling `Academy:LogPath`.
- Vlaggen, quizantwoorden en andere ingevoerde antwoorden worden niet gelogd, alleen of een poging goed of fout was.
- Bij een fout: kijk eerst in het nieuwste bestand en zoek naar `[ERR]` of `[FTL]`.

## Bekende beperkingen

- De knoppen en de quiz zijn nog niet in een echte browser getest: de CI test de pagina's en services, maar niet het klikken. Meld wat niet werkt.
- Labs en code-opdrachten zijn er nu voor SQL injection (twee labs) en secure coding in C# (drie opdrachten). Meer volgt in fase 6.
- De vlaggen van de labs staan in de broncode van de testapp (de tests hebben ze nodig). Het werkt op eerlijkheid: lees die code pas na de challenge.
- Schema via `EnsureCreated`, geen migraties.
- Duur van externe cursussen is een eigen schatting.
- Microsoft Learn Catalog API-koppeling en examensimulaties: fase 5.
