"""Derive actual decode owner from frozen471, with independent demux callbacks."""
from pathlib import Path
r=Path.cwd();n=r/'Tools/Native/CodecOverlapOracle'
s=(n/'codec_ogg_initialization_oracle471.cpp').read_text(encoding='utf-8').split('int wmain(',1)[0]
s=s.replace('#include "owner_audit471.h"', '#include "owner_audit472.h"\n#include "integer_owner468_helpers.h"\n#include "genuine_stream467_bridge.h"\n#include "native_owner_decode472_bridge.h"')
s=s.replace('OwnerCode471','OwnerCode472').replace('CookieRaw470','CookieRaw472').replace('CookieHash470','CookieHash472').replace('{0x46D350,0x46D9EA}','{0x46D350,0x46DD1D}')
s=s.replace('Code469&ogg;void*data=', 'Code469&ogg;void*truncation=nullptr;double*factor=nullptr;void*data=')
s=s.replace('OwnerCode472(const wchar_t*path,Code469&og):ogg(og)', 'OwnerCode472(const wchar_t*path,Code469&og,void*conversionEntry):ogg(og),truncation(conversionEntry)')
s=s.replace('imports=base+80;', 'imports=base+80;factor=(double*)(base+256);require(FactorRaw472+8<=image.size()&&sha(image.data()+FactorRaw472,8)==FactorHash472,"native S16 factor snapshot");memcpy(factor,image.data()+FactorRaw472,8);require(*factor==32767.0,"native S16 scale identity");')
s=s.replace('t=ogg.entry(c.target);', 't=oggTarget472(c.target);if(!t&&c.target>=Code469::Start&&c.target<Code469::End)t=ogg.entry(c.target);')
s=s.replace('if(!t)t=codecTarget471(c.target);', 'if(!t&&c.target==0x557C30)t=truncation;if(!t)t=decodeTarget472(c.target);if(!t)t=codecTarget471(c.target);')
s=s.replace('if(g.address==0x5C6750)target=identity;', 'if(g.address==0x5C6750)target=identity;else if(g.address==0x57E9F0)target=factor;')
s=s.replace('Ogg471::extent469(dst,requested);', 'Ogg471::extent469(dst,requested);')
s=s.replace('readCounts471.push_back(n);events470.push_back(7);', 'mirrorRead472(dst,requested,n);readCounts471.push_back(n);events470.push_back(7);')
# Cross-boundary operations verify both independently initialized decoders.
s=s.replace('owned_block_clear471(block471,b);', 'if(activeDecode472)owned_decode_clear_block472(activeDecode472);else owned_block_clear471(block471,b);')
s=s.replace('clear471->address(0x5479D0))(d);', 'clear471->address(0x5479D0))(d);mirrorDspClear472();')
s=s.replace('outer471->commentClear(vc);', 'outer471->commentClear(vc);mirrorCommentClear472();')
s=s.replace('nativeClear460(*header471,vi);require(freeOrder', 'nativeClear460(*header471,vi);mirrorInfoClear472();require(freeOrder')
at=s.index('static BOOL WINAPI read471(')
s=s[:at]+'''struct PublicInitialization471;
static PublicInitialization471*mirror472=nullptr;
static void*activeDecode472=nullptr;static char*mirrorWrite472=nullptr;
static void mirrorRead472(void*,unsigned,unsigned);
static void mirrorDspClear472();static void mirrorCommentClear472();static void mirrorInfoClear472();
static void*oggTarget472(unsigned);static void*decodeTarget472(unsigned);
'''+s[at:]
s+='''
static size_t pageBytes472=0,packetBytes472=0;
static void mirrorRead472(void*src,unsigned requested,unsigned n){if(activeDecode472){require(mirror472&&mirrorWrite472&&requested==std::min(mirror472->remaining,4096u)&&mirror472->position+n==activeCursor470->current,"independent decode resource remaining/cursor");memcpy(mirrorWrite472,src,n);mirror472->remaining-=n;mirror472->position+=n;}}
static void mirrorDspClear472(){if(activeDecode472){vorbis_dsp_clear(&mirror472->dsp);require(memcmp(owner471+0x25F0,&mirror472->dsp,112)==0,"native/public populated DSP clear");}}
static void mirrorCommentClear472(){if(activeDecode472){vorbis_comment_clear(&mirror472->comment);require(memcmp(owner471+0x25E0,&mirror472->comment,16)==0,"native/public populated comment clear");}}
static void mirrorInfoClear472(){if(activeDecode472){vorbis_info_clear(&mirror472->info);require(memcmp(owner471+0x25C0,&mirror472->info,32)==0,"native/public populated info clear");}}
static char*__cdecl reserve472(ogg_sync_state*s,long count){require(s==(ogg_sync_state*)(owner471+0x240C)&&count==4096,"same native sync reserve owner");auto*value=ogg471->call<char*>(0x546ED0,s,count);if(activeDecode472){mirrorWrite472=ogg_sync_buffer(&mirror472->sync,count);pageBytes472+=Ogg471::compareSync469(*s,mirror472->sync);}return value;}
static int __cdecl commit472(ogg_sync_state*s,long count){int nr=ogg471->call<int>(0x546F50,s,count);if(activeDecode472){require(nr==ogg_sync_wrote(&mirror472->sync,count),"native/public decode input commit");pageBytes472+=Ogg471::compareSync469(*s,mirror472->sync);mirrorWrite472=nullptr;}return nr;}
static int __cdecl pageout472(ogg_sync_state*s,ogg_page*p){int nr=ogg471->call<int>(0x547090,s,p);if(activeDecode472){int pr=ogg_sync_pageout(&mirror472->sync,&mirror472->page);require(nr==pr&&nr>=0,"native/public actual decode pageout");pageBytes472+=Ogg471::compareSync469(*s,mirror472->sync);if(nr){auto&q=mirror472->page;require(p->header_len==q.header_len&&p->body_len==q.body_len&&memcmp(p->header,q.header,p->header_len)==0&&memcmp(p->body,q.body,p->body_len)==0,"independent complete decode page bytes");pageBytes472+=16+p->header_len+p->body_len;}}return nr;}
static int __cdecl pagein472(ogg_stream_state*s,ogg_page*p){int nr=ogg471->call<int>(0x5470E0,s,p);if(activeDecode472){require(nr==ogg_stream_pagein(&mirror472->stream,&mirror472->page),"native/public actual decode pagein");pageBytes472+=Ogg471::compareStream469(*s,mirror472->stream);}return nr;}
static int __cdecl packetout472(ogg_stream_state*s,ogg_packet*p){int nr=ogg471->call<int>(0x547480,s,p);if(activeDecode472){int pr=ogg_stream_packetout(&mirror472->stream,&mirror472->packet);require(nr==pr&&nr>=0,"native/public actual decode packetout");packetBytes472+=Ogg471::compareStream469(*s,mirror472->stream);if(nr){auto x=*p,y=mirror472->packet;x.packet=y.packet=nullptr;require(memcmp(&x,&y,32)==0&&memcmp(p->packet,mirror472->packet.packet,p->bytes)==0,"independently demuxed raw packet flags/granule/sequence/bytes");packetBytes472+=32+p->bytes;}}return nr;}
static int __cdecl streamClear472(ogg_stream_state*s){int nr=ogg471->call<int>(0x546D10,s);if(activeDecode472){require(ogg_stream_clear(&mirror472->stream)==nr,"native/public stream clear return");pageBytes472+=Ogg471::compareStream469(*s,mirror472->stream);}return nr;}
static int __cdecl syncReset472(ogg_sync_state*s){int nr=ogg471->call<int>(0x547350,s);if(activeDecode472){require(ogg_sync_reset(&mirror472->sync)==nr,"native/public sync reset");pageBytes472+=Ogg471::compareSync469(*s,mirror472->sync);}return nr;}
static int __cdecl synthesis472(vorbis_block*b,ogg_packet*p){require(activeDecode472&&b==(vorbis_block*)(owner471+0x2660)&&p==(ogg_packet*)(owner471+0x25A0),"native decode uses actual embedded block/packet");return owned_decode_synthesis472(activeDecode472,p,&mirror472->packet);}
static int __cdecl overlap472(vorbis_dsp_state*d,vorbis_block*b){require(activeDecode472&&d==(vorbis_dsp_state*)(owner471+0x25F0)&&b==(vorbis_block*)(owner471+0x2660),"native overlap uses same actual owners");return owned_decode_overlap472(activeDecode472);}
static int __cdecl output472(vorbis_dsp_state*d,float***p){require(activeDecode472&&d==(vorbis_dsp_state*)(owner471+0x25F0),"native PCM output uses same DSP");return owned_decode_output472(activeDecode472,p);}
static int __cdecl consume472(vorbis_dsp_state*d,int count){require(activeDecode472&&d==(vorbis_dsp_state*)(owner471+0x25F0)&&get470(owner471,0x26D4)==1&&count==(int)get470(owner471,0x26D8),"native consumes actual previous publication");return owned_decode_read472(activeDecode472,count);}
static void*oggTarget472(unsigned a){switch(a){case 0x546ED0:return(void*)&reserve472;case 0x546F50:return(void*)&commit472;case 0x547090:return(void*)&pageout472;case 0x5470E0:return(void*)&pagein472;case 0x547480:return(void*)&packetout472;case 0x546D10:return(void*)&streamClear472;case 0x547350:return(void*)&syncReset472;default:return nullptr;}}
static void*decodeTarget472(unsigned a){switch(a){case 0x548B50:return(void*)&synthesis472;case 0x547C40:return(void*)&overlap472;case 0x548280:return(void*)&output472;case 0x5482E0:return(void*)&consume472;default:return nullptr;}}
'''
p=n/'codec_ogg_decode_oracle472.cpp';assert not p.exists();p.write_text(s,encoding='utf-8')
print('PASS actual decode owner and independent page/packet callback prefix prepared; no execution')
