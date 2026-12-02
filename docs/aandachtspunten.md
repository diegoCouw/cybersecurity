# Aandachtspunten en signaalmomenten

Dingen die we niet mogen vergeten. In `agenda.md` staat een 🔔 bij de sessies waar een signaal hoort. **Ik controleer dit bestand telkens als je een sessie meldt** en zeg het dan expliciet.

## 1. Werkcode bekijken (nu: niet doen)

**Besluit:** voorlopig alleen lesmateriaal en simulaties.

**Wanneer het relevant wordt:**
- Na **S41** (einde module 3): je kunt dan zelf kwetsbaarheden in C# herkennen.
- Na de **SC-300**: je kunt dan ook identity-configuratie beoordelen.

**Hoe het veilig kan, als je het wilt:**
1. Vraag eerst toestemming aan je werkgever/teamlead.
2. Begin met **niet-intrusieve dingen**: `dotnet list package --vulnerable`, nagaan welke .NET-versie draait (8 en 9 zijn sinds 2026-11-10 niet meer ondersteund), secrets-scan van een repo waar je schrijfrechten op hebt.
3. Breng geen werkcode of klantgegevens naar deze map of naar mij zonder expliciete toestemming. Beschrijf bevindingen algemeen.
4. Meld bevindingen via de gebruikelijke weg in je team.

## 2. Betaalde cursussen en resources

**Besluit:** gratis starten. Je werkgever betaalt examens en eventuele resources, dus geld is geen blokkade, maar we gebruiken eerst wat gratis is.

**Evaluatiemomenten:**
- **S10 (einde M1):** vragen we of de gratis TryHackMe-laag volstaat. De gratis laag heeft beperkingen (o.a. 1 uur AttackBox per dag volgens de prijzenpagina van TryHackMe). Overweeg dan Premium (prijs verifiëren op tryhackme.com/pricing).
- **S42 (start Azure-fundament):** vraag je werkgever naar **toegang tot betaalde leerplatformen en oefenexamens** voor Azure (bijv. wat jullie al hebben). Examens als AZ-104 en SC-500 hebben baat bij goede oefenexamens.
- **Voor SC-500 (S69):** nieuw materiaal verschijnt nog; controleer dan of er officiële of betaalde prep is.
- **Als je HTB Academy dieper wilt doen:** de plannen zijn betaald en de prijzen zijn op 2026-10-12 gewijzigd. Controleer de actuele prijzen vóór je beslist.

## 3. Examens inplannen

- Plan het examen pas als je oefenexamens consequent boven ~85% scoren (richtwaarde; slaagscore is 700/1000).
- Vraag bij je werkgever hoe de voucher werkt vóór je een examen boekt.
- Controleer de examenpagina op wijzigingen: SC-300 kreeg een update op 2026-10-28.

## 4. Later te bekijken

- SC-200 (security operations) en SC-401 (information security) als extra's.
- Platformcertificaten (TryHackMe, HTB, PortSwigger BSCP): alleen als je offensieve kant wilt versterken.
- Entra ID-login en Azure-deployment van de Academy.
