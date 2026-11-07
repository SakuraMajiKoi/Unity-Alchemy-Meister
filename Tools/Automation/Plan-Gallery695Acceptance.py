from pathlib import Path
import sys,json
r=Path.cwd();suffix=sys.argv[1];assert suffix in ('D','E','F')
p=r/'Tools/Artifacts/Room695/acceptance-planB.json';d=json.loads(p.read_text(encoding='utf-8'))
d['changed']=['Gallery optional EU column1 classified before cold pixels, metadata-backed black leases and record2000 override; native category admission1..<20 and master fallback preparation','Conservative exact-row page*100+subindex classification retained but was not cause of50332358','Input-only page/category/pan callback diagnostic and namespace quarantine checks']
for stage in d['stages']:
 stage['command']=[x.replace('695PlayerNavigationB','695PlayerNavigation'+suffix).replace('695PlayerMusicB','695PlayerMusic'+suffix).replace('695PlayerAppendixB','695PlayerAppendix'+suffix).replace('695PlayerTitleB','695PlayerTitle'+suffix).replace('CodexGallery695B','CodexGallery695'+suffix) for x in stage['command']]
d['stages'][0]['reason']='Changed695C trace pins missing50332358 to6FA8 optional presentation after category wheel, not thumbnail page.37 focused checks prove pre-cold actual namespace classification; physical header-backed black record, page/category and all4 pan callback clamps require exact-player proof.'
d['stages'][0]['reaches']+=' Explicit category16/50332358 pre-decode exclusion and opaque record2000 center.'
q=r/('Tools/Artifacts/Room695/acceptance-plan'+suffix+'.json');assert not q.exists();q.write_text(json.dumps(d,indent=2),encoding='utf-8')
