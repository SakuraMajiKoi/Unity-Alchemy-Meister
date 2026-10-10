// Complete native setup-header payload parser and owner cleanup on owned data.
// Static code fragments are hash-pinned; age.exe is never loaded or executed.
#include "large440_root_helpers.h"
#include "packet404_numeric.h"
#include "packet404_code.h"
#include "staticbook_audit442.h"
#include "setup_parse_audit452.h"
#include "mapping_parse_audit458.h"
#include "setup_header_audit460.h"
#include <vorbis/codec.h>
#define class public_class460
#include "codec_internal.h"
#include "registry.h"
#include "backends.h"
#undef class

static_assert(offsetof(vorbis_func_floor,unpack)==4&&offsetof(vorbis_func_floor,free_info)==12&&offsetof(vorbis_func_residue,unpack)==4&&offsetof(vorbis_func_residue,free_info)==12&&offsetof(vorbis_func_mapping,unpack)==4&&offsetof(vorbis_func_mapping,free_info)==8,"native registry callback ABI");

extern "C" int owned_public_setup460(vorbis_info*, oggpack_buffer*);
static_assert(sizeof(codec_setup_info)==3704&&sizeof(vorbis_info)==32,"setup and outer native layouts");
static_assert(sizeof(vorbis_info_mode)==16&&sizeof(vorbis_info_floor1)==1120&&sizeof(vorbis_info_residue0)==1812&&sizeof(vorbis_info_mapping0)==3208,"nested native callback record layouts");

static std::vector<size_t> allocBytes460;
static size_t callocCalls460=0, mallocCalls460=0, memsetCalls460=0;
static std::vector<void*> nullFrees460;
static void* activeVi460=nullptr;
static bool floor0Probe460=false;
static size_t floor0FreeCalls460=0;
struct HeaderCode460;
static HeaderCode460* activeHeader460=nullptr;

static void* __cdecl calloc460(size_t n,size_t width){
    require(n>0&&width>0&&n<=1048576/width,"bounded positive native calloc extent");
    size_t bytes=n*width;auto a=add(bytes);a->zeroBeforeFree=(bytes==52||bytes==1120||bytes==1812||bytes==3208);memset(a->pointer(),0,bytes);allocBytes460.push_back(bytes);callocCalls460++;return a->pointer();
}
static void* __cdecl malloc460(size_t bytes){
    require(bytes>0&&bytes<=1048576,"bounded positive native malloc extent");auto a=add(bytes);a->zeroBeforeFree=(bytes==52||bytes==1120||bytes==1812||bytes==3208);allocBytes460.push_back(bytes);mallocCalls460++;return a->pointer();
}
static void* __cdecl memset460(void* p,int value,size_t bytes){
    require(p&&value==0&&(bytes==52||bytes==1120||bytes==1812||bytes==3208||bytes==96),"native exact supported memset size and zero value");bool found=false;
    uintptr_t at=(uintptr_t)p;for(auto& a:allocations){uintptr_t base=(uintptr_t)a->pointer();if(!a->freed&&at>=base&&at+bytes>=at&&at+bytes<=base+a->size)found=true;}
    require(found,"native memset destination range is within a live owned allocation");memsetCalls460++;return memset(p,value,bytes);
}
static void __cdecl free460(void* p){
    if(!p){nullFrees460.push_back(nullptr);return;}
    owned_free(p);
}
static void* __cdecl floor0UnpackNull460(vorbis_info* vi,oggpack_buffer* opb){
    require(floor0Probe460&&vi==activeVi460&&opb,"controlled floor0-null cleanup sentinel only");return nullptr;
}
static void __cdecl floor0Free460(vorbis_info_floor* p);
static int __cdecl forbiddenCall460(){require(false,"excluded psy or unbound callback invoked");return 0;}

struct Bits460 {
    std::vector<unsigned char> bytes;size_t bits=0;
    void put(uint32_t v,unsigned n){require(n<=32,"fixture bit width");for(unsigned i=0;i<n;i++){
        if(bits/8>=bytes.size())bytes.push_back(0);bytes[bits/8]|=(unsigned char)(((v>>i)&1u)<<(bits%8));bits++;
    }}
};
enum class Invalid460 { none, timeType, modeWindow, modeTransform, modeMapping, framing, floor0Null };
struct Fixture460 { Bits460 writer;int residueType=0;int modes=1;int objects=1;Invalid460 invalid=Invalid460::none;bool valid()const{return invalid==Invalid460::none;} };

static void staticBook460(Bits460& b,unsigned maptype){
    // One entry, one dimension, dense code length 1. Maps 1 and 2 each have
    // one quant value, independently sufficient to exercise both code paths.
    b.put(0x564342,24);b.put(1,16);b.put(1,24);b.put(0,1);b.put(0,1);b.put(0,5);
    b.put(maptype,4);if(maptype){b.put(0xE2800001,32);b.put(0x60155555,32);b.put(3,4);b.put(0,1);b.put(maptype==1?0:1,4);}
}
static void floor1Info460(Bits460& b){
    b.put(1,5);b.put(0,4); // one partition, class zero
    b.put(0,3);b.put(0,2); // class dimension one, no subclasses
    b.put(1,8); // subbook zero is encoded as ID+1 even with no subclasses
    b.put(0,2);b.put(6,4); // multiplier one, rangebits six
    b.put(1,6); // first explicit post; implicit posts are 0 and 64
}
static void residueInfo460(Bits460& b){
    b.put(17,24);b.put(257,24);b.put(3,24); // begin/end/grouping
    b.put(0,6);b.put(0,8); // one partition, phrasebook zero
    b.put(1,3);b.put(0,1);b.put(1,8); // stage zero uses book one
}
static void mappingInfo460(Bits460& b){
    b.put(0,1); // one submap
    b.put(0,1); // no coupling
    b.put(0,2); // reserved
    b.put(0,8);b.put(0,8);b.put(0,8); // time, floor and residue index zero
}
static Fixture460 fixture460(int residue,int modes,int objects=1,Invalid460 invalid=Invalid460::none){
    Fixture460 f;f.residueType=residue;f.modes=modes;f.objects=objects;f.invalid=invalid;auto& b=f.writer;
    b.put(2,8); // three books
    staticBook460(b,0);staticBook460(b,1);staticBook460(b,2);
    b.put(0,6);b.put(invalid==Invalid460::timeType?1:0,16); // one time backend
    if(invalid==Invalid460::timeType)return f;
    b.put((unsigned)(objects-1),6);
    for(int i=0;i<objects;i++){b.put(invalid==Invalid460::floor0Null?0:1,16);if(invalid==Invalid460::floor0Null)return f;floor1Info460(b);}
    b.put((unsigned)(objects-1),6);for(int i=0;i<objects;i++){b.put((unsigned)(i==0?residue:(residue+1)%3),16);residueInfo460(b);}
    b.put((unsigned)(objects-1),6);for(int i=0;i<objects;i++){b.put(0,16);mappingInfo460(b);}
    b.put((unsigned)(modes-1),6);
    for(int i=0;i<modes;i++){b.put(i&1,1);b.put(invalid==Invalid460::modeWindow?1:0,16);b.put(invalid==Invalid460::modeTransform?1:0,16);b.put(invalid==Invalid460::modeMapping?(unsigned)objects:(unsigned)(i%objects),8);}
    b.put(invalid==Invalid460::framing?0:1,1);
    return f;
}

struct HeaderCode460 {
    struct Region{unsigned start;size_t length;std::unique_ptr<Page> page;};
    RootCode root;PacketCode packet;Page registryPage{512};std::vector<Region> regions;std::vector<std::pair<unsigned,size_t>> spans;std::vector<std::pair<size_t,std::string>> spanHashes;
    vorbis_func_floor* floors=(vorbis_func_floor*)registryPage.data;
    vorbis_func_residue* residues=(vorbis_func_residue*)(registryPage.data+64);
    vorbis_func_mapping* mappings=(vorbis_func_mapping*)(registryPage.data+160);
    vorbis_func_floor** floorTable=(vorbis_func_floor**)(registryPage.data+192);
    vorbis_func_residue** residueTable=(vorbis_func_residue**)(registryPage.data+200);
    vorbis_func_mapping** mappingTable=(vorbis_func_mapping**)(registryPage.data+212);
    explicit HeaderCode460(const wchar_t* path):root(path),packet(path){
        memset(registryPage.data,0,512);
        const unsigned starts[]={0x548410,0x5483D0,0x548740,0x550D60,0x5529B0,0x552A70,0x552B80,0x551840,0x5519C0,0x554260,0x5542C0,0x554480,0x5560A0};
        const size_t lengths[]={0x175,0x32,0x2A9,0x24B,36,18,295,36,460,36,22,520,33};
        for(size_t i=0;i<sizeof(starts)/sizeof(starts[0]);i++)regions.push_back({starts[i],lengths[i],std::unique_ptr<Page>(new Page(lengths[i]))});
        std::ifstream f(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(f.good(),"immutable executable data open");auto n=f.tellg();
        require(n>0&&n<64*1024*1024,"bounded immutable executable extent");std::vector<unsigned char> image((size_t)n);f.seekg(0);f.read((char*)image.data(),n);
        require(f.good()&&sha256(image.data(),image.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4","exact immutable executable identity");
        auto addSpan=[&](unsigned start,size_t raw,size_t length,const char* hash){
            require(raw+length<=image.size()&&sha256(image.data()+raw,length)==hash,"complete frozen native span hash");
            for(auto q:spans)require(start+length<=q.first||q.first+q.second<=start,"native code spans do not overlap");
            bool copied=false;for(auto& region:regions)if(start>=region.start&&start+length<=region.start+region.length){memcpy(region.page->data+(start-region.start),image.data()+raw,length);copied=true;break;}
            require(copied,"audited function span maps to one declared logical code region");spans.push_back({start,length});spanHashes.push_back({spans.size()-1,hash});
        };
        for(auto s:HeaderSpans)addSpan(s.start,s.raw,s.length,s.hash);
        for(auto s:SetupParseSpans)addSpan(s.start,s.raw,s.length,s.hash);
        for(auto s:StaticBookSpans)addSpan(s.start,s.raw,s.length,s.hash);
        for(auto s:MappingParseSpans)addSpan(s.start,s.raw,s.length,s.hash);
        // Registry descriptors retain the verified public 1.0 ABI slot layout.
    floors[0].unpack=floor0UnpackNull460;floors[0].free_info=floor0Free460;
        floors[1].unpack=(decltype(floors[1].unpack))address(0x554480);floors[1].free_info=(decltype(floors[1].free_info))address(0x554260);
        for(int i=0;i<2;i++)floorTable[i]=&floors[i];
        for(int i=0;i<3;i++){residues[i].unpack=(decltype(residues[i].unpack))address(0x552B80);residues[i].free_info=(decltype(residues[i].free_info))address(0x5529B0);residueTable[i]=&residues[i];}
        mappings[0].unpack=(decltype(mappings[0].unpack))address(0x5519C0);mappings[0].free_info=(decltype(mappings[0].free_info))address(0x551840);mappingTable[0]=&mappings[0];
        for(auto c:HeaderCalls)patchCall(c.instruction,c.target,c.displacement);
        for(auto c:SetupParseCalls)patchCall(c.instruction,c.target,c.displacement);
        for(auto c:StaticBookCalls)patchCall(c.instruction,c.target,c.displacement);
        for(auto c:MappingParseCalls)patchCall(c.instruction,c.target,c.displacement);
        for(auto g:HeaderGlobals){auto p=address(g.instruction);uint32_t prior;memcpy(&prior,p+g.displacement,4);require(prior==g.address,"native registry global relocation source word");void* target=nullptr;
            if(g.address==0x5BFDD0)target=floorTable;else if(g.address==0x5BFDD8)target=residueTable;else if(g.address==0x5BFDE4)target=mappingTable;else require(false,"only three audited callback registries");
            uint32_t value=(uint32_t)(uintptr_t)target;memcpy(p+g.displacement,&value,4);
        }
        for(auto& h:spanHashes)h.second=sha256(address(spans[h.first].first),spans[h.first].second);
        registryPage.protect(PAGE_READONLY);
        for(auto& region:regions){region.page->protect(PAGE_EXECUTE_READ);require(FlushInstructionCache(GetCurrentProcess(),region.page->data,region.length)!=0,"private native function publication");}
    }
    unsigned char* address(unsigned va){for(auto row:spans)if(va>=row.first&&va-row.first<row.second)for(auto& region:regions)if(va>=region.start&&va-region.start<region.length)return region.page->data+(va-region.start);return nullptr;}
    void* target(unsigned va){
        if(va==0x55CA45)return (void*)calloc460;if(va==0x55C713)return (void*)malloc460;
        if(va==0x55B5EB)return (void*)free460;if(va==0x556A50)return (void*)memset460;
        if(va==0x56EA10)return (unsigned char*)packet.code+va-PacketCode::Start;
        if(va==0x548CA0||va==0x548D00||va==0x549360||va==0x549430||va==0x549450)return root.integers.address(va);
        if(va==0x548EB0)return root.math.address(va);
        if(va==0x548CC0)return root.floating.address(va);
        if(va==0x549970)return (void*)forbiddenCall460;
        auto p=address(va);if(p)return p;throw std::runtime_error("native call target outside pinned owned leaves");
    }
    void patchCall(unsigned at,unsigned to,size_t disp){auto p=address(at);require(p&&disp==1&&p[0]==0xE8,"audited direct-call instruction present");uint32_t old;memcpy(&old,p+disp,4);require(at+5+old==to,"original call target matches audit");void* dest=target(to);uint32_t rel=(uint32_t)((uintptr_t)dest-(uintptr_t)(p+5));memcpy(p+disp,&rel,4);}
    void seal(){for(auto& region:regions){DWORD old;require(VirtualProtect(region.page->data,region.length,PAGE_EXECUTE_READ,&old)!=0,"native function RX");}}
    void guards(){for(auto h:spanHashes){auto row=spans[h.first];auto p=address(row.first);require(sha256(p,row.second)==h.second,"copied native span hash remains immutable except audited relocations");}for(auto& region:regions)region.page->guards(0,region.length);}
};

static void __cdecl floor0Free460(vorbis_info_floor* p){
    require(activeHeader460!=nullptr,"active native code for floor0 free callback");
    floor0FreeCalls460++;using F=void(__cdecl*)(void*);
    ((F)activeHeader460->address(0x5560A0))(p);
}

static int nativeHeader460(HeaderCode460& code,vorbis_info* vi,oggpack_buffer* reader){
    void* entry=code.address(0x548740);int result=-999;
    __asm { push esi } __asm { push edi } __asm { mov esi,reader } __asm { push vi } __asm { mov edi,entry } __asm { call edi } __asm { add esp,4 } __asm { mov result,eax } __asm { pop edi } __asm { pop esi }
    return result;
}
static unsigned flags460(){unsigned flags;__asm { pushfd } __asm { pop eax } __asm { mov flags,eax } return flags;}
static void clearDirection460(){__asm { cld }}
static void nativeInit460(HeaderCode460& code,vorbis_info* vi){using F=void(__cdecl*)(void*);((F)code.address(0x5483D0))(vi);}
static void nativeClear460(HeaderCode460& code,vorbis_info* vi){using F=void(__cdecl*)(void*);((F)code.address(0x548410))(vi);}

static void setupPublic460(vorbis_info& vi,int channels){vorbis_info_init(&vi);vi.channels=channels;auto* ci=(codec_setup_info*)vi.codec_setup;require(ci,"public initialized setup allocation");ci->blocksizes[0]=64;ci->blocksizes[1]=256;}
static void setupNative460(HeaderCode460& code,vorbis_info* vi,int channels){memset(vi,0,sizeof(*vi));nativeInit460(code,vi);vi->channels=channels;auto* ci=(codec_setup_info*)vi->codec_setup;require(ci,"native initialized setup allocation");ci->blocksizes[0]=64;ci->blocksizes[1]=256;}
static void compareReader460(const oggpack_buffer& a,const oggpack_buffer& b){require(a.endbyte==b.endbyte&&a.endbit==b.endbit&&a.storage==b.storage&&a.ptr-a.buffer==b.ptr-b.buffer,"whole native/public payload reader cursor");}
static std::vector<size_t> allocationModel460(int objects,int modes,bool parsedThroughModes=true){
    std::vector<size_t> out{3704};for(int book=0;book<3;book++){out.push_back(52);out.push_back(4);if(book)out.push_back(4);}
    if(!parsedThroughModes)return out;
    for(int i=0;i<objects;i++)out.push_back(1120);
    for(int i=0;i<objects;i++)out.push_back(1812);
    for(int i=0;i<objects;i++)out.push_back(3208);
    for(int i=0;i<modes;i++)out.push_back(16);return out;
}
static void verifyRetirement460(int objects,int modes,bool parsedBodies){
    auto at=[](size_t i){require(i<allocations.size(),"independent retirement allocation index");return allocations[i]->pointer();};std::vector<void*> expected;
    if(parsedBodies){for(int i=0;i<modes;i++)expected.push_back(at(9+objects*3+i));for(int i=0;i<objects;i++)expected.push_back(at(9+objects*2+i));for(int i=0;i<objects;i++)expected.push_back(at(9+i));for(int i=0;i<objects;i++)expected.push_back(at(9+objects+i));}
    for(size_t i:{2u,1u,5u,4u,3u,8u,7u,6u,0u})expected.push_back(at(i));
    require(freeOrder==expected,"independent complete/partial retirement allocation-index order");
    require(mallocCalls460==5&&callocCalls460==4+(parsedBodies?objects*3+modes:0),"independent calloc/malloc call counts");
    require(memsetCalls460==3+(parsedBodies?objects*4:0)&&zeroCalls==3,"independent parser and destructor zero callback counts");
}
static void requireAllNativeFreed460(){for(auto& a:allocations)require(a->freed,"every native setup allocation released exactly once");}
static void normalizeSetup460(codec_setup_info& ci){
    memset(ci.mode_param,0,sizeof(ci.mode_param));memset(ci.map_param,0,sizeof(ci.map_param));memset(ci.floor_param,0,sizeof(ci.floor_param));
    memset(ci.residue_param,0,sizeof(ci.residue_param));memset(ci.book_param,0,sizeof(ci.book_param));ci.fullbooks=nullptr;memset(ci.psy_param,0,sizeof(ci.psy_param));
}
static void compareSetup460(const codec_setup_info& n,const codec_setup_info& p,const Fixture460& f){
    int objects=f.objects;
    codec_setup_info a=n,b=p;normalizeSetup460(a);normalizeSetup460(b);require(memcmp(&a,&b,sizeof(a))==0,"complete normalized 3704-byte setup object");
    require(n.modes>=1&&n.modes<=64&&n.maps==objects&&n.floors==objects&&n.residues==objects&&n.books==3&&n.psys==0,"complete fixture count contract");
    for(int i=0;i<n.modes;i++){auto* mode=n.mode_param[i];require(mode&&mode->blockflag==(i&1)&&mode->windowtype==0&&mode->transformtype==0&&mode->mapping==i%objects,"independent mode field model");}
    for(int i=0;i<objects;i++)require(n.floor_type[i]==1&&n.map_type[i]==0&&n.residue_type[i]==(i==0?f.residueType:(f.residueType+1)%3),"independent registry tag model");
    for(int i=0;i<n.modes;i++)require(n.mode_param[i]&&p.mode_param[i]&&memcmp(n.mode_param[i],p.mode_param[i],sizeof(vorbis_info_mode))==0,"complete nested mode record");
    for(int i=0;i<objects;i++){
        require(n.map_param[i]&&p.map_param[i]&&memcmp(n.map_param[i],p.map_param[i],sizeof(vorbis_info_mapping0))==0,"complete nested mapping object");
        require(n.floor_param[i]&&p.floor_param[i]&&memcmp(n.floor_param[i],p.floor_param[i],sizeof(vorbis_info_floor1))==0,"complete nested floor1 object");
        require(n.residue_param[i]&&p.residue_param[i]&&memcmp(n.residue_param[i],p.residue_param[i],sizeof(vorbis_info_residue0))==0,"complete inline nested residue object");
    }
    for(int i=0;i<3;i++){auto* x=n.book_param[i];auto* y=p.book_param[i];require(x&&y,"all three owned static book records");static_codebook ax=*x,ay=*y;ax.lengthlist=ay.lengthlist=nullptr;ax.quantlist=ay.quantlist=nullptr;require(memcmp(&ax,&ay,sizeof(ax))==0,"normalized staticbook record");require(x->dim==1&&x->entries==1&&x->maptype==i&&x->allocedp==1,"independent staticbook scalar model");require(x->lengthlist&&y->lengthlist&&x->lengthlist[0]==1&&y->lengthlist[0]==1,"native/public independently owned book lengths");if(i)require(x->quantlist&&y->quantlist&&x->quantlist[0]==(i==1?0:1)&&y->quantlist[0]==x->quantlist[0],"native/public independently owned quant values");else require(x->quantlist==nullptr&&y->quantlist==nullptr,"maptype zero owns no quantlist");require(x->lengthlist!=y->lengthlist,"native/public length arrays separately owned");if(i)require(x->quantlist!=y->quantlist,"native/public quant arrays separately owned");}
    auto* map=(vorbis_info_mapping0*)n.map_param[0];require(map->submaps==1&&map->chmuxlist[0]==0&&map->floorsubmap[0]==0&&map->residuesubmap[0]==0,"independent mapping0 fields");
    auto* floor=(vorbis_info_floor1*)n.floor_param[0];require(floor->partitions==1&&floor->partitionclass[0]==0&&floor->class_dim[0]==1&&floor->class_subs[0]==0&&floor->class_subbook[0][0]==0&&floor->mult==1&&floor->postlist[0]==0&&floor->postlist[1]==64&&floor->postlist[2]==1,"independent floor1 fields");
    auto* residue=(vorbis_info_residue0*)n.residue_param[0];require(residue->begin==17&&residue->end==257&&residue->grouping==4&&residue->partitions==1&&residue->groupbook==0&&residue->secondstages[0]==1&&residue->booklist[0]==1,"independent residue fields");
}
static size_t appendComparableState460(const codec_setup_info& n,std::vector<unsigned char>& transcript){
    size_t bytes=sizeof(codec_setup_info);codec_setup_info root=n;normalizeSetup460(root);auto add=[&](const void* p,size_t len){auto* b=(const unsigned char*)p;transcript.insert(transcript.end(),b,b+len);};add(&root,sizeof(root));
    for(int i=0;i<n.modes;i++){add(n.mode_param[i],sizeof(vorbis_info_mode));bytes+=sizeof(vorbis_info_mode);}
    for(int i=0;i<n.maps;i++){add(n.map_param[i],sizeof(vorbis_info_mapping0));bytes+=sizeof(vorbis_info_mapping0);}
    for(int i=0;i<n.floors;i++){add(n.floor_param[i],sizeof(vorbis_info_floor1));bytes+=sizeof(vorbis_info_floor1);}
    for(int i=0;i<n.residues;i++){add(n.residue_param[i],sizeof(vorbis_info_residue0));bytes+=sizeof(vorbis_info_residue0);}
    for(int i=0;i<n.books;i++){auto b=*n.book_param[i];b.lengthlist=b.quantlist=nullptr;add(&b,sizeof(b));add(n.book_param[i]->lengthlist,4);bytes+=sizeof(b)+4;if(b.maptype){add(n.book_param[i]->quantlist,4);bytes+=4;}}
    return bytes;
}
int wmain(int argc,wchar_t** argv){
    SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);
    try{
        require(argc==2,"immutable original age.exe path required");HeaderCode460 code(argv[1]);
        const Fixture460 fixtures[]={fixture460(0,1,1),fixture460(0,2,2),fixture460(1,1,1),fixture460(1,2,2),fixture460(2,1,1),fixture460(2,2,2),
            fixture460(0,1,1,Invalid460::timeType),fixture460(0,1,1,Invalid460::modeWindow),fixture460(0,1,1,Invalid460::modeTransform),fixture460(0,1,1,Invalid460::modeMapping),fixture460(0,1,1,Invalid460::framing)};
        size_t cases=0,complete=0,invalid=0,leafChecks=0,compared=0;std::vector<unsigned char> transcript;
        for(int precision:{24,53}){Profile436 profile(precision);code.root.math.initialize(0,0,1);
            for(const auto& f:fixtures){reset();allocBytes460.clear();nullFrees460.clear();callocCalls460=mallocCalls460=memsetCalls460=0;floor0Probe460=false;
                Page ownerPage{sizeof(vorbis_info)};memset(ownerPage.data+32,0,sizeof(vorbis_info));auto* nvi=(vorbis_info*)(ownerPage.data+32);setupNative460(code,nvi,2);
                Page pubPage{sizeof(vorbis_info)};memset(pubPage.data+32,0,sizeof(vorbis_info));auto* pvi=(vorbis_info*)(pubPage.data+32);setupPublic460(*pvi,2);
                auto* nci=(codec_setup_info*)nvi->codec_setup;auto* pci=(codec_setup_info*)pvi->codec_setup;
                OwnedBookBuffer inputPage(f.writer.bytes.size()+128);memset(inputPage.data,0,f.writer.bytes.size()+128);memcpy(inputPage.data,f.writer.bytes.data(),f.writer.bytes.size());auto inputHash=sha256(inputPage.data,f.writer.bytes.size());inputPage.protect(PAGE_READONLY);
                oggpack_buffer nr{},pr{};oggpack_readinit(&nr,inputPage.data,(long)f.writer.bytes.size());oggpack_readinit(&pr,inputPage.data,(long)f.writer.bytes.size());
                clearDirection460();activeHeader460=&code;activeVi460=nvi;int rc=nativeHeader460(code,nvi,&nr);require((flags460()&0x400)==0,"native payload parser returns with DF clear");int rp=owned_public_setup460(pvi,&pr);activeVi460=nullptr;
                require(rc==rp,"exact native/public setup payload return code");compareReader460(nr,pr);
                if(rc==0){require(f.valid(),"only complete valid setup payload succeeds");require(nci->blocksizes[0]==64&&nci->blocksizes[1]==256,"initialized native block-size prefix retained");compareSetup460(*nci,*pci,f);
                    require(nvi->channels==pvi->channels&&nvi->version==pvi->version&&nvi->rate==pvi->rate&&nvi->bitrate_upper==pvi->bitrate_upper&&nvi->bitrate_nominal==pvi->bitrate_nominal&&nvi->bitrate_lower==pvi->bitrate_lower,"native/public info scalar state");
                    compared+=appendComparableState460(*nci,transcript)*2;complete++;
                    // Native and public nested roots are checked field-for-field above; cleanup topology is captured before native release.
                    std::vector<void*> expected;for(int i=0;i<nci->modes;i++)expected.push_back(nci->mode_param[i]);for(int i=0;i<nci->maps;i++)expected.push_back(nci->map_param[i]);for(int i=0;i<nci->floors;i++)expected.push_back(nci->floor_param[i]);for(int i=0;i<nci->residues;i++)expected.push_back(nci->residue_param[i]);
                    for(int i=0;i<nci->books;i++){auto* b=nci->book_param[i];if(b->quantlist)expected.push_back(b->quantlist);if(b->lengthlist)expected.push_back(b->lengthlist);expected.push_back(b);}expected.push_back(nci);
                    clearDirection460();nativeClear460(code,nvi);require((flags460()&0x400)==0,"native owner cleanup returns with DF clear");require(freeOrder==expected,"native exact modes/maps/floors/residues/book quant-length-record/setup free order");require(allocBytes460==allocationModel460(f.objects,f.modes),"exact native allocation size and order model");require(callocCalls460+mallocCalls460==allocBytes460.size()&&nullFrees460.empty(),"all native allocator calls accounted without unexpected NULL free");verifyRetirement460(f.objects,f.modes,true);requireAllNativeFreed460();
                    vorbis_info_clear(pvi);require(!nvi->codec_setup,"native cleanup clears all eight outer owner dwords");for(size_t i=0;i<sizeof(*nvi);i++)require(((unsigned char*)nvi)[i]==0,"native cleanup complete outer owner clear");
                }else{require(!f.valid()&&rc==-133,"only controlled complete invalid payload fails natively");require(!nvi->codec_setup,"native parse failure performs owner cleanup");for(size_t i=0;i<sizeof(*nvi);i++)require(((unsigned char*)nvi)[i]==0,"native partial cleanup zeroes outer owner");
                    bool throughModes=f.invalid!=Invalid460::timeType;require(allocBytes460==allocationModel460(f.objects,throughModes?1:0,throughModes),"exact native partial allocation prefix at controlled failure point");require(callocCalls460+mallocCalls460==allocBytes460.size()&&nullFrees460.empty(),"all partial native allocator calls accounted without unexpected NULL free");verifyRetirement460(f.objects,throughModes?1:0,throughModes);requireAllNativeFreed460();vorbis_info_clear(pvi);invalid++;}
                require(sha256(inputPage.data,f.writer.bytes.size())==inputHash,"immutable fixture input unchanged");require(cw436()==profile.cw&&(_mm_getcsr()&~0x3Fu)==0x1F80,"native/public x87 24/53 and MXCSR control state");ownerPage.guards(32,sizeof(vorbis_info));pubPage.guards(32,sizeof(vorbis_info));inputPage.guards(0,f.writer.bytes.size()+128);code.root.math.guards();cases++;
            }
        }
        // Trigger floor type zero with an explicit failing unpack sentinel. Cleanup
        // must route NULL through the copied native floor0 free_info leaf 005560A0.
        for(int precision:{24,53}){Profile436 profile(precision);reset();floor0Probe460=true;allocBytes460.clear();nullFrees460.clear();callocCalls460=mallocCalls460=memsetCalls460=0;floor0FreeCalls460=0;Page owner{sizeof(vorbis_info)};memset(owner.data+32,0,sizeof(vorbis_info));auto* vi=(vorbis_info*)(owner.data+32);setupNative460(code,vi,2);
            auto f0=fixture460(0,1,1,Invalid460::floor0Null);OwnedBookBuffer in(f0.writer.bytes.size()+128);memset(in.data,0,f0.writer.bytes.size()+128);memcpy(in.data,f0.writer.bytes.data(),f0.writer.bytes.size());in.protect(PAGE_READONLY);oggpack_buffer r{};oggpack_readinit(&r,in.data,(long)f0.writer.bytes.size());clearDirection460();activeHeader460=&code;activeVi460=vi;int rc=nativeHeader460(code,vi,&r);activeVi460=nullptr;
            require(rc==-133&&!vi->codec_setup,"floor0 callback-null path fails through normal native cleanup");require(nullFrees460.empty()&&floor0FreeCalls460==1,"native floor0 free_info leaf is called with NULL once");require(allocBytes460==allocationModel460(1,0,false),"exact floor0 NULL partial allocation prefix");verifyRetirement460(1,0,false);requireAllNativeFreed460();for(size_t i=0;i<sizeof(*vi);i++)require(((unsigned char*)vi)[i]==0,"floor0 null cleanup resets owner");floor0Probe460=false;owner.guards(32,sizeof(vorbis_info));in.guards(0,f0.writer.bytes.size()+128);require(cw436()==profile.cw&&(_mm_getcsr()&~0x3Fu)==0x1F80,"floor0 cleanup preserves FPU controls");cases++;leafChecks++;
        }
        require(complete==12&&invalid==10&&leafChecks==2&&cases==24,"exact fixture/profile and separate leaf-check totals");code.guards();reset();
        printf("{\"status\":\"PASS_SCOPED_NATIVE_SETUP_HEADER_ORACLE\",\"cases\":%zu,\"completeValid\":%zu,\"controlledInvalid\":%zu,\"floor0NullLeafChecks\":%zu,\"comparedBytes\":%zu,\"outputSha256\":\"%s\",\"scope\":\"Full native setup payload and init/cleanup; independently packed graphs cover modes/maps/floors/residues counts 1 and 2, three staticbook maptypes, and residue types 0/1/2. Five controlled header failures: time type1, mode window1, mode transform1, out-of-range mapping, framing0. Separate floor0 unpack-NULL cleanup leaf protocol check; no valid non-NULL floor0 parse. x87 precision24/53, normalized setup state, nested objects/cursors, allocator sizes, exact allocator/zero/free order, immutable inputs and guards. Whole outer header dispatcher/shared DSP/full floor0/allocator failure/unsafe malformed EOF/live context/audio/persistence/Unity/production/C3 excluded. Full DSP, live audio, production, Unity and C3 excluded.\"}\n",cases,complete,invalid,leafChecks,compared,sha256(transcript.data(),transcript.size()).c_str());return 0;
    }catch(const std::exception& e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}
}
