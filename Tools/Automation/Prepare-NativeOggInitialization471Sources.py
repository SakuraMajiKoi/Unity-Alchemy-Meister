"""Derive471 harness from accepted470; no edits to accepted sources."""
from pathlib import Path
r=Path.cwd();n=r/'Tools/Native/CodecOverlapOracle'
s=(n/'codec_ogg_preamble_oracle470.cpp').read_text(encoding='utf-8').split('int wmain(',1)[0]
s=s.replace('#include "ogg469_helpers.h"\n#include "owner_audit470.h"', '#include "stream_setup466_helpers.h"\n#undef min\n#undef max\n#include <ogg/ogg.h>\n#include <cstdarg>\n#include "ogg471_helpers.h"\n#include "owner_audit471.h"\nusing Ogg471::Code469;\nusing Ogg471::Record469;\nstatic std::string sha(const void*p,size_t n){return sha256((const unsigned char*)p,n);}\nstatic std::vector<unsigned char>read(const wchar_t*p,size_t bound){return Ogg471::read(p,bound);}')
s=s.replace('OwnerCode470','OwnerCode471').replace('{0x46D7C0,0x46D9EA}','{0x46D350,0x46D9EA}').replace('slot<16','slot<64')
s=s.replace('vt[1]=(unsigned)(uintptr_t)&initSpy470;', 'vt[1]=(unsigned)(uintptr_t)entry(0x46D350);')
s=s.replace('if(!t)t=(void*)&trap470;', 'if(!t)t=codecTarget471(c.target);if(!t)t=(void*)&trap470;')
s=s.replace('g.address==0x5740F0?(void*)&debug470:', 'g.address==0x574210?(void*)&read471:g.address==0x574320?(void*)&format471:g.address==0x5740F0?(void*)&debug471:')
at=s.index('struct OwnerCode471{')
callbacks='''
extern "C" void* owned_block_create471(const wchar_t*);
extern "C" void owned_block_init471(void*,vorbis_dsp_state*,vorbis_block*);
extern "C" void owned_block_clear471(void*,vorbis_block*);
extern "C" void owned_block_destroy471(void*);
static HeaderCode460*header471=nullptr;static OuterCode465*outer471=nullptr;
static SharedCode464*shared471=nullptr;static ClearCode462*clear471=nullptr;
static void*block471=nullptr;static unsigned char*owner471=nullptr;
static Code469*ogg471=nullptr;static const std::vector<unsigned char>*input471=nullptr;
static std::vector<unsigned>codecEvents471;static std::vector<unsigned>readCounts471;
static bool initialization471=false;static unsigned initialReleaseReady471=99;
static BOOL WINAPI read471(HANDLE h,void*dst,DWORD requested,LPDWORD got,OVERLAPPED*overlap){
 require(h==(HANDLE)activeCursor470&&activeCursor470->open&&depth470==1&&!overlap&&got&&requested<=4096&&input471&&activeCursor470->current<=input471->size(),"native init bounded owned resource read");
 Ogg471::extent469(dst,requested);unsigned n=(unsigned)std::min((size_t)requested,input471->size()-activeCursor470->current);memcpy(dst,input471->data()+activeCursor470->current,n);activeCursor470->current+=n;*got=n;readCounts471.push_back(n);events470.push_back(7);return TRUE;
}
static int __cdecl format471(char*dst,const char*format,...){require(dst&&format,"opaque native diagnostic call");dst[0]=0;events470.push_back(8);return 0;}
static void WINAPI debug471(const char*){events470.push_back(9);}
static void __cdecl infoInit471(vorbis_info*vi){require(vi==(vorbis_info*)(owner471+0x25C0),"actual embedded info owner");codecEvents471.push_back(10);nativeInit460(*header471,vi);}
static void __cdecl commentInit471(vorbis_comment*vc){require(vc==(vorbis_comment*)(owner471+0x25E0),"actual embedded comment owner");codecEvents471.push_back(11);outer471->commentInit(vc);}
static int __cdecl headerIn471(vorbis_info*vi,vorbis_comment*vc,ogg_packet*op){require(vi==(vorbis_info*)(owner471+0x25C0)&&vc==(vorbis_comment*)(owner471+0x25E0)&&op==(ogg_packet*)(owner471+0x25A0),"same native embedded packet/header owners");Ogg471::extent469(op->packet,op->bytes);codecEvents471.push_back(12);activeHeader460=header471;activeVi460=vi;clearDirection460();int rc=outer471->dispatch(vi,vc,op);activeVi460=nullptr;require(rc==0,"owned valid native header returns success");return rc;}
static int __cdecl sharedInit471(vorbis_dsp_state*d,vorbis_info*vi){require(d==(vorbis_dsp_state*)(owner471+0x25F0)&&vi==(vorbis_info*)(owner471+0x25C0),"actual embedded DSP initialized from native headers");codecEvents471.push_back(13);return shared471->initialize(d,vi);}
static int __cdecl blockInit471(vorbis_dsp_state*d,vorbis_block*b){require(d==(vorbis_dsp_state*)(owner471+0x25F0)&&b==(vorbis_block*)(owner471+0x2660),"actual embedded block initialized from same native DSP");codecEvents471.push_back(14);owned_block_init471(block471,d,b);return 0;}
static int __cdecl blockClear471(vorbis_block*b){require(b==(vorbis_block*)(owner471+0x2660),"actual embedded block cleanup");auto*stream=(ogg_stream_state*)(owner471+0x2428);unsigned char zero[360]{};require(memcmp(stream,zero,360)==0,"native stream clear precedes block clear");codecEvents471.push_back(16);owned_block_clear471(block471,b);return 0;}
static void __cdecl dspClear471(vorbis_dsp_state*d){require(d==(vorbis_dsp_state*)(owner471+0x25F0),"same embedded DSP cleanup");codecEvents471.push_back(17);((void(__cdecl*)(void*))clear471->address(0x5479D0))(d);}
static void __cdecl commentClear471(vorbis_comment*vc){require(vc==(vorbis_comment*)(owner471+0x25E0),"same embedded comment cleanup");codecEvents471.push_back(18);outer471->commentClear(vc);}
static void __cdecl infoClear471(vorbis_info*vi){require(vi==(vorbis_info*)(owner471+0x25C0),"same embedded info cleanup");codecEvents471.push_back(19);nativeClear460(*header471,vi);}
static void*codecTarget471(unsigned address){switch(address){
 case 0x5483D0:return(void*)&infoInit471;case 0x548340:return(void*)&commentInit471;case 0x5489F0:return(void*)&headerIn471;
 case 0x547C10:return(void*)&sharedInit471;case 0x5474A0:return(void*)&blockInit471;case 0x5475D0:return(void*)&blockClear471;
 case 0x5479D0:return(void*)&dspClear471;case 0x548360:return(void*)&commentClear471;case 0x548410:return(void*)&infoClear471;default:return nullptr;}}
'''
s=s[:at]+callbacks+s[at:]
# Observe initialization publication while the actual resource release runs.
s=s.replace('static void WINAPI leave470(', 'static void observeRelease471();\nstatic void WINAPI leave470(')
s=s.replace('events470.push_back(4);depth470--;', 'observeRelease471();events470.push_back(4);depth470--;')
s+='''
static void observeRelease471(){if(initialization471&&codecEvents471.size()>=7){initialReleaseReady471=get470(owner471,0x26FC);require(initialReleaseReady471==0,"native release precedes ready publication");}}
'''
(n/'codec_ogg_initialization_oracle471.cpp').write_text(s,encoding='utf-8')
print('PASS new471 owner/resource harness prefix prepared; actual initializer slot bound')
