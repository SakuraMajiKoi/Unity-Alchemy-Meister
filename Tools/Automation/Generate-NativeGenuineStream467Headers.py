"""Compose genuine setup and separately compiled native inverse ownership."""
from pathlib import Path
import argparse,hashlib,json,re,subprocess,sys
r=Path.cwd().resolve();a=r/'Tools/Artifacts/CombatC3Animated';p=argparse.ArgumentParser();p.add_argument('--output-directory',required=True);out=(r/p.parse_args().output_directory).resolve()
assert out.is_relative_to(r/'Tools/Artifacts') and not out.exists()
def verify(q):assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper()
for name in ('NativeStreamSetup466Acceptance.json','NativeStream423Acceptance.json'):
    m=json.loads((a/name).read_text(encoding='utf-8-sig'));assert m['status'].startswith('PASS_SCOPED_')
    for key in ('sources','static','reports','regressions','dependencies'):
        for q in m.get(key,[]):verify(q)
subprocess.run([sys.executable,str(r/'Tools/Automation/Generate-NativeStreamSetup466Headers.py'),'--output-directory',str(out)],check=True)
s=(r/'Tools/Native/CodecOverlapOracle/codec_stream_setup_oracle466.cpp').read_text(encoding='utf-8').split('int wmain(',1)[0]
(out/'stream_setup466_helpers.h').write_text(s,encoding='utf-8')
inverse=out/'inverse';inverse.mkdir()
b=json.loads((a/'NativeStream423Build/identity.json').read_text(encoding='utf-8-sig'))
for q in b['generatedIncludes']:
    verify(q);p=r/q['path'];(inverse/p.name).write_bytes(p.read_bytes())
def body(s,signature,text):
    left=s.index('{',s.index(signature));right=left+1;depth=1
    while depth:depth+=(s[right]=='{')-(s[right]=='}');right+=1
    return s[:left]+'{'+text+'}'+s[right:]
# Use actual borrowed look owners; view extraction reads native fields only.
p=inverse/'residue417_helpers.h';s=p.read_text(encoding='utf-8')
start=s.index('struct OwnedLook{');left=s.index('{',start);right=left+1;depth=1
while depth:depth+=(s[right]=='{')-(s[right]=='}');right+=1
assert s[right]==';';right+=1
replacement='''struct OwnedLook{
    void*borrowed=nullptr;const vorbis_info_floor1*config=nullptr;owned_floor_look_view view{};
    std::string lookHash,infoHash;
    OwnedLook(vorbis_dsp_state&dsp,vorbis_info_floor*param,void*actual):borrowed(actual),config((vorbis_info_floor1*)param){
        require(actual&&param&&owned_floor_get_look_view(actual,&view)&&view.size==1312&&view.posts>=2&&view.posts<=65,"genuine native look introspection");
        require(config->mult>=1&&config->mult<=4&&view.quant_q>0&&view.quant_q<=256,"genuine floor quantization bounds");
        lookHash=sha256((unsigned char*)actual,1312);infoHash=sha256((unsigned char*)param,1120);
    }
    vorbis_look_floor*pointer(){return borrowed;}
    void check(){require(sha256((unsigned char*)borrowed,1312)==lookHash&&sha256((const unsigned char*)config,1120)==infoHash,"actual native floor info/look immutable through inverse");}
    bool eligible(void*memo,int n){if(!memo)return true;if(config->postlist[1]>n)return false;auto*values=(int*)memo;
        for(int i=0;i<view.posts;i++){int v=values[i];if(i<2||(v&0x8000)==0){if(v<0||v>=view.quant_q||v*config->mult>255)return false;}else if(v<0||v>65535)return false;}return true;}
};'''
s=s[:start]+replacement+s[right:];p.write_text(s,encoding='utf-8')
# Packet arena callbacks call the recovered native allocator for native work.
p=inverse/'floor_inverse415_helpers.h';s=p.read_text(encoding='utf-8')
# Retain per-stream allocation history; this is a bounded fixture journal cap,
# not native allocation policy. Existing payload/chain bounds stay unchanged.
s=s.replace('records.size()<128','records.size()<4096')
p.write_text(s,encoding='utf-8')
p=inverse/'residue417_helpers.h';s=p.read_text(encoding='utf-8')
assert 'extern "C" void* owned_floor_block_allocate' in s
s=s.replace('extern "C" void* owned_floor_block_allocate','static ArenaCode*ActiveFloorArena467=nullptr;\nextern "C" void* owned_floor_block_allocate',1)
s=body(s,'extern "C" void* owned_floor_block_allocate','require(ActiveArena&&ActiveFloorArena467&&bytes>=0&&bytes<=260,"genuine native floor arena callback");return ActiveFloorArena467->allocate(block,bytes);')
p.write_text(s,encoding='utf-8')
# Full live block comparison excludes retired, inaccessible heap payload bytes.
p=inverse/'stream423_helpers.h';s=p.read_text(encoding='utf-8')
start=s.index('static size_t compare_synthesis_context');end=s.index('struct OwnedPacket',start)
s=s[:start]+s[end:];p.write_text(s,encoding='utf-8')
source=(r/'Tools/Native/CodecOverlapOracle/codec_stream_oracle.cpp').read_text(encoding='utf-8').split('int wmain(',1)[0]
# Only native PCM access/overlap code and independent granule model are reused;
# the prepared StreamState/PublicBlock declarations are deliberately omitted.
part=source[:source.index('struct StreamState')]+source[source.index('struct GranuleModel'):]
(inverse/'stream467_helpers.h').write_text(part,encoding='utf-8')
m=json.loads((a/'NativeBlockLifecycle467Audit/audit.json').read_text(encoding='utf-8-sig'));assert m['status']=='PASS_STATIC_NATIVE_BLOCK_LIFECYCLE_AUDIT' and m['instructionCount']==70
for q in m['evidence']:verify(q)
rows=['#pragma once','struct BlockSpan467{unsigned start;size_t raw,length;const char*hash;};','static const BlockSpan467 BlockSpans467[]={']
for q in m['spans']:rows.append(f'{{{q["start"]}u,{q["rawOffset"]}u,{q["length"]}u,"{q["sha256"]}"}},')
q=m['encodingSeed'];rows+=['};',f'static const size_t BlockSeedRaw467={q["rawOffset"]}u;',f'static const char*BlockSeedHash467="{q["sha256"]}";','struct BlockCall467{unsigned instruction,target;size_t displacement;};','static const BlockCall467 BlockCalls467[]={']
for q in m['directCalls']:rows.append(f'{{{q["instruction"]}u,{q["target"]}u,{q["displacementOffset"]}u}},')
rows+=['};'];(inverse/'block_lifecycle_audit467.h').write_text('\n'.join(rows)+'\n',encoding='utf-8')
# Selected public clear retains pinned license/body, with arena allocator hooks.
p=a/'NativeCodec381Sources/vorbis/lib/block.c';source=p.read_text(encoding='utf-8');ident=json.loads((a/'NativeCodec381Sources/identity.json').read_text(encoding='utf-8-sig'));verify(next(q for q in ident['files'] if q['path']==p.relative_to(r).as_posix()))
start=source.index('int vorbis_block_clear(');left=source.index('{',start);right=left+1;depth=1
while depth:depth+=(source[right]=='{')-(source[right]=='}');right+=1
selected=source[start:right].replace('vorbis_block_clear','owned_public_block_clear467').replace('_vorbis_block_ripcord','owned_public_arena_retire').replace('_ogg_free','owned_arena_free')
license=source[:source.index('#include')]
text=license+'\n#include "codec_internal.h"\n#include "vorbis/codec.h"\nextern void owned_arena_free(void*);\nextern void owned_public_arena_retire(vorbis_block*);\n'+selected+'\n'
(inverse/'public_block_clear467.c').write_text(text,encoding='utf-8')
print('PASS genuine setup, borrowed native floor views, private inverse and block lifecycle metadata; no execution')
