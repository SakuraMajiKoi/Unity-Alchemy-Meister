#pragma once
#include <mmsystem.h>
#include <dsound.h>
// Tools-only private native oracle. Typed observation forwards actual native
// virtual calls and Windows APIs; no fake rewind/decode/ring implementation.
static OwnerCode472* code485=nullptr;
static const wchar_t* image485=nullptr;
static PublicInitialization471 public485;
static size_t epochs485=0,publications485=0,integerBytes485=0,compared485=0;
static std::vector<int> calls485;
static void*bufferRoot485=nullptr;static bool bufferFreed485=false;
struct Publication485 {int status;unsigned short cw;std::vector<unsigned char> bytes;};
static std::vector<Publication485> chunks485;
// Same owned safety preparation as frozen residue417/genuine467 oracle.
// A bridge constructed on main does not commit the worker's stack pages.
__declspec(noinline) static void prepareStack485(){volatile unsigned char*bytes=(volatile unsigned char*)_alloca(16384);for(int i=0;i<16384;i+=4096)bytes[i]=0;bytes[16383]=0;}
static LONG WINAPI fault485(EXCEPTION_POINTERS*p){
 unsigned native=0;uintptr_t at=(uintptr_t)p->ExceptionRecord->ExceptionAddress;
 if(code485)for(auto&r:code485->regions)if(at>=(uintptr_t)r.memory&&at-(uintptr_t)r.memory<r.size)native=r.start+(unsigned)(at-(uintptr_t)r.memory);
 fprintf(stderr,"FAIL:joined exception code=%08X native=%08X phase=%ld thread=%lu accessed=%08X\n",p->ExceptionRecord->ExceptionCode,native,phase485,GetCurrentThreadId(),p->ExceptionRecord->NumberParameters>1?(unsigned)p->ExceptionRecord->ExceptionInformation[1]:0);
 fflush(stderr);TerminateProcess(GetCurrentProcess(),3);return EXCEPTION_EXECUTE_HANDLER;
}
static void finish485(){
 if(!activeDecode472)return;
 GenuineStreamStats467 stats{};owned_decode_finish472(activeDecode472,&stats);
 compared485+=stats.comparedBytes;activeDecode472=nullptr;mirror472=nullptr;
 public485.clear();epochs485++;
}
static void prepareMirror485(){
 public485.init(*input471);
 auto*ni=(vorbis_info*)(owner471+0x25C0);auto*nc=(vorbis_comment*)(owner471+0x25E0);auto*nd=(vorbis_dsp_state*)(owner471+0x25F0);auto*nb=(vorbis_block*)(owner471+0x2660);
 require(get470(owner471,0x26E0)==public485.remaining&&activeCursor470->current==public485.position&&readCounts471==public485.reads,"joined public/native initialization read ownership");
 std::vector<unsigned char> graph;compared485+=compareInfo465(ni,&public485.info,graph)+compareComment465(nc,&public485.comment,graph)+graph466(nd,&public485.dsp,graph);
 cleanupExpected471=freeOrder;auto retired=retirement464(nd);auto*ci=(codec_setup_info*)ni->codec_setup;auto split=std::find(retired.begin(),retired.end(),ci->mode_param[0]);require(split!=retired.end(),"joined typed retirement boundary");
 cleanupExpected471.insert(cleanupExpected471.end(),retired.begin(),split);auto comments=commentRetirement465(nc);cleanupExpected471.insert(cleanupExpected471.end(),comments.begin(),comments.end());cleanupExpected471.insert(cleanupExpected471.end(),split,retired.end());
 mirror472=&public485;activeDecode472=owned_decode_create472(image485,nd,&public485.dsp,nb,&public485.block);
}
static void* __fastcall initialize485(void*root,void*,void*source,int index){
 require(root==owner471,"joined actual current initialization owner");finish485();
 codecEvents471.clear();readCounts471.clear();events470.clear();priorHasPcm471=get470(owner471,0x26D4);initialReleaseReady471=99;initialization471=true;
 void*result=code485->call<void*>(0x46D350,root,source,index);initialization471=false;
 require(initialReleaseReady471==0&&get470(owner471,0x26FC)==1,"joined initialization readiness before release");prepareMirror485();return result;
}
static int __fastcall decode485(void*root,void*){try{
 prepareStack485();phase485=10;require(root==owner471&&activeDecode472,"joined genuine decoder owner");calls485.push_back(1);require(chunks485.size()<10000,"bounded joined decoder progress");
 unsigned short context=cw436();int result=code485->call<int>(0x46D9F0,root);require(cw436()==context&&(result==0||result==1),"joined decode return/control context");
 require(get470(owner471,0x26E0)==public485.remaining&&activeCursor470->current==public485.position&&depth470==0,"joined decode resource cursor");
 Publication485 p{result,context,{}};
 if(result){size_t samples=0;auto*expected=owned_decode_publication472(activeDecode472,&samples);unsigned length=get470(root,0x26DC);require(length==samples*2&&length<=8192&&get470(root,0x26FC)==1,"joined complete genuine PCM extent");
  p.bytes.assign(owner471+0x408,owner471+0x408+length);require(std::all_of(p.bytes.begin(),p.bytes.end(),[](unsigned char x){return x==0;}),"physical fixture publishes only exact generated zero PCM");
  for(size_t i=0;i<samples;i++){int x=IntegerOwner427::reference_convert(expected[i],context,false),y=IntegerOwner427::reference_convert(expected[i],context,true);require(x==y,"joined independent integer routes");short value=(short)std::max(-32768,std::min(32767,x));require(memcmp(p.bytes.data()+i*2,&value,2)==0,"joined public/native PCM sample");}
  publications485++;integerBytes485+=length;compared485+=length;
 }else require(get470(root,0x26FC)==0&&get470(root,0x26DC)==0,"joined genuine EOF clears graph");
 chunks485.push_back(std::move(p));return result;
 }catch(const std::exception&e){fprintf(stderr,"FAIL:joined decode:%s\n",e.what());fflush(stderr);ExitProcess(4);}
}
static void* __fastcall data485(void*root,void*){calls485.push_back(3);auto*p=code485->call<void*>(0x46CCC0,root);require(p==owner471+0x408,"actual joined native data getter");return p;}
static int __fastcall length485(void*root,void*){calls485.push_back(2);return code485->call<int>(0x46CCD0,root);}
static void __fastcall rewind485(void*root,void*){calls485.push_back(4);code485->call<void*>(0x46D910,root);}

static void __cdecl rootFree485(void*p){
 if(p==owner471){finish485();owned_free(p);calls485.push_back(26);}
 else{require(p==bufferRoot485&&!bufferFreed485,"actual deleting buffer frees exact caller allocation once");bufferFreed485=true;calls485.push_back(25);}
}

#include <vorbis/vorbisenc.h>
static const int FixtureFrames=88200,FixtureRate=44100,FixtureSerial=1001;
static void append485(std::vector<unsigned char>& bytes,ogg_page& page){bytes.insert(bytes.end(),page.header,page.header+page.header_len);bytes.insert(bytes.end(),page.body,page.body+page.body_len);}
static std::vector<unsigned char> encode485(){
    vorbis_info info;vorbis_comment comments;vorbis_dsp_state dsp;vorbis_block block;ogg_stream_state stream;
    vorbis_info_init(&info);require(!vorbis_encode_init_vbr(&info,1,FixtureRate,.5f),"encoder init");
    vorbis_comment_init(&comments);require(!vorbis_analysis_init(&dsp,&info),"analysis init");require(!vorbis_block_init(&dsp,&block),"block init");require(!ogg_stream_init(&stream,FixtureSerial),"stream init");
    ogg_packet a,b,c,packet;ogg_page page;std::vector<unsigned char> bytes;
    require(!vorbis_analysis_headerout(&dsp,&comments,&a,&b,&c),"headers");ogg_stream_packetin(&stream,&a);ogg_stream_packetin(&stream,&b);ogg_stream_packetin(&stream,&c);
    while(ogg_stream_flush(&stream,&page))append485(bytes,page);
    float** input=vorbis_analysis_buffer(&dsp,FixtureFrames);memset(input[0],0,FixtureFrames*sizeof(float));vorbis_analysis_wrote(&dsp,FixtureFrames);vorbis_analysis_wrote(&dsp,0);
    while(vorbis_analysis_blockout(&dsp,&block)==1){vorbis_analysis(&block,nullptr);vorbis_bitrate_addblock(&block);while(vorbis_bitrate_flushpacket(&dsp,&packet)){ogg_stream_packetin(&stream,&packet);while(ogg_stream_pageout(&stream,&page))append485(bytes,page);}}
    while(ogg_stream_flush(&stream,&page))append485(bytes,page);
    ogg_stream_clear(&stream);vorbis_block_clear(&block);vorbis_dsp_clear(&dsp);vorbis_comment_clear(&comments);vorbis_info_clear(&info);
    require(!bytes.empty(),"fixture bytes");return bytes;
}

#include "physical_sound485_body.h"
