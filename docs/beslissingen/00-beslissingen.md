# Beslissingen

Genomen op 2026-12-02 na jouw antwoorden. Wijzigen kan altijd; zeg het en ik pas dit bestand en de plannen aan.

| # | Vraag | Besluit | Gevolg |
|---|---|---|---|
| B1 | Frontend | **Blazor Web App** (jij kent Angular/TypeScript en wilt Blazor erbij leren) | Ik leg Blazor-concepten kort uit bij het bouwen, met verwijzingen naar Angular-equivalenten waar dat helpt |
| B2 | .NET-versie | **.NET 10 (LTS)** | Solution target `net10.0` |
| B3 | Database | **SQLite** lokaal via EF Core | Later Azure SQL mogelijk via provider-wissel |
| B4 | Authenticatie | **Geen login** in de MVP | Entra ID later; `IUserContext`-abstractie blijft |
| B5 | Azure-basis | **Je hebt amper Azure-kennis**: Azure-fundament (AZ-900-basis + AZ-104) wordt een eigen blok vóór SC-300 en SC-500 | +15 sessies; SC-500 blok ingekort omdat AZ-104 de basis dekt |
| B6 | Examenkosten | **Werkgever betaalt examens én eventuele resources** | Betaalde oefenexamens en cursussen zijn bespreekbaar; zie `docs/aandachtspunten.md` |
| B7 | Gratis of betaald | **Gratis starten**, later evalueren | Evaluatiemoment na module 1 (S10), zie aandachtspunten |
| B8 | Code-locatie | **`src/`** in deze map | Lokale Git-repo vanaf fase 3 |
| B9 | Werkcode reviewen | **Nee, momenteel niet**. Alleen lesmateriaal en simulaties | S40 is vervangen door review van kwetsbare voorbeeldcode. Signaalmoment staat in aandachtspunten |

## Gerelateerd

.NET 8 en .NET 9 zijn sinds 2026-11-10 niet meer ondersteund. Dat staat als eerste werkpunt in `werkpunten.md`: je kunt het navragen zonder code te bekijken.

## Aanvullende technische keuzes in fase 3

| Keuze | Besluit | Reden |
|---|---|---|
| Bouwen en testen | Via GitHub Actions in repo `diegoCouw/cybersecurity` | Deze omgeving heeft geen toegang tot .NET en NuGet |
| Content | YAML ingebed in de Infrastructure-assembly (`catalog.yaml`, `quizzes.yaml`) | Deterministisch laden, ook in tests |
| Schema | `EnsureCreated`, nog geen migraties | Schema is nog in beweging |
| XP | Afgeleid van voortgang, niet als aparte events | Voorkomt XP-farming door statuswissels |
| Handmatige XP | 25% van een gevalideerde stap | Afvinken mag nooit meer lonen dan doen |
| Streak | Per week, niet per dag | Past bij 5 uur studietijd per week |
| Agenda | `agenda.md` blijft de bron, app leest alleen | Eén bron van waarheid |
| Pakketversies | Exact gepind, Dependabot wekelijks | Voorspelbare builds |

## Technische keuzes in fase 4 (eerste deel)

| Keuze | Besluit | Reden |
|---|---|---|
| Plaats van labs | Aparte map `labs/` met eigen project, los van de hoofdapp | De kwetsbare code mag nooit in `src/` of in een deployment van de Academy terechtkomen |
| Isolatie | Docker, poort alleen op `127.0.0.1`, `read_only`, `cap_drop: ALL`, `no-new-privileges`, in-memory database met `PRAGMA query_only` | Een geslaagde injectie kan niets wijzigen en de app is niet vanaf het netwerk bereikbaar |
| Extra vangnet | Lab-app weigert elke aanvraag met een andere Host-header dan localhost of 127.0.0.1 | Tegen per ongeluk delen en DNS-rebinding |
| Vlaggen | Alleen als SHA-256-hash in de catalogus; vergelijking met vaste tijd; formaat `CYBER{...}` | De catalogus verklapt niets; vlaggen staan wel in de lab-broncode (eerlijk spelen) |
| Challenge-URL | Validatie dat `labUrl` alleen naar localhost of 127.0.0.1 wijst | Voorkomt dat de catalogus ooit naar een extern kwetsbaar systeem wijst |
| Hints | Opgeslagen als `HintsUsed` in de voortgang; na voltooiing gratis | XP blijft afgeleid van de status en kan niet worden afgetapt |
| Verificatie | CI start de container en voert beide aanvallen uit, controleert poortbinding en Host-weigering | Ik kan Docker hier niet zelf draaien; CI bewijst dat het werkt |

## Technische keuzes in fase 4 (tweede deel)

| Keuze | Besluit | Reden |
|---|---|---|
| Code-opdrachten | Aparte solution `labs/CodeLabs` met `Exercise/` (kwetsbaar) en `Solution/` (referentie), gekozen via `LabVariant` | De gewone testrun blijft groen en je werkt in je eigen IDE met de tools die je kent |
| Bewijs in CI | Solution moet groen zijn, de beveiligingstests moeten op Exercise allemaal falen, de basistests moeten slagen | Een opdracht die al groen is of niets controleert, valt meteen op |
| Vlag bij code-opdrachten | Tests schrijven de vlag naar `labs/CodeLabs/vlaggen/` zodra de beveiligingstests slagen | Zelfde challenge-pagina en hints als bij de labs |
| Skill-voorkennis | In de YAML (`requires`), niet in de database | De graaf is inhoud, geen gebruikersdata; geen schemawijziging nodig |
| Voorkennis | Adviserend: niets wordt geblokkeerd | Jij kent soms al iets; geforceerd slot zou frustreren |
| Zelfbeoordeling | Nieuwe tabel `SkillAssessments`, aangemaakt met `CREATE TABLE IF NOT EXISTS` bij het starten | Bestaande `academy.db` blijft werken zonder verwijderen; migraties blijven een werkpunt |
| Aanbevelingen | Regelgebaseerd: afmaken wat bezig is, dan de eerste open module, daarbinnen laagste zelfbeoordeling en voorkennis in orde | Voorspelbaar en uitlegbaar, geen AI nodig |
| Mastery | Aandeel van het XP-gewicht van afgeronde stappen per skill; 80% telt als beheerst, 50% ontgrendelt vervolgskills | Grote onderdelen wegen zwaarder dan kleine |
