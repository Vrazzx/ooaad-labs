import os
from pathlib import Path
import sys
import xml.etree.ElementTree as ET


reports = list(Path(sys.argv[1]).rglob("coverage.cobertura.xml"))
lines = {}
for report in reports:
    for source in ET.parse(report).findall(".//class"):
        for line in source.findall("./lines/line"):
            key = (source.attrib["filename"], line.attrib["number"])
            lines[key] = lines.get(key, False) or int(line.attrib["hits"]) > 0

total = len(lines)
covered = sum(lines.values())
if total:
    passed = covered * 100 > total * 90
    summary = f"Покрытие строк: **{covered / total:.2%}** ({covered}/{total}). Порог: > 90%."
elif not any(
    file.is_file() and not {"bin", "obj"}.intersection(file.parts)
    for file in Path("GameServer").rglob("*.cs")
):
    passed = True
    summary = "Покрытие строк: в решении пока нет исполняемых строк."
else:
    passed = False
    summary = "Покрытие строк не вычислено: отсутствует отчёт Cobertura."

print(summary)
if output := os.environ.get("GITHUB_OUTPUT"):
    with open(output, "a", encoding="utf-8") as file:
        print(f"summary={summary}", file=file)
sys.exit(0 if passed else 1)
