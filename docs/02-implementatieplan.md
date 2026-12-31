# Fase 2: Implementatieplan

**Status:** fase 3 en fase 4 zijn klaar (2026-12-31). Het leerplan zelf is op 2026-12-31 herwerkt; zie `docs/leertraject.md`, `docs/exam-mapping.md` en `docs/wijzigingen-herwerking.md`. Fase 5 (certificeringstrajecten in de app) volgt; tot dan is `agenda.md` leidend voor de inhoud van de nieuwe modules.

Uitgangspunt: kleine stappen die elk apart te testen zijn. Het leertraject start **niet** pas als de app klaar is: de agenda en Markdown-bestanden werken vanaf dag 1.

## Fase 3: MVP (dashboard, modules, XP, opdrachten)

Beslist: Blazor Web App, .NET 10, SQLite, geen login, code in `src/`. Omdat je Angular/TypeScript kent, leg ik Blazor-concepten (componenten, render modes, DI) kort uit bij het bouwen.

| Stap | Opleveren | Test |
|---|---|---|
| 3.1 | Solution-skelet, projecten, logging, foutafhandeling, CI-build | Build + lege test slaagt |
| 3.2 | Domeinmodel + EF Core + migraties + seed uit YAML | Unit- en integratietest: seed laadt |
| 3.3 | Catalogus-pagina: externe opleidingen met platform, niveau, duur, URL, certificering, status | UI-test, link opent in nieuw tabblad |
| 3.4 | Handmatige voortgang ("Markeer als voltooid"), notities, datum | Integratietest |
| 3.5 | XP-engine + levels + streak per week | Unit-tests op regels (ook rand- en misbruikgevallen) |
| 3.6 | Quizmodule (meerkeuze, uitleg pas na antwoord) | Unit-tests |
| 3.7 | Dashboard: level, XP, volgend level, voortgang per module, aanbevolen stap | Visuele controle + integratietest |
| 3.8 | Agenda-weergave van sessies met planning | Integratietest |
| 3.9 | Import van het logboek/resultaten uit Markdown | **Nog niet gebouwd**: uitgesteld naar fase 4 |

Gebouwd in fase 3: 3.1 t/m 3.8. Bij 3.8 is de agenda alleen-lezen; plannen blijft in `agenda.md`. Het schema gebruikt `EnsureCreated`; migraties volgen zodra het schema stabiel is.

## Fase 4: Eerste modules en labs

- 4.1 Content voor M1 en M2 (quizzen, eigen oefeningen). **Klaar**: twee extra quizzen (Fundamentals 2, Web Application Security 2) en twee SQLi-labs.
- 4.2 `VulnerableShop` in Docker (localhost-only), met eerste SQLi-challenge en vlag-validatie. **Klaar**: twee labs (verborgen producten, UNION), CI start de container en voert beide aanvallen uit.
- 4.3 Kwetsbare C#-fragmenten + validatie via unit tests. **Klaar**: drie opdrachten in `labs/CodeLabs`; CI bewijst dat de kwetsbare variant rood en de oplossing groen is.
- 4.4 Hints in stappen, XP-aftrek per hint. **Klaar**: hints per challenge, 10% XP-aftrek per hint (maximaal 50%).
- 4.5 Skill tree en `SkillAssessment`, regelgebaseerde aanbevelingen. **Klaar**.
- 4.6 Content M3. **Klaar**: code-opdrachten en quiz Secure C# 2.

## Fase 5: Microsoft-certificeringstrajecten

- 5.1 Roadmap-pagina (SC-900, SC-300, SC-500, optioneel SC-200/AZ-104) met scheiding tussen interne badges, platformbewijs en officiële certificering.
- 5.2 Integratie met de Microsoft Learn Catalog API (cache, vernieuwen, fouten afhandelen), met controle op afgeschafte of gewijzigde examens.
- 5.3 Examensimulaties met eigen vragen per skills-measured-domein.
- 5.4 Content voor SC-900, SC-300, SC-500.

## Fase 6: Geavanceerd

- Geavanceerde labs (JWT-fout, RBAC-misconfiguratie, detectie van verdachte aanmeldingen in KQL-oefendata, pipeline-beveiliging).
- AI Learning Coach achter `ILearningCoach`.
- Optioneel Entra ID-login, Azure-deployment van de hoofdapp (nooit van de lab-app).

## Teststrategie

- Unit-tests voor XP, levels, streaks, aanbevelingen, validatoren.
- Integratietests met `WebApplicationFactory` en een SQLite-in-memory database.
- Content-validatietest: elke YAML-stap verwijst naar bestaande skills; elke externe URL is syntactisch geldig (geen netwerkcontrole in tests).
- Security-controles op de app zelf: `dotnet list package --vulnerable` in CI, antiforgery, geen secrets in repo.

## Documentatie tijdens het bouwen

Elke fase eindigt met: bijgewerkte README, een kort beslissingsrecord per grote keuze in `docs/beslissingen/`, een regel in het logboek en een lijst bekende beperkingen.
