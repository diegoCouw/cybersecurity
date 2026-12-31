# Examendoelstellingen gekoppeld aan sessies

**Bijgewerkt:** 2026-12-31, op basis van de officiële Microsoft-studiegidsen van die dag.

Per examen staan hier de officiële vaardigheidsgebieden met hun weging, samengevat in eigen woorden, en de sessies uit `agenda.md` die ze behandelen. Gebruik dit als checklist vóór je een examen boekt: elk gebied moet een sessie hebben die je als **Gedaan** hebt gemarkeerd.

De studiegidsen wijzigen een paar keer per jaar. Controleer de officiële lijst opnieuw vlak voor je boekt; bij elk examen staat hieronder de link.

---

## SC-900 Security, Compliance, and Identity Fundamentals

**Vaardigheden gemeten vanaf:** 21 oktober 2026. **Duur:** 45 minuten. **Studiegids:** https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/sc-900

| Domein | Weging | Onderwerpen (samengevat) | Sessies |
|---|---|---|---|
| Concepten van security, compliance en identity | 10-15% | Shared responsibility, defense in depth, Zero Trust, versleuteling en hashing, GRC, authenticatie en autorisatie, identity providers, directory services en Active Directory, federatie | S44, voorbereid door S03-S09 |
| Mogelijkheden van Microsoft Entra | 25-30% | Entra ID en identiteitstypen inclusief workload identities, hybride identiteit, authenticatiemethoden, MFA, wachtwoordbescherming, Conditional Access, rollen en RBAC, ID Governance, access reviews, PIM, ID Protection | S45, S46, S47 |
| Mogelijkheden van Microsoft-securityoplossingen | 35-40% | DDoS Protection, Azure Firewall, WAF, netwerksegmentatie, NSG, Bastion, Key Vault, Defender for Cloud, CSPM, workload protection, Sentinel met SIEM en SOAR, Defender XDR met Office 365, Endpoint, Cloud Apps, Identity, Vulnerability Management, Threat Intelligence en het Defender-portaal | S48, S49, S50, S51 |
| Mogelijkheden van Microsoft-complianceoplossingen | 20-25% | Service Trust Portal, privacyprincipes, Purview-portaal, Compliance Manager en compliance score, dataclassificatie, Content en Activity explorer, gevoeligheidslabels, DLP, records management, retentie, insider risk management, eDiscovery, audit | S52, S53, S54 |

**Verhouding:** 10 inhoudelijke sessies, verdeeld 1 / 3 / 4 / 3. Dat volgt de weging, met een lichte nadruk op het zwaarste domein.

---

## AZ-104 Microsoft Azure Administrator

**Vaardigheden gemeten vanaf:** 17 april 2026. **Studiegids:** https://learn.microsoft.com/en-us/certifications/resources/study-guides/az-104

| Domein | Weging | Onderwerpen (samengevat) | Sessies |
|---|---|---|---|
| Azure-identiteiten en governance beheren | 20-25% | Entra-gebruikers en groepen, toegang tot Azure-resources, subscriptions en governance | S65, S66, S69, S70, S71 |
| Opslag implementeren en beheren | 15-20% | Toegang tot opslag, storage accounts configureren, Azure Files en Blob Storage | S72, S73, S74 |
| Azure-compute uitrollen en beheren | 20-25% | Uitrol automatiseren met ARM of Bicep, virtuele machines, containers in het portaal, App Service | S62, S63, S75, S76, S77, S78, S79 |
| Virtuele netwerken implementeren en beheren | 15-20% | Virtuele netwerken configureren, veilige toegang tot netwerken, naamresolutie en load balancing | S80, S81, S82, S83 |
| Azure-resources monitoren en onderhouden | 10-15% | Resources monitoren, back-up en herstel | S84, S85 |

**Verhouding:** 17 inhoudelijke sessies (S62-S63 en S65-S66 uit M5 meegerekend), verdeeld 5 / 3 / 7 / 4 / 2. Compute telt zwaar omdat Bicep en VM-beheer voor jou nieuw zijn. S84 leert je eenvoudige KQL-query's lezen; de diepgang volgt in M7.

**Voorbereiding die hier al in zit:** S57-S61 (cloudconcepten, kostenbeheer, Azure CLI, PowerShell) en S67 (samenhangend lab). Zonder die basis is dit examen voor een Azure-beginner niet haalbaar.

---

## SC-300 Microsoft Identity and Access Administrator

**Vaardigheden gemeten vanaf:** 28 oktober 2026. **Duur:** 100 minuten. **Let op:** de examenpagina meldt een update van de Engelse versie op **26 januari 2027**. Controleer de studiegids opnieuw in S128. **Studiegids:** https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/sc-300

| Domein | Weging | Onderwerpen (samengevat) | Sessies |
|---|---|---|---|
| Gebruikersidentiteiten implementeren en beheren | 20-25% | Tenant configureren, Entra-rollen inclusief custom rollen en administratieve eenheden, effectieve permissies, domeinen, company branding, gebruikers en groepen, custom security attributes, bulkbewerkingen, device join en registratie, licenties, externe gebruikers en tenants, cross-tenant access en synchronisatie, externe identity providers, hybride identiteit met Connect Sync, Cloud Sync, PHS, PTA, seamless SSO, migratie weg van AD FS en Connect Health | S97, S98, S99, S100, S101, S102, S103, S104, S105, S106 |
| Authenticatie en toegangsbeheer implementeren | 25-30% | Authenticatiemethoden inclusief certificaatgebaseerd, Temporary Access Pass, Authenticator en passkeys, MFA tenant-breed, SSPR, Windows Hello for Business, Entra password protection, Entra Kerberos, Conditional Access met assignments, controls, sessiebeheer, device-restricties, continuous access evaluation, authentication context en protected actions, ID Protection, Global Secure Access met Private Access en Internet Access | S101, S107, S108, S109, S110, S111, S112, S113 |
| Workload identities plannen en implementeren | 20-25% | Managed identities en service principals kiezen en maken, enterprise applications met SSO, Application Proxy en SaaS-integratie, consent en permissies, app collections, app registrations met API-permissies en app roles, Defender for Cloud Apps met cloud discovery, connected apps, Conditional Access app control, access- en sessiebeleid en OAuth-app-beleid | S114, S115, S116, S117, S118, S119 |
| Identity governance plannen en automatiseren | 20-25% | Entitlement management met catalogi en access packages, terms of use, connected organizations, levenscyclus van externe gebruikers, access reviews, PIM voor Entra-rollen, Azure-resources en groepen, aanvraag- en goedkeuringsproces, auditgeschiedenis, noodtoegangsaccounts, monitoring met logs, diagnostic settings, KQL, workbooks en Identity Secure Score | S120, S121, S122, S123, S124, S125 |

**Verhouding:** 29 inhoudelijke sessies, verdeeld 10 / 8 / 6 / 6. Domein 1 krijgt bewust meer dan zijn weging, omdat hybride identiteit en AD DS voor jou volledig nieuw zijn en de rest van het examen erop voortbouwt.

**Voorkennis die eerder in het traject is opgebouwd:** AD DS (S07), PowerShell en Microsoft Graph PowerShell (S60, S61), KQL en Log Analytics (S91-S96), Azure RBAC (S65, S70), OAuth en OIDC vanuit aanvalsperspectief (S26).

---

## SC-500 Cloud and AI Security Engineer

**Vaardigheden gemeten vanaf:** 26 april 2026. **Pass:** 700/1000. **Studiegids:** https://learn.microsoft.com/en-us/credentials/certifications/resources/study-guides/sc-500

Microsoft verwacht praktische ervaring met het beheren van Azure en hybride omgevingen (compute, netwerk, opslag), sterke vertrouwdheid met Microsoft Entra ID en vertrouwdheid met Microsoft 365-beheer. Daarom staat dit examen pas na M4 tot en met M9.

| Domein | Weging | Onderwerpen (samengevat) | Sessies |
|---|---|---|---|
| Identity, access en governance beheren | 20-25% | Toegang beveiligen met Entra ID: PIM, Conditional Access, authenticatiemethoden, identiteit voor applicaties, OAuth-permissies en consent, managed identities. Key Vault uitrollen, instellen, toegang en firewall, sleutels, secrets en certificaten, secret scanning met Defender CSPM, Defender for Key Vault. Governance met Azure Policy, regulatory compliance in Defender for Cloud, security standards en aanbevelingen, resource locks, ingebouwde en custom rollen, te ruime toegang opsporen, beveiliging van Azure Backup, controles via infrastructure as code | S141, S142, S143, S144, S145, S146 |
| Opslag, databases en netwerken beveiligen | 25-30% | Storage accounts beveiligen, storage firewall, Defender for Storage, toegangsbeleid. Azure SQL platformbeveiliging, auditing, Defender for Databases. NSG en ASG, Azure Virtual Network Manager, Virtual WAN, VPN-beveiliging, Microsoft Entra Private Access, private endpoints en Private Link, Azure Firewall, effectieve regels beoordelen met Network Watcher | S147, S148, S149, S150, S151, S152 |
| Compute beveiligen, inclusief AI | 20-25% | Schijfversleuteling, Azure Bastion, just-in-time VM-toegang, Azure Arc voor hybride en multicloud, Defender for Servers met vulnerability scanning en EDR, agentless scanning, secure boot en vTPM, Azure Machine Configuration. Defender for Containers, AKS, Container Registry, Container Instances en Container Apps, Azure Functions, Logic Apps, App Service, Web Application Firewall, back-end API-bescherming met API Management. AI: overexposure in SharePoint, Purview DSPM voor Copilot en AI-apps, realtime bescherming voor Copilot Studio-agents, Conditional Access voor Entra Agent ID, blast radius met Defender XDR, Entra Agent ID-toegang, AI Gateway in API Management voor Foundry, Defender for AI Service, guardrails in Foundry, het Data and AI security dashboard, agentbeheer in het Microsoft 365-beheercentrum | S153, S154, S155, S156, S157, S158, S159 |
| Security posture beheren en monitoren | 20-25% | Defender CSPM, compliance tegen frameworks, workload protection plans, hybride en multicloud aansluiten inclusief AWS en GCP, Defender Vulnerability Management voor VM's, Defender External Attack Surface Management. Sentinel: workspaces, rollen, content hub, Microsoft-dataconnectoren, syslog en CEF, Windows-beveiligingsgebeurtenissen met data collection rules en Windows Event Forwarding, eigen logtabellen, automation rules en playbooks, dataretentie, Purview Audit in Defender XDR. Security Copilot: workspaces, permissies en rollen, plugins, Microsoft- en Security Store-agents | S160, S161, S162, S163, S164, S165 |

**Verhouding:** 25 inhoudelijke sessies, verdeeld 6 / 6 / 7 / 6, plus het samenhangende lab S166. Domein 3 krijgt een sessie extra omdat AI-security het nieuwste en meest onbekende deel is: drie volle sessies (S157-S159) in plaats van de ene sessie uit het oude plan.

**Voorkennis die eerder in het traject is opgebouwd:** Azure-beheer (M5 en M6), KQL en Log Analytics (M7), Entra ID in de diepte (M8), containers en IaC-scanning (M9), Microsoft 365 en Purview (M4).

---

## Dekkingscontrole

Deze onderwerpen ontbraken volledig in het oude plan en zijn nu expliciet belegd:

| Onderwerp | Examen | Sessie |
|---|---|---|
| Microsoft 365, Defender XDR, Purview | SC-900, SC-300, SC-500 | S43, S51, S52, S53, S54 |
| Active Directory Domain Services | SC-300 (voorkennis) | S07 |
| PowerShell en Microsoft Graph PowerShell | AZ-104, SC-300 | S60, S61, S100 |
| KQL en Log Analytics | SC-300, SC-500 | S91-S96 |
| Hybride identiteit | SC-300 | S105, S106 |
| Global Secure Access | SC-300 | S112, S113 |
| Defender for Cloud Apps | SC-300 | S117, S118 |
| Administratieve eenheden, custom security attributes | SC-300 | S98 |
| Device join en Windows Hello for Business | SC-300 | S101 |
| Continuous access evaluation, authentication context, protected actions | SC-300 | S110 |
| Noodtoegangsaccounts (break-glass) | SC-300 | S124 |
| Microsoft Security Copilot | SC-500 | S165 |
| AI-security in de diepte | SC-500 | S157, S158, S159 |
| Azure Arc, multicloud (AWS en GCP) | SC-500 | S154, S161 |
| Defender EASM | SC-500 | S161 |
| Azure Bastion, just-in-time, schijfversleuteling | SC-500 | S153 |
| Azure Virtual Network Manager, Virtual WAN, VPN | SC-500 | S150 |
| Syslog en CEF, data collection rules, Windows Event Forwarding | SC-500 | S163 |
| Azure Backup-beveiliging | SC-500 | S145 |
| Azure Functions, Logic Apps, API Management | SC-500 | S156 |
| Examentechniek en oefenexamens per domein | alle | S55, S87, S88, S127, S128, S167, S168 |
