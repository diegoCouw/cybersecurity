# Agenda: sessies

Elke sessie is **±2,5 uur**. Bij 5 uur per week zijn dat twee sessies per week. Jij plant ze zelf: vul **Gepland** en **Gedaan** in (of zeg het mij, dan doe ik het). Als je een sessie overslaat of langer nodig hebt, schuiven we de rest op.

Totaal: **93 sessies**, ongeveer 232 uur, dus ongeveer 47 weken (±11 maanden) plus 3 tot 4 weken buffer. Dat past binnen jouw 6 tot 12 maanden.

De volgorde is een voorstel en hangt af van goedkeuring van het plan. Sessies die de Academy-app nodig hebben, kunnen pas vanaf de bijhorende fase; tot dan staat er een alternatief (externe labs).

Externe cursusinhoud wordt hier niet overgenomen: alleen verwijzingen. Exacte Microsoft Learn-modules neem ik op uit de actuele studiegids vlak voor de bijhorende sessies (examens veranderen vaak).

Status: ☐ gepland ☐ bezig ☑ klaar. Kolom *Wk* is de voorgestelde weekvolgorde, geen kalenderweek.


## M0 Start

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S01 | 1 | Accounts en omgeving: TryHackMe, HTB Academy, PortSwigger, persoonlijk Microsoft Learn-profiel (niet je werkaccount), Burp Suite Community. Lees README. | - | Accounts aangemaakt | | | |
| S02 | 1 | Kennismaking TryHackMe: eerste gratis rooms, AttackBox of eigen VM via OpenVPN uitproberen | TryHackMe (gratis rooms) | Welke rooms, hoe het ging | | | |

## M1 Fundamentals

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S03 | 2 | Netwerkbasis: OSI/TCP-IP, IP-adressen, poorten | TryHackMe Pre Security (https://tryhackme.com/path/outline/presecurity) | Rooms voltooid | | | |
| S04 | 2 | DNS, HTTP en HTTPS: bekijk eigen requests in browser-devtools en met curl | TryHackMe Pre Security + eigen oefening | Notitie: wat zie je in een request? | | | |
| S05 | 3 | Linux fundamentals: shell, rechten, processen | TryHackMe Linux-rooms | Rooms voltooid | | | |
| S06 | 3 | Windows security: accounts, groepen, NTLM/Kerberos op conceptniveau | TryHackMe Windows-rooms | Rooms voltooid | | | |
| S07 | 4 | Authenticatie en autorisatie, hashing en symmetrische/asymmetrische cryptografie | TryHackMe Cryptography-rooms + eigen C#-oefening (hash een wachtwoord) | Eigen code bewaard in src/ of resultaten/ | | | |
| S08 | 4 | TLS en certificaten (je werkt veel met certificaten): bekijk een certificaatketen, vervaldata, SAN | openssl/browser + MS-documentatie over PKI | Notitie: hoe werkt een keten | | | |
| S09 | 5 | Quiz en herhaling module 1; werkpunten bijwerken | Eigen quizzen in de Academy: Fundamentals en Fundamentals 2 | Score + werkpunten | | | |
| S10 | 5 | Boss module 1: afrondende gratis room/challenge zonder hints 🔔 Signaal: beoordeel of de gratis laag volstaat of betaalde cursussen nodig zijn (zie docs/aandachtspunten.md) | TryHackMe | Resultaat in resultaten/ | | | |

## SC-900

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S11 | 6 | SC-900 deel 1: concepten security, compliance, identity (Zero Trust, shared responsibility) | Microsoft Learn SC-900 learning path (via https://learn.microsoft.com/en-us/credentials/certifications/exams/sc-900/) | Notities | | | |
| S12 | 6 | SC-900 deel 2: Microsoft Entra (identity, authenticatie, Conditional Access op overzichtsniveau) | Microsoft Learn SC-900 | Notities | | | |
| S13 | 7 | SC-900 deel 3: Defender, Sentinel, Purview: wat doet wat | Microsoft Learn SC-900 | Notities | | | |
| S14 | 7 | SC-900 oefenexamen (Microsoft Learn Practice Assessment) en gaten dichten | Microsoft Learn Practice Assessment | Score in resultaten/ | | | |
| S15 | 8 | SC-900 examen (45 min, proctored via Pearson VUE). Boek vooraf; stem af met werkgever over voucher | Pearson VUE | Behaald? Score. Link naar transcript | | | |

## M2 Web Application Security

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S16 | 8 | OWASP Top 10 overzicht + PortSwigger leerpad starten; Burp instellen | https://portswigger.net/web-security/learning-paths | Leerpad gekozen | | | |
| S17 | 9 | SQL injection: theorie en eerste labs (verborgen data, login-bypass) | https://portswigger.net/web-security/sql-injection | Aantal labs opgelost | | | |
| S18 | 9 | SQL injection: UNION-aanvallen | https://portswigger.net/web-security/sql-injection/union-attacks | Labs opgelost | | | |
| S19 | 10 | SQL injection: blind + preventie. Schrijf de veilige C#-variant (parameterized query) | https://portswigger.net/web-security/sql-injection + eigen C# | Labs + eigen code | | | |
| S20 | 10 | Eigen SQLi-challenges in de lokale testapp: start VulnerableShop met Docker en los lab 1 en lab 2 op (Academy, menu Oefeningen) | Academy (VulnerableShop) | Gevonden? Hints gebruikt? | | | |
| S21 | 11 | Cross-site scripting: reflected en stored | https://portswigger.net/web-security/cross-site-scripting | Labs opgelost | | | |
| S22 | 11 | XSS DOM-based, CSP en preventie (output encoding in Razor/Blazor) | https://portswigger.net/web-security/cross-site-scripting + MS docs ASP.NET Core security | Labs + notitie | | | |
| S23 | 12 | CSRF en SameSite-cookies; antiforgery in ASP.NET Core | https://portswigger.net/web-security/csrf + MS docs | Labs opgelost | | | |
| S24 | 12 | Authenticatiekwetsbaarheden | https://portswigger.net/web-security/authentication | Labs opgelost | | | |
| S25 | 13 | Authenticatie in ASP.NET Core: lockout, wachtwoordbeleid, Identity. Bekijk jouw eigen aanpak | MS docs ASP.NET Core Identity | Notitie: wat zou je anders doen? | | | |
| S26 | 13 | Access control en IDOR | https://portswigger.net/web-security/access-control | Labs opgelost | | | |
| S27 | 14 | JWT-aanvallen en correcte validatie | https://portswigger.net/web-security/jwt | Labs opgelost | | | |
| S28 | 14 | OAuth 2.0 en OpenID Connect: aanvallen en juiste flows | https://portswigger.net/web-security/oauth | Labs opgelost | | | |
| S29 | 15 | API-testing | https://portswigger.net/web-security/learning-paths/api-testing | Labs opgelost | | | |
| S30 | 15 | ASP.NET Core security-checklist doornemen + quizzen Web Application Security en Web Application Security 2 (Academy) | MS docs ASP.NET Core security | Score | | | |
| S31 | 16 | Boss module 2: gemengde Practitioner-labs + beveilig een kwetsbare API (Academy, fase 4) | https://portswigger.net/web-security + Academy | Resultaat | | | |

## M3 Secure Software Development

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S32 | 16 | Secure coding C#: input validatie, model binding, over-posting | MS docs + OWASP Cheat Sheet Series | Eigen voorbeelden + code-opdracht 3 (path traversal) in de Academy | | | |
| S33 | 17 | Parameterized queries en valkuilen in ORMs (FromSqlRaw, string-interpolatie, Dapper) | MS docs EF Core + OWASP | Code-opdracht 1 (SQL injection herstellen) in de Academy | | | |
| S34 | 17 | Wachtwoord-hashing en ASP.NET Core Identity | MS docs + OWASP Password Storage Cheat Sheet | Code-opdracht 2 (wachtwoordopslag) in de Academy | | | |
| S35 | 18 | Cookie- vs bearer-authenticatie, token-validatieparameters correct instellen | MS docs | Code-oefening | | | |
| S36 | 18 | Autorisatiebeleid en resource-based authorization | MS docs | Code-oefening | | | |
| S37 | 19 | Secrets-beheer: user-secrets, omgevingsvariabelen, secret scanning, Key Vault (intro) | MS docs + GitHub secret scanning docs | Notitie | | | |
| S38 | 19 | Afhankelijkheden: dotnet list package --vulnerable, Dependabot, SBOM | MS docs + GitHub docs | Scan-resultaat van eigen project | | | |
| S39 | 20 | OWASP ASVS: kies niveau 1 en maak een checklist | OWASP ASVS | Checklist in docs/ | | | |
| S40 | 20 | Review van kwetsbare voorbeeldcode (uit de Academy of een bewust kwetsbaar voorbeeldproject): zoek 5 zwakke plekken met je ASVS-checklist. 🔔 Signaal: vanaf nu kan werkcode-beoordeling relevant worden (zie docs/aandachtspunten.md) | ASVS-checklist | Bevindingen in werkpunten.md | | | |
| S41 | 21 | Boss module 3: herhaal de drie code-opdrachten zonder hints, plus de quizzen Secure C# en Secure C# 2 | Academy (fase 4) | Score | | | |

## Azure-fundament (AZ-900-basis + AZ-104)

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S42 | 21 | Azure-basis: cloudconcepten, regio's, subscriptions, resource groups, kosten en shared responsibility. 🔔 Signaal: vraag de werkgever naar toegang tot betaalde leerplatformen en oefenexamens voor Azure (zie docs/aandachtspunten.md) | Microsoft Learn Azure-fundamentals (AZ-900-materiaal) | Notities | | | |
| S43 | 22 | Azure portal, CLI en PowerShell; eerste resources in een gratis Azure-account (controleer wat Microsoft nu aanbiedt en zet een kostenlimiet) | Microsoft Learn + MS docs | Account + kostenlimiet ingesteld | | | |
| S44 | 22 | Identiteiten en governance: Entra-gebruikers/groepen, Azure RBAC en scopes | Microsoft Learn AZ-104 (https://learn.microsoft.com/en-us/credentials/certifications/exams/az-104/) | Lab gedaan | | | |
| S45 | 23 | Governance: Azure Policy, resource locks, tags, management groups, kosten | Microsoft Learn AZ-104 | Lab gedaan | | | |
| S46 | 23 | ARM/Bicep: je eerste template implementeren | Microsoft Learn AZ-104 + Bicep-docs | Template bewaard | | | |
| S47 | 24 | Opslag: storage accounts, redundantie, toegang (SAS, firewall) | Microsoft Learn AZ-104 | Lab gedaan | | | |
| S48 | 24 | Compute: virtuele machines, schijven, beschikbaarheid | Microsoft Learn AZ-104 | Lab gedaan | | | |
| S49 | 25 | Containers en App Service, Container Apps | Microsoft Learn AZ-104 | Lab gedaan | | | |
| S50 | 25 | Virtuele netwerken: subnets, peering, routering | Microsoft Learn AZ-104 | Lab gedaan | | | |
| S51 | 26 | Netwerkbeveiliging basis: NSG's, DNS, load balancing | Microsoft Learn AZ-104 | Lab gedaan | | | |
| S52 | 26 | Monitoring en back-up: Azure Monitor, Log Analytics, alerts, Backup | Microsoft Learn AZ-104 | Lab gedaan | | | |
| S53 | 27 | Samenhangend lab: een kleine .NET-app in Azure met Bicep | Eigen lab | Documentatie | | | |
| S54 | 27 | AZ-104 oefenexamen (het oude Learn Practice Assessment wordt niet meer bijgewerkt; gebruik het nieuwe op AI Skills Navigator) | Microsoft Learn Practice Assessment | Score | | | |
| S55 | 28 | AZ-104 oefenexamen 2 en gaten dichten | Oefenexamen | Score | | | |
| S56 | 28 | AZ-104 examen (100 min). Hou rekening met de update van april 2026 (meer Entra ID, Container Apps, Azure Arc) | Pearson VUE | Behaald? Score | | | |

## SC-300 Identity and Access Administrator

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S57 | 29 | Testomgeving: gratis Azure-account of testtenant (controleer wat Microsoft nu aanbiedt); gebruikers en groepen in Entra | Microsoft Learn SC-300 (https://learn.microsoft.com/en-us/credentials/certifications/exams/sc-300/) | Tenant gereed | | | |
| S58 | 29 | Externe identiteiten (B2B/B2C-concepten), hybride identiteit | Microsoft Learn SC-300 | Notities | | | |
| S59 | 30 | MFA, passwordless, SSPR | Microsoft Learn SC-300 | Lab gedaan | | | |
| S60 | 30 | Conditional Access | Microsoft Learn SC-300 | Lab gedaan | | | |
| S61 | 31 | App registrations, enterprise apps, consent en permissions (raakt je dev-werk) | Microsoft Learn SC-300 | Lab gedaan | | | |
| S62 | 31 | Workload identities: managed identities en service principals | Microsoft Learn SC-300 | Lab gedaan | | | |
| S63 | 32 | Identity Protection en risicogebaseerde toegang | Microsoft Learn SC-300 | Notities | | | |
| S64 | 32 | PIM en access reviews | Microsoft Learn SC-300 | Lab gedaan | | | |
| S65 | 33 | Entitlement management en governance | Microsoft Learn SC-300 | Notities | | | |
| S66 | 33 | Samenhangend lab: bouw CA-beleid + PIM in je testtenant | Eigen lab | Documentatie van het lab | | | |
| S67 | 34 | SC-300 oefenexamen en gaten dichten | Microsoft Learn Practice Assessment | Score | | | |
| S68 | 34 | SC-300 examen (100 min). Controleer eerst of het Engelse examen is bijgewerkt | Pearson VUE | Behaald? Score | | | |

## SC-500 Cloud and AI Security Engineer

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S69 | 35 | Key Vault: toegang, rotatie, firewall | Microsoft Learn SC-500 (studiegids via Microsoft Learn) | Lab gedaan | | | |
| S70 | 35 | Managed identity voor een .NET-app naar Key Vault (hands-on, past bij je werk) | Eigen lab + MS docs | Code + notitie | | | |
| S71 | 36 | Opslag en databases beveiligen: Entra-auth, TDE, auditing, firewall | Microsoft Learn SC-500 | Lab gedaan | | | |
| S72 | 36 | Netwerk: NSG, ASG, Azure Firewall (netwerk is 25-30% van het examen) | Microsoft Learn SC-500 | Lab gedaan | | | |
| S73 | 37 | Private endpoints, service endpoints, WAF/Front Door | Microsoft Learn SC-500 | Lab gedaan | | | |
| S74 | 37 | Compute en app-platform beveiligen: VM's, containers, AKS/Container Apps, App Service | Microsoft Learn SC-500 | Lab gedaan | | | |
| S75 | 38 | AI-workloads en Purview: Foundry-guardrails, Entra Agent ID, DSPM | Microsoft Learn SC-500 | Notities | | | |
| S76 | 38 | Defender for Cloud: CSPM, aanbevelingen, workload-bescherming, regulatory compliance | Microsoft Learn SC-500 | Lab gedaan | | | |
| S77 | 39 | Sentinel: workspace en data connectors | Microsoft Learn SC-500 | Lab gedaan | | | |
| S78 | 39 | KQL-basis; detecteer verdachte aanmeldingen (koppelt aan module 6-challenge) | Microsoft Learn KQL | Query's bewaard | | | |
| S79 | 40 | Sentinel: analytics rules en automatisering | Microsoft Learn SC-500 | Lab gedaan | | | |
| S80 | 40 | Samenhangend lab: harden een Azure-voorbeeld met IaC (Bicep) | Eigen lab | Documentatie | | | |
| S81 | 41 | SC-500 oefenexamen 1 | Microsoft Learn Practice Assessment | Score | | | |
| S82 | 41 | SC-500 oefenexamen 2 en gaten dichten | Microsoft Learn Practice Assessment | Score | | | |
| S83 | 42 | SC-500 examen. Controleer vooraf prijs en studiegids | Pearson VUE | Behaald? Score | | | |

## M5 DevSecOps

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S84 | 42 | GitHub Actions: workflows en veilige instellingen (permissions, actions vastpinnen) | GitHub docs | Pipeline in repo | | | |
| S85 | 43 | Secrets in CI; OIDC naar Azure zonder opgeslagen secrets | GitHub docs + MS docs | Pipeline | | | |
| S86 | 43 | SAST: CodeQL en SonarQube (lokaal) | GitHub docs + SonarQube docs | Scanrapport | | | |
| S87 | 44 | SCA: Dependabot en OWASP Dependency-Check | GitHub docs + OWASP | Scanrapport | | | |
| S88 | 44 | DAST: OWASP ZAP tegen je lokale testapp (alleen localhost) | OWASP ZAP docs | Rapport | | | |
| S89 | 45 | Docker en container-scanning (non-root, minimale images, Trivy) | Docker + Trivy docs | Dockerfile + scanrapport | | | |
| S90 | 45 | IaC-security: scan Bicep/Terraform (bijv. Checkov, Defender for DevOps) | Tool-docs | Scanrapport | | | |
| S91 | 46 | Azure DevOps pipelines vergelijken met GitHub Actions; bouw een veilige pipeline voor de Academy-repo | MS docs + eigen werk | Pipeline | | | |
| S92 | 46 | Boss module 5 | Academy | Resultaat | | | |

## M6 Capstone

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S93 | 47 | Eindopdracht: threat model, beveilig een API, voeg CI-controles toe en schrijf een rapport. Opties erna: SC-200, AZ-104, een platformcertificaat | Eigen werk | Rapport in docs/ | | | |
