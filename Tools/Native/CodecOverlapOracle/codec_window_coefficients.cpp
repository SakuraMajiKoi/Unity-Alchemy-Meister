#include "window396_trig_helpers.h"
#include "window_audit396.h"
extern "C" {
#include "window.h"
}
using WindowBuilder=float*(__cdecl*)(int,int);
static TrigCode* activeTrig=nullptr;
static float* activeWindow=nullptr;
static int activeLeft=0,allocationCalls=0,freeCalls=0,sineCalls=0;
static void callback_failure(const char* error){fprintf(stderr,"FAIL owned window callback: %s\n",error);fflush(stderr);TerminateProcess(GetCurrentProcess(),4);}
static void* __cdecl owned_calloc(size_t count,size_t width){
    if(!activeWindow||count!=(size_t)activeLeft||width!=sizeof(float)||allocationCalls!=0)callback_failure("bounded calloc contract");
    allocationCalls++;memset(activeWindow,0,count*width);return activeWindow;
}
static void __cdecl owned_free(void* pointer){
    if(pointer!=activeWindow||allocationCalls!=1||freeCalls!=0)callback_failure("matched owned allocation retirement");
    freeCalls++;
}
static double __cdecl owned_sine(double input){
    if(!activeTrig||!std::isfinite(input)||std::fabs(input)>activeTrig->pi)callback_failure("finite named-pi sine domain");
    sineCalls++;return original_trig(*activeTrig,true,input);
}
// Native00559650 accepts/returns x87 ST0, rather than a C stack argument.
static __declspec(naked) void owned_sine_st0(){
    __asm { sub esp,8 }
    __asm { fstp qword ptr [esp] }
    __asm { call owned_sine }
    __asm { add esp,8 }
    __asm { ret }
}
struct WindowConstructionCode {
    void* code=nullptr;void* constants=nullptr;
    ~WindowConstructionCode(){if(code)VirtualFree(code,0,MEM_RELEASE);if(constants)VirtualFree(constants,0,MEM_RELEASE);}
    explicit WindowConstructionCode(const wchar_t* path){
        std::ifstream file(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(file.good(),"immutable original read");auto size=file.tellg();require(size>0&&size<64*1024*1024,"bounded original size");
        std::vector<unsigned char> bytes((size_t)size);file.seekg(0);file.read(reinterpret_cast<char*>(bytes.data()),size);
        require(file.good()&&sha256(bytes.data(),bytes.size())==OriginalHash,"complete original identity");
        require(WindowRaw+WindowLength<=bytes.size()&&sha256(bytes.data()+WindowRaw,WindowLength)==WindowHash,"audited window constructor identity");
        code=VirtualAlloc(nullptr,WindowLength,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);
        constants=VirtualAlloc(nullptr,sizeof(WindowConstants)/sizeof(WindowConstants[0])*8,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);
        if(!code||!constants){if(code)VirtualFree(code,0,MEM_RELEASE);if(constants)VirtualFree(constants,0,MEM_RELEASE);code=constants=nullptr;throw std::runtime_error("owned constructor allocation");}
        try {
            memcpy(code,bytes.data()+WindowRaw,WindowLength);
            for(size_t i=0;i<sizeof(WindowConstants)/sizeof(WindowConstants[0]);i++){
                const auto& c=WindowConstants[i];require(c.raw+8<=bytes.size()&&sha256(bytes.data()+c.raw,8)==c.hash,"owned constructor file constant identity");memcpy((char*)constants+i*8,bytes.data()+c.raw,8);
            }
            for(const auto& r:WindowReads){
                size_t offset=r.instruction-WindowStart+r.displacement;require(r.instruction>=WindowStart&&offset+4<=WindowLength,"bounded constructor read operand");
                uint32_t prior;memcpy(&prior,(char*)code+offset,4);require(prior==r.address,"original constructor read displacement");bool found=false;
                for(size_t i=0;i<sizeof(WindowConstants)/sizeof(WindowConstants[0]);i++)if(WindowConstants[i].address==r.address){uint32_t owned=(uint32_t)((uintptr_t)constants+i*8);memcpy((char*)code+offset,&owned,4);found=true;break;}
                require(found,"classified constructor constant relocation");
            }
            for(const auto& c:WindowCalls){
                size_t offset=c.instruction-WindowStart+c.displacement;require(c.instruction>=WindowStart&&offset+4<=WindowLength,"bounded constructor call operand");
                uint32_t prior;memcpy(&prior,(char*)code+offset,4);require((uint32_t)(c.instruction+c.displacement+4+prior)==c.target,"classified original dependency call");
                void* target=nullptr;
                switch(c.target){case 0x55ca45:target=(void*)&owned_calloc;break;case 0x55b5eb:target=(void*)&owned_free;break;case 0x559650:target=(void*)&owned_sine_st0;break;}
                require(target!=nullptr,"only reviewed owned dependencies");uint32_t displacement=(uint32_t)((uintptr_t)target-((uintptr_t)code+offset+4));memcpy((char*)code+offset,&displacement,4);
            }
            DWORD prior;require(VirtualProtect(constants,sizeof(WindowConstants)/sizeof(WindowConstants[0])*8,PAGE_READONLY,&prior)!=0,"constructor snapshots read-only");
            require(VirtualProtect(code,WindowLength,PAGE_EXECUTE_READ,&prior)&&FlushInstructionCache(GetCurrentProcess(),code,WindowLength),"owned constructor RX");
        }catch(...){VirtualFree(code,0,MEM_RELEASE);VirtualFree(constants,0,MEM_RELEASE);code=constants=nullptr;throw;}
    }
    WindowBuilder entry(){return reinterpret_cast<WindowBuilder>(code);}
};
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable original path required");TrigCode trig(argv[1]);WindowConstructionCode builder(argv[1]);activeTrig=&trig;
    unsigned short caller=word();int cases=0;size_t compared=0;
    for(int bits:{24,53})for(int left:{128,1024})for(int type:{0,-1,1}){
        std::array<float,1024+Guard*2> storage;
        for(float& value:storage){uint32_t raw=Canary;memcpy(&value,&raw,4);}
        activeWindow=storage.data()+Guard;activeLeft=left;allocationCalls=freeCalls=sineCalls=0;
        require(activeLeft>0&&activeLeft<=1024,"bounded constructed coefficient capacity");
        float* original=nullptr;float* candidate=nullptr;
        trig_context(bits,[&]{original=builder.entry()(type,left);candidate=_vorbis_window(type,left);});
        if(type==0){
            require(original==activeWindow&&candidate!=nullptr&&allocationCalls==1&&freeCalls==0&&sineCalls==2*left,"native constructor callback order/counts");
            if(memcmp(original,candidate,left*4)){for(int i=0;i<left;i++)if(memcmp(original+i,candidate+i,4)){fprintf(stderr,"Window coefficient mismatch bits=%d left=%d index=%d original=%.9g candidate=%.9g\n",bits,left,i,original[i],candidate[i]);break;}}
            require(memcmp(original,candidate,left*4)==0,"controlled original constructor versus public full coefficient bytes");compared+=left*4;
        }else require(original==nullptr&&candidate==nullptr&&allocationCalls==1&&freeCalls==1&&sineCalls==0,"unsupported type allocates then retires without sine");
        if(candidate)free(candidate);
        for(int i=0;i<(int)storage.size();i++)if(i<Guard||i>=Guard+left){uint32_t raw;memcpy(&raw,&storage[i],4);require(raw==Canary,"constructor allocation boundary guard");}
        require(word()==caller&&(__readeflags()&0x400)==0,"caller constructor numeric state restored");cases++;
    }
    activeTrig=nullptr;activeWindow=nullptr;
    printf("{\"status\":\"PASS_SCOPED_CONTROLLED_WINDOW_COEFFICIENT_ORACLE\",\"cases\":%d,\"comparedBytes\":%zu,\"callerCW\":%u,\"constructorInstructions\":60,\"scope\":\"Original148-byte window arithmetic/sequence with bounded owned calloc/free and finite-domain audited SSE2 sine callbacks, exact file constants, explicit x8724/53/MXCSR1F80. Full two-size coefficient arrays match public1.0. Not original allocator/CRT/live global/init execution/full PCM/audio/Unity/production/C3.\"}\n",cases,compared,caller);return 0;
}catch(const std::exception& error){fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
