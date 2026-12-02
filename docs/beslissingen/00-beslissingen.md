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
