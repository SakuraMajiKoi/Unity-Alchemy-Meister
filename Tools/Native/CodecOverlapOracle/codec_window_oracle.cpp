// Reuse owned hash/FPU/fault helpers. Previous oracle entrypoint is never called.
#define wmain previous_overlap_oracle_main
#include "codec_overlap_oracle.cpp"
#undef wmain
#include <intrin.h>
extern "C" {
#include "window.h"
}
using WindowFunction=void(__cdecl*)(float*,float**,long*,int,int,int);
// NativeWindow388StringAudit:0054F920..0054FB0C, complete493-byte leaf.
static const size_t WindowRawOffset=1371424,WindowLeafSize=493;
static const char* WindowLeafHash="96C21BAB2AECD6C1A1DB1718A7524F91FFBC1A539F142DF1A43DE5B90646DD48";
struct WindowCode {
    void* memory=nullptr;
    ~WindowCode(){if(memory)VirtualFree(memory,0,MEM_RELEASE);}
    explicit WindowCode(const wchar_t* path,size_t raw,size_t length,const char* hash){
        std::ifstream file(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(file.good(),"immutable original read");auto size=file.tellg();require(size>0&&size<64*1024*1024,"bounded original size");
        std::vector<unsigned char> bytes((size_t)size);file.seekg(0);file.read(reinterpret_cast<char*>(bytes.data()),size);require(file.good(),"complete original read");
        require(sha256(bytes.data(),bytes.size())==OriginalHash&&raw+length<=bytes.size()&&sha256(bytes.data()+raw,length)==hash,"original/window leaf identity");
        memory=VirtualAlloc(nullptr,length,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);require(memory!=nullptr,"owned window code allocation");memcpy(memory,bytes.data()+raw,length);
        DWORD prior;if(!VirtualProtect(memory,length,PAGE_EXECUTE_READ,&prior)||!FlushInstructionCache(GetCurrentProcess(),memory,length)){VirtualFree(memory,0,MEM_RELEASE);memory=nullptr;throw std::runtime_error("owned window code publication");}
    }
};
static void invoke_window(WindowFunction function,float* samples,float** windows,long* sizes,int previous,int current,int next,int bits){
    unsigned short dataSegment,extraSegment;
    __asm { mov ax,ds }
    __asm { mov dataSegment,ax }
    __asm { mov ax,es }
    __asm { mov extraSegment,ax }
    require(dataSegment!=0&&dataSegment==extraSegment&&(__readeflags()&0x400)==0,"REP STOSD requires matching data segments and clear direction flag");
    require(sizes[0]==256&&sizes[1]==2048&&previous>=0&&previous<=1&&current>=0&&current<=1&&next>=0&&next<=1,"owned window indices/capacities");
    int n=(int)sizes[current],left=(int)sizes[current?previous:0],right=(int)sizes[current?next:0];
    int leftBegin=n/4-left/4,leftEnd=leftBegin+left/2,rightBegin=n/2+n/4-right/4,rightEnd=rightBegin+right/2;
    require(0<=leftBegin&&leftBegin<=leftEnd&&leftEnd<=rightBegin&&rightBegin<=rightEnd&&rightEnd<=n&&n<=2048,"bounded zero-fill/multiply intervals");
    __declspec(align(16)) unsigned char saved[512];
    __asm { fxsave saved }
    unsigned short desired=(unsigned short)(bits==24?0x007f:0x027f);
    __asm { fnclex }
    __asm { fldcw desired }
    function(samples,windows,sizes,previous,current,next);
    unsigned short after=word();
    __asm { fxrstor saved }
    require(after==desired&&(__readeflags()&0x400)==0,"window leaf changed control word/direction flag");
}
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable original path required");
    WindowCode code(argv[1],WindowRawOffset,WindowLeafSize,WindowLeafHash);
    auto original=reinterpret_cast<WindowFunction>(code.memory);unsigned short before=word();int cases=0;size_t comparedBytes=0;
    for(int bits:{24,53})for(int previous=0;previous<2;previous++)for(int current=0;current<2;current++)for(int next=0;next<2;next++)for(int seed=0;seed<32;seed++){
        std::array<float,Capacity+Guard*2> native,candidate;
        std::array<std::array<float,1024>,2> windows;
        long sizes[2]={256,2048};float* pointers[2]={windows[0].data(),windows[1].data()};uint32_t random=0x388u+(uint32_t)seed;
        for(int i=0;i<Capacity+Guard*2;i++){uint32_t raw=Canary;if(i>=Guard&&i<Guard+Capacity){random=random*1664525u+1013904223u;raw=(random&0x807fffffu)|((90u+(random%61u))<<23);}memcpy(&native[i],&raw,4);}candidate=native;
        for(auto& row:windows)for(float& value:row){random=random*1664525u+1013904223u;value=(float)(random%32769u)/32768.0f;}
        auto windowsBefore=windows;
        invoke_window(original,native.data()+Guard,pointers,sizes,previous,current,next,bits);
        invoke_window(_vorbis_apply_window,candidate.data()+Guard,pointers,sizes,previous,current,next,bits);
        if(memcmp(native.data(),candidate.data(),sizeof(native)))fprintf(stderr,"Window mismatch bits=%d previous/current/next=%d/%d/%d seed=%d\n",bits,previous,current,next,seed);
        require(memcmp(native.data(),candidate.data(),sizeof(native))==0,"original window application versus public float bytes");
        require(memcmp(windows.data(),windowsBefore.data(),sizeof(windows))==0&&sizes[0]==256&&sizes[1]==2048,"window/size inputs unchanged");
        for(int i=0;i<Guard;i++){uint32_t a,b;memcpy(&a,&native[i],4);memcpy(&b,&native[Guard+Capacity+i],4);require(a==Canary&&b==Canary,"owned window PCM boundary guard");}
        require(word()==before,"complete caller window numeric context restored");cases++;comparedBytes+=sizeof(native);
    }
    printf("{\"status\":\"PASS_SCOPED_ORIGINAL_WINDOW_ORACLE\",\"cases\":%d,\"comparedBytes\":%zu,\"callerCW\":%u,\"leafBytes\":%zu,\"scope\":\"Only audited allocation-free original window application leaf executes on bounded owned samples/coefficients. Explicit24/53 contexts, zero-fill bounds, matching ES/DS and DF clear. No original window coefficient construction/full synthesis/stream PCM/physical audio/Unity/production/C3 acceptance.\"}\n",cases,comparedBytes,before,WindowLeafSize);return 0;
}catch(const std::exception& error){fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
