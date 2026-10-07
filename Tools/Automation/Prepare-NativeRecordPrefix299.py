"""Prepare numeric-only witnessed saved-prefix commands. No native time adoption."""
import pathlib, json, hashlib, struct
root=pathlib.Path(__file__).resolve().parents[2]
source=root/'Tools/Artifacts/CombatC3Animated/NativeRecordMatrices222Prefix/native-record-matrix-review.json'
expected='89BC88F4EFE9BE5E88720FE4D889CD5F4C352694FF238C5418DD6D63281FB5D8'
assert hashlib.sha256(source.read_bytes()).hexdigest().upper()==expected
capture=json.loads(source.read_text(encoding='utf-8-sig'))
assert capture['inputs']==142371 and capture['rng']==2888055511
for entry in capture['files']:
    path=root/'Doc/Readable_BIN_Files/ENG_Patched'/('patch/FIELD.BIN' if entry['name']=='FIELD.BIN' else entry['name'])
    assert hashlib.sha256(path.read_bytes()).hexdigest().upper()==entry['sha256']
accepted={0x1f6,0x1f7,0x214,0x215,0x21d,0x1fb,0x1fd,0x1fe,0x1ff,0x217,0x219,0x21e,0x21f,0x202,0x203,0x220,0x230,0x231,0x232,0x233,0x234,0x235,0x239}
commands=[i for i in capture['reached'] if i['opcode'] in accepted]
assert len(commands)==10563
out=root/'Tools/Artifacts/CombatC3Animated/NativeRecordPrefix299Fixture'
assert not out.exists(), 'Fresh prepared fixture required'
out.mkdir()
packet=bytearray(b'NRPF299\0')+struct.pack('<I',len(commands))
for command in commands:
    args=command['arguments'];packet+=struct.pack('<III',command['opcode'],command['offset'],len(args))
    for arg in args:
        assert arg['type'] in (0,3,9,12) and arg['floatWord'] is None
        value=arg['integer'];assert isinstance(value,int) and -(1<<31)<=value<(1<<31)
        packet+=struct.pack('<i',value)
(out/'commands.bin').write_bytes(packet)
(out/'identity.json').write_text(json.dumps({'status':'PREPARED','commands':len(commands),'captureSha256':expected,'commandsSha256':hashlib.sha256(packet).hexdigest().upper(),'files':[{k:x[k] for k in ('name','sha256')} for x in capture['files']],'scope':'Numeric witnessed cold raw-record commands only. Surface lifecycle/font/catalog/actual native clock and live adoption remain separate.'},indent=2)+'\n',encoding='utf-8')
print('PASS10563 numeric witnessed raw-record prefix commands prepared')
