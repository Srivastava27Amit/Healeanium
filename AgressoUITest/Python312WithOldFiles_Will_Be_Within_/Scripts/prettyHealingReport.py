# prettyHealingReport_v2.py
# Generate a polished single-execution Healenium report HTML from report_<UID>.json
# Usage: python prettyHealingReport_v2.py <UID>
 
import json, sys, pathlib, html
from string import Template
 
def esc(x): return html.escape("" if x is None else str(x))
 
def main():
   if len(sys.argv) < 2:
       print("Usage: python prettyHealingReport_v2.py <UID>")
       sys.exit(1)
 
   uid = sys.argv[1]
   json_path = pathlib.Path(f"report_{uid}.json")
   if not json_path.exists():
       print(f"JSON not found: {json_path}")
       sys.exit(2)
 
   j = json.loads(json_path.read_text(encoding="utf-8"))
   rows = j.get("data") or j.get("records") or []
   title = j.get("name") or f"Healing Report – {uid}"
 
   # sort (stable) if healingResultId exists; otherwise keep order
   try:
       rows = sorted(rows, key=lambda r: r.get("healingResultId", 0))
   except Exception:
       pass
 
   row_html = []
   for r in rows:
       f_type = r.get("failedLocatorType") or (r.get("failedLocator") or {}).get("type")
       f_val = r.get("failedLocatorValue") or (r.get("failedLocator") or {}).get("value")
       h_type = r.get("healedLocatorType") or (r.get("healedLocator") or {}).get("type")
       h_val = r.get("healedLocatorValue") or (r.get("healedLocator") or {}).get("value")
       shot  = r.get("screenShotPath") or ""
       succ  = r.get("successHealing", True)
       score = r.get("score", "")
 
       failed = f"{f_type} → {f_val}"
       healed = f"{h_type} → {h_val}"
 
       screenshot_html = (f"<a href='{esc(shot)}' target='_blank'><img src='{esc(shot)}' "
                         f"alt='screenshot'></a><div class='path'>{esc(shot)}</div>") if shot else ""
 
       row_html.append(
           f"""<tr class="row">
<td><div class="code">{esc(failed)}</div><button class="copy" data-copy="{esc(failed)}">Copy</button></td>
<td><div class="code">{esc(healed)}</div><button class="copy" data-copy="{esc(healed)}">Copy</button></td>
<td class="shot">{screenshot_html}</td>
<td><span class="badge {'ok' if succ else 'fail'}">{'SUCCESS' if succ else 'FAIL'}</span></td>
<td><span class="score">{esc(score)}</span></td>
</tr>"""
       )
 
   tpl = Template(r"""<!doctype html>
<meta charset="utf-8">
<title>${title}</title>
<style>
:root{
 --bg:#0b0c0f; --card:#151821; --text:#e9edf1; --muted:#aab3c0; --line:#232838;
 --ok:#18b86a; --fail:#ff5560; --accent:#4f46e5; --code:#0f1220;
}
.light{
 --bg:#f6f7fb; --card:#ffffff; --text:#1a1d29; --muted:#5c6370; --line:#e7e9ef;
 --ok:#0e9f6e; --fail:#e23d4c; --accent:#4f46e5; --code:#f4f6ff;
}
*{box-sizing:border-box}
body{margin:0;font:14px/1.5 system-ui,Segoe UI,Arial;background:var(--bg);color:var(--text)}
.header{display:flex;align-items:center;justify-content:space-between;padding:14px 18px;border-bottom:1px solid var(--line);position:sticky;top:0;background:var(--bg)}
.title{font-size:18px;font-weight:700}
.tools{display:flex;gap:8px;align-items:center}
.btn{border:1px solid var(--line);background:var(--card);color:var(--text);padding:8px 10px;border-radius:10px;cursor:pointer}
.btn:hover{border-color:var(--accent)}
.search{width:320px;padding:10px 12px;border-radius:10px;border:1px solid var(--line);background:var(--card);color:var(--text)}
.container{max-width:1200px;margin:22px auto;padding:0 16px}
.card{background:var(--card);border:1px solid var(--line);border-radius:16px;overflow:hidden;box-shadow:0 4px 20px rgba(0,0,0,.12)}
table{width:100%;border-collapse:separate;border-spacing:0}
th,td{padding:14px;border-bottom:1px solid var(--line);vertical-align:top}
th{text-align:left;font-weight:600;background:var(--card)}
tr.row td{background:color-mix(in srgb,var(--card),white 1%)}
tr.row:hover td{background:color-mix(in srgb,var(--card),white 3%)}
.code{font-family:ui-monospace,SFMono-Regular,Menlo,Consolas,monospace;background:var(--code);padding:8px 10px;border-radius:10px;overflow:auto;white-space:pre-wrap}
.copy{margin-top:6px;font-size:12px;padding:6px 8px;border:1px solid var(--line);background:transparent;color:var(--muted);border-radius:8px;cursor:pointer}
.copy:hover{color:var(--text);border-color:var(--accent)}
.shot img{max-height:92px;border-radius:10px;border:1px solid var(--line);display:block}
.path{margin-top:6px;color:var(--muted);font-size:12px;word-break:break-all}
.badge{font-size:12px;font-weight:700;padding:6px 10px;border-radius:999px}
.badge.ok{background:color-mix(in srgb,var(--ok),transparent 85%);color:var(--ok);border:1px solid color-mix(in srgb,var(--ok),black 20%)}
.badge.fail{background:color-mix(in srgb,var(--fail),transparent 85%);color:var(--fail);border:1px solid color-mix(in srgb,var(--fail),black 20%)}
.score{font-weight:700}
.footer{margin:14px 0 0;color:var(--muted);font-size:12px;text-align:right}
</style>
 
<body class="">
<div class="header">
 <div class="title">${title}</div>
 <div class="tools">
   <input id="q" class="search" placeholder="Filter: type text to search locators…">
   <button id="mode" class="btn">🌙 Dark</button>
 </div>
</div>
 
<div class="container">
 <div class="card">
   <table id="tbl">
     <thead>
       <tr>
         <th style="width:28%">Failed Locator</th>
         <th style="width:32%">Healed Locator</th>
         <th style="width:26%">Screenshot</th>
         <th style="width:7%">Success</th>
         <th style="width:7%">Score</th>
       </tr>
     </thead>
     <tbody>
       ${rows_html}
     </tbody>
   </table>
 </div>
 <div class="footer">Generated from ${fname}</div>
</div>
 
<script>
const body=document.body;
document.getElementById('mode').onclick=(e)=>{body.classList.toggle('light');e.target.textContent=body.classList.contains('light')?'🌞 Light':'🌙 Dark';};
document.querySelectorAll('.copy').forEach(b=>{b.addEventListener('click',e=>{navigator.clipboard.writeText(e.target.dataset.copy||'');e.target.textContent='Copied ✓';setTimeout(()=>e.target.textContent='Copy',1200);});});
document.getElementById('q').addEventListener('input',e=>{
 const t=e.target.value.toLowerCase();
 document.querySelectorAll('#tbl tbody tr.row').forEach(tr=>{tr.style.display=tr.textContent.toLowerCase().includes(t)?'':'none';});
});
</script>
""")
 
   html_out = tpl.substitute(
       title=esc(title),
       rows_html=("".join(row_html) if row_html else '<tr><td colspan="5">No records</td></tr>'),
       fname=esc(json_path.name)
   )
 
   out = pathlib.Path(f"healing_report_{uid}.html")
   out.write_text(html_out, encoding="utf-8")
   print(" written:", out)
 
if __name__ == "__main__":
   main()