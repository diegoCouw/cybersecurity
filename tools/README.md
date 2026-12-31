# tools

Hulpscripts voor het leerplan. Ze zijn geen onderdeel van de applicatie en worden niet gebouwd of getest door CI.

| Script | Doel |
|---|---|
| `sessions.py` | De bronlijst van alle sessies: module, doel, bron, vastleggen |
| `build_agenda.py` | Genereert `agenda.md` uit `sessions.py`, inclusief week- en sessienummering |
| `check.py` | Controleert de agenda en de documenten: dubbele of ontbrekende sessies, lege velden, verwijzingen naar niet-bestaande sessies, kostenmarkering |

Gebruik vanuit de hoofdmap van de repo:

```
python3 tools/build_agenda.py
python3 tools/check.py
```

Pas `sessions.py` aan en genereer opnieuw; bewerk `agenda.md` niet met de hand, behalve de kolommen **Gepland**, **Gedaan** en **Notitie**. Die worden door de generator leeg gelaten, dus genereer niet opnieuw zonder je ingevulde datums terug te zetten.
