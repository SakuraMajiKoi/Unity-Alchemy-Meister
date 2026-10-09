// Complete bounded constructors; native shared setup/encoding routes stay trapped.
#define NOMINMAX
#include "trunc425_helpers.h"
#include "init_audit430.h"
#include <vorbis/codec.h>
#define class owned_c_class_member
#include "codec_internal.h"
#undef class
#include <cstddef>
#include <array>
static_assert(sizeof(vorbis_info)==32&&sizeof(vorbis_comment)==16&&sizeof(vorbis_block)==112&&sizeof(vorbis_dsp_state)==112&&sizeof(codec_setup_info)==0xE78,"native32 constructor layouts");
static_assert(offsetof(vorbis_info,codec_setup)==28&&offsetof(vorbis_block,vd)==64&&offsetof(vorbis_block,localstore)==68&&offsetof(vorbis_block,localalloc)==76&&offsetof(vorbis_block,internal)==104,"native32 constructor fields");
static Page* allocationPage=nullptr;static bool failAllocation=false;static unsigned allocationCalls=0,memsetCalls=0;static void* blockDestination=nullptr;
static void reject(bool ok,const char* message){if(!ok){fprintf(stderr,"FAIL callback: %s\n",message);fflush(stderr);TerminateProcess(GetCurrentProcess(),4);}}
static void* __cdecl owned_calloc(size_t count,size_t bytes){reject(allocationPage&&count==1&&bytes==0xE78&&allocationCalls==0,"only audited info allocation extent");allocationCalls++;if(failAllocation)return nullptr;memset(allocationPage->data+32,0,bytes);return allocationPage->data+32;}
static void* __cdecl owned_memset(void* p,int value,size_t n){reject(p==blockDestination&&value==0&&n==112&&memsetCalls==0,"only bounded decoder block memset");memsetCalls++;return memset(p,value,n);}
static int __cdecl unproved_init_route(){fputs("FAIL: unproved native shared/encoding initialization route\n",stderr);fflush(stderr);TerminateProcess(GetCurrentProcess(),5);return 0;}
struct InitCode{
    std::vector<Page*> pages;Page constant{4};
    ~InitCode(){for(auto p:pages)delete p;}
    explicit InitCode(const wchar_t* path){
        std::ifstream f(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(f.good(),"constructor input read");auto n=f.tellg();require(n>0&&n<64*1024*1024,"constructor bounded source");std::vector<unsigned char> b(static_cast<size_t>(n));f.seekg(0);f.read(reinterpret_cast<char*>(b.data()),n);require(f.good()&&sha256(b.data(),b.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4","constructor immutable identity");
        for(const auto& s:InitSpans){require(s.raw+s.length<=b.size()&&s.length<=4096&&sha256(b.data()+s.raw,s.length)==s.hash,"complete constructor span");auto page=new Page(s.length);pages.push_back(page);memcpy(page->data,b.data()+s.raw,s.length);}
        require(pages.size()==5&&InitConstant.address==0x59E6E8&&InitConstant.length==4&&InitConstant.raw+4<=b.size()&&sha256(b.data()+InitConstant.raw,4)==InitConstant.hash,"analysis-only constant identity");memcpy(constant.data+32,b.data()+InitConstant.raw,4);float marker;memcpy(&marker,constant.data+32,4);require(marker==-9999.0f,"authored analysis marker");constant.protect(PAGE_READONLY);
        for(const auto& c:InitCalls){auto p=address(c.instruction);uint32_t old;memcpy(&old,p+c.displacement,4);require(p[0]==0xE8&&c.displacement==1&&c.instruction+5+old==c.target,"constructor direct call operand");void* target=reinterpret_cast<void*>(unproved_init_route);if(c.target==0x55CA45)target=reinterpret_cast<void*>(owned_calloc);else if(c.target==0x556A50)target=reinterpret_cast<void*>(owned_memset);uint32_t delta=static_cast<uint32_t>(reinterpret_cast<uintptr_t>(target)-reinterpret_cast<uintptr_t>(p+5));memcpy(p+1,&delta,4);}
        for(const auto& r:InitReads){auto p=address(r.instruction);uint32_t old;memcpy(&old,p+r.displacement,4);require(old==InitConstant.address&&r.address==InitConstant.address,"constructor readonly operand");void* target=constant.data+32;memcpy(p+r.displacement,&target,4);}
        for(auto p:pages){p->protect(PAGE_EXECUTE_READ);require(FlushInstructionCache(GetCurrentProcess(),p->data,p->size)!=0,"constructor code publication");}
    }
    unsigned char* address(unsigned value){for(size_t i=0;i<pages.size();i++){auto s=InitSpans[i];if(value>=s.start&&value-s.start<s.length)return pages[i]->data+value-s.start;}throw std::runtime_error("constructor target outside audited spans");}
};
static unsigned short current_cw(){unsigned short value;__asm{fnstcw value}return value;}
static unsigned independent_mode(unsigned input){if(!input)return 0;unsigned value=input-1,n=0;for(unsigned bit=0;bit<32;bit++)if(value&(1u<<bit))n=bit+1;return n;}
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable constructor source required");InitCode code(argv[1]);unsigned short cw=current_cw();unsigned mx=_mm_getcsr();size_t infoCases=0,commentCases=0,blockCases=0,modeCases=0,compared=0;
    using Info=void(__cdecl*)(vorbis_info*);using Comment=void(__cdecl*)(vorbis_comment*);using Block=int(__cdecl*)(vorbis_dsp_state*,vorbis_block*);using Mode=unsigned(__fastcall*)(unsigned);
    auto initInfo=reinterpret_cast<Info>(code.address(0x5483D0));auto initComment=reinterpret_cast<Comment>(code.address(0x548340));auto initBlock=reinterpret_cast<Block>(code.address(0x5474A0));auto mode=reinterpret_cast<Mode>(code.address(0x5542C0));
    for(unsigned pattern=0;pattern<16;pattern++){
        for(bool failure:{false,true}){Page infoPage{32},setupPage{0xE78};auto native=reinterpret_cast<vorbis_info*>(infoPage.data+32);memset(native,static_cast<int>(0xA0+pattern),32);allocationPage=&setupPage;failAllocation=failure;allocationCalls=0;initInfo(native);allocationPage=nullptr;
            require(allocationCalls==1,"native info allocator call count");vorbis_info expected;memset(&expected,0,32);expected.codec_setup=failure?nullptr:setupPage.data+32;require(memcmp(native,&expected,32)==0,"native complete info initialization model");
            if(!failure){vorbis_info candidate{};vorbis_info_init(&candidate);require(candidate.codec_setup!=nullptr,"public info allocation");auto normalized=*native;normalized.codec_setup=nullptr;auto other=candidate;other.codec_setup=nullptr;
                require(memcmp(&normalized,&other,32)==0&&memcmp(native->codec_setup,candidate.codec_setup,0xE78)==0,"native/public full info and zeroed setup bytes");vorbis_info_clear(&candidate);compared+=0xE78;}
            else for(size_t i=32;i<32+0xE78;i++)require(setupPage.data[i]==0xCC,"failed allocation writes no setup bytes");
            infoPage.guards(32,32);setupPage.guards(32,0xE78);compared+=32;infoCases++;
        }
        Page commentPage{16};auto nativeComment=reinterpret_cast<vorbis_comment*>(commentPage.data+32);memset(nativeComment,static_cast<int>(0xA0+pattern),16);initComment(nativeComment);vorbis_comment expectedComment{},publicComment;memset(&publicComment,static_cast<int>(0xA0+pattern),16);vorbis_comment_init(&publicComment);require(memcmp(nativeComment,&expectedComment,16)==0&&memcmp(nativeComment,&publicComment,16)==0,"native/public complete comment initialization");commentPage.guards(32,16);commentCases++;compared+=16;
        Page dspPage{112},blockPage{112};auto dsp=reinterpret_cast<vorbis_dsp_state*>(dspPage.data+32);memset(dsp,static_cast<int>(0xA0+pattern),112);dsp->analysisp=0;auto before=*dsp;auto nativeBlock=reinterpret_cast<vorbis_block*>(blockPage.data+32);memset(nativeBlock,static_cast<int>(0xA0+pattern),112);blockDestination=nativeBlock;memsetCalls=0;require(initBlock(dsp,nativeBlock)==0,"decoder block initialization return");blockDestination=nullptr;
        vorbis_block expectedBlock,publicBlock;memset(&expectedBlock,0,112);expectedBlock.vd=dsp;memset(&publicBlock,static_cast<int>(0xA0+pattern),112);require(vorbis_block_init(dsp,&publicBlock)==0,"public decoder block initialization");require(memsetCalls==1&&memcmp(nativeBlock,&expectedBlock,112)==0&&memcmp(nativeBlock,&publicBlock,112)==0&&memcmp(dsp,&before,112)==0,"native/public full decoder block bytes/input preservation");dspPage.guards(32,112);blockPage.guards(32,112);blockCases++;compared+=224;
    }
    std::vector<unsigned> inputs;for(unsigned i=0;i<65536;i++)inputs.push_back(i);for(unsigned bit=16;bit<32;bit++){unsigned value=1u<<bit;inputs.push_back(value-1);inputs.push_back(value);inputs.push_back(value+1);}inputs.push_back(0xFFFFFFFF);inputs.push_back(0xFFFFFFFE);inputs.push_back(0x80000000);inputs.push_back(0x7FFFFFFF);
    for(auto input:inputs){require(mode(input)==independent_mode(input),"native ceil-log2 versus independent bit scan");modeCases++;compared+=4;}
    require(current_cw()==cw&&_mm_getcsr()==mx,"non-FPU constructor profiles unchanged");code.constant.guards(32,4);
    printf("{\"status\":\"PASS_SCOPED_NATIVE_CODEC_INIT_ORACLE\",\"infoCases\":%zu,\"commentCases\":%zu,\"blockCases\":%zu,\"modeCases\":%zu,\"comparedBytes\":%zu,\"auditedInstructions\":92,\"scope\":\"Complete native info/comment/decoder-block initialization and mode bitcount on guarded owned memory versus public1.0 plus independent byte/bit models. Info allocation success and labelled callback NULL; typed owned zeroing/allocation. Shared wrapper statically audited but not executed; shared setup/encoding routes trap. No native header parse/table setup/CRT/live context/source audio/persistence/Unity/production/C3.\"}\n",infoCases,commentCases,blockCases,modeCases,compared);return 0;
}catch(const std::exception& e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}}
