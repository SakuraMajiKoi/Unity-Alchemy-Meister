// Isolated numeric oracle. Original instructions are read from the user's
// immutable executable at runtime, never embedded, saved or redistributed.
// Only the independently audited allocation-free1593-byte leaf executes.
#include <windows.h>
#include <bcrypt.h>
#include <float.h>
#include <stdio.h>
#include <stdint.h>
#include <string.h>
#include <array>
#include <vector>
#include <string>
#include <fstream>
#include <filesystem>
#include <stdexcept>
#include <stddef.h>
#include <vorbis/codec.h>
#define class owned_c_class_member // Public C header member; spelling only, ABI unchanged.
#include "codec_internal.h"
#undef class
static const size_t RawOffset=1339456,LeafSize=1593;
static const char* OriginalHash="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4";
static const char* LeafHash="0AE349F1833CE7438E1677C8E3F681A12416C9870CCD3E7B9D3BBA563D45DE3E";
static void require(bool yes,const char* message){if(!yes)throw std::runtime_error(message);}
static LONG WINAPI owned_fault(EXCEPTION_POINTERS*){fputs("FAIL: owned overlap helper exception\n",stderr);fflush(stderr);TerminateProcess(GetCurrentProcess(),3);return EXCEPTION_EXECUTE_HANDLER;}
static unsigned short word(){unsigned short value;__asm { fnstcw value }return value;}
static std::string sha256(const unsigned char* data,size_t size){
    BCRYPT_ALG_HANDLE algorithm=nullptr;require(BCryptOpenAlgorithmProvider(&algorithm,BCRYPT_SHA256_ALGORITHM,nullptr,0)>=0,"hash provider");
    unsigned char hash[32];NTSTATUS status=BCryptHash(algorithm,nullptr,0,const_cast<PUCHAR>(data),(ULONG)size,hash,sizeof(hash));BCryptCloseAlgorithmProvider(algorithm,0);require(status>=0,"hash bytes");
    std::string result;const char digits[]="0123456789ABCDEF";for(unsigned char b:hash){result+=digits[b>>4];result+=digits[b&15];}return result;
}
struct Code {
    void* memory=nullptr;
    ~Code(){if(memory)VirtualFree(memory,0,MEM_RELEASE);}
    explicit Code(const wchar_t* path){
        std::ifstream file(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(file.good(),"immutable original read");auto size=file.tellg();require(size>0&&size<64*1024*1024,"bounded immutable original size");
        std::vector<unsigned char> bytes((size_t)size);file.seekg(0);file.read(reinterpret_cast<char*>(bytes.data()),size);require(file.good(),"immutable original complete read");
        require(sha256(bytes.data(),bytes.size())==OriginalHash,"immutable original identity");require(RawOffset+LeafSize<=bytes.size(),"audited leaf range");
        require(sha256(bytes.data()+RawOffset,LeafSize)==LeafHash,"audited leaf identity");
        memory=VirtualAlloc(nullptr,LeafSize,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);require(memory!=nullptr,"owned code allocation");memcpy(memory,bytes.data()+RawOffset,LeafSize);
        DWORD prior;require(VirtualProtect(memory,LeafSize,PAGE_EXECUTE_READ,&prior)!=0,"owned code read-execute protection");require(FlushInstructionCache(GetCurrentProcess(),memory,LeafSize)!=0,"owned code cache publication");
    }
};
using Function=int(__cdecl*)(vorbis_dsp_state*,vorbis_block*);
static int invoke(Function function,vorbis_dsp_state* dsp,vorbis_block* block,int bits){
    // Preserve complete x87/SSE state, not just the control word. The isolated
    // leaf has no calls, changes only owned arguments/stack and x87 status.
    __declspec(align(16)) unsigned char saved[512];
    __asm { fxsave saved }
    unsigned short desired=(unsigned short)(bits==24?0x007f:0x027f);
    __asm { fnclex }
    __asm { fldcw desired }
    int result=function(dsp,block);
    unsigned short after=word();
    __asm { fxrstor saved }
    require(after==desired,"numeric leaf changed explicit control word");return result;
}
static_assert(sizeof(void*)==4&&sizeof(vorbis_dsp_state)==112&&sizeof(vorbis_block)==112,"audited native32 ABI");
static_assert(offsetof(vorbis_info,channels)==4&&offsetof(vorbis_info,codec_setup)==28,"audited native32 info offsets");
static_assert(offsetof(vorbis_dsp_state,pcm)==8&&offsetof(vorbis_dsp_state,pcm_current)==20&&offsetof(vorbis_dsp_state,pcm_returned)==24&&offsetof(vorbis_dsp_state,backend_state)==104,"audited native32 DSP offsets");
static_assert(offsetof(vorbis_block,vd)==64&&offsetof(vorbis_block,sequence)==56,"audited native32 block offsets");
static const int Channels=2,Small=256,Large=2048,Guard=16,Capacity=2048;
static const uint32_t Canary=0x4e385386;
struct State {
    codec_setup_info setup;vorbis_info info;vorbis_dsp_state dsp;vorbis_block block;
    std::array<std::array<float,Capacity+Guard*2>,Channels> output,input;
    float* outPointers[Channels];float* inPointers[Channels];
    explicit State(int previous,int next,int center,int pending,int granule,int sequence){
        // All zeros here belong to an explicitly synthetic fixture, not an
        // inference about original constructor or uninitialized memory.
        memset(&setup,0,sizeof(setup));memset(&info,0,sizeof(info));memset(&dsp,0,sizeof(dsp));memset(&block,0,sizeof(block));
        setup.blocksizes[0]=Small;setup.blocksizes[1]=Large;info.channels=Channels;info.codec_setup=&setup;
        dsp.vi=&info;dsp.pcm=outPointers;dsp.pcm_storage=Capacity;dsp.W=previous;dsp.centerW=center?Large/2:0;
        dsp.pcm_current=pending==2?1:0;dsp.pcm_returned=pending==0?-1:0;
        dsp.sequence=sequence==2?0:4;block.sequence=sequence==0?5:sequence==1?6:1;
        dsp.granulepos=granule<2?-1:granule==4?2048:granule==5?(1LL<<32)+256:256;
        block.granulepos=granule==0||granule==2?-1:granule==1?4000:granule==3?1024:granule==4?1001:(1LL<<32)+100;
        block.eofflag=granule==1||granule==3||granule==5;block.vd=&dsp;block.pcm=inPointers;block.W=next;block.pcmend=next?Large:Small;
        block.glue_bits=1;block.time_bits=2;block.floor_bits=3;block.res_bits=4;
        uint32_t random=0x385386u; // Owned fixture seed; never the game's RNG.
        for(int c=0;c<Channels;c++)for(int i=0;i<Capacity+Guard*2;i++){
            uint32_t a=Canary,b=Canary;
            if(i>=Guard&&i<Guard+Capacity){random=random*1664525u+1013904223u;a=(random&0x807fffffu)|((90u+(random%61u))<<23);random=random*1664525u+1013904223u;b=(random&0x807fffffu)|((90u+(random%61u))<<23);}
            memcpy(&output[c][i],&a,4);memcpy(&input[c][i],&b,4);
        }
        for(int c=0;c<Channels;c++){outPointers[c]=output[c].data()+Guard;inPointers[c]=input[c].data()+Guard;}
    }
    void validate()const{
        require(info.channels==Channels&&info.codec_setup==&setup&&dsp.vi==&info&&block.vd==&dsp,"owned argument graph");
        require(setup.blocksizes[0]==Small&&setup.blocksizes[1]==Large&&dsp.pcm_storage==Capacity,"owned loop capacities");
        require(dsp.W>=0&&dsp.W<=1&&block.W>=0&&block.W<=1&&(dsp.centerW==0||dsp.centerW==Large/2),"owned window indices");
        for(int c=0;c<Channels;c++)require(outPointers[c]==output[c].data()+Guard&&inPointers[c]==input[c].data()+Guard,"owned array pointers");
    }
    void guards()const{for(int c=0;c<Channels;c++)for(int i=0;i<Guard;i++){uint32_t a,b,x,y;memcpy(&a,&output[c][i],4);memcpy(&b,&output[c][Guard+Capacity+i],4);memcpy(&x,&input[c][i],4);memcpy(&y,&input[c][Guard+Capacity+i],4);require(a==Canary&&b==Canary&&x==Canary&&y==Canary,"owned PCM boundary guard");}}
    vorbis_dsp_state normalized()const{auto s=dsp;s.vi=nullptr;s.pcm=nullptr;s.pcmret=nullptr;s.backend_state=nullptr;return s;}
    vorbis_block normalizedBlock()const{auto s=block;s.vd=nullptr;s.pcm=nullptr;return s;}
};
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable original path required");Code code(argv[1]);auto original=reinterpret_cast<Function>(code.memory);unsigned short before=word();int cases=0;size_t comparedBytes=0;
    for(int bits:{24,53})for(int previous=0;previous<2;previous++)for(int next=0;next<2;next++)for(int center=0;center<2;center++)for(int pending=0;pending<3;pending++)for(int granule=0;granule<6;granule++)for(int sequence=0;sequence<3;sequence++){
        State native(previous,next,center,pending,granule,sequence),candidate(previous,next,center,pending,granule,sequence);native.validate();candidate.validate();
        auto inputBefore=native.input;auto blockBefore=native.normalizedBlock();auto infoBefore=native.info;auto setupBefore=native.setup;
        int a=invoke(original,&native.dsp,&native.block,bits),b=invoke(vorbis_synthesis_blockin,&candidate.dsp,&candidate.block,bits);
        native.guards();candidate.guards();auto x=native.normalized(),y=candidate.normalized();auto blockAfter=native.normalizedBlock();
        if(a!=b||memcmp(&x,&y,sizeof(x))||memcmp(native.output.data(),candidate.output.data(),sizeof(native.output)))fprintf(stderr,"Mismatch context bits=%d windows=%d/%d center=%d pending=%d granule=%d sequence=%d status=%d/%d\n",bits,previous,next,center,pending,granule,sequence,a,b);
        require(a==b&&memcmp(&x,&y,sizeof(x))==0&&memcmp(native.output.data(),candidate.output.data(),sizeof(native.output))==0,"original overlap versus public candidate raw-state/float bytes");
        require(memcmp(native.input.data(),inputBefore.data(),sizeof(native.input))==0&&memcmp(&blockBefore,&blockAfter,sizeof(blockBefore))==0&&memcmp(&infoBefore,&native.info,sizeof(infoBefore))==0&&memcmp(&setupBefore,&native.setup,sizeof(setupBefore))==0,"original only mutates owned DSP/output");
        require(word()==before,"full original/candidate numeric environment restored");cases++;comparedBytes+=sizeof(native.output)+sizeof(x);
    }
    printf("{\"status\":\"PASS_SCOPED_ORIGINAL_OVERLAP_ORACLE\",\"cases\":%d,\"comparedBytes\":%zu,\"callerCW\":%u,\"leafBytes\":%zu,\"originalSha256\":\"%s\",\"leafSha256\":\"%s\",\"scope\":\"Only audited allocation-free original overlap leaf executes on bounded synthetic owned native32 state; public1.0 candidate raw-state/float comparison. No original PE entrypoint/imports/globals, audio/window/AppData/save access, full native decoding/PCM/compiler/persistence/Unity/production/C3 acceptance.\"}\n",cases,comparedBytes,before,LeafSize,OriginalHash,LeafHash);return 0;
}catch(const std::exception& error){fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
