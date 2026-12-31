# -*- coding: utf-8 -*-
import sys; sys.path.insert(0, __import__('os').path.dirname(__file__))
from sessions import S

# Ritme: 2 sessies per week, elke 7e week is een consolidatie- en bufferweek zonder nieuwe stof.
def week_of(n):            # n is 1-gebaseerd
    block, pos = divmod(n-1, 12)
    return block*7 + pos//2 + 1

rows=[]
for i,(m,g,b,v) in enumerate(S, start=1):
    sid = f"S{i:02d}"
    for cell in (g,b,v):
        assert "|" not in cell, (sid, cell)
    rows.append((m, sid, week_of(i), g, b, v))

total=len(S)
last_week=week_of(total)
calendar=last_week + (last_week//7) + 1   # bufferweken zitten al in de nummering; één afsluitende week erbij

head = f"""# Agenda: sessies

Elke sessie is **ongeveer 2,5 uur**. Bij 5 uur per week zijn dat twee sessies. Jij plant ze zelf: vul **Gepland** en **Gedaan** in, of meld het mij en ik doe het.

**{total} sessies, ongeveer {int(total*2.5)} uur.** Elke zevende week is een consolidatieweek zonder nieuwe stof: herhalen, werkpunten bijwerken, uitloop opvangen. Met dat ritme loopt het traject over ongeveer **{last_week+1} weken, ongeveer 24 maanden**. Dat is bewust ruimer dan het oude plan van 11 maanden; zie `docs/leertraject.md` voor de onderbouwing en voor wat je kunt schrappen als je sneller wilt.

De kolom *Wk* is de voorgestelde weekvolgorde, geen kalenderweek. De bron vermeldt tussen haakjes of een sessie **(gratis)** is, **(kosten mogelijk)** heeft in Azure, of een **(proeftenant)** nodig heeft. Lees `docs/labs-en-licenties.md` vóór je aan M4 begint: daar staat wanneer je welke proefomgeving aanzet en hoe je de kosten beperkt.

Externe cursusinhoud wordt hier niet overgenomen, alleen verwijzingen. Exacte Microsoft Learn-modules haal ik uit de actuele studiegids vlak vóór het bijhorende blok, omdat examens vaak wijzigen.

Een 🔔 markeert een signaalmoment uit `docs/aandachtspunten.md`.

"""

out=[head]
cur=None
for m,sid,wk,g,b,v in rows:
    if m!=cur:
        cur=m
        out.append(f"\n## {m}\n")
        out.append("| ID | Wk | Wat te doen | Bron | Vastleggen | Gepland | Gedaan | Notitie |")
        out.append("|---|---|---|---|---|---|---|---|")
    out.append(f"| {sid} | {wk} | {g} | {b} | {v} |  |  |  |")
open("agenda.md","w").write("\n".join(out)+"\n")

print("sessies:", total, "laatste week:", last_week)
from collections import Counter
c=Counter(m for m,_,_,_,_,_ in rows)
for m in dict.fromkeys(m for m,_,_,_,_,_ in rows):
    ws=[w for mm,_,w,_,_,_ in rows if mm==m]
    print(f"{m:45s} {c[m]:3d} sessies  weken {min(ws)}-{max(ws)}  {c[m]*2.5:5.1f} uur")
