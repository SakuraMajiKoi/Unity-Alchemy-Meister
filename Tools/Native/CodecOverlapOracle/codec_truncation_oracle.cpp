// Isolated CRT conversion oracle. Audited original bytes are read privately at
// runtime, never embedded or persisted. All data/import operands are owned.
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <bcrypt.h>
#include <emmintrin.h>
#include <cstdint>
#include <cstring>
#include <cstdio>
#include <vector>
#include <string>
#include <fstream>
#include <filesystem>
#include <stdexcept>
#include "trunc_audit425.h"
static_assert(sizeof(void*)==4,"audited native32 ABI");
static void require(bool ok,const char* message){if(!ok)throw std::runtime_error(message);}
static LONG WINAPI owned_fault(EXCEPTION_POINTERS*){fputs("FAIL: owned CRT helper exception\n",stderr);fflush(stderr);TerminateProcess(GetCurrentProcess(),3);return EXCEPTION_EXECUTE_HANDLER;}
static std::string sha256(const unsigned char* p,size_t n){
    BCRYPT_ALG_HANDLE alg=nullptr;require(BCryptOpenAlgorithmProvider(&alg,BCRYPT_SHA256_ALGORITHM,nullptr,0)>=0,"hash provider");
    unsigned char digest[32];auto rc=BCryptHash(alg,nullptr,0,const_cast<PUCHAR>(p),static_cast<ULONG>(n),digest,32);BCryptCloseAlgorithmProvider(alg,0);require(rc>=0,"hash bytes");
    std::string out;const char digits[]="0123456789ABCDEF";for(auto b:digest){out+=digits[b>>4];out+=digits[b&15];}return out;
}
struct Page{
    unsigned char* base=nullptr;unsigned char* data=nullptr;size_t size=0;
    explicit Page(size_t bytes){SYSTEM_INFO si;GetSystemInfo(&si);size=si.dwPageSize;require(bytes<=size,"owned page extent");
        base=static_cast<unsigned char*>(VirtualAlloc(nullptr,size*3,MEM_RESERVE,PAGE_NOACCESS));require(base!=nullptr,"guard reservation");
        data=static_cast<unsigned char*>(VirtualAlloc(base+size,size,MEM_COMMIT,PAGE_READWRITE));require(data==base+size,"guarded commit");memset(data,0xCC,size);}
    Page(const Page&)=delete;Page& operator=(const Page&)=delete;
    ~Page(){if(base)VirtualFree(base,0,MEM_RELEASE);}
    void protect(DWORD protection){DWORD before;require(VirtualProtect(data,size,protection,&before)!=0,"owned protection");}
    void guards(size_t first,size_t bytes)const{for(size_t i=0;i<size;i++)if(i<first||i>=first+bytes)require(data[i]==0xCC,"owned page canary");}
};
static uint32_t featureCalls=0,featureValue=0;static int featureMode=0;
static BOOL WINAPI owned_feature(DWORD feature){require(feature==PF_XMMI64_INSTRUCTIONS_AVAILABLE&&feature==10,"initializer feature identity");featureCalls++;
    BOOL value=featureMode==0?IsProcessorFeaturePresent(feature):featureMode==1?FALSE:TRUE;featureValue=static_cast<uint32_t>(value);return value;}
struct Code{
    Page flag{4},iat{4},helper{171},initializer{16};uint32_t* rawFlag;void* entry;
    explicit Code(const wchar_t* path){
        std::ifstream f(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(f.good(),"immutable input read");auto n=f.tellg();require(n>0&&n<64*1024*1024,"bounded input");
        std::vector<unsigned char> bytes(static_cast<size_t>(n));f.seekg(0);f.read(reinterpret_cast<char*>(bytes.data()),n);require(f.good(),"complete input read");
        require(sha256(bytes.data(),bytes.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4","original hash");
        rawFlag=reinterpret_cast<uint32_t*>(flag.data+32);*rawFlag=0x42542542;void* callback=reinterpret_cast<void*>(owned_feature);memcpy(iat.data+32,&callback,4);iat.protect(PAGE_READONLY);
        size_t copied=0;for(const auto& span:TruncSpans){require(span.start>=0x557C30&&span.start-0x557C30+span.length<=171&&span.raw+span.length<=bytes.size(),"helper span bounds");
            require(sha256(bytes.data()+span.raw,span.length)==span.hash,"helper span hash");memcpy(helper.data+span.start-0x557C30,bytes.data()+span.raw,span.length);copied+=span.length;}
        require(copied==145&&sizeof(TruncReads)/sizeof(TruncReads[0])==1,"complete helper fragments");
        for(const auto& read:TruncReads){require(read.instruction==0x557C30&&read.address==0x5CE848&&read.displacement==2,"exact helper relocation");uint32_t old;memcpy(&old,helper.data+read.displacement,4);require(old==read.address,"helper old operand");memcpy(helper.data+read.displacement,&rawFlag,4);}
        require(InitializerRaw+InitializerSize<=bytes.size()&&InitializerSize==16,"initializer range");require(sha256(bytes.data()+InitializerRaw,InitializerSize)==InitializerHash,"initializer hash");memcpy(initializer.data,bytes.data()+InitializerRaw,InitializerSize);
        uint32_t oldImport,oldFlag;memcpy(&oldImport,initializer.data+4,4);memcpy(&oldFlag,initializer.data+9,4);
        require(initializer.data[0]==0x6A&&initializer.data[1]==10&&initializer.data[2]==0xFF&&initializer.data[3]==0x15&&initializer.data[8]==0xA3&&oldImport==InitIatAddress&&oldFlag==InitFlagAddress,"initializer exact import/store operands");
        void* cell=iat.data+32;memcpy(initializer.data+4,&cell,4);memcpy(initializer.data+9,&rawFlag,4);
        helper.protect(PAGE_EXECUTE_READ);initializer.protect(PAGE_EXECUTE_READ);require(FlushInstructionCache(GetCurrentProcess(),helper.data,helper.size)!=0&&FlushInstructionCache(GetCurrentProcess(),initializer.data,initializer.size)!=0,"code publication");entry=helper.data;
    }
    uint32_t initialize(int mode){flag.protect(PAGE_READWRITE);*rawFlag=0x42542542;featureMode=mode;featureCalls=0;featureValue=0xFFFFFFFF;
        auto invoke=reinterpret_cast<int(__cdecl*)()>(initializer.data);require(invoke()==0&&featureCalls==1&&*rawFlag==featureValue,"native initialization return/raw BOOL/callback");
        flag.protect(PAGE_READONLY);flag.guards(32,4);iat.guards(32,4);return *rawFlag;}
};
static int native_convert(void* function,float sample,unsigned short cw){
    __declspec(align(16)) unsigned char saved[512];unsigned mx=0x1F80,afterMx;unsigned short afterCw,status;double factor=32767.0,returned=0;int result;
    __asm{
        fxsave saved
        fninit
        fldcw cw
        ldmxcsr mx
        fld factor
        fld sample
        fmul st(0),st(1)
        call function
        mov result,eax
        fstp returned
        fnstcw afterCw
        fnstsw status
        stmxcsr afterMx
        fxrstor saved
    }
    require(afterCw==cw&&(status&0x3800)==0&&(afterMx&~0x3Fu)==mx&&returned==factor,"helper CW/MXCSR/lower x87 stack preservation");return result;
}
// Independent conversion: same product precision, explicit truncating FISTP64
// or SSE2 CVTTSD2SI. Neither calls the native CRT helper.
static int reference_convert(float sample,unsigned short cw,bool fallback){
    __declspec(align(16)) unsigned char saved[512];double factor=32767.0,product;long long integral;unsigned mx=0x1F80;unsigned short truncate=cw|0x0C00;int result;
    __asm{
        fxsave saved
        fninit
        fldcw cw
        ldmxcsr mx
        fld sample
        fmul factor
    }
    if(fallback){
        __asm{
            fldcw truncate
            fistp integral
        }
        result=static_cast<int>(integral);
    }
    else{__asm{fstp product}result=_mm_cvttsd_si32(_mm_set_sd(product));}
    __asm{fxrstor saved}return result;
}
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable original path required");require(IsProcessorFeaturePresent(PF_XMMI64_INSTRUCTIONS_AVAILABLE)!=FALSE,"host SSE2 required for audited branch");Code code(argv[1]);
    uint32_t host=code.initialize(0);require(host!=0,"owned host feature query");
    std::vector<uint32_t> cases={0,0x80000000,1,0x80000001,0x3F000000,0xBF000000,0x3F800000,0xBF800000,0x40000000,0xC0000000,0x47000000,0xC7000000};
    for(uint32_t raw=0x3F7FF000;raw<0x3F802000;raw++){cases.push_back(raw);cases.push_back(raw|0x80000000);}
    uint32_t seed=0x37032767;for(int i=0;i<32768;i++){seed=seed*1664525u+1013904223u;uint32_t raw=(seed&0x7FFFFFFF)%0x47000001;cases.push_back(raw);cases.push_back(raw|0x80000000);}
    require(cases.size()==90124,"pinned370 sample vector");size_t comparisons=0;std::string rows;
    for(int mode:{1,2}){uint32_t rawFlag=code.initialize(mode);require(rawFlag==static_cast<uint32_t>(mode-1),"explicit fixture branch");
        for(int bits:{24,53,64}){unsigned short cw=bits==24?0x007F:bits==53?0x027F:0x037F;std::vector<int> results;results.reserve(cases.size());
            for(uint32_t raw:cases){float sample;memcpy(&sample,&raw,4);int actual=native_convert(code.entry,sample,cw),a=reference_convert(sample,cw,false),b=reference_convert(sample,cw,true);
                if(actual!=a||actual!=b)fprintf(stderr,"Mismatch bits=%d flag=%u sample=%08X native=%d SSE=%d x87=%d\n",bits,rawFlag,raw,actual,a,b);
                require(actual==a&&actual==b,"native CRT versus two independent truncation routes");results.push_back(actual);comparisons+=2;}
            code.flag.guards(32,4);code.iat.guards(32,4);require(*code.rawFlag==rawFlag,"immutable branch flag");
            if(!rows.empty())rows+=",";rows+="{\"bits\":"+std::to_string(bits)+",\"fixtureRawFlag\":"+std::to_string(rawFlag)+",\"sha256\":\""+sha256(reinterpret_cast<const unsigned char*>(results.data()),results.size()*4)+"\"}";
        }
    }
    printf("{\"status\":\"PASS_SCOPED_NATIVE_TRUNCATION_ORACLE\",\"samples\":%zu,\"nativeCalls\":%zu,\"comparisons\":%zu,\"initializerCalls\":3,\"hostRawBool\":%u,\"helperInstructions\":47,\"helperBytes\":145,\"initializerBytes\":16,\"rows\":[%s],\"scope\":\"Complete audited CRT helper and initializer on guarded owned memory; host feature callback and separately labelled raw BOOL fixtures; finite bounded samples under explicit nearest24/53/64 x87 profiles. No original PE startup/import execution, live original flag/profile, complete PCM root, audio, Unity, production, saves or C3 acceptance.\"}\n",cases.size(),cases.size()*6,comparisons,host,rows.c_str());return 0;
}catch(const std::exception& e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}}
