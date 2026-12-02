# Leertraject (±11 maanden, 5 uur per week)

Volledige sessielijst met sessienummers: zie `agenda.md`. Hier de grote lijn. **93 sessies** van 2,5 uur ≈ 232 uur ≈ 47 weken, plus 3 à 4 weken buffer. Dat past net binnen 12 maanden. SC-200 en andere extra's vallen erbuiten.

| Fase | Weken | Sessies | Inhoud | Doel |
|---|---|---|---|---|
| M0 Start | 1 | S01-S02 | Accounts, omgeving, eerste rooms | Alles werkt |
| M1 Fundamentals | 2-5 | S03-S10 | Netwerk, Linux, Windows, crypto, TLS/certificaten | Basis om aanvallen te begrijpen |
| SC-900 | 6-8 | S11-S15 | Microsoft-securityoverzicht, examen | **Eerste certificering** |
| M2 Web App Security | 8-16 | S16-S31 | OWASP, SQLi, XSS, CSRF, auth, JWT, OAuth, API | Kwetsbaarheden herkennen en uitbuiten in labs |
| M3 Secure Development | 16-21 | S32-S41 | Veilig coderen in C#, ASVS, review van voorbeeldcode | **Je eigen code kunnen beoordelen** |
| Azure-fundament | 21-28 | S42-S56 | Azure-basis, AZ-104-stof, examen AZ-104 | Azure kennen vóór je het beveiligt |
| SC-300 | 29-34 | S57-S68 | Entra ID, Conditional Access, PIM, workload identities | **Certificering** |
| SC-500 | 35-42 | S69-S83 | Azure-security, Defender, Sentinel, AI-security | **Certificering** (vervangt AZ-500) |
| M5 DevSecOps | 42-46 | S84-S92 | GitHub Actions, SAST/DAST/SCA, containers, IaC | CI/CD beveiligen |
| M6 Capstone | 47 | S93 | Threat model, beveiligde API, pipeline, rapport | Portfolio-stuk |

## Waarom deze volgorde

- Web security en secure coding komen vóór de Azure-examens. Jouw grootste twijfel is of je eigen code secure is, en dat verdwijnt het snelst met module 2 en 3.
- SC-900 staat vroeg: het kost weinig en geeft meteen een eerste certificaat.
- Azure-fundament vóór SC-300 en SC-500: je zei dat je amper Azure kent. SC-500 verwacht praktische ervaring met Azure-beheer. Het AZ-104-examen zelf is optioneel maar past bij de werkgever-betaalde route.
- SC-300 vóór SC-500: identity is de basis van de rest van Azure-security en raakt je dev-werk (OAuth, app registrations).
- DevSecOps na de Azure-examens, zodat je pipelines al tegen echte Azure-omgevingen kunt beveiligen.

## Gratis starten

Alles tot en met M3 kan gratis: PortSwigger is volledig gratis, TryHackMe heeft een gratis laag met beperkingen (o.a. 1 uur AttackBox per dag, wat je omzeilt met een eigen VM via OpenVPN), HTB Academy heeft gratis Tier 0-modules. Microsoft Learn is gratis. Betaald: examens (via werkgever) en later eventueel TryHackMe Premium of oefenexamens. Zie `docs/aandachtspunten.md` voor de evaluatiemomenten.

## Ritme

Twee sessies van 2,5 uur per week. Elke vierde week een lichtere week voor herhaling en werkpunten. De buffer dekt ziekte, drukte op het werk en examens die uitgesteld worden.
