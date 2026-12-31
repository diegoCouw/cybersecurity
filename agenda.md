# Agenda: sessies

Elke sessie is **ongeveer 2,5 uur**. Bij 5 uur per week zijn dat twee sessies. Jij plant ze zelf: vul **Gepland** en **Gedaan** in, of meld het mij en ik doe het.

**177 sessies, ongeveer 442 uur.** Elke zevende week is een consolidatieweek zonder nieuwe stof: herhalen, werkpunten bijwerken, uitloop opvangen. Met dat ritme loopt het traject over ongeveer **104 weken, ongeveer 24 maanden**. Dat is bewust ruimer dan het oude plan van 11 maanden; zie `docs/leertraject.md` voor de onderbouwing en voor wat je kunt schrappen als je sneller wilt.

De kolom *Wk* is de voorgestelde weekvolgorde, geen kalenderweek. De bron vermeldt tussen haakjes of een sessie **(gratis)** is, **(kosten mogelijk)** heeft in Azure, of een **(proeftenant)** nodig heeft. Lees `docs/labs-en-licenties.md` vóór je aan M4 begint: daar staat wanneer je welke proefomgeving aanzet en hoe je de kosten beperkt.

Externe cursusinhoud wordt hier niet overgenomen, alleen verwijzingen. Exacte Microsoft Learn-modules haal ik uit de actuele studiegids vlak vóór het bijhorende blok, omdat examens vaak wijzigen.

Een 🔔 markeert een moment waarop je iets moet melden. Er zijn twee soorten:

- **🔔 Signaal**: er is een beslissing te nemen, bijvoorbeeld over betaalde cursussen, een testomgeving of het labbudget. Staat uitgewerkt in `docs/aandachtspunten.md`.
- **🔔 Bijwerken**: hier moet het plan zelf aangevuld worden. Meld het bij mij vóór je begint, dan haal ik de actuele studiegids erbij, vul ik de exacte Microsoft Learn-modules in en breid ik de Academy-catalogus uit voor die module. Studiegidsen wijzigen een paar keer per jaar, dus dat gebeurt bewust pas vlak voor het blok en niet nu.

Je hoeft dit niet te onthouden: ik controleer `docs/aandachtspunten.md` telkens als je een sessie meldt en zeg het dan zelf.



## M0 Start

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S01 | 1 | Accounts en omgeving: TryHackMe, HTB Academy, PortSwigger, persoonlijk Microsoft Learn-profiel (niet je werkaccount), Burp Suite Community. Lees README en docs/labs-en-licenties.md | Eigen opzet (gratis) | Accounts aangemaakt |  |  |  |
| S02 | 1 | Academy-app lokaal draaien, VulnerableShop met Docker starten, agenda leren bijhouden | Academy + Docker (gratis) | App draait, lab bereikbaar |  |  |  |

## M1 Fundamentals

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S03 | 2 | Netwerkbasis: OSI en TCP/IP, IP-adressen, poorten, routering | TryHackMe Pre Security https://tryhackme.com/path/outline/presecurity (gratis) | Rooms voltooid |  |  |  |
| S04 | 2 | DNS, HTTP en HTTPS: bekijk je eigen requests in devtools en met curl | TryHackMe Pre Security + eigen oefening (gratis) | Notitie: wat zie je in een request |  |  |  |
| S05 | 3 | Linux fundamentals: shell, rechten, processen, logbestanden | TryHackMe Linux-rooms (gratis) | Rooms voltooid |  |  |  |
| S06 | 3 | Windows security: accounts, groepen, rechten, NTLM en Kerberos op conceptniveau | TryHackMe Windows-rooms (gratis) | Rooms voltooid |  |  |  |
| S07 | 4 | Active Directory Domain Services: domein, OU, groepen, GPO, LDAP, Kerberos in de praktijk. Voorkennis die SC-300 expliciet verwacht | TryHackMe AD-rooms of lokale VM met AD DS (gratis) | Lab gedaan, notitie over OU en GPO |  |  |  |
| S08 | 4 | Cryptografie: hashing, symmetrisch en asymmetrisch, sleutelbeheer. Hash een wachtwoord in C# | TryHackMe Cryptography + eigen C#-oefening (gratis) | Eigen code in resultaten/ |  |  |  |
| S09 | 5 | TLS, PKI en certificaten: certificaatketen, vervaldata, SAN, revocatie | openssl en browser + Microsoft-documentatie over PKI (gratis) | Notitie: hoe werkt een keten |  |  |  |
| S10 | 5 | Threat modeling basis: STRIDE, data flow diagrams, trust boundaries. Model een eenvoudige webapplicatie | OWASP Threat Modeling + eigen oefening (gratis) | Diagram in resultaten/ |  |  |  |
| S11 | 6 | Quiz module 1 (Fundamentals en Fundamentals 2) en werkpunten bijwerken | Academy (gratis) | Score en werkpunten |  |  |  |
| S12 | 6 | Boss module 1: afrondende gratis room zonder hints. 🔔 Signaal: beoordeel of de gratis laag volstaat of betaalde cursussen nodig zijn (zie docs/aandachtspunten.md) | TryHackMe (gratis) | Resultaat in resultaten/ |  |  |  |

## M2 Web Application Security

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S13 | 8 | OWASP Top 10 overzicht, PortSwigger-leerpad starten, Burp Suite instellen | https://portswigger.net/web-security/learning-paths (gratis) | Leerpad gekozen, Burp werkt |  |  |  |
| S14 | 8 | SQL injection: theorie en eerste labs (verborgen data, login-bypass) | https://portswigger.net/web-security/sql-injection (gratis) | Aantal labs opgelost |  |  |  |
| S15 | 9 | SQL injection: UNION-aanvallen en database-enumeratie | https://portswigger.net/web-security/sql-injection/union-attacks (gratis) | Labs opgelost |  |  |  |
| S16 | 9 | SQL injection: blind en op tijd gebaseerd, plus preventie op hoofdlijnen | https://portswigger.net/web-security/sql-injection (gratis) | Labs opgelost |  |  |  |
| S17 | 10 | Eigen SQLi-labs in VulnerableShop: lab 1 en lab 2 oplossen | Academy VulnerableShop (gratis) | Vlaggen en aantal hints |  |  |  |
| S18 | 10 | Cross-site scripting: reflected en stored | https://portswigger.net/web-security/cross-site-scripting (gratis) | Labs opgelost |  |  |  |
| S19 | 11 | XSS: DOM-based, contexten en Content Security Policy | https://portswigger.net/web-security/cross-site-scripting (gratis) | Labs en notitie over CSP |  |  |  |
| S20 | 11 | CSRF en SameSite-cookies | https://portswigger.net/web-security/csrf (gratis) | Labs opgelost |  |  |  |
| S21 | 12 | Authenticatiekwetsbaarheden: brute force, 2FA-bypass, wachtwoordherstel | https://portswigger.net/web-security/authentication (gratis) | Labs opgelost |  |  |  |
| S22 | 12 | Access control en IDOR: horizontale en verticale escalatie | https://portswigger.net/web-security/access-control (gratis) | Labs opgelost |  |  |  |
| S23 | 13 | Path traversal, bestandsupload en SSRF | https://portswigger.net/web-security/file-path-traversal en /file-upload en /ssrf (gratis) | Labs opgelost |  |  |  |
| S24 | 13 | Command injection en onveilige deserialisatie | https://portswigger.net/web-security/os-command-injection en /deserialization (gratis) | Labs opgelost |  |  |  |
| S25 | 15 | JWT-aanvallen en correcte validatie | https://portswigger.net/web-security/jwt (gratis) | Labs opgelost |  |  |  |
| S26 | 15 | OAuth 2.0 en OpenID Connect: aanvallen en de juiste flows | https://portswigger.net/web-security/oauth (gratis) | Labs opgelost |  |  |  |
| S27 | 16 | API-testing: ontdekken, massa-toewijzing, server-side parameter pollution | https://portswigger.net/web-security/learning-paths/api-testing (gratis) | Labs opgelost |  |  |  |
| S28 | 16 | Race conditions en fouten in bedrijfslogica | https://portswigger.net/web-security/race-conditions en /logic-flaws (gratis) | Labs opgelost |  |  |  |
| S29 | 17 | Consolidatie module 2: quizzen Web Application Security 1 en 2, werkpunten bijwerken | Academy (gratis) | Score en werkpunten |  |  |  |
| S30 | 17 | Boss module 2: gemengde Practitioner-labs zonder hints | https://portswigger.net/web-security/all-labs (gratis) | Resultaat in resultaten/ |  |  |  |

## M3 Secure Development in .NET

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S31 | 18 | Secure coding in C#: invoervalidatie, model binding, over-posting. Code-opdracht 3 (path traversal) | Microsoft-documentatie en OWASP Cheat Sheets + Academy (gratis) | Opdracht opgelost |  |  |  |
| S32 | 18 | Parameterized queries en valkuilen in EF Core en Dapper. Code-opdracht 1 (SQL injection herstellen) | Microsoft-documentatie EF Core + Academy (gratis) | Opdracht opgelost |  |  |  |
| S33 | 19 | Wachtwoordopslag en ASP.NET Core Identity. Code-opdracht 2 (wachtwoordopslag) | OWASP Password Storage Cheat Sheet + Academy (gratis) | Opdracht opgelost |  |  |  |
| S34 | 19 | Cookie- versus bearer-authenticatie, token-validatieparameters correct instellen | Microsoft-documentatie (gratis) | Code-oefening in resultaten/ |  |  |  |
| S35 | 20 | Autorisatiebeleid, policies, claims en resource-based authorization | Microsoft-documentatie (gratis) | Code-oefening in resultaten/ |  |  |  |
| S36 | 20 | Verdediging tegen XSS en CSRF in ASP.NET Core: output encoding, antiforgery, security headers en CSP. Toepassing van wat je in M2 aanviel | Microsoft-documentatie ASP.NET Core security (gratis) | Headers en CSP toegepast in de Academy |  |  |  |
| S37 | 22 | Secrets-beheer: user secrets, omgevingsvariabelen, Key Vault op introniveau, secret scanning | Microsoft-documentatie + GitHub secret scanning (gratis) | Notitie en scan van eigen repo |  |  |  |
| S38 | 22 | Afhankelijkheden en toeleveringsketen: dotnet list package --vulnerable, Dependabot, SBOM genereren | Microsoft-documentatie + GitHub docs (gratis) | Scanresultaat en SBOM in resultaten/ |  |  |  |
| S39 | 23 | Logging en detectie vanuit de ontwikkelaar: wat loggen, wat nooit loggen, log injection, correlatie-id's | OWASP Logging Cheat Sheet + eigen app (gratis) | Logging-afspraken in docs/ |  |  |  |
| S40 | 23 | OWASP ASVS niveau 1: maak een checklist voor je eigen soort applicaties | OWASP ASVS (gratis) | Checklist in docs/ |  |  |  |
| S41 | 24 | Threat model van je eigen Academy-app met STRIDE, daarna review van kwetsbare voorbeeldcode met je ASVS-checklist. 🔔 Signaal: vanaf nu kan werkcode-beoordeling relevant worden (zie docs/aandachtspunten.md) | Eigen app + ASVS-checklist (gratis) | Threat model en bevindingen in werkpunten.md |  |  |  |
| S42 | 24 | Boss module 3: drie code-opdrachten zonder hints plus de quizzen Secure C# 1 en 2 | Academy (gratis) | Score in resultaten/ |  |  |  |

## M4 Microsoft-ecosysteem en SC-900

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S43 | 25 | 🔔 Bijwerken: meld dit bij mij vóór je begint, dan haal ik de actuele studiegids erbij en vul ik de agenda en de Academy-catalogus aan voor deze module. Testomgeving opzetten: Microsoft 365-proeftenant met Entra ID. Noteer de vervaldatum. 🔔 Signaal: vraag je werkgever naar een leer- of developertenant (zie docs/labs-en-licenties.md) | Microsoft 365 Developer Program of E5-proef (proeftenant) | Tenant gereed, vervaldatum genoteerd |  |  |  |
| S44 | 25 | SC-900 domein 1 (10-15%): shared responsibility, defense in depth, Zero Trust, versleuteling en hashing, GRC, identiteitsconcepten, directory services en federatie | Microsoft Learn SC-900-leerpad (gratis) | Notities |  |  |  |
| S45 | 26 | SC-900 domein 2 deel 1 (25-30%): Microsoft Entra ID, identiteitstypen inclusief workload identities, hybride identiteit | Microsoft Learn SC-900 + eigen proeftenant (proeftenant) | Notities en rondleiding in de tenant |  |  |  |
| S46 | 26 | SC-900 domein 2 deel 2: authenticatiemethoden, MFA, wachtwoordbeleid en -bescherming | Microsoft Learn SC-900 + proeftenant (proeftenant) | MFA aangezet in de proeftenant |  |  |  |
| S47 | 27 | SC-900 domein 2 deel 3: Conditional Access, Entra-rollen en RBAC, ID Governance, access reviews, PIM, ID Protection op overzichtsniveau | Microsoft Learn SC-900 + proeftenant (proeftenant) | Notities |  |  |  |
| S48 | 27 | SC-900 domein 3 deel 1 (35-40%): Azure-infrastructuurbeveiliging: DDoS Protection, Azure Firewall, WAF, netwerksegmentatie, NSG, Bastion, Key Vault | Microsoft Learn SC-900 (gratis) | Notities met een eigen schema |  |  |  |
| S49 | 29 | SC-900 domein 3 deel 2: Defender for Cloud, CSPM, security policies en aanbevelingen, cloud workload protection | Microsoft Learn SC-900 (gratis) | Notities |  |  |  |
| S50 | 29 | SC-900 domein 3 deel 3: Microsoft Sentinel, de begrippen SIEM en SOAR, detectie en respons | Microsoft Learn SC-900 (gratis) | Notities |  |  |  |
| S51 | 30 | SC-900 domein 3 deel 4: Defender XDR-familie: Office 365, Endpoint, Cloud Apps, Identity, Vulnerability Management, Threat Intelligence en het Defender-portaal | Microsoft Learn SC-900 + Defender-portaal in de proeftenant (proeftenant) | Rondleiding gedaan, notities |  |  |  |
| S52 | 30 | SC-900 domein 4 deel 1 (20-25%): Service Trust Portal, privacyprincipes, Purview-portaal, Compliance Manager en compliance score | Microsoft Learn SC-900 + proeftenant (proeftenant) | Notities |  |  |  |
| S53 | 31 | SC-900 domein 4 deel 2: dataclassificatie, Content en Activity explorer, gevoeligheidslabels, DLP, records management, retentiebeleid | Microsoft Learn SC-900 + Purview in de proeftenant (proeftenant) | Label en DLP-beleid geprobeerd |  |  |  |
| S54 | 31 | SC-900 domein 4 deel 3: insider risk management, eDiscovery en audit in Purview | Microsoft Learn SC-900 + proeftenant (proeftenant) | Notities |  |  |  |
| S55 | 32 | SC-900 oefenexamen en gaten dichten per domein | Microsoft Practice Assessment via AI Skills Navigator (gratis) | Score per domein in resultaten/ |  |  |  |
| S56 | 32 | SC-900 examen. Boek pas als je oefenexamens consequent 85% of meer halen | Pearson VUE (kosten: werkgever betaalt) | Behaald, score, link naar transcript |  |  |  |

## M5 Azure-fundament, CLI en IaC

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S57 | 33 | 🔔 Bijwerken: meld dit bij mij vóór je begint, dan haal ik de actuele studiegids erbij en vul ik de agenda en de Academy-catalogus aan voor deze module. Cloudconcepten op AZ-900-niveau: servicemodellen, regio's, availability zones, subscriptions, resource groups, shared responsibility | Microsoft Learn Azure Fundamentals (gratis) | Notities |  |  |  |
| S58 | 33 | Azure-account aanmaken, kostenbeheer inrichten: budget, kostenalarm, spending limit, tags voor kostentoewijzing. 🔔 Signaal: stem met je werkgever af wie de labkosten draagt | Azure-portaal (kosten mogelijk) | Budget en alarm ingesteld, screenshot in resultaten/ |  |  |  |
| S59 | 34 | Azure CLI: resources maken, opvragen en opruimen vanaf de opdrachtregel | Microsoft-documentatie Azure CLI (kosten mogelijk) | Scriptje in resultaten/ |  |  |  |
| S60 | 34 | PowerShell-basis voor beheer: pipeline, objecten, filters, scripts. Voorkennis die AZ-104 en SC-300 expliciet verwachten | Microsoft Learn PowerShell (gratis) | Oefeningen in resultaten/ |  |  |  |
| S61 | 36 | Az PowerShell en Microsoft Graph PowerShell: Azure-resources en Entra-objecten beheren vanuit scripts | Microsoft-documentatie Az en Microsoft Graph PowerShell (proeftenant) | Script dat gebruikers en groepen aanmaakt |  |  |  |
| S62 | 36 | Bicep deel 1: syntaxis, resources, parameters, een eerste template uitrollen | Microsoft Learn Bicep (kosten mogelijk) | Template in de repo |  |  |  |
| S63 | 37 | Bicep deel 2: modules, outputs, what-if, deployment scopes | Microsoft Learn Bicep (kosten mogelijk) | Template uitgebreid |  |  |  |
| S64 | 37 | Azure Resource Graph, naamgeving en tagging als basis voor governance | Microsoft-documentatie (kosten mogelijk) | Query's en naamgevingsconventie in docs/ |  |  |  |
| S65 | 38 | Identiteiten in Azure: Entra-gebruikers en groepen, Azure RBAC, scopes en overerving | Microsoft Learn AZ-104 (proeftenant) | Lab gedaan |  |  |  |
| S66 | 38 | Governance: Azure Policy, resource locks, management groups | Microsoft Learn AZ-104 (kosten mogelijk) | Policy toegewezen in een testresourcegroep |  |  |  |
| S67 | 39 | Samenhangend lab: een kleine .NET-app in Azure uitrollen met Bicep, daarna alles opruimen | Eigen lab (kosten mogelijk) | Documentatie en opruimbewijs |  |  |  |
| S68 | 39 | Consolidatie module 5: herhaal M1 en M3, en toets of je Azure-basis zit | Academy en eigen notities (gratis) | Werkpunten bijgewerkt |  |  |  |

## M6 AZ-104 Azure Administrator

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S69 | 40 | 🔔 Bijwerken: meld dit bij mij vóór je begint, dan haal ik de actuele studiegids erbij en vul ik de agenda en de Academy-catalogus aan voor deze module. AZ-104 domein 1 (20-25%): Entra-gebruikers en groepen beheren, inclusief bulkbewerkingen met PowerShell | Microsoft Learn AZ-104 https://learn.microsoft.com/en-us/certifications/resources/study-guides/az-104 (proeftenant) | Lab gedaan |  |  |  |
| S70 | 40 | AZ-104 domein 1: toegang tot Azure-resources, ingebouwde en custom rollen, roltoewijzingen | Microsoft Learn AZ-104 (kosten mogelijk) | Custom rol gemaakt |  |  |  |
| S71 | 41 | AZ-104 domein 1: subscriptions en governance, policy, locks, management groups, kostenbeheer | Microsoft Learn AZ-104 (kosten mogelijk) | Lab gedaan |  |  |  |
| S72 | 41 | AZ-104 domein 2 (15-20%): storage accounts, soorten, redundantie en replicatie | Microsoft Learn AZ-104 (kosten mogelijk) | Lab gedaan |  |  |  |
| S73 | 43 | AZ-104 domein 2: toegang tot opslag met SAS, toegangssleutels en Entra-autorisatie, plus storage firewall | Microsoft Learn AZ-104 (kosten mogelijk) | Lab gedaan |  |  |  |
| S74 | 43 | AZ-104 domein 2: Azure Files en Blob Storage, toegangslagen, lifecycle management, AzCopy en Storage Explorer | Microsoft Learn AZ-104 (kosten mogelijk) | Lab gedaan |  |  |  |
| S75 | 44 | AZ-104 domein 3 (20-25%): uitrol automatiseren met ARM-templates en Bicep, template specs | Microsoft Learn AZ-104 (kosten mogelijk) | Template in de repo |  |  |  |
| S76 | 44 | AZ-104 domein 3: virtuele machines maken en configureren, schijven, extensies | Microsoft Learn AZ-104 (kosten mogelijk) | VM-lab gedaan en opgeruimd |  |  |  |
| S77 | 45 | AZ-104 domein 3: beschikbaarheid, availability sets en zones, Virtual Machine Scale Sets | Microsoft Learn AZ-104 (kosten mogelijk) | Lab gedaan |  |  |  |
| S78 | 45 | AZ-104 domein 3: containers, Azure Container Instances, Container Apps en Container Registry | Microsoft Learn AZ-104 (kosten mogelijk) | Lab gedaan |  |  |  |
| S79 | 46 | AZ-104 domein 3: Azure App Service, plannen, deployment slots, schaling en netwerkinstellingen | Microsoft Learn AZ-104 (kosten mogelijk) | Lab gedaan |  |  |  |
| S80 | 46 | AZ-104 domein 4 (15-20%): virtuele netwerken, subnets, peering, user defined routes | Microsoft Learn AZ-104 (kosten mogelijk) | Lab gedaan |  |  |  |
| S81 | 47 | AZ-104 domein 4: veilige toegang tot netwerken, NSG en ASG, service endpoints en private endpoints | Microsoft Learn AZ-104 (kosten mogelijk) | Lab gedaan |  |  |  |
| S82 | 47 | AZ-104 domein 4: naamresolutie met Azure DNS en private DNS zones | Microsoft Learn AZ-104 (kosten mogelijk) | Lab gedaan |  |  |  |
| S83 | 48 | AZ-104 domein 4: load balancing met Load Balancer, Application Gateway, Front Door en Traffic Manager | Microsoft Learn AZ-104 (kosten mogelijk) | Lab gedaan |  |  |  |
| S84 | 48 | AZ-104 domein 5 (10-15%): Azure Monitor, metrics, alerts, Log Analytics (eenvoudige KQL-query's lezen) en Network Watcher | Microsoft Learn AZ-104 (kosten mogelijk) | Lab gedaan |  |  |  |
| S85 | 50 | AZ-104 domein 5: back-up en herstel met Azure Backup, Site Recovery en VM-snapshots | Microsoft Learn AZ-104 (kosten mogelijk) | Lab gedaan |  |  |  |
| S86 | 50 | Samenhangend lab: volledige omgeving met Bicep uitrollen, monitoren en opruimen | Eigen lab (kosten mogelijk) | Documentatie in resultaten/ |  |  |  |
| S87 | 51 | AZ-104 oefenexamen 1 en gaten dichten per domein | Practice Assessment via AI Skills Navigator (gratis) | Score per domein |  |  |  |
| S88 | 51 | AZ-104 oefenexamen 2. Examen boeken bij 85% of meer | Practice Assessment (gratis) | Score |  |  |  |
| S89 | 52 | AZ-104 examen (ongeveer 100 tot 120 minuten) | Pearson VUE (kosten: werkgever betaalt) | Behaald, score |  |  |  |
| S90 | 52 | Consolidatie en reserve: herkansing of gaten dichten na het examen | Eigen keuze (gratis) | Werkpunten bijgewerkt |  |  |  |

## M7 KQL, logging en monitoring

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S91 | 53 | 🔔 Bijwerken: meld dit bij mij vóór je begint, dan haal ik de actuele studiegids erbij en vul ik de agenda en de Academy-catalogus aan voor deze module. KQL-basis: where, project, summarize, extend, sorteren en tijdfilters | Microsoft Learn KQL + Log Analytics demo-omgeving (gratis) | Query's in resultaten/ |  |  |  |
| S92 | 53 | KQL gevorderd: join, union, parse, make-series, functies en materialized views | Microsoft Learn KQL (gratis) | Query's in resultaten/ |  |  |  |
| S93 | 54 | Log Analytics: workspaces, tabellen, retentie en wat ingestie kost | Microsoft-documentatie (kosten mogelijk) | Workspace gemaakt, kosten begrepen |  |  |  |
| S94 | 54 | Diagnostic settings: Entra-aanmeld- en auditlogs naar Log Analytics, storage en Event Hubs | Microsoft-documentatie (proeftenant) | Diagnostics ingesteld |  |  |  |
| S95 | 55 | Workbooks, rapportage en Identity Secure Score | Microsoft-documentatie (proeftenant) | Workbook gemaakt |  |  |  |
| S96 | 55 | Consolidatie: schrijf zelf drie detectiequery's op Entra-aanmeldlogs | Eigen lab (proeftenant) | Query's in resultaten/ |  |  |  |

## M8 Identity deep dive en SC-300

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S97 | 57 | 🔔 Bijwerken: meld dit bij mij vóór je begint, dan haal ik de actuele studiegids erbij en vul ik de agenda en de Academy-catalogus aan voor deze module. Let vooral op de SC-300-update van 2027-01-26. Tenantbeheer: tenantproperties, gebruikers-, groeps- en apparaatinstellingen, company branding, domeinen | Microsoft Learn SC-300 https://learn.microsoft.com/en-us/credentials/certifications/exams/sc-300/ (proeftenant) | Lab gedaan |  |  |  |
| S98 | 57 | Entra-rollen: ingebouwd en custom, effectieve permissies, administratieve eenheden en custom security attributes | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S99 | 58 | Gebruikers en groepen: levenscyclus, dynamische groepen, licenties toewijzen en rapporteren | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S100 | 58 | Bulkbewerkingen met het Entra-beheercentrum en Microsoft Graph PowerShell | Microsoft Learn SC-300 (proeftenant) | Script in resultaten/ |  |  |  |
| S101 | 59 | Apparaten: device join en registratie in Entra ID, Windows Hello for Business | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S102 | 59 | Externe identiteiten: B2B, external collaboration settings, gasten uitnodigen en beheren | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S103 | 60 | Cross-tenant access settings en cross-tenant synchronisatie | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S104 | 60 | Externe identity providers: SAML en WS-Fed, en sociale providers | Microsoft Learn SC-300 (proeftenant) | Notities en configuratie |  |  |  |
| S105 | 61 | Hybride identiteit deel 1: Microsoft Entra Connect Sync en password hash synchronisatie | Microsoft Learn SC-300 + AD DS-lab uit M1 (proeftenant) | Lab gedaan |  |  |  |
| S106 | 61 | Hybride identiteit deel 2: Cloud Sync, pass-through authentication, seamless SSO, Connect Health en migratie weg van AD FS | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S107 | 62 | Authenticatiemethoden: certificaatgebaseerde authenticatie, Temporary Access Pass, Authenticator en passkeys (FIDO2) | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S108 | 62 | MFA tenant-breed, self-service password reset, Entra password protection, Entra Kerberos voor hybride identiteiten | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S109 | 64 | Conditional Access deel 1: beleid plannen, assignments, controls en templates | Microsoft Learn SC-300 (proeftenant) | Beleid gemaakt in rapportagemodus |  |  |  |
| S110 | 64 | Conditional Access deel 2: sessiebeheer, device-restricties, continuous access evaluation, authentication context en protected actions. Testen en problemen oplossen | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S111 | 65 | Microsoft Entra ID Protection: gebruikersrisico, aanmeldrisico, registratiecampagnes, risky workload identities onderzoeken | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S112 | 65 | Global Secure Access deel 1: clients uitrollen en Microsoft Entra Private Access | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S113 | 66 | Global Secure Access deel 2: Microsoft Entra Internet Access en het Microsoft-traffic profile | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S114 | 66 | Workload identities: managed identities, service principals en wanneer je wat kiest | Microsoft Learn SC-300 (kosten mogelijk) | Lab gedaan |  |  |  |
| S115 | 67 | App registrations: authenticatie instellen, API-permissies, app roles, consent en toestemmingsbeleid | Microsoft Learn SC-300 (proeftenant) | Eigen app geregistreerd |  |  |  |
| S116 | 67 | Enterprise applications: SSO, SaaS-integratie, Application Proxy voor on-premises apps, app collections | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S117 | 68 | Defender for Cloud Apps deel 1: cloud discovery, connected apps en de cloud app catalog | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S118 | 68 | Defender for Cloud Apps deel 2: Conditional Access app control, access- en sessiebeleid, beleid voor OAuth-apps | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S119 | 69 | Workload identities beveiligen in de praktijk: certificaten en secrets van app registrations, risky workload identities, en wat jij als ontwikkelaar anders gaat doen | Microsoft Learn SC-300 + eigen app (proeftenant) | Notitie met concrete wijzigingen |  |  |  |
| S120 | 69 | Entitlement management: catalogi en access packages ontwerpen, toegangsaanvragen afhandelen | Microsoft Learn SC-300 (proeftenant) | Access package gemaakt |  |  |  |
| S121 | 71 | Terms of use, connected organizations en de levenscyclus van externe gebruikers | Microsoft Learn SC-300 (proeftenant) | Lab gedaan |  |  |  |
| S122 | 71 | Access reviews plannen, maken, opvolgen en afhandelen | Microsoft Learn SC-300 (proeftenant) | Review uitgevoerd |  |  |  |
| S123 | 72 | Privileged Identity Management deel 1: Entra-rollen in PIM, instellingen, toewijzingen, aanvraag- en goedkeuringsproces | Microsoft Learn SC-300 (proeftenant) | PIM ingericht |  |  |  |
| S124 | 72 | Privileged Identity Management deel 2: Azure-resources in PIM, PIM voor groepen, auditgeschiedenis en rapporten, noodtoegangsaccounts | Microsoft Learn SC-300 (proeftenant) | Break-glass account aangemaakt en getest |  |  |  |
| S125 | 73 | Identiteitsactiviteit monitoren: aanmeld-, audit- en provisioninglogs, diagnostic settings, KQL-query's, workbooks en Identity Secure Score | Microsoft Learn SC-300 + wat je in M7 leerde (proeftenant) | Query's en workbook in resultaten/ |  |  |  |
| S126 | 73 | Samenhangend lab: bouw Conditional Access, PIM en een access package samen in je proeftenant en documenteer het ontwerp | Eigen lab (proeftenant) | Documentatie in resultaten/ |  |  |  |
| S127 | 74 | SC-300 oefenexamen 1 en gaten dichten per domein | Practice Assessment via AI Skills Navigator (gratis) | Score per domein |  |  |  |
| S128 | 74 | SC-300 oefenexamen 2. 🔔 Bijwerken: meld dit, dan vergelijk ik de actuele studiegids met de agenda voor je boekt | Practice Assessment + examenpagina (gratis) | Score |  |  |  |
| S129 | 75 | SC-300 examen (100 minuten) | Pearson VUE (kosten: werkgever betaalt) | Behaald, score |  |  |  |
| S130 | 75 | Consolidatie en reserve: herkansing of gaten dichten | Eigen keuze (gratis) | Werkpunten bijgewerkt |  |  |  |

## M9 DevSecOps en toeleveringsketen

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S131 | 76 | 🔔 Bijwerken: meld dit bij mij vóór je begint, dan haal ik de actuele studiegids erbij en vul ik de agenda en de Academy-catalogus aan voor deze module. GitHub Actions: workflows, permissies zo klein mogelijk, acties vastpinnen op SHA, environments | GitHub-documentatie (gratis) | Pipeline in de repo |  |  |  |
| S132 | 76 | Secrets in CI en federatieve aanmelding met OIDC naar Azure zonder opgeslagen secrets | GitHub- en Microsoft-documentatie (kosten mogelijk) | Pipeline die zonder secret naar Azure deployt |  |  |  |
| S133 | 78 | SAST: CodeQL op je eigen repo, bevindingen beoordelen en vals-positieven afhandelen | GitHub-documentatie (gratis) | Scanrapport in resultaten/ |  |  |  |
| S134 | 78 | SCA en SBOM: Dependabot, OWASP Dependency-Check, een SBOM publiceren bij je build | GitHub- en OWASP-documentatie (gratis) | Scanrapport en SBOM |  |  |  |
| S135 | 79 | DAST: OWASP ZAP tegen VulnerableShop, alleen op localhost | OWASP ZAP-documentatie (gratis) | Rapport in resultaten/ |  |  |  |
| S136 | 79 | Containerbeveiliging: non-root, minimale images, Trivy, image-ondertekening | Docker- en Trivy-documentatie (gratis) | Dockerfile en scanrapport |  |  |  |
| S137 | 80 | IaC-security: je eigen Bicep scannen met Checkov of Defender for DevOps | Tooldocumentatie (kosten mogelijk) | Scanrapport |  |  |  |
| S138 | 80 | Toeleveringsketen: provenance, ondertekende builds, artefactbeheer en afhankelijkheidsbeleid | GitHub-documentatie en SLSA (gratis) | Notitie in docs/ |  |  |  |
| S139 | 81 | Eindopdracht module 9: een veilige pipeline voor de Academy-repo met SAST, SCA, DAST en IaC-scan | Eigen werk (gratis) | Pipeline groen in CI |  |  |  |
| S140 | 81 | Consolidatie module 9 en werkpunten bijwerken | Academy (gratis) | Werkpunten bijgewerkt |  |  |  |

## M10 SC-500 Cloud and AI Security Engineer

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S141 | 82 | 🔔 Bijwerken: meld dit bij mij vóór je begint, dan haal ik de actuele studiegids erbij en vul ik de agenda en de Academy-catalogus aan voor deze module. SC-500 domein 1 (20-25%): Key Vault uitrollen en instellen, RBAC versus access policies. 🔔 Signaal: controleer welk oefenmateriaal en welke Defender-proefperiodes er nu zijn (zie docs/aandachtspunten.md) | Microsoft Learn SC-500 https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/sc-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S142 | 82 | Key Vault beveiligen: firewall, private endpoint, sleutels, secrets en certificaten beheren, automatische rotatie, Defender for Key Vault | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S143 | 83 | Managed identity voor een .NET-app naar Key Vault, zonder secrets in configuratie | Eigen lab + Microsoft-documentatie (kosten mogelijk) | Code en notitie in resultaten/ |  |  |  |
| S144 | 83 | Toegang beveiligen met Entra ID vanuit SC-500-invalshoek: PIM, Conditional Access ook voor workload identities, authenticatiemethoden, OAuth-permissies en consent | Microsoft Learn SC-500 (proeftenant) | Lab gedaan |  |  |  |
| S145 | 85 | Governance: Azure Policy met deny en deployIfNotExists, custom rollen, resource locks, te ruime toegang opsporen en herstellen, beveiligingsinstellingen van Azure Backup | Microsoft Learn SC-500 (kosten mogelijk) | Policy's toegepast |  |  |  |
| S146 | 85 | Regulatory compliance beoordelen in Defender for Cloud en beveiligingscontroles uitrollen via infrastructure as code | Microsoft Learn SC-500 + eigen Bicep (kosten mogelijk) | Compliance-rapport en template |  |  |  |
| S147 | 86 | SC-500 domein 2 (25-30%): storage accounts hardenen, gedeelde sleutels uitschakelen, TLS afdwingen, firewallregels, Defender for Storage | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S148 | 86 | Databases beveiligen: platformbeveiliging in Azure SQL, Entra-authenticatie, auditing, Defender for Databases | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S149 | 87 | Netwerk deel 1: NSG en ASG, effectieve regels beoordelen met Network Watcher | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S150 | 87 | Netwerk deel 2: Azure Virtual Network Manager, beveiliging van Azure Virtual WAN en van VPN-verbindingen | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S151 | 88 | Netwerk deel 3: private endpoints en Private Link voor PaaS, en Microsoft Entra Private Access | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S152 | 88 | Netwerk deel 4: Azure Firewall, Web Application Firewall en Front Door | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan, let op de kosten van Azure Firewall |  |  |  |
| S153 | 89 | SC-500 domein 3 (20-25%): servers en VM's: schijfversleuteling, Azure Bastion, just-in-time VM-toegang | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S154 | 89 | Servers deel 2: Azure Arc voor hybride en multicloud, Defender for Servers, agentless scanning, EDR, Azure Machine Configuration, secure boot en vTPM | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S155 | 90 | Containers beveiligen: Defender for Containers, AKS, Container Registry, Container Apps en Container Instances | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S156 | 90 | Applicatieplatform beveiligen: App Service, Azure Functions, Logic Apps, Web Application Firewall en back-end API-bescherming met API Management | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S157 | 92 | AI-security deel 1: overexposure van data in SharePoint opsporen en risico's rond Copilot en AI-apps met Microsoft Purview DSPM | Microsoft Learn SC-500 + proeftenant (proeftenant) | Lab gedaan |  |  |  |
| S158 | 92 | AI-security deel 2: Microsoft Entra Agent ID, Conditional Access voor agents, blast radius analyseren met Defender XDR, agents beheren in het Microsoft 365-beheercentrum, realtime bescherming voor Copilot Studio-agents | Microsoft Learn SC-500 + proeftenant (proeftenant) | Lab gedaan |  |  |  |
| S159 | 93 | AI-security deel 3: AI Gateway in Azure API Management voor Microsoft Foundry, guardrails voor agents in Foundry, Defender for AI Service, het Data and AI security dashboard in Defender for Cloud | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S160 | 93 | SC-500 domein 4 (20-25%): Defender CSPM, security standards en aanbevelingen, workload protection plans aanzetten | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S161 | 94 | Posture deel 2: hybride en multicloud aansluiten (AWS en GCP), Defender External Attack Surface Management, Defender Vulnerability Management voor VM's | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan of gedocumenteerde rondleiding |  |  |  |
| S162 | 94 | Sentinel deel 1: workspace maken en koppelen, rollen toewijzen, content hub-oplossingen, Microsoft-dataconnectoren | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan, let op ingestiekosten |  |  |  |
| S163 | 95 | Sentinel deel 2: syslog en CEF, data collection rules, Windows-beveiligingsgebeurtenissen en Windows Event Forwarding, eigen logtabellen, dataretentie | Microsoft Learn SC-500 (kosten mogelijk) | Lab gedaan |  |  |  |
| S164 | 95 | Sentinel deel 3: analytics rules, automation rules en playbooks. Purview Audit raadplegen in Defender XDR | Microsoft Learn SC-500 (kosten mogelijk) | Detectie gemaakt op basis van je KQL uit M7 |  |  |  |
| S165 | 96 | Microsoft Security Copilot: workspaces instellen, permissies en rollen, plugins, Microsoft- en Security Store-agents, promptbooks | Microsoft Learn SC-500 (kosten mogelijk) | Notitie en lab of rondleiding |  |  |  |
| S166 | 96 | Samenhangend lab: harden een Azure-omgeving met Bicep, Defender for Cloud en Sentinel, en toon het verschil voor en na | Eigen lab (kosten mogelijk) | Documentatie in resultaten/ |  |  |  |
| S167 | 97 | SC-500 oefenexamen 1 en gaten dichten per domein. 🔔 Bijwerken: meld dit, dan controleer ik welk oefenmateriaal er dan officieel bestaat en vergelijk ik de studiegids met de agenda | Officieel oefenexamen indien beschikbaar, anders een alternatief uit docs/aandachtspunten.md (kosten mogelijk) | Score per domein |  |  |  |
| S168 | 97 | SC-500 oefenexamen 2 en laatste gaten dichten | Oefenexamen (kosten mogelijk) | Score |  |  |  |
| S169 | 99 | SC-500 examen (ongeveer 120 minuten) | Pearson VUE (kosten: werkgever betaalt) | Behaald, score |  |  |  |
| S170 | 99 | Consolidatie en reserve: herkansing of gaten dichten | Eigen keuze (gratis) | Werkpunten bijgewerkt |  |  |  |

## M11 Capstone en verankering

| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |
|---|---|---|---|---|---|---|---|
| S171 | 100 | 🔔 Bijwerken: meld dit bij mij vóór je begint, dan haal ik de actuele studiegids erbij en vul ik de agenda en de Academy-catalogus aan voor deze module. Capstone deel 1: threat model van een realistische applicatie met STRIDE en een risicobeoordeling | Eigen werk (gratis) | Threat model in docs/ |  |  |  |
| S172 | 100 | Capstone deel 2: bouw een beveiligde API met Entra-authenticatie, autorisatiebeleid en managed identity | Eigen werk (kosten mogelijk) | Code in de repo |  |  |  |
| S173 | 101 | Capstone deel 3: pipeline met SAST, SCA, DAST en IaC-scan rond die API | Eigen werk (gratis) | Pipeline groen |  |  |  |
| S174 | 101 | Capstone deel 4: detectie en monitoring voor je eigen applicatie in Sentinel | Eigen werk (kosten mogelijk) | Detectieregels in resultaten/ |  |  |  |
| S175 | 102 | Capstone deel 5: eindrapport schrijven dat het hele traject samenvat en als portfoliostuk kan dienen | Eigen werk (gratis) | Rapport in docs/ |  |  |  |
| S176 | 102 | Hernieuwingsplan: AZ-104, SC-300 en SC-500 verlopen jaarlijks. Plan de gratis online assessments in. 🔔 Signaal: zet de hernieuwingsdata in je eigen agenda | Microsoft Learn renewal (gratis) | Hernieuwingsdata in agenda.md |  |  |  |
| S177 | 103 | Eindevaluatie: wat ga je hierna doen (SC-200, SC-100, PortSwigger BSCP), en werkpunten afsluiten | Eigen keuze (gratis) | Besluit in docs/beslissingen/ |  |  |  |
