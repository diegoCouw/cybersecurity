# -*- coding: utf-8 -*-
import re, collections, pathlib
ag = pathlib.Path("agenda.md").read_text()
rows = re.findall(r"^\| (S\d{2,3}) \| (\d+) \| (.*?) \| (.*?) \| (.*?) \|", ag, re.M)
ids = [r[0] for r in rows]
print("sessies:", len(rows))
print("unieke id's:", len(set(ids)), "dubbel:", [i for i,c in collections.Counter(ids).items() if c>1])
nums = [int(i[1:]) for i in ids]
print("oplopend en zonder gaten:", nums == list(range(1, len(nums)+1)))
weeks = [int(r[1]) for r in rows]
print("weken oplopend:", all(weeks[i] <= weeks[i+1] for i in range(len(weeks)-1)), "laatste week:", weeks[-1])
print("lege doelen:", sum(1 for r in rows if not r[2].strip()))
print("lege bronnen:", sum(1 for r in rows if not r[3].strip()))
print("signaalsessies:", [r[0] for r in rows if "\U0001F514" in r[2]])
kost = collections.Counter()
for r in rows:
    for k in ("(gratis)","(kosten mogelijk)","(proeftenant)"):
        if k in r[3]: kost[k]+=1
print("kostenmarkering:", dict(kost), "zonder markering:", sum(1 for r in rows if not any(k in r[3] for k in ("(gratis)","(kosten mogelijk)","(proeftenant)"))))
# modules
mods = re.findall(r"^## (.+)$", ag, re.M)
print("modules:", len(mods))
# verwijzingen naar sessies in de docs moeten bestaan
bad=[]
for p in pathlib.Path("docs").glob("*.md"):
    if p.name.startswith("audit"): continue
    for m in re.findall(r"\bS(\d{2,3})\b", p.read_text()):
        if int(m) > len(rows) or int(m) < 1: bad.append((p.name, "S"+m))
print("verwijzingen naar niet-bestaande sessies:", sorted(set(bad)) or "geen")
