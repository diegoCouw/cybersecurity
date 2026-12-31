# Labs, testomgevingen en budget

**Bijgewerkt:** 2026-12-31. Prijzen en proefvoorwaarden wijzigen vaak: controleer ze opnieuw vlak voor je een omgeving aanzet.

Dit document bestond nog niet. Het oude plan ging ervan uit dat een gratis Azure-account en "een testtenant" voldoende waren. Dat klopt niet: drie van de vier examens verwachten een Microsoft 365-omgeving, en een deel van de SC-500-labs kost echt geld.

---

## 1. Welke omgevingen heb je nodig, en wanneer

| Omgeving | Nodig vanaf | Nodig tot | Waarvoor |
|---|---|---|---|
| Eigen pc met Docker | S02 | heel het traject | VulnerableShop, code-opdrachten, OWASP ZAP, Trivy |
| Lokale VM met AD DS | S07 | S106 | Active Directory-basis en later hybride identiteit |
| TryHackMe, PortSwigger, HTB Academy | S01 | S30 | Web security en fundamentals |
| Microsoft 365-tenant met Entra ID | S43 | S170 | SC-900, SC-300 en het AI- en Purview-deel van SC-500 |
| Azure-subscription | S58 | S170 | AZ-104 en SC-500 |

De Microsoft 365-tenant is de langste en lastigste: hij moet ongeveer **anderhalf jaar** mee, van S43 tot en met S170.

---

## 2. Microsoft 365-tenant: drie routes

Sinds de regels zijn aangescherpt krijg je **niet** meer automatisch een gratis developertenant. De sandbox met Microsoft 365 E5 vereist een kwalificerend lidmaatschap. Legacy-developertenants die met een persoonlijk account zijn gemaakt, worden bovendien verwijderd.

**Route A, voorkeur: via een Visual Studio-abonnement van je werkgever.**
Houders van een actief Visual Studio Professional of Enterprise standard-abonnement kwalificeren voor een Microsoft 365 E5-developerabonnement met 25 gebruikerslicenties. Veel .NET-werkgevers hebben die abonnementen al liggen. **Actie in S43: vraag je werkgever of er een Visual Studio Professional- of Enterprise-abonnement op jouw naam kan staan.** Dat is waarschijnlijk de goedkoopste en duurzaamste oplossing, en het past bij de afspraak dat je werkgever resources betaalt.

**Route B: Microsoft 365 E5-proefabonnement.**
Werkt zonder Visual Studio-abonnement, maar loopt af. Daarom: zet hem pas aan op het moment dat je hem nodig hebt, niet eerder. Omdat het traject twee lange tenantblokken heeft (M4 rond S43-S56 en M8 rond S97-S130), heb je met deze route waarschijnlijk **twee keer** een nieuwe proefomgeving nodig. Plan dat bewust in en exporteer je configuratie voor je hem kwijtraakt.

**Route C, terugvaloptie: Entra ID-proef in je eigen Azure-tenant.**
Geeft je de Entra-functies (Conditional Access, PIM, ID Protection, access reviews) zonder de Microsoft 365-werkbelastingen. Genoeg voor het grootste deel van SC-300, maar **niet** voor SharePoint-overexposure, Purview DSPM en Copilot-agents in SC-500, en niet voor het Purview-deel van SC-900. Voor die onderdelen val je dan terug op de documentatie en op demo-omgevingen.

**Afspraak:** beslis dit in **S43** en noteer in `werkpunten.md` welke route het wordt en wat de vervaldatum is. Zet de vervaldatum ook als notitie bij de eerste sessie van M8.

---

## 3. Azure: wat gratis is en wat geld kost

**Gratis of bijna gratis**
- Microsoft Learn-modules en de meeste sandbox-oefeningen in de browser.
- Entra ID-basisfuncties, gebruikers en groepen, app registrations, managed identities.
- Azure Policy-definities en toewijzingen, resource locks, RBAC.
- Bicep-templates schrijven en valideren met `what-if` zonder uit te rollen.
- Storage accounts met kleine hoeveelheden data.
- Een gratis Azure-account geeft bij start een tegoed en een aantal diensten die twaalf maanden gratis blijven. Controleer wat Microsoft nu precies aanbiedt.

**Kost geld zodra het draait, dus alleen aanzetten tijdens de sessie en daarna meteen opruimen**
- Virtuele machines en beheerde schijven (S76, S77, S153, S154).
- Azure Bastion (S153): wordt per uur afgerekend en is relatief duur.
- Azure Firewall (S152): een van de duurste diensten in dit traject, per uur plus dataverwerking.
- Application Gateway met WAF en Front Door (S83, S152).
- Azure Kubernetes Service (S155).
- Microsoft Sentinel en Log Analytics (S93, S162-S164): betaald per opgenomen gigabyte. Houd de ingestie klein en zet connectoren uit na de sessie.
- Defender for Cloud workload protection plans (S160): per resource per maand. Veel plannen hebben een proefperiode van 30 dagen; gebruik die bewust in het SC-500-blok en niet eerder.
- Microsoft Security Copilot (S165): wordt per compute-eenheid afgerekend en is de duurste dienst in de lijst. Overweeg hier een rondleiding in de documentatie in plaats van een eigen omgeving, tenzij je werkgever een omgeving heeft.

**Vaste regels voor elk Azure-lab**
1. Werk altijd in een aparte resourcegroep per lab, met een tag `lab=<sessie-id>`.
2. Zet aan het begin van de sessie een timer; ruim aan het eind de hele resourcegroep op.
3. Laat nooit een VM, Firewall, Bastion of AKS-cluster over het weekend staan.
4. Controleer je kosten wekelijks in Cost Management.

---

## 4. Budget inrichten (S58)

In S58 richt je dit in, vóór er iets duurs bestaat:
- Een **budget** op de subscription met een alarm op bijvoorbeeld 50%, 80% en 100%.
- Een **spending limit** als je accounttype dat ondersteunt.
- **Tags** per lab, zodat je achteraf ziet welke sessie geld kostte.
- Een wekelijkse herinnering om Cost Management te bekijken.

🔔 Signaalmoment: bespreek in S58 met je werkgever wie de labkosten draagt. Je werkgever betaalt al examens en resources. Een eigen Azure-subscription op bedrijfsrekening met een budgetlimiet is vaak eenvoudiger dan voorschieten.

---

## 5. Gratis alternatieven per duur onderdeel

| Duur onderdeel | Gratis of goedkoper alternatief |
|---|---|
| Azure Firewall | Microsoft Learn-sandbox en documentatie; NSG-labs doen het leeuwendeel van het begrip |
| Azure Bastion | Just-in-time VM-toegang oefenen met een kleine VM en die meteen opruimen |
| AKS | Container Apps of een lokale Kubernetes (kind of minikube) voor de concepten, AKS alleen voor de Defender-integratie |
| Sentinel | Microsoft Learn-oefeningen; eigen workspace alleen met een minimale connector en korte retentie |
| Security Copilot | Documentatie en demovideo's; alleen een echte omgeving als je werkgever er een heeft |
| Microsoft 365 E5 | Entra ID-proef (route C) voor de identiteitsonderwerpen |
| Oefenexamens | Officiële practice assessments waar ze bestaan; die zijn gratis |

---

## 6. Lokale labs (gratis, altijd beschikbaar)

- **VulnerableShop** in Docker: SQL injection, vanaf S02.
- **CodeLabs**: drie kwetsbare C#-fragmenten die je repareert, vanaf S31.
- **OWASP ZAP** tegen VulnerableShop op localhost, S133.
- **Trivy** en containerhardening, S134.
- **AD DS-lab**: een Windows Server-VM met Active Directory, vanaf S07. Deze VM heb je later weer nodig bij hybride identiteit (S105, S106), dus bewaar hem of bewaar het opbouwscript.

Alles hier draait op je eigen machine en kost niets. Richt de aanvallen nooit op iets anders dan deze labs en de platformen waar je expliciet toestemming voor hebt.

---

## 7. Controle: staan labs gepland op een moment dat de omgeving bestaat?

| Blok | Sessies | Omgeving | Beschikbaar? |
|---|---|---|---|
| M4 SC-900 | S43-S56 | M365-tenant | Ja, wordt in S43 aangezet |
| M5-M6 Azure | S57-S90 | Azure-subscription | Ja, vanaf S58 met budget |
| M7 KQL | S91-S96 | Log Analytics + Entra-logs | Ja, kleine workspace |
| M8 SC-300 | S97-S130 | M365-tenant met Entra P2 | Let op: bij route B moet hier een nieuwe proefomgeving komen |
| M9 DevSecOps | S131-S140 | Lokaal + GitHub + beetje Azure | Ja |
| M10 SC-500 | S141-S170 | Azure + M365-tenant | Let op: beide tegelijk nodig; plan de Defender-proefperiode hier |
