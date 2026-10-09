// Owned isolation helpers; previous oracle entrypoint is never invoked.
extern "C" {
#include "mdct.h"
}
#define wmain previous_overlap_oracle_main
#include "codec_overlap_oracle.cpp"
#undef wmain
#include <intrin.h>
#include <algorithm>
#include <cmath>
#include "mdct_audit391.h"
using MdctFunction=void(__cdecl*)(mdct_lookup*,float*,float*);
// Audited native entry; cluster boundaries derive from audit metadata below.
static constexpr unsigned MdctEntry=0x550620;
static_assert(sizeof(mdct_lookup)==20&&offsetof(mdct_lookup,trig)==8&&offsetof(mdct_lookup,bitrev)==12,"public/native32 lookup ABI");
struct MdctCode {
    void* code=nullptr;
    void* constants=nullptr;
    unsigned start=UINT32_MAX;
    size_t length=0;
    ~MdctCode(){if(code)VirtualFree(code,0,MEM_RELEASE);if(constants)VirtualFree(constants,0,MEM_RELEASE);}
    explicit MdctCode(const wchar_t* path){
        std::ifstream file(std::filesystem::path(path),std::ios::binary|std::ios::ate);
        require(file.good(),"immutable original read");auto size=file.tellg();require(size>0&&size<64*1024*1024,"bounded original size");
        std::vector<unsigned char> bytes((size_t)size);file.seekg(0);file.read(reinterpret_cast<char*>(bytes.data()),size);
        require(file.good()&&sha256(bytes.data(),bytes.size())==OriginalHash,"complete immutable original identity");
        unsigned end=0;for(const auto& span:MdctSpans){require(span.raw+span.length<=bytes.size()&&sha256(bytes.data()+span.raw,span.length)==span.hash,"audited MDCT span identity");start=(std::min)(start,span.start);end=(std::max)(end,span.start+(unsigned)span.length);}
        length=end-start;require(length>0&&length<4096&&MdctEntry>=start&&MdctEntry<end,"bounded audited cluster");
        code=VirtualAlloc(nullptr,length,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);
        constants=VirtualAlloc(nullptr,sizeof(MdctConstants)/sizeof(MdctConstants[0])*8,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);
        if(!code||!constants){if(code)VirtualFree(code,0,MEM_RELEASE);if(constants)VirtualFree(constants,0,MEM_RELEASE);code=constants=nullptr;throw std::runtime_error("owned MDCT memory allocation");}
        try {
            memset(code,0xcc,length); // Unassessed padding is trapped, never copied.
            for(const auto& span:MdctSpans)memcpy((char*)code+span.start-start,bytes.data()+span.raw,span.length);
            for(size_t i=0;i<sizeof(MdctConstants)/sizeof(MdctConstants[0]);i++){
                const auto& c=MdctConstants[i];require(c.raw+8<=bytes.size()&&sha256(bytes.data()+c.raw,8)==c.hash,"audited file constant identity");
                memcpy((char*)constants+i*8,bytes.data()+c.raw,8);
            }
            for(const auto& read:MdctReads){
                bool found=false;size_t offset=read.instruction-start+read.displacement;
                require(read.instruction>=start&&offset+4<=length,"bounded audited constant operand");
                uint32_t prior;memcpy(&prior,(char*)code+offset,4);require(prior==read.address,"exact audited displacement before relocation");
                for(size_t i=0;i<sizeof(MdctConstants)/sizeof(MdctConstants[0]);i++)if(MdctConstants[i].address==read.address){
                    uint32_t owned=(uint32_t)((uintptr_t)constants+i*8);memcpy((char*)code+offset,&owned,4);found=true;break;
                }
                require(found,"only reviewed read-only constant relocation");
            }
            DWORD prior;
            require(VirtualProtect(constants,sizeof(MdctConstants)/sizeof(MdctConstants[0])*8,PAGE_READONLY,&prior)!=0,"owned constant snapshot read-only");
            require(VirtualProtect(code,length,PAGE_EXECUTE_READ,&prior)&&FlushInstructionCache(GetCurrentProcess(),code,length),"owned audited MDCT code publication");
        }catch(...){VirtualFree(code,0,MEM_RELEASE);VirtualFree(constants,0,MEM_RELEASE);code=constants=nullptr;throw;}
    }
    MdctFunction entry(){return reinterpret_cast<MdctFunction>((char*)code+MdctEntry-start);}
};
template<class Action> static void isolated_context(int bits,Action action){
    __declspec(align(16)) unsigned char saved[512];
    __asm { fxsave saved }
    unsigned short desired=(unsigned short)(bits==24?0x007f:0x027f);
    __asm { fnclex }
    __asm { fldcw desired }
    try{action();}catch(...){__asm { fxrstor saved } throw;}
    unsigned short after=word();
    __asm { fxrstor saved }
    require(after==desired,"MDCT changed explicit control word");
}
struct Lookup {
    mdct_lookup value{};
    explicit Lookup(int n,int bits){isolated_context(bits,[&]{mdct_init(&value,n);});}
    ~Lookup(){mdct_clear(&value);}
};
static void validate_lookup(const mdct_lookup& value){
    require((value.n==256&&value.log2n==8)||(value.n==2048&&value.log2n==11),"bounded owned n/log2n relation");
    require(value.trig&&value.bitrev,"owned lookup arrays required");
    for(int i=0;i<value.n/4;i++)require(value.bitrev[i]>=0&&value.bitrev[i]+1<value.n/2,"bitreverse pair within owned second half");
    for(int i=0;i<value.n+value.n/4;i++)require(std::isfinite(value.trig[i]),"finite owned trig fixture");
    require((__readeflags()&0x400)==0,"clear direction flag");
}
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable original path required");MdctCode code(argv[1]);unsigned short caller=word();int cases=0;size_t compared=0;
    for(int bits:{24,53})for(int n:{256,2048}){
        Lookup lookup(n,bits);validate_lookup(lookup.value);
        std::vector<float> trig(lookup.value.trig,lookup.value.trig+n+n/4);
        std::vector<int> bitrev(lookup.value.bitrev,lookup.value.bitrev+n/4);
        auto before=lookup.value;
        for(int alias=0;alias<2;alias++)for(int seed=0;seed<32;seed++){
            std::array<float,Capacity+Guard*2> input,original,candidate;
            uint32_t random=0x391u+(uint32_t)seed;
            for(int i=0;i<Capacity+Guard*2;i++){
                uint32_t raw=Canary;
                if(i>=Guard&&i<Guard+n/2){random=random*1664525u+1013904223u;raw=(random&0x807fffffu)|((110u+random%17u)<<23);}
                memcpy(&input[i],&raw,4);
            }
            original=input;candidate=input;auto inputBefore=input;
            isolated_context(bits,[&]{code.entry()(&lookup.value,alias?original.data()+Guard:input.data()+Guard,original.data()+Guard);});
            isolated_context(bits,[&]{mdct_backward(&lookup.value,alias?candidate.data()+Guard:input.data()+Guard,candidate.data()+Guard);});
            if(memcmp(original.data(),candidate.data(),sizeof(original)))fprintf(stderr,"MDCT mismatch bits=%d n=%d alias=%d seed=%d\n",bits,n,alias,seed);
            require(memcmp(original.data(),candidate.data(),sizeof(original))==0,"original MDCT versus public raw float bytes");
            require(memcmp(input.data(),inputBefore.data(),sizeof(input))==0,"separate MDCT input unchanged");
            require(memcmp(&before,&lookup.value,sizeof(before))==0&&memcmp(trig.data(),lookup.value.trig,trig.size()*4)==0&&memcmp(bitrev.data(),lookup.value.bitrev,bitrev.size()*4)==0,"MDCT lookup/table fixture unchanged");
            for(int i=0;i<Capacity+Guard*2;i++)if(i<Guard||i>=Guard+n){uint32_t raw;memcpy(&raw,&original[i],4);require(raw==Canary,"MDCT output boundary guard");}
            require(word()==caller&&(__readeflags()&0x400)==0,"caller MDCT context restored");cases++;compared+=sizeof(original);
        }
    }
    printf("{\"status\":\"PASS_SCOPED_ORIGINAL_MDCT_SNAPSHOT_ORACLE\",\"cases\":%d,\"comparedBytes\":%zu,\"callerCW\":%u,\"auditedBytes\":2810,\"scope\":\"Only complete audited arithmetic call closure on owned public-generated tables, finite inputs and four explicit file constant snapshots. No native coefficient construction/live constant knownness/full PCM/audio/Unity/production/C3 acceptance.\"}\n",cases,compared,caller);return 0;
}catch(const std::exception& error){fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
