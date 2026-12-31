# Wat er is veranderd in de herwerking

**Datum:** 2026-12-31. Aanleiding: de audit in `docs/audit-leerplan-2026-12-31.md`.

## In één oogopslag

| | Oud plan | Nieuw plan |
|---|---|---|
| Sessies | 93 | 177 |
| Studie-uren | 232 | 442 |
| Doorlooptijd | 47 weken (11 maanden) | 103 weken (ongeveer 24 maanden) |
| Modules | 10 | 12 |
| Consolidatieweken | 0 (wel beloofd, niet ingepland) | elke 7e week |
| Reserve na een examen | geen | 3 sessies (S90, S130, S170) |
| Studietijd SC-900 | 7,5 uur | 30 uur |
| Studietijd AZ-104 | 30 uur | 42,5 uur plus 30 uur Azure-fundament vooraf |
| Studietijd SC-300 | 25 uur | 72,5 uur plus 15 uur KQL vooraf |
| Studietijd SC-500 | 30 uur | 62,5 uur |
| Documenten over labs en kosten | geen | `docs/labs-en-licenties.md` |
| Koppeling met examendoelstellingen | geen | `docs/exam-mapping.md` |

## Per auditpunt: wat is ermee gedaan

### Kritieke punten

| Auditpunt | Oplossing |
|---|---|
| Microsoft 365 ontbrak volledig | Nieuwe module M4 (S43-S56) met een eigen tenant, Defender XDR (S51) en Purview in drie sessies (S52-S54). M365 komt daarna terug in S117, S118, S157 en S158. |
| SC-300 miste Global Secure Access | S112 en S113 |
| SC-300 miste Defender for Cloud Apps | S117 en S118 |
| SC-500 miste Security Copilot | S165 |
| SC-500 gaf AI-security één sessie zonder lab | Drie volle sessies met labs: S157, S158, S159 |
| Geen tenantstrategie, geen labbudget | `docs/labs-en-licenties.md`, plus S43 (tenantroute kiezen) en S58 (budget en alarm). Kostenmarkering bij elke sessie in de agenda. |
| KQL stond ná SC-300 | Eigen module M7 (S91-S96) vóór M8 |
| PowerShell werd nooit geleerd | S60 (PowerShell) en S61 (Az en Microsoft Graph PowerShell), beide vóór AZ-104 en SC-300. Toegepast in S100. |
| AD DS ontbrak | S07, met dezelfde VM die in S105 en S106 terugkomt voor hybride identiteit |
| AZ-104 was onderbemeten | M5 (12 sessies Azure-fundament) plus M6 (22 sessies), samen 85 uur in plaats van 30 |

### Belangrijke punten

| Auditpunt | Oplossing |
|---|---|
| SC-900 was scheef verdeeld (S13 dekte 55-65% van het examen) | Nu 10 inhoudelijke sessies verdeeld 1 / 3 / 4 / 3, volgens de wegingen |
| Oefenexamens niet gegarandeerd voor SC-500 | Vastgelegd in `docs/certificeringen.md` dat het officiële oefenexamen er op 2026-12-31 nog niet was, met een controlemoment in S141 en S167 |
| SC-300-update niet verwerkt | De update van 2026-10-28 is doorgevoerd en de nieuwe update van **2027-01-26** staat nu genoteerd, met een controle in S128 |
| Vier echte dubbels | SQLi-preventie: aanval in S14-S17, verdediging in S32. XSS en CSRF: aanval in S18-S20, verdediging gebundeld in S36. Wachtwoordopslag: S08 (crypto-begrip) en S33 (implementatie). Afhankelijkheden: S38 en S132 zijn nu expliciet basis en verdieping. |
| Lichtere weken beloofd maar niet ingepland | Elke zevende week is nu echt een consolidatieweek, verwerkt in de weeknummering |
| Examens stonden op een vast sessienummer | Overal vastgelegd dat je boekt op score, niet op sessienummer |
| Geen herhaling over de lange termijn | Consolidatieweken, consolidatiesessies per module, en expliciete terugkoppeling (S68 herhaalt M1 en M3, S126 en S164 zijn samenhangende labs) |
| Geen hernieuwing gepland | S176 |

### Optionele punten

| Auditpunt | Oplossing |
|---|---|
| S41, S91 en S92 uit het oude plan waren zwak of leeg | De lege boss-sessie is vervangen door S140 (consolidatie met inhoud). De vergelijking Azure DevOps versus GitHub Actions is geschrapt. De herhaalsessie is vervangen door S42, dat de opdrachten zonder hints combineert met de quizzen. |
| Threat modeling kwam pas in de eindopdracht | Nu in S10 (basis), S41 (op je eigen app) en S171 (capstone) |
| M2 inkorten als certificaten voorrang krijgen | Niet gedaan, op jouw instructie. Wel staat in `docs/leertraject.md` precies welke sessies je kunt schrappen als je sneller wilt. |

## Wat er is toegevoegd dat niet in de audit stond

- **Web security uitgebreid** met SSRF, bestandsupload, path traversal, command injection, onveilige deserialisatie en race conditions (S23, S24, S28). Het oude plan behandelde die niet, terwijl ze in de OWASP Top 10 staan.
- **Logging en detectie vanuit de ontwikkelaar** (S39), inclusief log injection en wat je nooit logt.
- **Toeleveringsketen** (S136): provenance, ondertekende builds en afhankelijkheidsbeleid.
- **Capstone uitgebreid** van één naar vijf sessies, met detectie in Sentinel voor je eigen applicatie (S174).
- **Kostenmarkering per sessie** in de agenda: gratis, kosten mogelijk, of proeftenant nodig.

## Wat bewust niet is veranderd

- **De documentstructuur.** Dezelfde bestanden, dezelfde kolommen in `agenda.md`, dezelfde manier van loggen en werkpunten bijhouden. De Academy-app blijft de agenda inlezen zoals ze dat deed.
- **Module 2 en 3 in volle omvang.** Dat is de reden waarom je hieraan begon, en het is wat je dagelijkse werk verandert.
- **De regel dat werkcode voorlopig niet bekeken wordt.**
- **Gratis starten**, met de werkgever die examens en resources betaalt.
- **Het onderscheid tussen interne badges, platformcertificaten en officiële certificeringen.**
