from pathlib import Path
import csv,json
r=Path.cwd();a=r/'Tools/Artifacts/Opcode707';rows=list(csv.DictReader((a/'opcode-coverage.csv').open(encoding='utf-8')))
gaps=sorted((x for x in rows if x['current_execution_status']=='not-observed-in-this-batch' and int(x['retained_corpus_calls'])>0),key=lambda x:int(x['retained_corpus_calls']),reverse=True)
assert len(gaps)==48
(a/'retained-corpus-frontier.json').write_text(json.dumps(dict(status='UNOBSERVED_NOT_UNIMPLEMENTED',count=len(gaps),scope='Retained static corpus frequency, not a fresh full installed-corpus scan or proof of current reachability; all48 remain unobserved in successful audit routes.',rows=gaps),indent=2))
p=r/'Doc/Opcode707Audit.md';s=p.read_text();needle='The native kernel stayed enabled in every route.';s=s.replace(needle,'The observed221 IDs are all in the retained corpus-used set: **221/269**, leaving **48 retained corpus-used IDs unobserved**, plus168 constructor registrations unused in that retained corpus. Unobserved does not mean unimplemented. The full frequency-sorted frontier is `Tools/Artifacts/Opcode707/retained-corpus-frontier.json`; the highest-frequency unobserved ID is1D5 (already native-contract-verified). A fresh full installed-corpus census was not performed.\n\n'+needle);p.write_text(s,encoding='utf-8')
print('Retained48 used-but-unobserved IDs explicitly separated from168 retained-unused registrations')
