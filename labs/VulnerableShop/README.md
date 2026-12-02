# VulnerableShop

Een kleine webwinkel die **bewust kwetsbaar** is, zodat je in een veilige omgeving SQL injection kunt oefenen.

## Veiligheidsregels

- Draai de app **alleen lokaal** met de meegeleverde Docker-opzet. Die publiceert poort 8081 alleen op `127.0.0.1`.
- Zet de app **nooit** op een netwerk, server of in Azure, en toon hem niet aan anderen via port forwarding of tunnels.
- Oefen deze technieken **alleen** op deze app en op omgevingen waarvoor je expliciet toestemming hebt (zoals de labs van PortSwigger of TryHackMe). Nooit op werksystemen of andere websites.
- De database zit in het geheugen, staat op alleen-lezen voor queries en verdwijnt bij een herstart.

## Starten

```
docker compose -f labs/VulnerableShop/docker-compose.yml up --build
```

Open daarna http://localhost:8081/ en volg de challenges in de Academy (menu Oefeningen). Stoppen met Ctrl+C en `docker compose -f labs/VulnerableShop/docker-compose.yml down`.

## Eerlijk spelen

De vlaggen staan in de broncode (`LabFlags.cs`, `Program.cs`) omdat de tests ze nodig hebben. Lees die bestanden daarom pas **nadat** je een challenge opgelost hebt. Daarna is het leerzaam om `Program.cs` te lezen: zoek de regel waar de kwetsbaarheid zit en bedenk hoe je die zou herstellen (parameters gebruiken). Dat is de brug naar de code-opdrachten.
