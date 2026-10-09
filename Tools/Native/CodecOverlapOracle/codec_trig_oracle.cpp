// Public helpers only; previous original overlap entrypoint is never invoked.
#define wmain previous_overlap_oracle_main
#include "codec_overlap_oracle.cpp"
#undef wmain
#include <cmath>
#include <algorithm>
#include <intrin.h>
#include "trig_audit393.h"
// Audited x87 argument wrappers around the bounded SSE2 kernels.
static constexpr unsigned CosEntry=0x566640,SinEntry=0x5667f0;
struct TrigCode {
    void* code=nullptr;void* data=nullptr;
    unsigned start=UINT32_MAX,dataStart=UINT32_MAX;
    size_t length=0,dataLength=0;
    double pi=0;
    ~TrigCode(){if(code)VirtualFree(code,0,MEM_RELEASE);if(data)VirtualFree(data,0,MEM_RELEASE);}
    explicit TrigCode(const wchar_t* path){
        std::ifstream file(std::filesystem::path(path),std::ios::binary|std::ios::ate);
        require(file.good(),"immutable original read");auto size=file.tellg();require(size>0&&size<64*1024*1024,"bounded original size");
        std::vector<unsigned char> bytes((size_t)size);file.seekg(0);file.read(reinterpret_cast<char*>(bytes.data()),size);
        require(file.good()&&sha256(bytes.data(),bytes.size())==OriginalHash,"complete original identity");
        require(FixturePiRaw+8<=bytes.size()&&sha256(bytes.data()+FixturePiRaw,8)==FixturePiHash,"named native float pi identity");
        memcpy(&pi,bytes.data()+FixturePiRaw,8);require(pi==(double)(float)3.1415926536,"pinned public os.h single-precision pi");
        unsigned end=0,dataEnd=0;
        for(const auto& s:TrigSpans){require(s.raw+s.length<=bytes.size()&&sha256(bytes.data()+s.raw,s.length)==s.hash,"complete trig code span identity");start=(std::min)(start,s.start);end=(std::max)(end,s.start+(unsigned)s.length);}
        for(const auto& s:TrigSnapshots){require(s.raw+s.length<=bytes.size()&&sha256(bytes.data()+s.raw,s.length)==s.hash,"exact file trig data snapshot identity");dataStart=(std::min)(dataStart,s.start);dataEnd=(std::max)(dataEnd,s.start+(unsigned)s.length);}
        length=end-start+1;dataLength=dataEnd-dataStart;
        require(length<4096&&dataLength<8192&&dataStart%16==0,"bounded aligned owned trig spans");
        code=VirtualAlloc(nullptr,length,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);
        data=VirtualAlloc(nullptr,dataLength,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);
        if(!code||!data){if(code)VirtualFree(code,0,MEM_RELEASE);if(data)VirtualFree(data,0,MEM_RELEASE);code=data=nullptr;throw std::runtime_error("owned trig allocation");}
        try {
            memset(code,0xcc,length);memset(data,0,dataLength);
            for(const auto& s:TrigSpans)memcpy((char*)code+s.start-start,bytes.data()+s.raw,s.length);
            for(const auto& s:TrigSnapshots)memcpy((char*)data+s.start-dataStart,bytes.data()+s.raw,s.length);
            for(const auto& r:TrigReads){
                size_t offset=r.instruction-start+r.displacement;require(r.instruction>=start&&offset+4<length&&r.address>=dataStart&&r.address<dataEnd,"bounded audited absolute operand");
                uint32_t prior;memcpy(&prior,(char*)code+offset,4);require(prior==r.address,"audited trig operand before relocation");
                uint32_t owned=(uint32_t)((uintptr_t)data+r.address-dataStart);memcpy((char*)code+offset,&owned,4);
            }
            for(const auto& e:TrigExits){
                size_t offset=e.instruction-start+e.displacement;require(e.instruction>=start&&offset+4<length,"bounded large-input exit operand");
                uint32_t prior;memcpy(&prior,(char*)code+offset,4);require((uint32_t)(e.instruction+e.displacement+4+prior)==e.target,"exact unaudited external target before trap relocation");
                // Unreachable for validated finite |x|<=named pi. Failure traps locally.
                uint32_t displacement=(uint32_t)((uintptr_t)code+length-1-((uintptr_t)code+offset+4));memcpy((char*)code+offset,&displacement,4);
            }
            DWORD prior;require(VirtualProtect(data,dataLength,PAGE_READONLY,&prior)!=0,"owned trig snapshots read-only");
            require(VirtualProtect(code,length,PAGE_EXECUTE_READ,&prior)&&FlushInstructionCache(GetCurrentProcess(),code,length),"owned trig code RX");
        }catch(...){VirtualFree(code,0,MEM_RELEASE);VirtualFree(data,0,MEM_RELEASE);code=data=nullptr;throw;}
    }
    void* entry(bool sine){return (char*)code+(sine?SinEntry:CosEntry)-start;}
};
template<class Action> static void trig_context(int bits,Action action){
    __declspec(align(16)) unsigned char saved[512];
    __asm { fxsave saved }
    unsigned short desired=(unsigned short)(bits==24?0x007f:0x027f);
    unsigned mxcsr=0x1f80; // Explicit fixture: nearest, masked, DAZ/FTZ disabled.
    __asm { fnclex }
    __asm { fldcw desired }
    __asm { ldmxcsr mxcsr }
    try{action();}catch(...){__asm { fxrstor saved } throw;}
    unsigned short after=word();unsigned afterMxcsr;
    __asm { stmxcsr afterMxcsr }
    __asm { fxrstor saved }
    require(after==desired&&(afterMxcsr&~0x3fu)==mxcsr,"trig numeric control state changed");
}
static double original_trig(TrigCode& code,bool sine,double input){
    require(std::isfinite(input)&&std::fabs(input)<=code.pi,"audited finite coefficient domain");
    void* entry=code.entry(sine);double result;
    __asm { fld input }
    __asm { mov eax,entry }
    __asm { call eax }
    __asm { fstp result }
    return result;
}
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable original path required");TrigCode code(argv[1]);unsigned short caller=word();int cases=0,doubleDifferences=0;
    std::vector<double> inputs;
    // Owned finite dyadic probes, signed zero and actual public MDCT/window formula inputs.
    inputs.push_back(0.0);inputs.push_back(-0.0);
    for(int i=-12288;i<=12288;i+=3)inputs.push_back((double)i/4096.0);
    for(int bits:{24,53}){
        trig_context(bits,[&]{
            for(int n:{256,2048}){
                for(int i=0;i<n/4;i++){inputs.push_back((code.pi/n)*(4*i));inputs.push_back((code.pi/(2*n))*(2*i+1));}
                for(int i=0;i<n/8;i++)inputs.push_back((code.pi/n)*(4*i+2));
                for(int i=0;i<n/2;i++){
                    float x=(float)(((i+.5f)/(n/2))*code.pi/2.0);inputs.push_back(x);
                    x=(float)std::sin(x);x*=x;x*=(float)(code.pi/2.0);inputs.push_back(x);
                }
            }
        });
    }
    for(int bits:{24,53})for(bool sine:{false,true})for(double input:inputs){
        double original,candidate;float originalFloat,candidateFloat;
        trig_context(bits,[&]{original=original_trig(code,sine,input);candidate=sine?std::sin(input):std::cos(input);originalFloat=(float)original;candidateFloat=(float)candidate;});
        if(memcmp(&originalFloat,&candidateFloat,4))fprintf(stderr,"Trig float mismatch bits=%d sine=%d input=%.17g original=%.17g candidate=%.17g\n",bits,sine,input,original,candidate);
        require(memcmp(&originalFloat,&candidateFloat,4)==0,"original SSE2 versus current public CRT rounded float");
        if(memcmp(&original,&candidate,8))doubleDifferences++;
        require(word()==caller&&(__readeflags()&0x400)==0,"caller trig context restored");cases++;
    }
    printf("{\"status\":\"PASS_SCOPED_SSE_TRIG_FLOAT_SNAPSHOT_ORACLE\",\"cases\":%d,\"inputCount\":%zu,\"doubleDifferences\":%d,\"callerCW\":%u,\"auditedInstructions\":201,\"scope\":\"Only audited finite-domain SSE2 cores/wrappers with explicit file snapshots and MXCSR1F80, x87 nearest24/53. Rounded float comparison only; raw double differences retained. Does not prove live wrapper selection/constant values/native coefficient construction/full PCM/Unity/production/C3.\"}\n",cases,inputs.size(),doubleDifferences,caller);return 0;
}catch(const std::exception& error){fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
