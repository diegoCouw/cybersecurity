# Aandachtspunten en signaalmomenten

**Bijgewerkt:** 2026-12-31. In `agenda.md` staat een 🔔 bij de sessies die iets van je vragen. **Ik controleer dit bestand telkens als je een sessie meldt** en zeg het dan expliciet, dus je hoeft het niet te onthouden.

Er zijn twee soorten 🔔:

- **🔔 Signaal**: er is een beslissing te nemen. Zie paragraaf 1 tot en met 5 hieronder.
- **🔔 Bijwerken**: het plan zelf moet aangevuld worden. Zie paragraaf 0 hieronder.

## 0. Bijwerkmomenten: wanneer het plan aangevuld moet worden

De agenda beschrijft per sessie wát je doet, maar niet welke exacte Microsoft Learn-modules je volgt. Dat is bewust: studiegidsen wijzigen een paar keer per jaar, dus die lijst wordt pas vlak voor het blok opgehaald. Hetzelfde geldt voor de catalogus in de Academy-app, die nog geen inhoud heeft voor de modules M4 tot en met M11.

**Meld het bij mij als je bij een van deze sessies komt, vóór je begint:**

| Sessie | Wat ik dan doe |
|---|---|
| **S43** (start M4) | Actuele SC-900-studiegids ophalen, exacte Learn-modules invullen, Academy-catalogus voor M4 aanvullen. Plus de beslissing over de tenantroute. |
| **S57** (start M5) | Azure-fundament aanvullen met actuele Learn-modules en de huidige voorwaarden van het gratis Azure-account. |
| **S69** (start M6) | AZ-104-studiegids opnieuw vergelijken met de agenda en de modules invullen. |
| **S91** (start M7) | KQL- en Log Analytics-materiaal aanvullen. |
| **S97** (start M8) | SC-300-studiegids ophalen. **Let op: de Engelse versie wordt op 2027-01-26 bijgewerkt**, dus hier is een vergelijking echt nodig. |
| **S128** (vóór het SC-300-examen) | Studiegids nog eens vergelijken met wat je geleerd hebt, vlak voor je boekt. |
| **S131** (start M9) | DevSecOps-tooling verandert snel; actuele versies en alternatieven controleren. |
| **S141** (start M10) | SC-500-studiegids ophalen en de Defender-proefperiodes plannen. |
| **S167** (vóór het SC-500-examen) | Controleren welk oefenmateriaal er dan officieel bestaat. |
| **S171** (start M11) | Capstone-opdracht concreet maken op basis van wat je inmiddels kunt. |

Kom je bij zo'n sessie en meld je het niet, dan merk je het vanzelf: de sessie verwijst naar een studiegids in plaats van naar concrete modules. Maar het is minder werk als je het vooraf zegt.

## 1. Werkcode bekijken (nu: niet doen)

**Besluit:** voorlopig alleen lesmateriaal en simulaties.

**Wanneer het relevant wordt:**
- Na **S41** (threat model en codereview aan het einde van module 3): je kunt dan zelf kwetsbaarheden in C# herkennen en een threat model maken.
- Na **S129** (SC-300): je kunt dan ook identity-configuratie beoordelen.
- Na **S169** (SC-500): je kunt dan ook de Azure-omgeving beoordelen.

**Hoe het veilig kan, als je het wilt:**
1. Vraag eerst toestemming aan je werkgever of teamlead.
2. Begin met **niet-intrusieve dingen**: `dotnet list package --vulnerable`, nagaan welke .NET-versie draait (8 en 9 zijn sinds 2026-11-10 niet meer ondersteund), een secrets-scan van een repo waar je schrijfrechten op hebt.
3. Breng geen werkcode of klantgegevens naar deze map of naar mij zonder expliciete toestemming. Beschrijf bevindingen algemeen.
4. Meld bevindingen via de gebruikelijke weg in je team.

## 2. Betaalde cursussen en resources

**Besluit:** gratis starten. Je werkgever betaalt examens en resources, dus geld is geen blokkade, maar we gebruiken eerst wat gratis is.

**Evaluatiemomenten:**
- **S12 (einde M1):** volstaat de gratis TryHackMe-laag, of is Premium nuttig? Controleer de actuele prijs.
- **S43 (start M4):** vraag naar een **Visual Studio Professional- of Enterprise-abonnement**. Dat is de goedkoopste route naar een Microsoft 365 E5-testomgeving. Zie `docs/labs-en-licenties.md`.
- **S58 (start Azure):** spreek af wie de Azure-labkosten draagt en zet een budget met alarm.
- **S141 (start SC-500):** controleer welk oefenmateriaal er dan officieel bestaat en of je werkgever toegang heeft tot betaalde oefenexamens.

## 3. Testomgevingen en vervaldata

- De **Microsoft 365-tenant** moet mee van S43 tot en met S170, ongeveer anderhalf jaar. Noteer de vervaldatum in `werkpunten.md` zodra je hem aanmaakt.
- Bij een proefabonnement in plaats van een developerabonnement heb je waarschijnlijk **twee keer** een omgeving nodig: één voor M4 en één voor M8. Plan dat bewust.
- Microsoft verwijdert legacy-developertenants die met een persoonlijk account zijn gemaakt. Bouw er niets op dat je niet kunt heropbouwen; bewaar scripts in plaats van alleen handmatige configuratie.
- Proefperiodes van Defender-plannen duren ongeveer 30 dagen. Zet die pas aan in het SC-500-blok, niet eerder.

## 4. Examens inplannen

- **Boek op score, niet op sessienummer.** Het examennummer in de agenda is een richtpunt. Plan pas als je oefenexamens consequent **85% of meer** halen, met geen enkel domein onder 70%. De slaagscore is 700/1000.
- Vraag bij je werkgever hoe de voucher werkt vóór je boekt.
- Controleer de examenpagina op wijzigingen vlak voor je boekt. **SC-300 wordt op 2027-01-26 bijgewerkt in het Engels**; controleer in S128 welke versie je krijgt.
- Doe één keer de **exam sandbox** voor je eerste examen, zodat de interface geen verrassing is.
- Na elk examen staat een reservesessie (S90, S130, S170). Gebruik die voor een herkansing of voor de gaten die het examen blootlegde.

## 5. Hernieuwing

AZ-104, SC-300 en SC-500 verlopen jaarlijks. Het hernieuwingsvenster opent 180 dagen voor de vervaldatum en het assessment is gratis. S176 plant dit in, maar zet de data ook in je eigen agenda: de eerste hernieuwing van AZ-104 valt al rond het einde van dit traject.

## 6. Later te bekijken

- **SC-200** (security operations): na M7 en het Sentinel-deel van M10 heb je daar al een flinke voorsprong.
- **SC-100** (cybersecurity architect): pas zinvol met meer werkervaring in security.
- **PortSwigger BSCP**: alleen als je de offensieve kant van web security wilt aantonen.
- **Entra ID-login en Azure-deployment van de Academy-app zelf**: een mooi capstone-vervolg na S177.
