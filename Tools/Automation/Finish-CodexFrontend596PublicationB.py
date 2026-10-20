"""Resume only the unexecuted publication stages of failed publisher596.

Original publisher and already captured Sources remain immutable. The failure
was a mechanical literal substitution (2359296 -> 2359696), not a GPU failure.
"""
from pathlib import Path
import hashlib

root = Path.cwd()
original = root / 'Tools/Automation/Publish-CodexFrontend596.py'
text = original.read_text(encoding='utf-8')
assert text.count('2359696') == 1
out = root / 'Tools/Artifacts/CombatC3Animated/CodexFrontend596Publication'
assert out.is_dir() and {p.name for p in out.iterdir()} == {'Sources'}
assert not (root / 'Tools/Artifacts/CombatC3Animated/CodexFrontend596Manifest.json').exists()
prefix, tail = text.split('snap=[]', 1)
_, tail = tail.split("rows=rep['overTarget']", 1)
prefix = prefix.replace(";out.mkdir()", ";assert out.is_dir()")
resume = '''
snap=[]
for x in ident['sources']:
    q=out/'Sources'/x['path']
    assert sha(q)==x['sha256'].lower()
    assert sha(r/x['path'])==x['sha256'].lower()
    snap.append(pin(q))
failureNote=out/'publisher-failure.json'
save(failureNote,dict(operation='Original one-shot publisher596',stage='Functional report GPU byte assertion after immutable source snapshots, before diagnostics/ledger/manifest publication',observedException='AssertionError at line38',expectedByMistake=2359696,actual=rep['gpuBytes'],correctRasterBytes=1024*576*4,source=pin(r/'Tools/Automation/Publish-CodexFrontend596.py'),cause='Naive milestone-number replacement changed the raster byte-count literal. Original script and captured Sources retained; no player rerun or result modification.',limits='Original exception was delivered through execution output; this is a retained description, not a verbatim traceback.'))
save(out/'publisher-failure-event.json',dict(test='596publication GPU assertion',build=ident['player'],subsystem='Evidence publication',classification='Publisher literal substitution error after snapshots; runtime result unchanged',normalized_signature='Publisher596 assertion used2359696 instead of1024*576*4',raw_signature=failureNote.read_text(),evidence=pin(failureNote),measurements=dict(actual=rep['gpuBytes'],correct=1024*576*4),manifests=[]))
publisherFailureId=json.loads(cmd([r/'Tools/Automation/Workflow-Hygiene.py','record-failure','--input',out/'publisher-failure-event.json'],'publisher-failure-registration.txt'))['failure_id']
rows=rep['overTarget']
'''
tail = tail.lstrip(';')
tail = tail.replace('2359696', '(1024*576*4)')
tail = tail.replace("evidence=[run/'identity.json'", "evidence=[failureNote,out/'publisher-failure-event.json',out/'publisher-failure-registration.txt',r/'Tools/Automation/Finish-CodexFrontend596Publication.py',r/'Tools/Automation/Finish-CodexFrontend596PublicationB.py',run/'identity.json'")
exec(compile(prefix + resume + tail, str(original) + ':remaining-stages', 'exec'))
