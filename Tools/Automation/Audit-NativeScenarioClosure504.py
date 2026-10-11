# Numeric-only byte decoder for the SYSTEM4 New Game scenario (resource 109) literal call-script closure.
# No original text strings decoded or published; Readable listings are read internally for offsets/opcodes only.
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
manifest={r['Script'].upper():r for r in csv.DictReader((art/'Corpus/effective-sys4-scripts.csv').open(encoding='utf-8-sig'))}
# Resource names from the effective SYS4INI index (identity pinned to the Readable listing).
index_bin=root/'Ported Game/Original Game/SYS4INI.BIN';index_txt=root/'Doc/Readable_BIN_Files/ENG_Patched/SYS4INI.TXT'
itxt=index_txt.read_text(encoding='utf-8-sig')
assert re.search(r'Source SHA-256: ([0-9a-f]{64})',itxt).group(1).upper()==sha(index_bin.read_bytes())
names={int(i):n for i,n in re.findall(r'^0x[0-9A-F]{8} \((\d+)\) \| ([^ |]+) \|',itxt,re.M)}
assert names[109].upper()=='SC0000.BIN'
# Readable listings by source identity (only offsets/opcodes are retained).
listings={}
for t in (root/'Doc/Readable_BIN_Files').rglob('*.TXT'):
 with t.open(encoding='utf-8-sig') as f:head=[f.readline() for _ in range(3)]
 m=re.match(r'Source SHA-256: ([0-9a-f]{64})',head[1]) if len(head)>1 else None
 if m:listings.setdefault(m.group(1).upper(),t)
src=(root/'Ported Game/Assets/Scripts/Sys4ScriptParser.cs').read_text(encoding='utf-8-sig').split('class Sys4StartupOpcodeCatalog')[1]
catalog={int(a,16):int(b) for a,b in re.findall(r'0x([0-9A-F]+) => (\d+)',src)}
checks=0
def decode(name,data):
 global checks
 def word(at):return struct.unpack_from('<I',data,at)[0]
 assert data[:4]==b'SYS4' and word(32)==28,name
 footer=min(60+word(40)*4,60+word(48)*4,60+word(56)*4)
 at=60;end=footer;result=[]
 while at<end:
  offset=at;op=word(at);at+=4;entry=ledger[op]
  assert entry['CatalogPresent']=='True' and entry['DispatchPresent']=='True',(name,offset,op)
  argc=int(entry['ArgumentCount']);args=[]
  for i in range(argc):
   typ=word(at);raw=word(at+4);at+=8
   assert (typ<=14 or typ in (0x8003,0x8005,0x8009,0x800b)),(name,offset,op,i,typ)
   args.append((typ,raw))
   if typ==2:
    string_at=60+raw*4;assert 60<=string_at<len(data) and data.find(b'\xff',string_at)>=0;end=min(end,string_at)
   elif op==0x64 and i==1:
    array_at=60+raw*4;assert 60<=array_at<len(data) and array_at+4+word(array_at)*4<=footer;end=min(end,array_at)
  assert at<=end,(name,offset)
  result.append((offset,op,args));checks+=argc+2
 assert at==end,name
 return result
pending=[109];seen=set();scripts=[];used={}
while pending:
 rid=pending.pop(0)
 if rid in seen:continue
 seen.add(rid);name=names[rid];row=manifest[name.upper()]
 p=root/row['SelectedSource'];data=p.read_bytes();assert sha(data)==row['Sha256'];checks+=1
 ins=decode(name,data)
 txt=listings.get(sha(data));matched=None
 if txt is not None:
  listing=[(int(a,16),int(b,16)) for a,b in re.findall(r'\[byte 0x([0-9A-Fa-f]+)\].*?\[opcode 0x([0-9A-Fa-f]+)\]',txt.read_text(encoding='utf-8-sig'))]
  assert [(o,op) for o,op,_ in ins]==listing,name;checks+=len(listing)+1;matched=fp(txt)
 for o,op,args in ins:
  used.setdefault(op,set()).add(name)
  if op==3 and len(args)==1 and args[0][0]==0:pending.append(args[0][1])
 scripts.append(dict(resource=rid,script=name,source=row['SourceKind'],effective=fp(p),readableListing=matched,instructionCount=len(ins)))
additions={}
for op in sorted(used):
 argc=int(ledger[op]['ArgumentCount'])
 if op in catalog:assert catalog[op]==argc,('catalog arity differs',hex(op),catalog[op],argc);checks+=1
 else:additions['0x%X'%op]=dict(argumentCount=argc,scripts=sorted(used[op]))
unmatched=[s['script'] for s in scripts if s['readableListing'] is None]
result=dict(status='PASS_STATIC_SCENARIO_CLOSURE_NUMERIC_AUDIT',checks=checks,scriptCount=len(scripts),scripts=scripts,readableUnmatched=unmatched,
 parserCatalogAdditions=additions,ledger=fp(art/'opcode-ledger.csv'),nativeDispatch=fp(art/'native-dispatch.csv'),resourceIndex=fp(index_bin),
 scope='Complete native-catalog-arity byte decode of every effective script in the resource109 (SC0000) literal call-script closure; offsets/opcodes cross-checked with every Readable listing of identical source SHA. Arity is structural framing metadata only: it grants no opcode semantics, execution or acceptance. Existing parser arities re-verified against the native catalog.')
(out/'native-scenario-closure504.json').write_text(json.dumps(result,indent=2)+'\n')
print('PASS',len(scripts),'scripts',checks,'checks;additions',','.join(additions),';readable-unmatched',len(unmatched))
