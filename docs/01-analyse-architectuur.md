# Fase 1: Analyse en architectuurvoorstel

**Status:** beslissingen B1 t/m B9 zijn genomen (zie `docs/beslissingen/00-beslissingen.md`). Fase 1 wacht nog op jouw eindgoedkeuring van dit document. **Datum:** 2026-12-02.

## 1. Wat dit project is

Geen nieuw TryHackMe. Een persoonlijke **hub** bovenop bestaande platformen (TryHackMe, HTB Academy, PortSwigger, Microsoft Learn) met vier rollen:

1. **Planner**: sessies per module, jij plant zelf.
2. **Voortgangstracker**: extern (handmatig of via officiële bronnen) en intern.
3. **Gamificationlaag**: XP, levels, skill tree, streaks, boss battles.
4. **Aanbevelingsmotor**: bepaalt de beste volgende stap op basis van je zwakke punten.

Zelf gebouwd wordt alleen wat de platformen niet bieden: quizzen, C#-oefeningen (kwetsbare code herkennen en herstellen), een lokale kwetsbare testapp, en examensimulaties voor de Microsoft-certificeringen (eigen vragen, geen examenvragen overnemen).

## 2. Integratiematrix per platform

Gebaseerd op onderzoek van 2026-12-02. "Niet gevonden" betekent: ik vond geen officiële publieke API, niet dat ze bewezen niet bestaat.

| Platform | Catalogus | Persoonlijke voortgang | Gekozen aanpak |
|---|---|---|---|
| Microsoft Learn | **Officiële Catalog API**, publiek, zonder login: modules, learning paths, exams, certifications met titel, duur, niveau en URL | Geen publieke per-gebruiker API gevonden. Wel een deelbare transcript-link in je Learn-profiel | Catalogus via API (cache, onder Microsoft API Terms of Use). Voortgang handmatig + optioneel transcript-link opslaan als bewijs |
| TryHackMe | Niet gevonden (alleen een enterprise-API voor bedrijfsaccounts met seats) | Niet gevonden | Handmatige catalogus (eigen YAML) + deep links + handmatige voortgang + link naar publiek profiel |
| HTB Academy | Niet gevonden | Niet gevonden. Badges verschijnen op je publieke profiel | Handmatige catalogus + deep links + handmatige voortgang + badge-URL registreren |
| PortSwigger Web Security Academy | Niet gevonden. Learning paths en labs zijn publieke pagina's | Dashboard op de site. Vanaf 2026-11-17 synchroniseert de voortgang ook in Burp Suite (voor Burp, niet voor derden) | Handmatige catalogus + deep links + handmatige voortgang |

Gevolgen:
- **Geen scraping en geen onofficiële endpoints.** De voorwaarden van TryHackMe verbieden kopiëren en aggregeren van inhoud zonder toestemming; er zijn onofficiële endpoints, maar die zijn niet gedocumenteerd of toegestaan, en breken zonder verwittiging.
- Eén abstractie `IExternalProgressProvider` met vier implementaties: `OfficialApi`, `DeepLinkOnly`, `Manual`, `CertificateRegistration`. Komt er later een officiële API, dan vervang je één provider.

## 3. Architectuur (besluiten B1 t/m B4: Blazor, .NET 10, SQLite, geen login)

**Modulaire monoliet**, één solution, lokaal draaibaar zonder Docker (behalve de labs):

```
CyberAcademy.sln
├── src/
│   ├── CyberAcademy.Web            Blazor Web App (UI, dashboard, DI-opstart)
│   ├── CyberAcademy.Domain         Entiteiten en regels, geen dependencies
│   ├── CyberAcademy.Application    Use cases: XP, aanbevelingen, planning, validatie
│   ├── CyberAcademy.Infrastructure EF Core, content-import, Learn Catalog-client
│   └── CyberAcademy.Content        YAML/JSON: modules, cursussen, quizzen, opdrachten
├── labs/
│   └── VulnerableShop              Bewust kwetsbare ASP.NET Core-app, Docker, alleen localhost
└── tests/
    ├── CyberAcademy.UnitTests
    └── CyberAcademy.IntegrationTests
```

| Keuze | Voorstel | Alternatief | Reden |
|---|---|---|---|
| B1 Frontend | Blazor Web App (server-interactief) | React + ASP.NET API | Je bent .NET-dev; één taal, minder moving parts |
| B2 .NET-versie | **.NET 10 (LTS)** (besloten) | .NET 11 (STS, uit sinds 2026-11-10) | Meest volwassen tooling |
| B3 Database | EF Core + SQLite lokaal, provider-onafhankelijk | SQL Server (LocalDB) | Nul installatie; Azure SQL later via provider-wissel |
| B4 Auth | Geen login in MVP (single user). Entra ID als latere stap | Direct Entra ID | Eenvoudig starten; wel `IUserContext` abstractie |

Waarom geen microservices: één gebruiker, lokaal, 5 uur per week. Dat zou de bouwtijd opeten zonder leerwinst.

## 4. Domeinmodel (kern)

- `Module` (id, titel, volgorde, doel) bevat geordende `ModuleStep`s.
- `ModuleStep` is een van: `ExternalResource`, `Lesson`, `Quiz`, `Challenge`, `Lab`, `Exam`.
- `ExternalResource` (platform, titel, beschrijving, onderwerp, niveau, duur, URL, bijhorende certificering, providerType).
- `Challenge` (titel, beschrijving, niveau, leerdoelen, voorkennis, instructies, hints[], verwachte oplossing, validatie-type, XP, uitleg).
- `Skill` (bv. "SQL injection", "Entra Conditional Access") met `Prerequisites`; vormt de skill tree. Elke stap levert bewijs voor één of meer skills.
- `UserProgress` (stap, status: NietGestart/Bezig/Voltooid, datum, bron: Handmatig/Gevalideerd, score, notities).
- `XpEvent`, `Achievement`, `Streak`, `CertificationTrack` en `CertificationMilestone`.
- `SkillAssessment`: score per skill, afgeleid uit quizzen en challenges; stuurt de aanbevelingen.

## 5. Content als data

Alle inhoud staat in YAML/JSON-bestanden in `Content/` en wordt bij opstart in de database geladen (seed). Een nieuwe PortSwigger-lab-aanbeveling toevoegen is een bestand bewerken, geen code. Zo kun jij en ik de catalogus bijhouden, en kan het logboek later geïmporteerd worden.

## 6. Interactieve opdrachten en validatie

| Type | Hoe automatisch gevalideerd |
|---|---|
| Multiple choice | Antwoordsleutel; uitleg pas na antwoord |
| Debug kwetsbare C#-code | Je levert een herstelde versie in; unit tests (xUnit) draaien tegen jouw fix en tegen aanvalsinvoer. Uitvoering in een proces met timeout, lokaal |
| Code-analyse | Je markeert regels/kwetsbaarheidstype; vergelijking met sleutel |
| Lokale lab (SQLi e.d.) | Challenge geeft een vlag (token) die je vindt in de kwetsbare app; invoer wordt gecontroleerd |
| Beveilig een API | Testsuite die aanvallen herhaalt tegen jouw versie |
| Externe labs | Handmatig; XP beperkt (zie 7) |
| Boss battle / examen | Combinatie, tijdsbeperkt, geen hints |

Hints komen in stappen (hint 1, 2, 3). De oplossing wordt pas na een poging getoond. Hint-gebruik verlaagt de XP.

## 7. Gamification (voorstel)

- **XP**: gevalideerd werk telt volledig. Een extern handmatig afgevinkte cursus levert **een vaste, lage XP** (bv. 25% van een gevalideerde stap), zodat afvinken niet loont boven echt doen. Optioneel te verhogen als je er een quiz-bewijs aan hangt.
- **Levels** (zoals jouw voorbeeld): 1 Cyber Beginner, 2 Security Explorer, 3 Web Security Analyst, 4 Application Security Developer, 5 DevSecOps Engineer, 6 Cloud Security Specialist, 7 Cybersecurity Expert. XP-drempels in configuratie, af te stellen na MVP.
- **Streaks**: gebaseerd op sessies per week i.p.v. dagen, omdat je 5 u per week studeert. Een dagelijkse streak zou je afstraffen.
- **Dagelijkse challenges** worden **korte micro-oefeningen (10 min)**, optioneel. **Wekelijkse missie** = je geplande sessies voor die week.
- **Boss battles**: einde van elke module, gecombineerd praktisch examen.
- **Leaderboard**: weggelaten (single user).

## 8. Aanbevelingen

Fase 1: regelgebaseerd. Elke `ExternalResource` en `Challenge` heeft skill-tags. Na elke quiz of challenge wordt `SkillAssessment` bijgewerkt. Volgende stap = stap met de laagste skill-score waarvan de voorkennis voldaan is, met voorkeur voor het platform dat past bij het skilltype (web → PortSwigger, networking → TryHackMe, Azure → Microsoft Learn). Later: aansluitpunt `IRecommendationStrategy` voor de AI-coach.

## 9. AI Learning Coach (voorbereid, niet gebouwd)

Interface `ILearningCoach` met `Explain`, `Hint`, `EvaluateAnswer`, `GenerateExercise`, `AnalyzeWeaknesses`, `SimulateExam`. Standaardimplementatie: `NullCoach` (geen AI). Later te vervangen door een implementatie achter Azure AI Foundry of een andere provider. De coach krijgt je niveau (.NET dev, 3 jaar) en skill-scores als context, nooit je credentials.

## 10. Veiligheid van de labs

- `VulnerableShop` draait in Docker, gebonden aan `127.0.0.1`, niet in de solution-startup van de hoofdapp.
- Nooit deployen naar Azure of een netwerk. README met waarschuwing en een CI-check dat het project niet in de deploymentpipeline zit.
- Offensieve oefeningen enkel hier of in de labs van de platformen zelf.
- Geen echte secrets in de kwetsbare app.

## 11. Niet-functioneel

Serilog-logging, centrale foutafhandeling, responsive UI, xUnit voor unit tests, WebApplicationFactory voor integratietests, seed-data, documentatie in `docs/`, secrets via user-secrets (later Key Vault), afhankelijkheidsscan (`dotnet list package --vulnerable`) vanaf de eerste commit. Zo oefen je meteen wat je leert.

## 12. Bewust niet in de MVP

Entra ID, Azure-deployment, AI-coach, automatische sync met externe platformen, mobiele app.
