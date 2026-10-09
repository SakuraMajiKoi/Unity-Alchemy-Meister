extern "C" {
#include "mdct.h"
}
#include "mdct398_trig_helpers.h"
#include "mdct_audit398.h"
struct MdctConstructionCode;
static MdctConstructionCode* activeMath=nullptr;
static TrigCode* activeTrig=nullptr;
static int activeN=0,allocationCalls=0,logCalls=0,floorCalls=0,truncCalls=0,cosCalls=0,sinCalls=0;
static int* activeBitrev=nullptr;
static float* activeCoefficients=nullptr;
static LONG WINAPI mdct_fault(EXCEPTION_POINTERS* fault){
    fprintf(stderr,"FAIL owned MDCT exception code=%08lX address=%p n=%d alloc=%d log=%d floor=%d trunc=%d cos=%d sin=%d\n",
        fault->ExceptionRecord->ExceptionCode,fault->ExceptionRecord->ExceptionAddress,activeN,allocationCalls,logCalls,floorCalls,truncCalls,cosCalls,sinCalls);
    fflush(stderr);TerminateProcess(GetCurrentProcess(),3);return EXCEPTION_EXECUTE_HANDLER;
}
static void callback_failure(const char* reason){fprintf(stderr,"FAIL owned MDCT callback: %s\n",reason);fflush(stderr);TerminateProcess(GetCurrentProcess(),4);}
static void* __cdecl owned_malloc(size_t bytes){
    if(activeN!=256&&activeN!=2048)callback_failure("supported n");
    if(allocationCalls==0&&bytes==(size_t)activeN){allocationCalls++;return activeBitrev;}
    if(allocationCalls==1&&bytes==(size_t)activeN*5){allocationCalls++;return activeCoefficients;}
    callback_failure("allocation order/size");return nullptr;
}
static double __cdecl owned_log(double);
static double __cdecl owned_floor(double);
static int __cdecl owned_trunc(double);
static double __cdecl owned_cos(double input){
    if(!activeTrig||!std::isfinite(input)||input<0||input>activeTrig->pi)callback_failure("cos domain");
    cosCalls++;return original_trig(*activeTrig,false,input);
}
static double __cdecl owned_sin(double input){
    if(!activeTrig||!std::isfinite(input)||input<0||input>activeTrig->pi)callback_failure("sin domain");
    sinCalls++;return original_trig(*activeTrig,true,input);
}
#define ST0_BRIDGE(name,callee) static __declspec(naked) void name(){ \
    __asm { sub esp,8 } __asm { fstp qword ptr [esp] } \
    __asm { call callee } __asm { add esp,8 } __asm { ret } }
ST0_BRIDGE(log_st0,owned_log)
ST0_BRIDGE(cos_st0,owned_cos)
ST0_BRIDGE(sin_st0,owned_sin)
ST0_BRIDGE(trunc_st0,owned_trunc)
struct MdctConstructionCode {
    void* code=nullptr;void* data=nullptr;
    unsigned start=0x54fb10;
    size_t length=0,dataLength=0;
    std::vector<size_t> offsets;
    ~MdctConstructionCode(){if(code)VirtualFree(code,0,MEM_RELEASE);if(data)VirtualFree(data,0,MEM_RELEASE);}
    void* entry(unsigned address){require(address>=start&&address-start<length,"owned fragment entry");return (char*)code+address-start;}
    explicit MdctConstructionCode(const wchar_t* path){
        std::ifstream file(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(file.good(),"immutable original read");auto size=file.tellg();require(size>0&&size<64*1024*1024,"bounded original size");
        std::vector<unsigned char> bytes((size_t)size);file.seekg(0);file.read(reinterpret_cast<char*>(bytes.data()),size);
        require(file.good()&&sha256(bytes.data(),bytes.size())==OriginalHash,"complete original identity");
        for(const auto& s:MdctSpans){require(s.start>=start&&s.raw+s.length<=bytes.size()&&sha256(bytes.data()+s.raw,s.length)==s.hash,"MDCT fragment identity");length=(std::max)(length,(size_t)(s.start-start)+s.length);}
        length++;require(length<128*1024,"bounded owned RX span");
        for(const auto& s:MdctSnapshots){require(s.raw+s.length<=bytes.size()&&sha256(bytes.data()+s.raw,s.length)==s.hash,"MDCT snapshot identity");dataLength=(dataLength+15)&~size_t(15);offsets.push_back(dataLength);dataLength+=s.length;}
        require(dataLength<8192,"bounded snapshots");
        code=VirtualAlloc(nullptr,length,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);data=VirtualAlloc(nullptr,dataLength,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);
        if(!code||!data){if(code)VirtualFree(code,0,MEM_RELEASE);if(data)VirtualFree(data,0,MEM_RELEASE);code=data=nullptr;throw std::runtime_error("owned fragments allocation");}
        try {
            memset(code,0xcc,length);memset(data,0,dataLength);
            for(const auto& s:MdctSpans)memcpy((char*)code+s.start-start,bytes.data()+s.raw,s.length);
            for(size_t i=0;i<offsets.size();i++)memcpy((char*)data+offsets[i],bytes.data()+MdctSnapshots[i].raw,MdctSnapshots[i].length);
            for(const auto& r:MdctReads){
                size_t offset=r.instruction-start+r.displacement;require(offset+4<length,"read relocation bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);require(prior==r.target,"read operand identity");bool found=false;
                for(size_t i=0;i<offsets.size();i++){const auto& s=MdctSnapshots[i];if(r.target>=s.start&&r.target-s.start<s.length){uint32_t owned=(uint32_t)((uintptr_t)data+offsets[i]+r.target-s.start);memcpy((char*)code+offset,&owned,4);found=true;break;}}
                require(found,"classified snapshot operand");
            }
            for(const auto& c:MdctCalls){
                void* target=nullptr;
                switch(c.target){case 0x55c713:target=(void*)&owned_malloc;break;case 0x559c20:target=(void*)&log_st0;break;case 0x559e80:target=(void*)&owned_floor;break;case 0x557c30:target=(void*)&trunc_st0;break;case 0x559520:target=(void*)&cos_st0;break;case 0x559650:target=(void*)&sin_st0;break;}
                require(target!=nullptr,"classified callback");redirect(c,target);
            }
            for(const auto& e:MdctExits)redirect(e,(char*)code+length-1);
            DWORD prior;require(VirtualProtect(data,dataLength,PAGE_READONLY,&prior),"snapshots read-only");require(VirtualProtect(code,length,PAGE_EXECUTE_READ,&prior)&&FlushInstructionCache(GetCurrentProcess(),code,length),"audited fragments RX");
        }catch(...){VirtualFree(code,0,MEM_RELEASE);VirtualFree(data,0,MEM_RELEASE);code=data=nullptr;throw;}
    }
    void redirect(const MdctOperand& r,void* target){
        size_t offset=r.instruction-start+r.displacement;require(offset+4<length,"call/exit relocation bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);require((uint32_t)(r.instruction+r.displacement+4+prior)==r.target,"original call/exit identity");
        uint32_t replacement=(uint32_t)((uintptr_t)target-((uintptr_t)code+offset+4));memcpy((char*)code+offset,&replacement,4);
    }
};
static double __cdecl owned_log(double input){
    if(!activeMath||logCalls>=2||input!=(logCalls==0?(double)activeN:2.0))callback_failure("ordered log domain");
    logCalls++;void* entry=activeMath->entry(0x567020);double result;
    __asm { fld input } __asm { mov eax,entry } __asm { call eax } __asm { fstp result }
    if(!std::isfinite(result)||result<=0)callback_failure("log result");return result;
}
static double __cdecl owned_floor(double input){
    if(!activeMath||floorCalls||input!=(activeN==256?8.5:11.5))callback_failure("floor finite domain");
    floorCalls++;using Function=double(__cdecl*)(double);double result=((Function)activeMath->entry(0x559ec0))(input);
    if(result!=(activeN==256?8.0:11.0))callback_failure("floor result");return result;
}
static int __cdecl owned_trunc(double input){
    if(!activeMath||truncCalls||input!=(activeN==256?8.0:11.0))callback_failure("trunc integral domain");
    truncCalls++;void* entry=activeMath->entry(0x557c39);int result;
    __asm { fld input } __asm { mov eax,entry } __asm { call eax } __asm { mov result,eax }
    if(result!=(activeN==256?8:11))callback_failure("trunc result");return result;
}
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(mdct_fault);try{
    require(argc==2,"immutable original path required");TrigCode trig(argv[1]);MdctConstructionCode math(argv[1]);activeTrig=&trig;activeMath=&math;
    unsigned short caller=word();int cases=0;size_t compared=0;
    for(int bits:{24,53})for(int n:{256,2048}){
        std::array<uint32_t,512+Guard*2> bitrev;std::array<uint32_t,2560+Guard*2> coefficients;std::array<uint32_t,5+Guard*2> lookup;
        bitrev.fill(Canary);coefficients.fill(Canary);lookup.fill(Canary);
        activeBitrev=(int*)(bitrev.data()+Guard);activeCoefficients=(float*)(coefficients.data()+Guard);activeN=n;
        allocationCalls=logCalls=floorCalls=truncCalls=cosCalls=sinCalls=0;
        mdct_lookup* native=(mdct_lookup*)(lookup.data()+Guard);mdct_lookup candidate{};
        static_assert(sizeof(mdct_lookup)==20,"native lookup layout");
        using Constructor=void(__cdecl*)(mdct_lookup*,int);
        trig_context(bits,[&]{((Constructor)math.entry(0x54fb10))(native,n);mdct_init(&candidate,n);});
        require(native->n==candidate.n&&native->log2n==candidate.log2n&&memcmp(&native->scale,&candidate.scale,4)==0,"normalized MDCT scalar fields");
        require(native->trig==activeCoefficients&&native->bitrev==activeBitrev,"native owned table pointers");
        require(allocationCalls==2&&logCalls==2&&floorCalls==1&&truncCalls==1&&cosCalls==5*n/8&&sinCalls==5*n/8,"native dependency counts");
        require(memcmp(native->trig,candidate.trig,(n+n/4)*4)==0,"complete trig coefficients");require(memcmp(native->bitrev,candidate.bitrev,n)==0,"complete bit-reversal table");
        compared+=(n+n/4)*4+n+12;
        for(size_t i=0;i<bitrev.size();i++)if(i<Guard||i>=Guard+n/4)require(bitrev[i]==Canary,"bitrev canary");
        for(size_t i=0;i<coefficients.size();i++)if(i<Guard||i>=Guard+n+n/4)require(coefficients[i]==Canary,"trig canary");
        for(size_t i=0;i<lookup.size();i++)if(i<Guard||i>=Guard+5)require(lookup[i]==Canary,"lookup canary");
        mdct_clear(&candidate);require(word()==caller&&(__readeflags()&0x400)==0,"caller numeric state restored");cases++;
    }
    activeMath=nullptr;activeTrig=nullptr;activeBitrev=nullptr;activeCoefficients=nullptr;
    printf("{\"status\":\"PASS_SCOPED_CONTROLLED_MDCT_COEFFICIENT_ORACLE\",\"cases\":%d,\"comparedBytes\":%zu,\"callerCW\":%u,\"auditedInstructions\":310,\"scope\":\"Original MDCT constructor with owned bounded allocation, selected finite SSE2 log/floor/trunc and trig kernels, exact file constants, explicit x8724/53 MXCSR1F80. No original live dispatch/allocator/CRT/init/full PCM/audio/Unity/production/C3.\"}\n",cases,compared,caller);return 0;
}catch(const std::exception& error){fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
