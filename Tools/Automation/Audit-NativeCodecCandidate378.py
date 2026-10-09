"""Compare four bounded native codec contracts with pinned public releases."""
from pathlib import Path
import hashlib,json,struct
root=Path.cwd()
base=root/'Tools/Artifacts/CombatC3Animated'
output=base/'NativeCodec378Comparison'
if output.exists(): raise SystemExit('Fresh comparison evidence required')
output.mkdir()
def pin(p): return {'path':p.relative_to(root).as_posix(),'sha256':hashlib.sha256(p.read_bytes()).hexdigest().upper()}
def body(text,name):
    at=text.index('int '+name+'('); begin=text.index('{',at); depth=1;end=begin+1
    while depth:
        if text[end]=='{':depth+=1
        if text[end]=='}':depth-=1
        end+=1
    return text[at:end],text[:at].count('\n')+1
rows=[]; refs=[]
for version in ['1.0','1.0.1','1.1.2','1.2.3','1.3.2']:
    parent=base/('NativeCodec378Reference100' if version=='1.0' else 'NativeCodec378ReferencesSchannel')
    identity=json.loads((parent/'identity.json').read_text(encoding='utf-8'))
    row=next(x for x in identity['sources'] if x['version']==version)
    for ref in row['files']:
        assert pin(root/ref['path'])['sha256']==ref['sha256']
        refs.append(ref)
    archive=parent/('libvorbis-'+version+'.tar.gz'); assert pin(archive)['sha256']==row['sha256']
    refs.extend([pin(archive),pin(parent/'SHA256SUMS'),pin(parent/'identity.json')])
    file=parent/('libvorbis-'+version)/'lib/block.c';text=file.read_text(encoding='utf-8')
    init,line=body(text,'vorbis_synthesis_init'); block,blockline=body(text,'vorbis_block_init'); overlap,overlapline=body(text,'vorbis_synthesis_blockin')
    shared,_=body(text,'_vds_shared_init')
    markers={
        'direct_init_sentinels':all(x in init for x in ['v->pcm_returned=-1','v->granulepos=-1','v->sequence=-1']) and 'vorbis_synthesis_restart' not in init,
        'dynamic_windows_without_halfrate':'_vorbis_window(0,ci->blocksizes[0]/2)' in shared and 'halfrate_flag' not in shared,
        'one_inline_packet_buffer':'oggpack_writeinit(&vb->opb)' in block and 'for(i=0;i<PACKETBLOBS' not in block,
        'old_granule_tracking':'sample_count' not in overlap and 'halfrate_flag' not in overlap,
    }
    rows.append({'version':version,'matchesNativeMarkers':markers,'matchingMarkers':sum(markers.values()),'of':4,'source':pin(file),'functionLines':{'init':line,'block':blockline,'overlap':overlapline}})
assert rows[0]['matchingMarkers']==4 and all(x['matchingMarkers']<4 for x in rows[1:])
num=base/'NativeCodec378Numeric'; lifetime=base/'NativeSound375DecoderLifetime'
init=(lifetime/'function-00547c10.txt').read_text();block=(lifetime/'function-005474a0.txt').read_text();shared=(num/'function-00547630.txt').read_text();overlap=(num/'function-00547c40.txt').read_text()
assert 'CALL 0x00547630' in init and all('[EBX + '+x+']' in init for x in ['0x18','0x38','0x3c','0x40','0x44'])
assert 'CALL 0x0056e7d0' in block and block.split('DECOMPILATION')[0].count('CALL 0x0056e7d0')==1
assert shared.split('DECOMPILATION')[0].count('CALL 0x0054f880')==2
# Numeric-only original PE constant, no strings/images or executable instructions run.
age=root/'Original Translated Game/age.exe'; data=age.read_bytes(); pe=struct.unpack_from('<I',data,0x3c)[0]
assert data[pe:pe+4]==b'PE\0\0'
sections=struct.unpack_from('<H',data,pe+6)[0]; optbytes=struct.unpack_from('<H',data,pe+20)[0]
assert struct.unpack_from('<H',data,pe+24)[0]==0x10b
image=struct.unpack_from('<I',data,pe+24+28)[0]; rva=0x0059e6e8-image
raw=None
for i in range(sections):
    section=pe+24+optbytes+i*40
    size,va,rawsize,offset=struct.unpack_from('<IIII',data,section+8)
    if va<=rva and rva+4<=va+rawsize:raw=offset+rva-va;break
assert raw is not None
bits=struct.unpack_from('<I',data,raw)[0]; value=struct.unpack_from('<f',data,raw)[0]
assert value==-9999.0
prior=json.loads((base/'NativeOgg377Acceptance.json').read_text())
for ref in prior['protected']:assert pin(root/ref['path'])['sha256']==ref['sha256']
static=[pin(p) for folder in [num,lifetime] for p in sorted(folder.glob('*')) if p.suffix in ['.txt','.json']]
result={'status':'PASS_SCOPED_CODEC_FAMILY_COMPARISON','scope':'Five official hash-verified releases against four recovered native structural contracts. Libvorbis1.0 matches this bounded family; not exact entire revision, full codec/ABI/PCM/FPU/production equivalence.',
    'rows':rows,'ampmax':{'nativeAddress':'0059E6E8','fileOffset':raw,'floatBits':f'{bits:08X}','value':value},'references':refs,'static':static,'protected':prior['protected'],
    'unresolved':['Remaining codec functions and Ogg dependency revision','MSVC ABI/packing/calling conventions and build flags','All synthesis arithmetic, dynamic window/MDCT/CRT precision and thread FPU contexts','Actual resource-backed PCM and physical audio/persistence/production/C3 acceptance']}
(output/'comparison.json').write_text(json.dumps(result,indent=2)+'\n',encoding='utf-8')
for row in rows:print('Source'+row['version']+':'+str(row['matchingMarkers'])+'/4 native family markers')
print('PASS: bounded codec family comparison; native ampmax numeric constant confirmed')
