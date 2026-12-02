# CodeLabs: code-opdrachten

Drie kwetsbare C#-fragmenten die jij herstelt. De tests vertellen je of de kwetsbaarheid weg is.

| Opdracht | Bestand om te herstellen | Test | Agenda |
|---|---|---|---|
| 1. SQL injection | `CodeLabs/Exercise/ProductRepository.cs` | `Oefening1SqlInjectionTests` | S33 |
| 2. Wachtwoordopslag | `CodeLabs/Exercise/PasswordHasher.cs` | `Oefening2PasswordHasherTests` | S34 |
| 3. Path traversal | `CodeLabs/Exercise/DocumentStore.cs` | `Oefening3DocumentStoreTests` | S32 |

## Werkwijze

1. Lees de opdracht in de Academy (menu Oefeningen) en de commentaar boven de klasse.
2. Voer in deze map uit, bijvoorbeeld voor opdracht 1: `dotnet test --filter "FullyQualifiedName~Oefening1"`.
3. De tests met categorie `Security` zijn rood zolang de kwetsbaarheid bestaat. Herstel de code tot alles groen is.
4. Dan verschijnt je vlag in `vlaggen/oefening-<nummer>.txt`. Dien die in bij de challenge in de Academy.
5. Pas daarna mag je kijken naar `CodeLabs/Solution/` en naar de testbestanden.

Gebruik de hints in de Academy alleen als je vastzit: elke hint kost XP.

## Veiligheid

- Alles draait lokaal en werkt op een tijdelijke in-memory database of in een tijdelijke map.
- De kwetsbare code staat alleen in `Exercise/` en wordt nooit door de Academy zelf gebruikt.

## Waarom niet in de gewone testrun?

`dotnet test CyberAcademy.slnx` hoort groen te zijn. Daarom staat deze map in een eigen solution (`CodeLabs.slnx`).
De CI controleert apart dat de kwetsbare variant rood is (en dus echt kwetsbaar) en dat de referentieoplossing in `Solution/` alle tests laat slagen.
Daarvoor bouwt de CI met `-p:LabVariant=Solution`.

## Eerlijkheid

De vlaggen staan in `CodeLabs.Tests/LabSupport.cs`. Lees dat bestand pas nadat je klaar bent.
