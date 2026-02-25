import json, sys, pathlib

uid = sys.argv[1]  # navigation UID, just for filenames
json_file = pathlib.Path(f"report_{uid}.json")
data = json.loads(json_file.read_text(encoding="utf-8"))

rows = []
for r in data.get("data", []):
    failed = f"{r.get('failedLocatorType','')} → {r.get('failedLocatorValue','')}"
    healed = f"{r.get('healedLocatorType','')} → {r.get('healedLocatorValue','')}"
    screenshot = r.get("screenShotPath", "")
    success = str(r.get("successHealing", "")).lower()
    score = r.get("score", "")
    rows.append(f"""
    <tr>
      <td><code>{failed}</code></td>
      <td><code>{healed}</code></td>
      <td>{screenshot}</td>
      <td>{success}</td>
      <td>{score}</td>
    </tr>""")

html = f"""<!doctype html>
<meta charset="utf-8">
<title>Healing Report – {uid}</title>
<style>
body{{font:14px Segoe UI,Arial}}
table{{border-collapse:collapse;width:100%}}
th,td{{border:1px solid #ddd;padding:8px;vertical-align:top}}
th{{background:#f5f5f5}}
code{{background:#f0f3f7;padding:2px 4px;border-radius:4px}}
</style>
<h2>Healing Report – {uid}</h2>
<table>
<thead>
<tr><th>Failed Locator</th><th>Healed Locator</th><th>Screenshot</th><th>Success</th><th>Score</th></tr>
</thead>
<tbody>{''.join(rows) or '<tr><td colspan=5>No healing records</td></tr>'}</tbody>
</table>
"""

out_file = pathlib.Path(f"healing_report_{uid}.html")
out_file.write_text(html, encoding="utf-8")
print(" Written:", out_file)
