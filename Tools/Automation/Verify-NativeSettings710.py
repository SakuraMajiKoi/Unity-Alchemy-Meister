"""Independent generic-parser cross-check on the two admitted INI fixtures only.

No full-format/native-runtime claim: ConfigParser has different EOF/token rules.
Latin1 is a lossless byte carrier here; no keys or values are printed/exported.
"""
from pathlib import Path
import configparser
import hashlib
import json

root=Path(__file__).resolve().parents[2]
area=root/'Tools/Artifacts/Save710/SettingsOracleA'
area.mkdir(exist_ok=False)
managed=root/'Tools/Artifacts/Save710/SettingsA/Run/result.json'
expected=json.loads(managed.read_text(encoding='utf-8'))
results=[]
for entry in expected['files']:
    source=root/entry['file'];raw=source.read_bytes()
    assert hashlib.sha256(raw).hexdigest().upper()==entry['sourceSha256']
    parser=configparser.ConfigParser(interpolation=None,delimiters=('=',),strict=True)
    parser.optionxform=str
    parser.read_string(raw.decode('latin1'))
    digest=hashlib.sha256();count=0
    for section in parser.sections():
        for key,value in parser.items(section,raw=True):
            count+=1
            for field in (section,key,value):digest.update(field.encode('latin1')+b'\0')
    assert count==entry['entries']
    assert digest.hexdigest().upper()==entry['rawFieldsSha256']
    results.append(dict(file=entry['file'],entries=count,rawFieldsSha256=digest.hexdigest(),sourceSha256=hashlib.sha256(raw).hexdigest()))
result=dict(status='PASS_ADMITTED_FIXTURES_ONLY',files=results,managedResultSha256=hashlib.sha256(managed.read_bytes()).hexdigest(),scope='Independent Python ConfigParser yields identical ordered raw field bytes on both admitted original fixtures. Not an oracle for native malformed/EOF/quote/parenthesis semantics, which use reviewed native exports and focused tests. No application or output strings.')
with (area/'result.json').open('x',encoding='utf-8') as target:json.dump(result,target,indent=2)
print('PASS independent settings field hashes:2files')
