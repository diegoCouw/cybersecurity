# Leertraject (ongeveer 24 maanden, 5 uur per week)

**Herwerkt op 2026-12-31** na de audit in `docs/audit-leerplan-2026-12-31.md`. De volledige sessielijst staat in `agenda.md`, de koppeling met de officiële examendoelstellingen in `docs/exam-mapping.md`, en de omgevingen en kosten in `docs/labs-en-licenties.md`.

## Twee doelen, allebei volledig

Het oude plan diende twee doelen half. Dit plan dient ze allebei, en dat kost tijd:

1. **Certificeringen:** SC-900, AZ-104, SC-300 en SC-500, elk met genoeg studietijd en volledige dekking van de officiële leerdoelen.
2. **Praktische vaardigheid:** web security, secure coding in .NET, cloud security, identity security en hands-on testen. Die blokken zijn behouden, niet uitgekleed.

**177 sessies van 2,5 uur, ongeveer 442 uur.** Elke zevende week is een consolidatieweek zonder nieuwe stof. Daarmee loopt het traject over ongeveer **104 weken, zo'n 24 maanden**.

Dat is bewust ruimer dan de 11 maanden van het oude plan. Die 11 maanden waren niet haalbaar: AZ-104 kreeg 30 uur en SC-300 kreeg 25 uur, terwijl je amper Azure kende en nog nooit in een Entra-tenant had gewerkt.

## De fasen

| Fase | Weken | Sessies | Inhoud | Doel |
|---|---|---|---|---|
| M0 Start | 1 | S01-S02 | Accounts, omgeving, Academy en VulnerableShop draaien | Alles werkt |
| M1 Fundamentals | 2-6 | S03-S12 | Netwerk, Linux, Windows, **AD DS**, crypto, TLS, **threat modeling** | Basis om aanvallen én identity te begrijpen |
| M2 Web Application Security | 8-17 | S13-S30 | OWASP, SQLi, XSS, CSRF, auth, access control, **SSRF, upload, deserialisatie, race conditions**, JWT, OAuth, API | Kwetsbaarheden herkennen en uitbuiten |
| M3 Secure Development in .NET | 18-24 | S31-S42 | Secure C#, ASP.NET Core-verdediging, secrets, afhankelijkheden, **logging**, ASVS, **threat model van je eigen app** | Je eigen code kunnen beoordelen |
| M4 Microsoft-ecosysteem en SC-900 | 25-32 | S43-S56 | **M365-tenant**, Entra, Azure-securitydiensten, **Defender XDR**, **Purview**, examen | **Eerste certificering** plus de M365-basis voor alles erna |
| M5 Azure-fundament, CLI en IaC | 33-39 | S57-S68 | Cloudconcepten, **kostenbeheer**, CLI, **PowerShell en Graph PowerShell**, Bicep, RBAC, governance | Azure kunnen bedienen vóór je het beheert |
| M6 AZ-104 | 40-52 | S69-S90 | Alle vijf examendomeinen met labs, twee oefenexamens, examen, reserve | **Certificering** |
| M7 KQL, logging en monitoring | 53-55 | S91-S96 | KQL, Log Analytics, diagnostic settings, workbooks | Voorkennis die SC-300 en SC-500 eisen |
| M8 Identity deep dive en SC-300 | 57-75 | S97-S130 | Entra in de volle breedte: tenant, **hybride identiteit**, auth, CA, ID Protection, **Global Secure Access**, workload identities, **Defender for Cloud Apps**, governance, PIM, examen | **Certificering** |
| M9 DevSecOps en toeleveringsketen | 76-81 | S131-S140 | Actions, OIDC, SAST, SCA, SBOM, DAST, containers, IaC-scanning, provenance | CI/CD beveiligen |
| M10 SC-500 | 82-99 | S141-S170 | Key Vault, governance, opslag, databases, netwerk, compute, **AI-security in drie sessies**, Defender, Sentinel, **Security Copilot**, examen | **Certificering** |
| M11 Capstone en verankering | 100-103 | S171-S177 | Threat model, beveiligde API, pipeline, detectie, rapport, **hernieuwingsplan** | Portfolio en onderhoud |

## Waarom deze volgorde

De audit liet zien dat het oude plan voorkennis ná de examens plaatste die ze nodig hadden. Dat is rechtgezet:

- **AD DS staat in M1 (S07)**, lang vóór SC-300. De studiegids van SC-300 noemt AD DS als verwachte voorkennis, en in M8 bouw je er hybride identiteit bovenop met dezelfde VM.
- **Microsoft 365 staat in M4**, vóór SC-900. Meer dan de helft van dat examen gaat over Defender XDR en Purview, en M365 komt daarna terug in SC-300 en in het AI-deel van SC-500.
- **PowerShell en Graph PowerShell staan in M5 (S60, S61)**, vóór AZ-104 en SC-300. Beide studiegidsen verwachten het.
- **KQL staat in M7**, vóór SC-300 in plaats van erna. SC-300 toetst monitoring met KQL, en SC-500 bouwt er Sentinel-detecties mee.
- **Azure vóór SC-300 en SC-500**, want Microsoft verwacht bij SC-500 praktische ervaring met het beheren van Azure en hybride omgevingen.
- **Web security en secure coding blijven vooraan.** Jouw oorspronkelijke zorg was of je eigen code veilig genoeg is. Dat antwoord krijg je in de eerste zes maanden, niet pas na twee jaar.
- **DevSecOps staat vóór SC-500**, zodat containers, IaC en pipelines al bekend zijn als SC-500 ze vanuit beveiligingsoogpunt behandelt.

## Herhaling en consolidatie

Het oude plan had 34 weken tussen SC-900 en SC-500 zonder één terugblik. Nu:

- **Elke zevende week is een consolidatieweek.** Geen nieuwe stof: herhaal werkpunten, maak quizzen opnieuw, werk je logboek bij.
- **Elke module eindigt met een consolidatiesessie** of een boss-sessie zonder hints.
- **Na elk examen staat een reservesessie** (S90, S130, S170) voor een herkansing of voor gaten dichten. Het oude plan had daar niets voor.
- **M5 begint met een terugblik op M1 en M3** (S68), M8 hergebruikt de AD DS-VM uit S07, en M10 hergebruikt je KQL uit M7.

## Ritme en flexibiliteit

Twee sessies van 2,5 uur per week. Als je een week overslaat, schuift alles op en vangt de consolidatieweek het verschil op. Meld gewoon wat je gedaan hebt; ik werk logboek en agenda bij.

**Examens worden geboekt op score, niet op sessienummer.** De sessie waar het examen staat is een richtpunt. De regel uit `docs/aandachtspunten.md` gaat voor: pas boeken als je oefenexamens consequent 85% of meer halen.

## Sneller dan 24 maanden

Wil je rond de 20 maanden uitkomen, dan zijn dit de eerlijke keuzes, in volgorde van wat het minst kost:

1. **M2 inkorten** door S23, S24 en S28 (SSRF en upload, command injection en deserialisatie, race conditions) over te slaan. Je verliest breedte in web security, maar geen examenstof. Bespaart 3 sessies.
2. **M9 inkorten** tot de kern (S129-S132 plus S137) als je werkgever al een volwassen pipeline heeft. Bespaart 5 sessies.
3. **Het AZ-104-examen overslaan** en alleen de stof doen als voorbereiding op SC-500. Bespaart 4 sessies, maar kost je een certificaat.
4. **Drie sessies in sommige weken doen** in plaats van twee. Dat is 7,5 uur in die week.

Wat ik **niet** zou schrappen: M1 tot en met M3 (dat is waarom je hieraan begon), de hybride-identiteitssessies, de drie AI-sessies van SC-500, en de oefenexamens.

## Gratis starten

Alles tot en met M3 kan gratis: PortSwigger is volledig gratis, TryHackMe heeft een gratis laag, HTB Academy heeft gratis modules, Microsoft Learn is gratis. Vanaf M4 heb je een Microsoft 365-tenant nodig en vanaf M5 een Azure-subscription; `docs/labs-en-licenties.md` legt uit welke routes er zijn, wat geld kost en welk gratis alternatief er bestaat. Examens en resources betaalt je werkgever.
