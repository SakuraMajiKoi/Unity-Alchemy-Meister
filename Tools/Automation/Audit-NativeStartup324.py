# Numeric-only byte decoder. No original text strings decoded or published.
from pathlib import Path
import csv,hashlib,json,re,struct,sys
root=Path(__file__).resolve().parents[2]
out=(root/sys.argv[1]).resolve()
assert out.is_relative_to(root) and not out.exists();out.mkdir(parents=True)
def sha(data):return hashlib.sha256(data).hexdigest().upper()
def fp(p):return dict(path=p.relative_to(root).as_posix(),sha256=sha(p.read_bytes()))
art=root/'Tools/Artifacts/OpcodeCensus'
summary=json.loads((art/'summary.json').read_text())
assert sha((art/'native-dispatch.csv').read_bytes())==summary['native_dispatch_sha256']
ledger={int(r['Opcode'],16):r for r in csv.DictReader((art/'opcode-ledger.csv').open(encoding='utf-8-sig'))}
manifest=list(csv.DictReader((art/'Corpus/effective-sys4-scripts.csv').open(encoding='utf-8-sig')))
selected=[];checks=0
for name,readable in [('SYSTEM4.BIN','ALF_ORIGINAL/DATA1/SYSTEM4.BIN'),('TITLE.BIN','ENG_Patched/patch/TITLE.bin')]:
 row=next(r for r in manifest if r['Script'].upper()==name)
 p=root/row['SelectedSource'];data=p.read_bytes();rp=root/'Doc/Readable_BIN_Files'/readable
 assert sha(data)==row['Sha256']==sha(rp.read_bytes());checks+=2
 txt=rp.with_suffix('.TXT');assert txt.exists()
 # Read listing internally; retain only numeric instruction identities.
 listing=[(int(a,16),int(b,16)) for a,b in re.findall(r'\[byte 0x([0-9A-Fa-f]+)\].*?\[opcode 0x([0-9A-Fa-f]+)\]',txt.read_text(encoding='utf-8-sig'))]
 def word(at):return struct.unpack_from('<I',data,at)[0]
 assert data[:4]==b'SYS4' and word(32)==28
 footer=min(60+word(40)*4,60+word(48)*4,60+word(56)*4)
 at=60;end=footer;instructions=[]
 while at<end:
  offset=at;op=word(at);at+=4;entry=ledger[op]
  assert entry['CatalogPresent']=='True' and entry['DispatchPresent']=='True'
  argc=int(entry['ArgumentCount']);args=[]
  for i in range(argc):
   typ=word(at);raw=word(at+4);at+=8
   assert (typ<=14 or typ in (0x8003,0x8005,0x8009,0x800b)), (name,offset,op,i,typ)
   args.append(dict(type=typ,raw=raw))
   if typ==2:
    string_at=60+raw*4;assert 60<=string_at<len(data) and data.find(b'\xff',string_at)>=0;end=min(end,string_at)
   elif op==0x64 and i==1:
    array_at=60+raw*4;assert 60<=array_at< len(data) and array_at+4+word(array_at)*4<=footer;end=min(end,array_at)
  assert at<=end
  instructions.append(dict(offset=offset,opcode=op,arguments=args));checks+=argc+2
 assert at==end and [(i['offset'],i['opcode']) for i in instructions]==listing;checks+=len(listing)+1
 events=[i for i in instructions if i['opcode'] in (9,0x1f8,0x1f9,0x1fa,0x216,0x23d,0x249,0x70,0x71)]
 dependencies=[]
 for i in instructions:
  if any(a['type'] in (3,6,12) and a['raw']==3088 for a in i['arguments']):dependencies.append(i)
 selected.append(dict(script=name,effective=fp(p),readable=fp(rp),listing=fp(txt),instructionCount=len(instructions),instructionEnd=end,selectedEvents=events,global3088IndexDependencies=dependencies,resetCount=sum(i['opcode']==9 for i in instructions)))
# Native70 arity independently proved from current Kamidori dispatch/handler.
handler=root/'Tools/Artifacts/CombatC3Animated/NativeStartup323AdvHandlers/function-0041c5c0.txt'
s=handler.read_text(encoding='utf-8-sig');assert 'MOV dword ptr [ESI + ECX*0x8 + 0x58014],0xb' in s
for n in range(1,6):assert f'PUSH 0x{n:x}' in s
assert s.count('CALL 0x004198d0')==5 and 'CALL 0x00453cd0' in s
result=dict(status='PASS_STATIC_STARTUP_NUMERIC_AUDIT',checks=checks,scripts=selected,native70Handler=fp(handler),ledger=fp(art/'opcode-ledger.csv'),scope='Complete catalog-arity byte decode of effective SYSTEM4 and patched TITLE, all instruction offsets/opcodes cross-checked with matching Readable listings. Catalog arity is structural metadata, not runtime semantics. Cleanup/create/query presence and global3088 dependencies do not prove executed branch or initial718. No native execution, unknown text/media publication, source reset, production parser/VM/save/factory/video/gameplay change.')
(out/'native-startup-instructions324.json').write_text(json.dumps(result,indent=2)+'\n')
print('PASS static startup numeric audit',checks,[(r['script'],r['instructionCount'],r['resetCount']) for r in selected])



