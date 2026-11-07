"""Retain the actual restored font/allocator service proof on the exact player."""
from pathlib import Path
import ast
ROOT=Path(__file__).resolve().parents[2]
s=(ROOT/'Tools/Automation/Test-TitleRestore837Map.py').read_text()
target="                    outcome['firstMapSha256']=first[2]"
assert target in s
s=s.replace(target,target+"\n                    services=re.search(r'CANONICAL_RESTORE841_SERVICES coldFontExtensions=(\\d+) lateFontExtensions=0 freshAllocations=(\\d+) sameOwners=True guarded=True',log);assert services and int(services[1])>0 and int(services[2])>0\n                    outcome['coldFontExtensions']=int(services[1]);outcome['lateFontExtensions']=0;outcome['freshAllocations']=int(services[2])")
s=s.replace("'Actual original-save837 '","'Actual original-save841 '")
ast.parse(s)
with (ROOT/'Tools/Automation/Test-TitleRestore841Map.py').open('x',encoding='utf-8') as f:f.write(s)
print('Prepared841exactUnity manual startup/Map/Town and no-late-font/owned-allocator verifier.')
