"""Split accepted genuine packet proof at actual owner callback boundaries."""
from pathlib import Path
import argparse
r=Path.cwd();p=argparse.ArgumentParser();p.add_argument('--output',required=True);out=(r/p.parse_args().output).resolve();assert out.is_relative_to((r/'Tools/Artifacts').resolve()) and not out.exists()
s=(r/'Tools/Native/CodecOverlapOracle/codec_genuine_stream_inverse_bridge467.cpp').read_text(encoding='utf-8')
prefix=s[:s.index('struct GenuineStream467')]
prefix=prefix.replace('nx->vd=ny->vd=nullptr;', '''if(decoded){require((uintptr_t)nx->opb.ptr-(uintptr_t)nx->opb.buffer==(uintptr_t)ny->opb.ptr-(uintptr_t)ny->opb.buffer,"independent native/public packet cursor offsets");}nx->opb.buffer=ny->opb.buffer=nullptr;nx->opb.ptr=ny->opb.ptr=nullptr;nx->vd=ny->vd=nullptr;''')
prefix+='#include "native_owner_decode472_bridge.h"\n'
start=s.index('struct GenuineStream467');end=s.index('    void accept(',start)
declaration=s[start:end].replace('struct GenuineStream467','struct Decode472').replace('GenuineStream467(const wchar_t*path,vorbis_dsp_state*nv,vorbis_dsp_state*pv)', 'Decode472(const wchar_t*path,vorbis_dsp_state*nv,vorbis_dsp_state*pv,vorbis_block*nb,vorbis_block*pb)').replace('a(ac,0,0),b(bc,0,0)', 'a(ac,nb),b(bc,pb)')
declaration=declaration.replace('lifecycle.init(n,a.block());require(vorbis_block_init(p,b.block())==0,"independent public block init");', 'require(a.block()->vd==n&&b.block()->vd==p&&!a.block()->localstore&&!b.block()->localstore,"borrow actual already initialized embedded blocks");')
declaration=declaration.replace('bool published=false,closed=false;', 'bool published=false,closed=false;ogg_packet lastPacket{};int lastFlag=0;bool packetReady=false;std::vector<float>lastPublication;int savedChannels;')
declaration=declaration.replace('grow_owned_stack();', 'savedChannels=n->vi->channels;grow_owned_stack();')
start=s.index('    void accept(');end=s.index('        int count=model.accept(',start)
accept=s[start:end].replace('void accept(ogg_packet*op)', 'int accept(ogg_packet*op,ogg_packet*publicPacket)')
accept=accept.replace('ogg_packet np=*op,pp=*op;', 'require(publicPacket&&publicPacket->bytes==op->bytes&&memcmp(publicPacket->packet,op->packet,op->bytes)==0,"independently demuxed identical packet bytes");ogg_packet np=*op,pp=*publicPacket;auto publicBefore=pp;')
accept=accept.replace('memcmp(&before,&pp,32)==0', 'memcmp(&publicBefore,&pp,32)==0')
accept=accept.replace('auto before=*op;', 'auto inputHash=sha256(op->packet,op->bytes);auto before=*op;')
accept=accept.replace('stats.comparedBytes+=compare_block467(a,ac,b,bc,true);', 'stats.comparedBytes+=compare_block467(a,ac,b,bc,true);require(sha256(op->packet,op->bytes)==inputHash&&sha256(publicPacket->packet,publicPacket->bytes)==inputHash,"independent native/public packet buffers remain immutable");')
accept+='        lastPacket=before;lastFlag=m->blockflag;packetReady=true;stats.packets++;return nr;\n    }\n'
methods='''
    int blockin(){require(!closed&&packetReady,"one decoded packet before native overlap");int count=model.accept(lastPacket,lastFlag);using F=int(__cdecl*)(vorbis_dsp_state*,vorbis_block*);auto beforeNative=*a.block(),beforePublic=*b.block();int nr=((F)overlap.memory)(n,a.block()),pr=vorbis_synthesis_blockin(p,b.block());require(nr==pr&&nr==0&&memcmp(&beforeNative,a.block(),112)==0&&memcmp(&beforePublic,b.block(),112)==0,"native/public overlap preserves actual borrowed blocks");stats.comparedBytes+=compare_dsp467(n,p,published);require(access.output(n,nullptr)==count&&vorbis_synthesis_pcmout(p,nullptr)==count&&n->granulepos==model.granule&&n->sequence==model.sequence,"independent native granule pending count");for(auto&look:floors)look->check();mapping.check();synthesis.check();packetReady=false;return nr;}
    int output(float***out){float**xp=nullptr,**yp=nullptr;int nr=access.output(n,out?&xp:nullptr),pr=vorbis_synthesis_pcmout(p,out?&yp:nullptr);require(nr==pr&&nr>=0&&nr<=2048,"actual native/public owner PCM output count");lastPublication.clear();if(nr&&out){require(!closed&&xp&&yp,"positive actual codec owner PCM");published=true;stats.comparedBytes+=compare_dsp467(n,p,true);for(int i=0;i<nr;i++)for(int c=0;c<n->vi->channels;c++){require(memcmp(&xp[c][i],&yp[c][i],4)==0,"actual owner native/public float sample");lastPublication.push_back(yp[c][i]);actual.push_back(xp[c][i]);expected.push_back(yp[c][i]);stats.comparedBytes+=4;}stats.frames+=nr;}else if(!closed)stats.comparedBytes+=compare_dsp467(n,p,published);else require(memcmp(n,p,112)==0,"zero retired DSP PCM output");if(out&&nr>0)*out=xp;return nr;}
    int consume(int count){require(count>=0&&count<=2048,"bounded native owner previous-frame consumption");int nr=access.read(n,count),pr=vorbis_synthesis_read(p,count);require(nr==pr,"native/public previous-frame consume including retired DSP rejection");if(!closed)stats.comparedBytes+=compare_dsp467(n,p,published);else require(memcmp(n,p,112)==0,"retired DSP read retains raw state");return nr;}
    void clearBlock(){require(!closed,"native owner block retirement once");ActiveArena=&ac;lifecycle.clear(a.block());ActiveArena=&bc;require(owned_public_block_clear467(b.block())==0,"independent public actual block retirement");ActiveArena=nullptr;stats.comparedBytes+=compare_block467(a,ac,b,bc,false);for(auto&r:ac.records)require(!r.alive,"native embedded packet arena fully retired");for(auto&r:bc.records)require(!r.alive,"public packet arena fully retired");closed=true;}
    void finish(GenuineStreamStats467*out){require(out&&closed&&actual.size()==expected.size()&&memcmp(actual.data(),expected.data(),actual.size()*4)==0&&actual.size()==stats.frames*savedChannels&&stats.frames==model.emitted,"complete actual owner float stream and arena retirement");ac.guards();bc.guards();auto hash=sha256((unsigned char*)actual.data(),actual.size()*4);memcpy(stats.pcmSha256,hash.c_str(),65);*out=stats;ActiveFloorArena467=nullptr;}
};
extern "C" void*owned_decode_create472(const wchar_t*p,vorbis_dsp_state*n,vorbis_dsp_state*q,vorbis_block*b,vorbis_block*c){return new Decode472(p,n,q,b,c);}
extern "C" int owned_decode_synthesis472(void*p,ogg_packet*n,ogg_packet*q){return ((Decode472*)p)->accept(n,q);}
extern "C" int owned_decode_overlap472(void*p){return ((Decode472*)p)->blockin();}
extern "C" int owned_decode_output472(void*p,float***out){return ((Decode472*)p)->output(out);}
extern "C" int owned_decode_read472(void*p,int n){return ((Decode472*)p)->consume(n);}
extern "C" void owned_decode_clear_block472(void*p){((Decode472*)p)->clearBlock();}
extern "C" const float*owned_decode_publication472(void*p,size_t*n){auto&x=*(Decode472*)p;require(n,"publication count pointer");*n=x.lastPublication.size();return x.lastPublication.data();}
extern "C" void owned_decode_finish472(void*p,GenuineStreamStats467*out){auto&x=*(Decode472*)p;x.finish(out);delete &x;}
'''
out.write_text(prefix+declaration+accept+methods,encoding='utf-8')
print('PASS borrowed native/public block callback bridge generated; no execution')
