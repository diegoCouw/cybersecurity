# Microsoft-certificeringen

**Onderzocht op:** 2026-12-02. Examens veranderen vaak: controleer vóór je boekt altijd de officiële examenpagina en studiegids (links hieronder).

## Belangrijkste vondst: AZ-500 bestaat niet meer

AZ-500 (Azure Security Engineer) is op **31 augustus 2026 afgeschaft**. De opvolger is **SC-500, Cloud and AI Security Engineer Associate**. Oude studiegidsen en cursussen die AZ-500 noemen zijn dus verouderd. Het oorspronkelijke project noemde AZ-500; dat wordt SC-500.

## Overzicht

| Examen | Certificering | Niveau | Status (2026-12-02) | Verlengen |
|---|---|---|---|---|
| AZ-900 | Azure Fundamentals | Fundamentals | Actief (pagina meldt geen afschaffing) | n.v.t. |
| AZ-104 | Azure Administrator | Associate | Actief; update op 2026-04-17 | Jaarlijks, gratis online assessment |
| SC-900 | Security, Compliance, and Identity Fundamentals | Fundamentals | Actief, 45 min | Verloopt niet (volgens derde partijen; zie noot) |
| SC-300 | Identity and Access Administrator | Associate | Actief; Engelse versie wordt bijgewerkt op 2026-10-28 | Jaarlijks, gratis online assessment |
| SC-500 | Cloud and AI Security Engineer | Associate | Actief, vervangt AZ-500 | Jaarlijks (aan te nemen, verifiëren) |
| SC-200 | Security Operations Analyst | Associate | Actief | Jaarlijks, gratis online assessment |
| SC-401 | Information Security Administrator | Associate | Actief (volgens derde partijen) | Verifiëren |
| AZ-500 | Azure Security Engineer | Associate | **Afgeschaft 2026-08-31** | n.v.t. |

Noot: voor SC-900, SC-500 en SC-401 heb ik de details niet allemaal rechtstreeks op de Microsoft-pagina kunnen controleren (de SC-500-pagina was niet bereikbaar). Verifieer prijs, vernieuwing en percentages in de studiegids voor je boekt.

## Skills measured per examen (samenvatting, geen volledige studiegids)

**SC-900:** concepten van security, compliance en identity; Microsoft Entra; Microsoft security-oplossingen; Microsoft compliance-oplossingen.

**SC-300:** gebruikersidentiteiten beheren; authenticatie en toegangsbeheer; workload identities; identity governance.

**SC-500** (gewichten volgens meerdere studiegidsen, controleer in de officiële gids):
- Identity, access en governance: 20 tot 25%
- Opslag, databases en netwerk beveiligen: 25 tot 30%
- Compute beveiligen (incl. AI-workloads): 20 tot 25%
- Security posture beheren en monitoren: 20 tot 25%
- Nieuw t.o.v. AZ-500: AI-beveiliging (o.a. Purview DSPM, Entra Agent ID, guardrails in Foundry)
- Richtprijs volgens derde partijen: ongeveer 165 USD. Werkelijke prijs hangt af van het land.
- Microsoft verwacht praktische ervaring met Azure-beheer en sterke kennis van Entra ID.

**SC-200:** security operations omgeving beheren; incidenten afhandelen; threat hunting (Sentinel, Defender XDR, KQL).

## Voorgestelde volgorde voor jou

Je werkt als .NET-developer en hebt amper Azure-kennis. Dat bepaalt de volgorde:

1. **SC-900** (laagdrempelig): vocabulaire en overzicht van het Microsoft-ecosysteem.
2. **Azure-fundament**: Azure-basis (AZ-900-niveau, examen optioneel) en daarna **AZ-104**. SC-500 verwacht praktische ervaring met Azure-beheer, dus dit blok komt eerst.
3. **SC-300**: identity ligt het dichtst bij ontwikkelwerk (OAuth2, OIDC, Entra ID, managed identities).
4. **SC-500**: de kern van je Cloud Security-doel.
5. **SC-200** (optioneel, later): detectie en Sentinel.

Examenvouchers en resources: je werkgever betaalt ze (bevestigd 2026-12-02).

Noot over oefenmateriaal: voor AZ-104 wordt het oude Learn Practice Assessment niet meer bijgewerkt; Microsoft raadt het nieuwe aan op AI Skills Navigator.

## Onderscheid dat de app moet bewaren

| Soort | Wie geeft het uit | Voorbeeld |
|---|---|---|
| Interne leerbadge | Mijn Academy | "Web Security Analyst: module 2 voltooid" |
| Platformcertificaat/badge | TryHackMe, HTB, PortSwigger, Microsoft Learn | HTB-modulebadge, Learn-trofee |
| Officiële Microsoft-certificering | Microsoft, na een proctored examen | SC-300 |

De app toont de eerste soort zelf. De tweede en derde registreert ze alleen (datum, link naar verifieerbaar bewijs). Ze mag nooit zelf iets uitreiken dat op een Microsoft-certificaat lijkt.

## Bronnen
- https://learn.microsoft.com/en-us/credentials/certifications/exams/sc-900/
- https://learn.microsoft.com/en-us/credentials/certifications/exams/sc-300/
- https://learn.microsoft.com/en-us/credentials/certifications/exams/sc-200/
- Studiegidsen: aka.ms/sc900-StudyGuide, aka.ms/sc300-StudyGuide, aka.ms/SC200-StudyGuide
- SC-500: studiegids via https://learn.microsoft.com/en-us/credentials/certifications/ (zoek "Cloud and AI Security Engineer Associate")
