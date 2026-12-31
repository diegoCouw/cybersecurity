# Audit van het leerplan

**Datum:** 2026-12-31
**Scope:** `agenda.md` (S01-S93), `docs/leertraject.md`, `docs/certificeringen.md`, `docs/aandachtspunten.md`
**Vraag:** hoe goed bereidt dit plan voor op de beoogde certificaten?
**Afbakening:** dit is uitsluitend analyse. Er is niets herschreven, toegevoegd of opnieuw ingepland.

**Getoetst aan:** de officiële Microsoft-studiegidsen zoals opgehaald op 2026-12-31 (SC-900 skills measured 2026-10-21; SC-300 skills measured 2026-10-28; SC-500 skills measured 2026-04-26; AZ-104 skills measured 2026-04-17). Links staan onderaan.

---

## 1. Algemene beoordeling

Het plan is **twee plannen in één jas**, en dat is de kern van vrijwel elk probleem hieronder.

- **Plan A, loopbaan:** .NET-developer wordt iemand die zijn eigen code en pipelines kan beoordelen. Daar is het plan sterk, soms uitstekend.
- **Plan B, certificaten:** vier Microsoft-examens halen. Daar is het plan onderbemeten en op twee van de vier examens onvolledig.

De verhouding is hard te maken:

| | Sessies | Uren | Aandeel |
|---|---|---|---|
| Sessies die naar een examen leiden (SC-900, AZ-104, SC-300, SC-500) | 47 | 117,5 | 50,5% |
| Sessies die naar geen enkel examen leiden (M0-M3, M5, M6) | 46 | 115,0 | 49,5% |

Binnen de examenblokken blijft er netto dit over aan echte studietijd (oefenexamens en examendag niet meegeteld):

| Examen | Studiesessies | Studie-uren |
|---|---|---|
| SC-900 | S11-S13 | 7,5 |
| AZ-104 | S42-S53 | 30 |
| SC-300 | S57-S66 | 25 |
| SC-500 | S69-S80 | 30 |

Beoordeeld als **certificeringsplan** is dit onvoldoende voor SC-300 en SC-500, krap voor AZ-104 en net aan voldoende voor SC-900. Beoordeeld als **loopbaanplan** is het beter dan de meeste betaalde trajecten. De opdracht van vandaag was het eerste, dus het oordeel hieronder is streng op dat punt.

Een tweede constante: het plan is consequent **sterk waar het over code gaat en zwak waar het over een tenant gaat**. Alles wat je op je eigen machine kunt oefenen is grondig uitgewerkt. Alles wat een Microsoft 365- of Entra-tenant vereist, is samengevat tot één regel per sessie. Precies daar liggen drie van de vier examens.

---

## 2. Sterke punten (behouden)

1. **De AZ-500 naar SC-500-vondst klopt nog steeds.** Opnieuw gecontroleerd: AZ-500 is op 2026-08-31 afgeschaft, SC-500 is de opvolger met vier domeinen en de gewichten die in `certificeringen.md` staan. Veel gidsen op het internet hangen hier nog achter.
2. **De volgorde Azure vóór SC-500 is juist onderbouwd.** Microsoft schrijft in het SC-500-audience-profiel letterlijk praktische ervaring met het beheren van Azure en hybride omgevingen voor. Een plan dat meteen met SC-500 begint, zou mislukken.
3. **SC-900 eerst** is een goede keuze: laag risico, vroege winst, en het vocabulaire van de rest.
4. **PortSwigger als ruggengraat van module 2.** De Web Security Academy is gratis, de labs zijn van uitzonderlijke kwaliteit en M2 gebruikt ze in een verdedigbare volgorde (SQLi, XSS, CSRF, auth, access control, JWT, OAuth, API). Dit blok maakt je echt goed in webkwetsbaarheden.
5. **Module 3 raakt je werkelijke probleem.** Je oorspronkelijke zorg was of je eigen code veilig genoeg is. S32-S41 beantwoordt die vraag rechtstreeks, met eigen code-opdrachten die door tests worden gecontroleerd. Dit is het deel dat je maandagochtend verandert.
6. **De governance is goed:** `werkpunten.md`, logboek, `resultaten/`, signaalmomenten, en de regel dat een examen pas geboekt wordt bij consequent 85% of meer op oefenexamens.
7. **Het onderscheid interne badge, platformcertificaat en officiële certificering** is expliciet vastgelegd en eerlijk.
8. **Inhoudelijke discipline:** geen overgenomen cursusinhoud, alleen geverifieerde links, en de afspraak om de actuele studiegids pas vlak vóór het blok te raadplegen.

---

## 3. Ontbrekende onderdelen

### 3.1 Dwars door het hele plan: Microsoft 365 ontbreekt volledig

Nul vermeldingen van Microsoft 365, SharePoint, Copilot of Defender XDR in de hele agenda. Dat is geen detail:

- **SC-900:** de domeinen "Microsoft security solutions" (35-40%) en "compliance solutions" (20-25%) gaan grotendeels over Defender XDR, Defender for Office 365, Defender for Endpoint, Defender for Cloud Apps, Defender for Identity en Purview. Samen 55-65% van het examen.
- **SC-300:** Defender for Cloud Apps is een eigen subgebied.
- **SC-500:** AI-beveiliging draait om overexposure in SharePoint, Purview DSPM, Copilot Studio-agents en agentbeheer in het M365-beheercentrum. Microsoft noemt vertrouwdheid met M365-beheer expliciet in het audience-profiel.

Er is ook geen plan voor **hoe** je aan zo'n tenant komt. Een gratis Azure-account geeft je geen M365 E5-omgeving.

### 3.2 Voorkennis die het plan veronderstelt maar nooit onderwijst

| Nodig voor | Vaardigheid | In het plan |
|---|---|---|
| SC-300 (expliciet in audience-profiel), SC-500 | **KQL** | 1 sessie (S78), en die staat **ná** SC-300 |
| AZ-104, SC-300 (expliciet) | **PowerShell** | 1 halve vermelding (S43) |
| SC-300 (expliciet) | **AD DS** | nergens; S06 blijft conceptueel |
| SC-300, SC-500 | **Hybride identiteit** (Entra Connect Sync, Cloud Sync, PHS, PTA, seamless SSO) | een halve sessie (S58) |

Dit is een echte afhankelijkheidsfout, geen smaakkwestie: de studiegids van SC-300 noemt AD DS, PowerShell en KQL bij name als verwachte voorkennis.

### 3.3 SC-300: twee complete subgebieden ontbreken

- **Global Secure Access** (Entra Private Access, Entra Internet Access, Microsoft-traffic profile), onderdeel van het zwaarste domein (25-30%), nul sessies.
- **Defender for Cloud Apps** (cloud discovery, connected apps, Conditional Access app control, access- en sessiebeleid, OAuth-app-beleid, cloud app catalog), onderdeel van het workload-identities-domein (20-25%), nul sessies.

Verder onderbelicht of afwezig: administratieve eenheden, custom security attributes, licentiebeheer, bulkbewerkingen, device join en registratie, Windows Hello for Business, certificaatgebaseerde authenticatie, Temporary Access Pass, passkeys, Entra password protection, continuous access evaluation, authentication context, protected actions, Application Proxy, terms of use, connected organizations, emergency access accounts (break-glass), en het hele monitoringdeel (diagnostic settings, Log Analytics, workbooks, Identity Secure Score).

### 3.4 SC-500: één heel subgebied ontbreekt, een tweede is één sessie

- **Microsoft Security Copilot** (workspaces, rollen en permissies, plugins, agents), een benoemd subgebied binnen het posture-domein (20-25%), nul sessies, nul vermeldingen.
- **Beveiliging van AI** telt elf taakbullets in de studiegids. Het plan geeft er **één sessie** (S75) aan, met als vastlegging "Notities", dus zelfs zonder lab. Dit is nu juist het onderdeel waarin SC-500 verschilt van het oude AZ-500.

Verder afwezig of te dun: Azure Arc en hybride/multicloud (AWS- en GCP-connectoren naar Defender for Cloud), Defender EASM, Azure Bastion, just-in-time VM-toegang, schijfversleuteling, secure boot en vTPM, Azure Machine Configuration, Azure Virtual Network Manager, Virtual WAN, VPN-beveiliging, Azure Backup-beveiligingsfuncties, syslog en CEF, data collection rules en Windows Event Forwarding, custom log tables, dataretentie, Purview Audit in Defender XDR, en beveiliging van Azure Functions, Logic Apps en API Management.

### 3.5 Praktische randvoorwaarden

- **Geen labbudget.** Nul vermeldingen van "budget" in de agenda. Azure Firewall, Bastion, Sentinel-ingestie en de workload protection plans van Defender for Cloud zijn allemaal betaald en lopen op als je ze laat draaien. Het plan zegt alleen "zet een kostenlimiet" (S43). Voor S72-S79 is dat onvoldoende sturing.
- **Geen tenantstrategie.** Proefabonnementen verlopen (vaak 30 of 90 dagen). SC-300 en SC-500 beslaan samen 27 sessies over 14 weken. Eén proeftenant dekt dat niet.
- **Geen examentechniek.** Geen sessie over case studies, interactieve labonderdelen of de exam sandbox, terwijl de SC-500-pagina expliciet interactieve onderdelen vermeldt.
- **Geen herhaling over de lange termijn.** Tussen SC-900 (week 8) en SC-500 (week 42) zit 34 weken zonder enige geplande terugblik op SC-900-stof, terwijl die stof in SC-500 terugkomt.
- **Geen hernieuwing.** AZ-104, SC-300 en SC-500 verlopen jaarlijks. De eerste hernieuwing van AZ-104 valt rond week 80, maar er is geen enkele sessie voor gereserveerd.

### 3.6 Voor de loopbaandoelen (los van de examens)

Threat modeling verschijnt pas in S93, één keer, als onderdeel van de eindopdracht. Voor een AppSec-rol is dat de kernvaardigheid en hoort ze veel vroeger en vaker terug. Verder ontbreken logging en detectie vanuit het perspectief van de ontwikkelaar, incident response, en de beveiliging van de toeleveringsketen voorbij SBOM (zoals ondertekende builds).

---

## 4. Overbodige onderdelen

Beoordeeld op examenrendement. Bij elk punt staat wat je verliest als je het schrapt.

| Onderdeel | Oordeel | Toelichting |
|---|---|---|
| **M2 Web App Security (S16-S31, 16 sessies, 40 uur)** | Nul examenrendement, hoog loopbaanrendement | Geen enkel Microsoft-examen toetst SQLi-exploitatie, XSS of Burp. Dit is het grootste blok van het plan. Wil je sneller certificeren, dan is dit de enige plek waar echt tijd te halen valt. Wil je een AppSec-rol, dan zou ik het niet schrappen. |
| **S41 "Boss module 3"** | Schrappen of inkorten | 2,5 uur om drie al opgeloste code-opdrachten te herhalen plus twee al gemaakte quizzen. |
| **S92 "Boss module 5"** | Leeg | Inhoud is "Academy", vastlegging "Resultaat". Dit is een plaatshouder, geen sessie. |
| **S91 Azure DevOps vs GitHub Actions** | Twijfelachtig | Op geen enkel beoogd examen. Alleen zinvol als je werkgever Azure DevOps gebruikt. |
| **S03-S08 (6 sessies fundamentals)** | Inkortbaar | Je bent drie jaar .NET-developer. HTTP, DNS en poorten ken je grotendeels. |

**Echte dubbels** (dezelfde stof, drie keer):

- SQL injection-preventie: S19 (PortSwigger preventie plus C# parameterized), S33 (parameterized queries en ORM-valkuilen), code-opdracht 1. Plus S20 en S17-S18 voor de exploitatiekant.
- Wachtwoord-hashing: S07 (hash een wachtwoord in C#), S34 (wachtwoord-hashing), code-opdracht 2.
- ASP.NET Core-beveiliging: S22 en S23 (preventie), S30 (checklist), S32 (secure coding).
- Afhankelijkheden: S38 (`dotnet list package --vulnerable`, Dependabot, SBOM) en S87 (Dependabot, OWASP Dependency-Check). Grotendeels hetzelfde.

Dat is grofweg 4 tot 6 sessies aan herhaling die niet als bewuste herhaling is ingepland, maar als nieuwe stof.

---

## 5. Structurele problemen

1. **Omgekeerde afhankelijkheid: KQL.** S78 (KQL) staat tien sessies ná het SC-300-examen (S68), terwijl SC-300 KQL in Log Analytics als examenstof en als voorkennis noemt.
2. **Omgekeerde afhankelijkheid: M365.** SC-900 (S11-S15, week 6-8) toetst voor meer dan de helft M365-diensten die pas veel later, of nooit, aan bod komen.
3. **Gewichtsscheefheid binnen SC-900.** S11 dekt een domein van 10-15%. S12 dekt 25-30%. S13 dekt in één sessie de twee domeinen die samen 55-65% wegen. De tijdverdeling staat haaks op de examenweging.
4. **AZ-104 is onderbemeten voor jouw startpunt.** 30 uur studie voor een associate-examen met vijf domeinen, terwijl je zelf aangaf amper Azure te kennen. De praktijkgangbare richttijd voor een beginner ligt een factor twee tot drie hoger. Dit is het meest waarschijnlijke punt waarop de planning scheurt.
5. **Alle risico stapelt zich in de tweede helft.** Weken 21 tot 42 bevatten drie associate-examens achter elkaar zonder tussenruimte. Eén tegenvaller (een gezakt examen, een drukke periode op het werk) schuift alles op, inclusief de volgende examenboeking.
6. **Interne tegenspraak over het tempo.** `leertraject.md` belooft "elke vierde week een lichtere week voor herhaling". In `agenda.md` bestaat die week niet: alle 93 sessies zijn volle inhoudssessies, en de weeknummers lopen onafgebroken door.
7. **Interne tegenspraak over examenboeking.** De agenda zet het examen op een vaste sessie (S15, S56, S68, S83), terwijl `aandachtspunten.md` zegt pas te boeken bij consequent 85% of meer. Eén van beide moet wijken, en nu is onduidelijk welke.
8. **Oefenexamens zijn niet gegarandeerd.** S81 en S82 rekenen op twee Microsoft Learn Practice Assessments voor SC-500. De officiële certificeringspagina meldt vandaag dat die voor dit examen **nog niet beschikbaar** is. Voor AZ-104 vermeldt het plan terecht dat het oude assessment niet meer wordt bijgewerkt.
9. **Verouderde aanname over SC-300.** `certificeringen.md` noemt de update van 2026-10-28 als toekomstig. Die is doorgevoerd. De examenpagina meldt nu een **nieuwe** update van de Engelse versie op **2027-01-26**, dus rond het moment waarop jij SC-300 zou voorbereiden.
10. **Geen capaciteitsreserve voor zakken.** Vier examens, geen enkele sessie gereserveerd voor een herkansing.

---

## 6. Certificeringsdekking

Mijn inschatting van hoeveel van de officiële leerdoelen het plan expliciet aanraakt, en of de tijd volstaat.

| Examen | Inhoudelijke dekking | Tijd | Grootste gaten | Slaagkans zoals gepland |
|---|---|---|---|---|
| **SC-900** | ongeveer 70% | Krap (7,5 u) | Purview-compliance (20-25%), Defender XDR-familie (35-40%) in één sessie | Redelijk. SC-900 is vergevingsgezind, maar de marge is dunner dan het lijkt. |
| **AZ-104** | ongeveer 85% | **Te weinig** | PowerShell/CLI-diepte, labkosten, geen echte beheerervaring | Wisselvallig. Dekking is goed, tijd is het probleem. |
| **SC-300** | **ongeveer 55%** | Te weinig | Global Secure Access, Defender for Cloud Apps, hybride identiteit, monitoring en KQL, PowerShell, AD DS | **Laag zonder aanpassing.** |
| **SC-500** | **ongeveer 60%** | Te weinig | Security Copilot, AI-beveiliging in de diepte, Arc en multicloud, Sentinel-dataverzameling, M365-context | **Laag zonder aanpassing.** |

Percentages zijn een inschatting op basis van de leerdoelenlijsten, geen meting.

Ter vergelijking: Microsoft heeft voor SC-500 een eigen cursus (SC-500T00) die volgens meerdere studiegidsen uit twaalf leerpaden met in totaal 63 modules bestaat. Het plan reserveert daar twaalf sessies van 2,5 uur voor.

---

## 7. Prioriteiten

**Kritiek** (zonder dit haal je SC-300 of SC-500 waarschijnlijk niet):

1. Ontbrekende subgebieden SC-300: Global Secure Access en Defender for Cloud Apps.
2. Ontbrekend subgebied SC-500: Security Copilot. En AI-beveiliging van één sessie naar een volwaardig blok.
3. Tenantstrategie en labbudget voor Entra, M365 en de betaalde Azure-diensten.
4. Voorkennisketen rechtzetten: KQL en PowerShell vóór SC-300, niet erna. Hybride identiteit en AD DS ergens onderbrengen.
5. AZ-104 opnieuw dimensioneren, of bewust accepteren dat dit examen later komt.

**Belangrijk** (kost je punten of tijd):

6. SC-900 herverdelen naar de examenweging; S13 is nu overbelast.
7. M365-blootstelling toevoegen vóór SC-900, al is het maar oriënterend.
8. Oefenexamens: controleren wat er echt bestaat voor SC-500 en AZ-104, en een alternatief kiezen.
9. SC-300-update van 2027-01-26 inplannen als controlemoment.
10. De vier dubbels uit paragraaf 4 samenvoegen of expliciet tot herhaling bestempelen.
11. De tegenspraken oplossen: lichtere weken, en examenboeking op score in plaats van op sessienummer.
12. Herhaling over de lange termijn en hernieuwing van certificaten inplannen.

**Optioneel** (smaak of loopbaankeuze):

13. M2 inkorten als certificaten voorrang krijgen. Mijn advies is dat niet te doen, maar het is wel waar de tijd zit.
14. S41, S91 en S92 schrappen of herdefiniëren.
15. Threat modeling naar voren halen en vaker laten terugkomen.
16. Overwegen of een leverancieronafhankelijk certificaat (bijvoorbeeld Security+) of een AppSec-certificaat (bijvoorbeeld PortSwigger BSCP) past bij de vacatures die je wilt. Nu is het plan volledig Microsoft.

---

## 8. Eindoordeel

**Als certificeringsplan: onvoldoende in de huidige vorm, en er zijn fundamentele aanpassingen nodig, geen cosmetische.**

- SC-900 en AZ-104 zijn met bijsturing haalbaar. SC-900 heeft een herverdeling nodig, AZ-104 vooral meer tijd.
- SC-300 en SC-500 zijn **niet** haalbaar zoals gepland. Niet omdat het plan slordig is, maar omdat het bij deze twee examens de brede tenantkant systematisch heeft samengevat tot één regel per sessie, en bij allebei een benoemd subgebied volledig mist.
- De oorzaak is in beide gevallen dezelfde en is te herstellen: het plan is geschreven vanuit wat je op je eigen machine kunt oefenen.

**Als loopbaanplan: goed tot zeer goed.** M1 tot M3 en M5 vormen een samenhangend traject dat een .NET-developer tot een geloofwaardige application security engineer maakt. Dat deel zou ik niet uitkleden om sneller aan certificaten te komen.

**De echte vraag is dus niet wat er mis is met het plan, maar welk van de twee doelen voorrang heeft.** Die keuze is niet gemaakt, en daardoor dient het plan beide doelen half. Zolang dat open staat, is elke herwerking voorbarig:

- Krijgen **certificaten** voorrang, dan moet M2 krimpen en moeten SC-300 en SC-500 ongeveer verdubbelen in omvang.
- Krijgt **de loopbaan** voorrang, dan is het eerlijker om SC-500 uit het eerste jaar te halen en het plan te herijken op SC-900, AZ-104 en SC-300.
- Wil je **beide volledig**, dan is 5 uur per week te weinig en moet de doorlooptijd naar 18 à 24 maanden.

---

## Bronnen

- SC-900 studiegids: https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/sc-900
- SC-900 examenpagina: https://learn.microsoft.com/en-us/credentials/certifications/exams/sc-900/
- SC-300 studiegids: https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/sc-300
- SC-300 examenpagina: https://learn.microsoft.com/en-us/credentials/certifications/exams/sc-300/
- SC-500 studiegids: https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/sc-500
- SC-500 certificeringspagina: https://learn.microsoft.com/en-us/credentials/certifications/cloud-and-ai-security-engineer-associate/
- AZ-104 studiegids: https://learn.microsoft.com/en-us/certifications/resources/study-guides/az-104
- Overzicht oefenexamens: https://learn.microsoft.com/credentials/practice-assessments-for-microsoft-certifications
