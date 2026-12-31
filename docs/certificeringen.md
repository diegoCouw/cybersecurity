# Microsoft-certificeringen

**Gecontroleerd op:** 2026-12-31, rechtstreeks op de officiële examenpagina's en studiegidsen. Examens veranderen vaak: controleer vóór je boekt altijd opnieuw. De koppeling tussen examendoelstellingen en sessies staat in `docs/exam-mapping.md`.

## Overzicht

| Examen | Certificering | Niveau | Status (2026-12-31) | Vaardigheden gemeten vanaf | Verlengen |
|---|---|---|---|---|---|
| SC-900 | Security, Compliance, and Identity Fundamentals | Fundamentals | Actief, 45 minuten | 2026-10-21 | Fundamentals verlopen niet |
| AZ-104 | Azure Administrator | Associate | Actief | 2026-04-17 | Jaarlijks, gratis online assessment |
| SC-300 | Identity and Access Administrator | Associate | Actief, 100 minuten. **Engelse versie wordt bijgewerkt op 2027-01-26** | 2026-10-28 | Jaarlijks, gratis online assessment |
| SC-500 | Cloud and AI Security Engineer | Associate | Actief, vervangt AZ-500. Pass 700/1000 | 2026-04-26 | Jaarlijks, gratis online assessment |
| SC-200 | Security Operations Analyst | Associate | Actief, buiten dit traject | 2026-01-22 | Jaarlijks |
| AZ-900 | Azure Fundamentals | Fundamentals | Actief. **In dit traject alleen als stof, niet als examen** | n.v.t. | Verloopt niet |
| AZ-500 | Azure Security Engineer | Associate | **Afgeschaft op 2026-08-31** | n.v.t. | n.v.t. |

## Domeinen en wegingen

**SC-900** (4 domeinen)
- Concepten van security, compliance en identity: 10-15%
- Mogelijkheden van Microsoft Entra: 25-30%
- Mogelijkheden van Microsoft-securityoplossingen: 35-40%
- Mogelijkheden van Microsoft-complianceoplossingen: 20-25%

Let op: de twee laatste domeinen zijn samen 55-65% en gaan grotendeels over Defender XDR en Purview, dus over Microsoft 365. Daarom staat de M365-tenant in S43, vóór de SC-900-stof.

**AZ-104** (5 domeinen)
- Azure-identiteiten en governance beheren: 20-25%
- Opslag implementeren en beheren: 15-20%
- Azure-compute uitrollen en beheren: 20-25%
- Virtuele netwerken implementeren en beheren: 15-20%
- Azure-resources monitoren en onderhouden: 10-15%

**SC-300** (4 domeinen)
- Gebruikersidentiteiten implementeren en beheren: 20-25%
- Authenticatie en toegangsbeheer implementeren: 25-30%
- Workload identities plannen en implementeren: 20-25%
- Identity governance plannen en automatiseren: 20-25%

Verwachte voorkennis volgens de studiegids: Azure, Microsoft 365-diensten en workloads, **Active Directory Domain Services**, **PowerShell** en **Kusto Query Language**. Die vier staan in dit traject vóór M8: S07, S60 en S61, S91 tot en met S96.

**SC-500** (4 domeinen)
- Identity, access en governance beheren: 20-25%
- Opslag, databases en netwerken beveiligen: 25-30%
- Compute beveiligen, inclusief AI: 20-25%
- Security posture beheren en monitoren: 20-25%

Verwachte ervaring volgens de studiegids: praktisch beheer van Azure en hybride omgevingen (compute, netwerk, opslag), sterke vertrouwdheid met Microsoft Entra ID en vertrouwdheid met Microsoft 365-beheer. Dat is precies waarom SC-500 in dit traject als laatste staat, na AZ-104 en SC-300.

Nieuw ten opzichte van AZ-500: beveiliging van AI, met Purview DSPM, Entra Agent ID, AI Gateway in API Management, guardrails in Microsoft Foundry en Defender for AI Service. Plus Microsoft Security Copilot binnen het posture-domein.

## Oefenexamens

- **SC-900, AZ-104, SC-300:** er is een gratis officieel oefenexamen. Microsoft verwijst naar de nieuwe versie op AI Skills Navigator; de oude versie op Microsoft Learn wordt niet meer bijgewerkt.
- **SC-500:** de certificeringspagina meldde op 2026-12-31 dat het oefenexamen voor dit examen **nog niet beschikbaar** is. Controleer dit opnieuw in S167. Is het er dan nog niet, kies dan een alternatief en noteer dat in `werkpunten.md`. De sessies S167 en S168 blijven hoe dan ook staan: zelftoetsen per domein tegen de studiegids is ook zonder officieel oefenexamen mogelijk.
- Alle examens hebben een **exam sandbox** waarin je de examenomgeving kunt uitproberen. Doe dat één keer voor je eerste examen.

## Volgorde in dit traject, en waarom

1. **SC-900** (S56, rond week 32). Laagdrempelig, geeft vroeg een certificaat, en de M365-kennis die je ervoor opbouwt heb je later overal nodig.
2. **AZ-104** (S89, rond week 51). Azure leren bedienen vóór je het beveiligt. Het examen is optioneel maar past bij de door je werkgever betaalde route, en de stof is hoe dan ook nodig.
3. **SC-300** (S129, rond week 74). Identity ligt het dichtst bij ontwikkelwerk: OAuth, OIDC, app registrations, managed identities.
4. **SC-500** (S169, rond week 98). De kern van je cloud security-doel, en het examen dat het meest van alle voorgaande kennis veronderstelt.
5. **SC-200** blijft buiten dit traject. Overweeg het daarna; door M7 en het Sentinel-deel van M10 heb je dan al een voorsprong.

## Examenvouchers

Je werkgever betaalt examens en resources (bevestigd 2026-12-02). Vraag vóór je eerste boeking hoe de voucher werkt. Vraag in S43 ook naar een Visual Studio Professional- of Enterprise-abonnement: dat is de goedkoopste route naar een Microsoft 365-testomgeving (zie `docs/labs-en-licenties.md`).

## Onderscheid dat de app moet bewaren

| Soort | Wie geeft het uit | Voorbeeld |
|---|---|---|
| Interne leerbadge | Mijn Academy | "Web Security Analyst: module 2 voltooid" |
| Platformcertificaat of badge | TryHackMe, HTB, PortSwigger, Microsoft Learn | HTB-modulebadge, Learn-trofee |
| Officiële Microsoft-certificering | Microsoft, na een proctored examen | SC-300 |

De app toont de eerste soort zelf. De tweede en derde registreert ze alleen, met datum en een link naar verifieerbaar bewijs. Ze mag nooit zelf iets uitreiken dat op een Microsoft-certificaat lijkt.

## Hernieuwing

AZ-104, SC-300 en SC-500 verlopen **jaarlijks** en worden verlengd met een gratis online assessment op Microsoft Learn. SC-900 verloopt niet.

Als je AZ-104 rond week 51 haalt, valt de eerste hernieuwing rond week 103, dus precies aan het einde van dit traject. S176 plant die hernieuwingen in. Zet ze ook in je eigen agenda: het venster opent 180 dagen voor de vervaldatum.

## Bronnen

- SC-900 examen: https://learn.microsoft.com/en-us/credentials/certifications/exams/sc-900/
- SC-900 studiegids: https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/sc-900
- AZ-104 studiegids: https://learn.microsoft.com/en-us/certifications/resources/study-guides/az-104
- SC-300 examen: https://learn.microsoft.com/en-us/credentials/certifications/exams/sc-300/
- SC-300 studiegids: https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/sc-300
- SC-500 certificering: https://learn.microsoft.com/en-us/credentials/certifications/cloud-and-ai-security-engineer-associate/
- SC-500 studiegids: https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/sc-500
- Oefenexamens: https://learn.microsoft.com/credentials/practice-assessments-for-microsoft-certifications
