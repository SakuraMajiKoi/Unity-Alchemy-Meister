// Owned candidate bridge ABI. Public BSD1.0 codec, not original instructions.
#define main candidate_probe_main381
#include "../VorbisCandidateProbe/vorbis_candidate_probe.cpp"
#undef main
#include <stdlib.h>
struct Owner {
    ogg_sync_state sync; ogg_stream_state stream; ogg_page page; ogg_packet packet;
    vorbis_info info; vorbis_comment comments; vorbis_dsp_state dsp; vorbis_block block;
    float** pcm; char* input; unsigned flags,known; int precision; bool pendingInput;
};
static LONG owners=0;
// Live/known flags are owned safety bookkeeping, not native codec defaults.
enum {Sync=1,Stream=2,Info=4,Comments=8,Dsp=16,Block=32,Page=64,Packet=128};
struct PrecisionGuard {
    unsigned short previous,active;
    PrecisionGuard(int bits){previous=word();active=(unsigned short)((previous&~0x0f00)|(bits==24?0:0x0200));unsigned short desired=active;__asm { fldcw desired }}
    ~PrecisionGuard(){unsigned short saved=previous;__asm { fldcw saved }}
};
#include "owned_signal_fixture.h"
static int write_owned_bytes(const char* path,const std::vector<unsigned char>& bytes){FILE* f=fopen(path,"wb");if(!f)return 0;size_t written=fwrite(bytes.data(),1,bytes.size(),f);int closed=fclose(f);return written==bytes.size()&&closed==0?(int)bytes.size():0;}
extern "C" __declspec(dllexport) void* kc_create(int precision){
    if(precision!=24&&precision!=53)return nullptr;
    Owner* o=(Owner*)malloc(sizeof(Owner));if(!o)return nullptr;
    o->flags=o->known=0;o->precision=precision;o->input=nullptr;o->pcm=nullptr;o->pendingInput=false;InterlockedIncrement(&owners);return o;
}
extern "C" __declspec(dllexport) int kc_owners(){return owners;}
extern "C" __declspec(dllexport) unsigned kc_flags(Owner* o){return o?o->flags:~0u;}
extern "C" __declspec(dllexport) int kc_release(Owner* o){if(!o||o->flags)return 0;free(o);InterlockedDecrement(&owners);return 1;}
// Numbers belong only to this explicit owned ABI; they are not SYS4 opcodes.
extern "C" __declspec(dllexport) int kc_call(Owner* o,int operation,int argument){
    if(!o)return -20000;PrecisionGuard guard(o->precision);
    switch(operation){
    case 1:if(o->flags&Sync)return -20000;ogg_sync_init(&o->sync);o->flags|=Sync;o->known|=Sync;return 0;
    case 2:if(!(o->flags&Sync))return -20000;o->known&=~Page;o->input=ogg_sync_buffer(&o->sync,4096);o->pendingInput=o->input!=nullptr;return o->input?0:-20000;
    case 3:if(!(o->flags&Sync)||!o->pendingInput||!o->input||argument<0||argument>4096)return -20000;{int result=ogg_sync_wrote(&o->sync,argument);o->pendingInput=false;o->input=nullptr;return result;}
    case 4:if(!(o->flags&Sync))return -20000;{int result=ogg_sync_pageout(&o->sync,&o->page);if(result>0)o->known|=Page;return result;}
    case 5:if(!(o->known&Page))return -20000;return ogg_page_serialno(&o->page);
    case 6:if(o->flags&Stream)return -20000;o->known&=~Packet;{int result=ogg_stream_init(&o->stream,argument);o->flags|=Stream;o->known|=Stream;return result;}
    case 7:if(o->flags&Info)return -20000;vorbis_info_init(&o->info);o->flags|=Info;o->known|=Info;return 0;
    case 8:if(o->flags&Comments)return -20000;vorbis_comment_init(&o->comments);o->flags|=Comments;o->known|=Comments;return 0;
    case 9:if(!(o->flags&Stream)||!(o->known&Page))return -20000;o->known&=~Packet;return ogg_stream_pagein(&o->stream,&o->page);
    case 10:if(!(o->known&Stream))return -20000;o->known&=~Packet;{int result=ogg_stream_packetout(&o->stream,&o->packet);if(result>0)o->known|=Packet;return result;}
    case 11:if(!(o->known&Packet)||!(o->flags&Info)||!(o->flags&Comments))return -20000;return vorbis_synthesis_headerin(&o->info,&o->comments,&o->packet);
    case 12:if(!(o->flags&Info))return -20000;return o->info.channels;
    case 13:if(!(o->flags&Info))return -20000;return o->info.rate;
    case 14:if(!(o->flags&Info)||o->flags&Dsp)return -20000;{int result=vorbis_synthesis_init(&o->dsp,&o->info);o->flags|=Dsp;o->known|=Dsp;return result;}
    case 15:if(!(o->flags&Dsp)||o->flags&Block)return -20000;{int result=vorbis_block_init(&o->dsp,&o->block);o->flags|=Block;o->known|=Block;return result;}
    case 16:if(!(o->flags&Stream))return -20000;ogg_stream_clear(&o->stream);o->flags&=~Stream;o->known&=~Packet;return 0;
    case 17:if(!(o->flags&Block))return -20000;vorbis_block_clear(&o->block);o->flags&=~Block;return 0;
    case 18:if(!(o->flags&Dsp))return -20000;vorbis_dsp_clear(&o->dsp);o->flags&=~Dsp;o->pcm=nullptr;return 0;
    case 19:if(!(o->flags&Comments))return -20000;vorbis_comment_clear(&o->comments);o->flags&=~Comments;return 0;
    case 20:if(!(o->flags&Info))return -20000;vorbis_info_clear(&o->info);o->flags&=~Info;return 0;
    case 21:if(!(o->flags&Sync))return -20000;o->pendingInput=false;o->input=nullptr;return ogg_sync_reset(&o->sync);
    case 22:if(!(o->flags&Sync))return -20000;ogg_sync_clear(&o->sync);o->flags&=~Sync;o->known&=~Page;o->pendingInput=false;o->input=nullptr;return 0;
    case 23:if(!(o->known&Dsp))return -20000;return vorbis_synthesis_read(&o->dsp,argument);
    case 24:if(!(o->known&Dsp))return -20000;{int result=vorbis_synthesis_pcmout(&o->dsp,&o->pcm);if(result<=0)o->pcm=nullptr;return result;}
    case 25:if(!(o->flags&Block)||!(o->known&Packet))return -20000;return vorbis_synthesis(&o->block,&o->packet);
    case 26:if(!(o->flags&Dsp)||!(o->flags&Block))return -20000;return vorbis_synthesis_blockin(&o->dsp,&o->block);
    case 27:if(!(o->known&Page))return -20000;return ogg_page_eos(&o->page);
    default:return -20000;
    }
}
extern "C" __declspec(dllexport) void* kc_input(Owner* o){return o&&(o->flags&Sync)&&o->pendingInput?o->input:nullptr;}
extern "C" __declspec(dllexport) void* kc_pcm_channel(Owner* o,int channel){return o&&o->pcm&&(o->flags&Info)&&(o->flags&Dsp)&&channel>=0&&channel<o->info.channels?o->pcm[channel]:nullptr;}
extern "C" __declspec(dllexport) int kc_fixture(const char* path){try{PrecisionGuard guard(53);auto bytes=encode();FILE* f=fopen(path,"wb");if(!f)return 0;size_t written=fwrite(bytes.data(),1,bytes.size(),f);int closed=fclose(f);return written==bytes.size()&&closed==0?(int)bytes.size():0;}catch(...){return 0;}}
extern "C" __declspec(dllexport) unsigned kc_word(){return word();}
extern "C" __declspec(dllexport) int kc_precision(Owner* o,int bits){if(!o||(bits!=24&&bits!=53))return 0;o->precision=bits;return 1;}
extern "C" __declspec(dllexport) int kc_signal_states(){return signalScopes384;}
extern "C" __declspec(dllexport) int kc_signal_fixture(const char* path){try{PrecisionGuard guard(53);return write_owned_bytes(path,encode_signal384());}catch(...){return 0;}}
extern "C" __declspec(dllexport) int kc_signal_reference(const char* encoded,const char* output,int initBits,int decodeBits){
    if((initBits!=24&&initBits!=53)||(decodeBits!=24&&decodeBits!=53))return 0;
    try{PrecisionGuard guard(initBits);FILE* f=fopen(encoded,"rb");if(!f)return 0;std::vector<unsigned char> bytes;unsigned char part[4096];size_t n;while((n=fread(part,1,sizeof(part),f))>0){if(bytes.size()+n>1024*1024){fclose(f);return 0;}bytes.insert(bytes.end(),part,part+n);}int bad=ferror(f);fclose(f);if(bad)return 0;return write_owned_bytes(output,reference_signal384(bytes,decodeBits));}catch(...){return 0;}
}
