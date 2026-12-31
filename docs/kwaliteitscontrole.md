# Kwaliteitscontrole van het herwerkte plan

**Datum:** 2026-12-31. Uitgevoerd ná de herwerking, tegen de officiële studiegidsen van dezelfde dag.

## 1. Dekken alle officiële examendoelstellingen een sessie?

Ja. De volledige koppeling staat in `docs/exam-mapping.md`. Per examen is elk vaardigheidsgebied uit de studiegids aan minstens één sessie gekoppeld, en de twintig onderwerpen die in het oude plan volledig ontbraken hebben nu een eigen sessie.

| Examen | Domeinen | Inhoudelijke sessies | Verdeling | Weging volgens Microsoft |
|---|---|---|---|---|
| SC-900 | 4 | 10 | 1 / 3 / 4 / 3 | 10-15 / 25-30 / 35-40 / 20-25% |
| AZ-104 | 5 | 17 | 5 / 3 / 7 / 4 / 2 | 20-25 / 15-20 / 20-25 / 15-20 / 10-15% |
| SC-300 | 4 | 29 | 10 / 8 / 6 / 6 | 20-25 / 25-30 / 20-25 / 20-25% |
| SC-500 | 4 | 25 | 6 / 6 / 7 / 6 | 20-25 / 25-30 / 20-25 / 20-25% |

**Bewuste afwijkingen van de weging**, met reden:
- **SC-300 domein 1 krijgt 34% in plaats van 20-25%.** Daarin zitten hybride identiteit en tenantbeheer, allebei volledig nieuw voor jou, en de rest van het examen bouwt erop voort.
- **SC-500 domein 3 krijgt een sessie extra.** AI-security is het nieuwste deel van het examen en heeft in de studiegids elf taakbullets; die krijgen nu drie sessies.
- **SC-500 domein 2 krijgt 24% waar de weging 25-30% is.** Netwerken is deels al gedekt door AZ-104 (S80-S83), dus hier wordt alleen de beveiligingslaag toegevoegd.

## 2. Krijgt elk examen genoeg studietijd?

| Examen | Studietijd in dit plan | Inclusief voorbereiding | Oordeel |
|---|---|---|---|
| SC-900 | 25 uur plus oefenexamen | S43 tenantopzet | Ruim. SC-900 is een fundamentals-examen. |
| AZ-104 | 42,5 uur | plus 30 uur M5 | Passend voor een Azure-beginner. |
| SC-300 | 72,5 uur | plus 15 uur M7 en S07, S60, S61 | Passend. Dit was het zwakste blok en is nu het grootste. |
| SC-500 | 62,5 uur | plus M5, M6, M7, M8 en M9 | Passend, mits de voorgaande modules echt gedaan zijn. |

## 3. Ontbreken er nog belangrijke onderwerpen?

Niet voor de vier examens. Buiten de examens zijn deze bewust beperkt gehouden:

- **Offensieve diepte voorbij web** (netwerk-pentesting, Active Directory-aanvallen). Alleen aangeraakt in M1. Hoort bij een andere loopbaanrichting.
- **Incident response als proces** (draaiboeken, forensics). Alleen de detectiekant komt aan bod, via Sentinel.
- **Compliance-kaders in de diepte** (ISO 27001, NIS2). Alleen via SC-900 en ASVS.
- **SC-200** staat buiten het traject, maar M7 en S160-S164 maken het daarna makkelijk.

## 4. Zijn er nog duplicaten?

De vier dubbels uit de audit zijn opgelost of expliciet tot gelaagde herhaling gemaakt:

| Onderwerp | Oud | Nu |
|---|---|---|
| SQL injection | Drie keer nieuwe stof | Aanval in S14-S17, verdediging in C# in S32, herhaling zonder hints in S42 |
| XSS en CSRF | Verspreid over vier sessies | Aanval in S18-S20, verdediging gebundeld in S36 |
| Wachtwoordopslag | S07 en S34 beide als nieuw | S08 is het cryptografische begrip, S33 de implementatie |
| Afhankelijkheden | S38 en S87 vrijwel identiek | S38 is de basis in je eigen project, S132 voegt SBOM-publicatie en Dependency-Check toe |

Bewuste herhaling die blijft: elke module eindigt met consolidatie, en elke zevende week is een consolidatieweek. Dat is gespreide herhaling, geen duplicatie.

## 5. Staat alle voorkennis op de juiste plaats?

| Voorkennis | Nodig voor | Wordt geleerd in | Volgorde klopt |
|---|---|---|---|
| Netwerk, HTTP, DNS | M2, AZ-104 | S03, S04 | ja |
| Linux | M2, containers | S05 | ja |
| Windows en AD DS | SC-300, hybride identiteit | S06, S07 | ja |
| Cryptografie en TLS | M3, Key Vault, SC-500 | S08, S09 | ja |
| Threat modeling | S41, capstone | S10 | ja |
| Microsoft 365 | SC-900, SC-300, SC-500 | S43, S51-S54 | ja |
| Azure-basis en kosten | AZ-104, SC-500 | S57, S58 | ja |
| CLI en PowerShell | AZ-104, SC-300 | S59, S60, S61 | ja |
| Bicep | AZ-104, SC-500 | S62, S63 | ja |
| KQL en Log Analytics | SC-300, SC-500 | S91-S96 | ja |
| Entra ID in de diepte | SC-500 | M8 | ja |
| Containers en IaC-scanning | SC-500 | M9 | ja |

**Eén bewuste uitzondering:** AZ-104 toetst Log Analytics (domein 5, 10-15%) terwijl de KQL-module pas erna komt. S84 leert je daarom eenvoudige query's lezen; de diepgang volgt in M7, vlak erna. Dat is genoeg voor dat domein en voorkomt dat KQL twee keer wordt behandeld.

## 6. Is de planning realistisch binnen 5 uur per week?

177 sessies van 2,5 uur is 442 uur. Bij twee sessies per week en elke zevende week vrij komt dat uit op 104 weken, bijna 24 maanden. Dat past binnen de 18 tot 24 maanden die je noemde, maar het zit aan de bovenkant.

Risico's en wat ertegen staat:
- **Uitloop:** elke zevende week is leeg en vangt een gemiste week op.
- **Een gezakt examen:** S90, S130 en S170 zijn reservesessies.
- **Werkdrukpieken:** `docs/leertraject.md` benoemt vier concrete manieren om 8 tot 12 sessies te besparen als je sneller moet.

## 7. Zijn alle documenten onderling consistent?

Geautomatiseerd gecontroleerd op 2026-12-31:

```
sessies: 177
unieke id's: 177, geen duplicaten
nummering oplopend en zonder gaten: ja
weeknummers oplopend: ja, laatste week 103
sessies zonder doel of bron: 0
modules: 12
verwijzingen in docs/ naar niet-bestaande sessies: geen
kostenmarkering: 72 gratis, 55 kosten mogelijk, 46 proeftenant, 4 examensessies
signaalmomenten in de agenda: S12, S41, S43, S58, S141, S176
```

De signaalmomenten in `agenda.md` komen overeen met de evaluatiemomenten in `docs/aandachtspunten.md`. De sessienummers in `docs/leertraject.md`, `docs/certificeringen.md`, `docs/exam-mapping.md` en `docs/labs-en-licenties.md` verwijzen allemaal naar bestaande sessies.

## 8. Zijn de labs uitvoerbaar?

| Soort | Uitvoerbaar | Opmerking |
|---|---|---|
| Lokaal (Docker, CodeLabs, ZAP, Trivy) | Ja, gratis | Draait op je eigen machine |
| AD DS-VM | Ja, gratis | Windows Server-evaluatie; bewaar het opbouwscript voor S105 |
| PortSwigger, TryHackMe, HTB | Ja | PortSwigger volledig gratis |
| Microsoft 365-tenant | **Afhankelijk van de route** | De gratis developersandbox vereist nu een kwalificerend abonnement. S43 kiest de route; zie `docs/labs-en-licenties.md` |
| Azure-labs | Ja, met budget | Firewall, Bastion, AKS en Sentinel kosten geld; elke sessie is gemarkeerd |
| Security Copilot (S165) | **Mogelijk niet zelf** | De duurste dienst in het traject. Alternatief: documentatie en demo, tenzij je werkgever een omgeving heeft |
| Defender-plannen | Ja, binnen de proefperiode | Ongeveer 30 dagen; pas aanzetten in M10 |

## 9. Is er genoeg ruimte voor evaluatie en herhaling?

- 14 consolidatieweken zonder nieuwe stof.
- 7 consolidatie- of boss-sessies aan het einde van modules.
- 3 reservesessies na examens.
- 7 oefenexamensessies, met gaten dichten per domein.
- Werkpunten worden na elke module bijgewerkt.

## Resterende aandachtspunten

Deze blijven open en horen in `werkpunten.md`:

1. **De Microsoft 365-tenantroute is nog niet beslist.** Dit is het grootste openstaande risico: zonder tenant zijn M4, M8 en het AI-deel van M10 fors beperkt. Beslis dit uiterlijk in S43, en vraag er eerder naar als je werkgever traag beslist.
2. **Het officiële oefenexamen voor SC-500 bestaat mogelijk nog niet.** Controleren in S141 en S167.
3. **SC-300 wordt op 2027-01-26 bijgewerkt in het Engels.** De agenda is gebaseerd op de versie van 2026-10-28. Opnieuw controleren in S128.
4. **Security Copilot (S165) is mogelijk niet zelf te oefenen.** Alternatief vastleggen.
5. **De Academy-app kent nog geen inhoud voor de nieuwe modules M4 tot en met M11.** De agenda is leidend; de catalogus in de app volgt per module. De momenten waarop dat moet gebeuren staan als **🔔 Bijwerken** in de agenda en in `docs/aandachtspunten.md` paragraaf 0.
6. **Migraties in plaats van `CREATE TABLE IF NOT EXISTS`** blijft openstaan als technisch werkpunt.
7. **GitHub Actions staan op versietags, niet op SHA.** Wordt opgelost in S129, waar dat precies de leerstof is.
