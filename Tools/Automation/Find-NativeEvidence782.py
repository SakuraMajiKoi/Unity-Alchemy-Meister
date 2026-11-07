"""One bounded admission lookup: full entries/interiors plus admitted windows."""
from pathlib import Path
import json,hashlib,runpy,sys
ROOT=Path(__file__).resolve().parents[2]
def find(targets):
    result=runpy.run_path(str(ROOT/'Tools/Automation/Find-NativeExports780.py'))['find'](targets)
    read=lambda p:json.loads(p.read_text(encoding='utf-8-sig'));sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
    g=read(ROOT/'Doc/SaveLoadRestorationGraph.json');old=read(ROOT/'Tools/Artifacts/Save766/native-window-reuse-A.json');exports={j['export']['path']:j['export'] for j in old['jobs']}
    for pin in g['sourceJobs']:
        p=ROOT/pin['path'];assert sha(p)==pin['sha256'];d=read(p)
        if d.get('acceptance',{}).get('windows'):
            # Fixed launchers store this one export under their operation stem.
            candidates=[q for q in (p.parent/'exports').glob('*.json') if sha(q)==d['export_sha256']]
            assert len(candidates)==1
            q=candidates[0];exports[q.relative_to(ROOT).as_posix()]=dict(path=q.relative_to(ROOT).as_posix(),sha256=sha(q))
    matches={t:[] for t in targets};count=0
    for pin in exports.values():
        p=ROOT/pin['path'];assert p.resolve().is_relative_to(ROOT) and sha(p)==pin['sha256']
        for w in read(p)['windows']:
            count+=1
            for t in targets:
                if int(t,16) in {i['address'] for i in w['instructions']}:
                    matches[t].append(dict(source=pin,start=w['start'],entryMatch=False,scope='Numericwindow/interioronly;notfullfunctionorsemanticclosure'))
    result.update(numericWindows=count,windowMatches=matches,scope='Recentfulljobentries/interiors+historical780manifestprofile+older766windowregistry+currentacceptedjobwindows. Otherroots/schemas/indirectreferencesremainunknown. Missinglookupmatchaloneisnotall-researchabsence.')
    return result
if __name__=='__main__':print(json.dumps(find(sys.argv[1:])))
