#define NOMINMAX
#include "packet404_helpers.h"
#include "arena_audit413.h"
extern "C" void* owned_public_arena_allocate(vorbis_block*,long);
extern "C" void owned_public_arena_retire(vorbis_block*);
struct ArenaRecord { unsigned char* raw;size_t size;bool alive;void* pointer()const{return raw+Guard;} };
struct ArenaEvent { unsigned kind,id,size,result;bool operator==(const ArenaEvent& other)const{return kind==other.kind&&id==other.id&&size==other.size&&result==other.result;} };
struct ArenaContext {
    std::vector<ArenaRecord> records;std::vector<ArenaEvent> events;
    ~ArenaContext(){for(auto& r:records)free(r.raw);}
    unsigned id(void* pointer,bool alive=true)const{if(!pointer)return 0;for(size_t i=0;i<records.size();i++)if(records[i].pointer()==pointer){require(!alive||records[i].alive,"only logically live arena pointer");return (unsigned)i+1;}throw std::runtime_error("only owned arena pointers");}
    void* create(size_t size){require(size<=65536&&records.size()<128,"bounded successful owned arena allocation");size_t payload=(std::max)(size,(size_t)1);auto* raw=(unsigned char*)malloc(payload+Guard*2);require(raw!=nullptr,"owned arena allocation succeeds");memset(raw,0xa5,payload+Guard*2);memset(raw+Guard,0xcc,payload);require(((uintptr_t)(raw+Guard)&7)==0,"owned allocation8byte alignment");records.push_back({raw,size,true});return raw+Guard;}
    void* allocate(size_t size){void* p=create(size);events.push_back({1,0,(unsigned)size,id(p)});return p;}
    void release(void* p){unsigned index=id(p);require(index>0,"non-null owned arena free");events.push_back({2,index,(unsigned)records[index-1].size,0});records[index-1].alive=false;}
    void* resize(void* p,size_t size){unsigned old=id(p);require(old>0,"owned non-null arena realloc");void* result=create(size);memcpy(result,p,(std::min)(size,records[old-1].size));records[old-1].alive=false;events.push_back({3,old,(unsigned)size,id(result)});return result;}
    std::pair<unsigned,unsigned> address(void* p)const{if(!p)return {0,0};uintptr_t value=(uintptr_t)p;for(size_t i=0;i<records.size();i++){auto& r=records[i];uintptr_t start=(uintptr_t)r.pointer();if(r.alive&&value>=start&&value<=start+r.size)return {(unsigned)i+1,(unsigned)(value-start)};}throw std::runtime_error("owned active arena returned extent");}
    void guards()const{for(auto& r:records){size_t length=(std::max)(r.size,(size_t)1);for(int i=0;i<Guard;i++)require(r.raw[i]==0xa5&&r.raw[Guard+length+i]==0xa5,"arena allocation canary");}}
};
static ArenaContext* ActiveArena=nullptr;
extern "C" void* owned_arena_malloc(size_t size){require(ActiveArena!=nullptr,"known owned allocation context");return ActiveArena->allocate(size);}
extern "C" void owned_arena_free(void* p){require(ActiveArena!=nullptr,"known owned free context");ActiveArena->release(p);}
extern "C" void* owned_arena_realloc(void* p,size_t size){require(ActiveArena!=nullptr,"known owned realloc context");return ActiveArena->resize(p,size);}
struct ArenaCode {
    void* code=nullptr;static constexpr unsigned Start=0x5474f0;static constexpr size_t Length=0x5475c3-Start;
    ~ArenaCode(){if(code)VirtualFree(code,0,MEM_RELEASE);}
    explicit ArenaCode(const wchar_t* path){
        std::ifstream file(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(file.good(),"immutable original read");auto size=file.tellg();require(size>0&&size<64*1024*1024,"bounded original file");std::vector<unsigned char> bytes((size_t)size);file.seekg(0);file.read(reinterpret_cast<char*>(bytes.data()),size);require(file.good()&&sha256(bytes.data(),bytes.size())==OriginalHash,"whole original identity");
        for(const auto& s:ArenaSpans)require(s.start>=Start&&s.start-Start+s.length<=Length&&s.raw+s.length<=bytes.size()&&sha256(bytes.data()+s.raw,s.length)==s.hash,"complete arena fragment identity");
        code=VirtualAlloc(nullptr,Length,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);require(code!=nullptr,"owned arena code allocation");
        try{memset(code,0xcc,Length);for(const auto& s:ArenaSpans)memcpy((char*)code+s.start-Start,bytes.data()+s.raw,s.length);
            for(const auto& c:ArenaCalls){size_t offset=c.instruction-Start+c.displacement;require(offset+4<=Length,"arena call bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);require((uint32_t)(c.instruction+c.displacement+4+prior)==c.target,"original arena dependency operand");
                uintptr_t target=c.target==0x55c713?(uintptr_t)&owned_arena_malloc:c.target==0x55b5eb?(uintptr_t)&owned_arena_free:c.target==0x55c998?(uintptr_t)&owned_arena_realloc:0;require(target!=0,"only owned allocator callbacks");uint32_t replacement=(uint32_t)(target-((uintptr_t)code+offset+4));memcpy((char*)code+offset,&replacement,4);
            }DWORD previous;require(VirtualProtect(code,Length,PAGE_EXECUTE_READ,&previous)&&FlushInstructionCache(GetCurrentProcess(),code,Length),"owned audited arena RX");
        }catch(...){VirtualFree(code,0,MEM_RELEASE);code=nullptr;throw;}
    }
    void* allocate(vorbis_block* block,long size){require(size>=0&&size<=4096,"bounded native arena request");using F=void*(__cdecl*)(vorbis_block*,long);return ((F)code)(block,size);}
    void retire(vorbis_block* block){using F=void(__cdecl*)(vorbis_block*);((F)((char*)code+0x547560-Start))(block);}
};
static void* independent_allocate(vorbis_block* block,long bytes){
    long aligned=((bytes+7)/8)*8;
    if(block->localalloc-block->localtop<aligned){
        if(block->localstore){auto* link=(alloc_chain*)owned_arena_malloc(sizeof(alloc_chain));link->ptr=block->localstore;link->next=block->reap;block->reap=link;block->totaluse+=block->localtop;}
        block->localalloc=aligned;block->localstore=owned_arena_malloc(aligned);block->localtop=0;
    }
    void* result=(void*)((uintptr_t)block->localstore+block->localtop);block->localtop+=aligned;return result;
}
static void independent_retire(vorbis_block* block){
    auto* link=block->reap;while(link){auto* next=link->next;owned_arena_free(link->ptr);memset(link,0,sizeof(*link));owned_arena_free(link);link=next;}
    if(block->totaluse){block->localstore=owned_arena_realloc(block->localstore,block->localalloc+block->totaluse);block->localalloc+=block->totaluse;block->totaluse=0;}
    block->localtop=0;block->reap=nullptr;
}
struct ArenaState {
    alignas(8) std::array<unsigned char,sizeof(vorbis_block)+Guard*2> bytes;
    vorbis_block* block(){return (vorbis_block*)(bytes.data()+Guard);}
    ArenaState(ArenaContext& context,int capacity,int top){bytes.fill(0xa5);memset(bytes.data()+Guard,0xcd,sizeof(vorbis_block));auto* b=block();b->localstore=capacity?context.allocate(capacity):nullptr;b->localtop=top;b->localalloc=capacity;b->totaluse=0;b->reap=nullptr;}
    void validate(ArenaContext& context){auto* b=block();require(b->localtop>=0&&b->localtop<=b->localalloc&&b->localalloc<=65536&&b->totaluse>=0&&b->totaluse<=65536,"bounded known arena counters");if(b->localstore)require(context.records[context.id(b->localstore)-1].size==(size_t)b->localalloc,"arena current allocation capacity");else require(b->localtop==0&&b->localalloc==0,"known empty arena");
        std::vector<unsigned> seen;for(auto* link=b->reap;link;link=link->next){unsigned id=context.id(link);require(context.records[id-1].size==8&&std::find(seen.begin(),seen.end(),id)==seen.end(),"owned acyclic8byte arena links");seen.push_back(id);require(seen.size()<=128,"bounded arena chain");require(context.id(link->ptr)>0,"owned retained arena store");}
        context.guards();for(int i=0;i<Guard;i++)require(bytes[i]==0xa5&&bytes[Guard+sizeof(vorbis_block)+i]==0xa5,"arena state canary");
    }
    std::array<unsigned char,sizeof(vorbis_block)+Guard*2> normalized(ArenaContext& context){auto result=bytes;unsigned local=context.id(block()->localstore),reap=context.id(block()->reap);memcpy(result.data()+Guard+68,&local,4);memcpy(result.data()+Guard+84,&reap,4);return result;}
};
static size_t compare_context(ArenaState& a,ArenaContext& ac,ArenaState& b,ArenaContext& bc){
    a.validate(ac);b.validate(bc);require(a.normalized(ac)==b.normalized(bc),"complete normalized guarded arena state");require(ac.events==bc.events&&ac.records.size()==bc.records.size(),"exact arena allocator callbacks/order/sizes/pointer epochs");size_t compared=sizeof(a.bytes);
    std::vector<unsigned> links;for(auto* link=a.block()->reap;link;link=link->next)links.push_back(ac.id(link));
    for(size_t i=0;i<ac.records.size();i++){auto& x=ac.records[i];auto& y=bc.records[i];require(x.size==y.size&&x.alive==y.alive,"arena allocation identity/lifetime");
        if(std::find(links.begin(),links.end(),(unsigned)i+1)!=links.end()){auto* ax=(alloc_chain*)x.pointer();auto* by=(alloc_chain*)y.pointer();require(ac.id(ax->ptr)==bc.id(by->ptr)&&ac.id(ax->next)==bc.id(by->next),"normalized retained store/next pointers");}
        else require(memcmp(x.pointer(),y.pointer(),(std::max)(x.size,(size_t)1))==0,"all owned arena payloads including logically retired storage");
        compared+=(std::max)(x.size,(size_t)1)+Guard*2;
    }return compared;
}
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable original path required");static_assert(offsetof(vorbis_block,localstore)==68&&offsetof(vorbis_block,localtop)==72&&offsetof(vorbis_block,localalloc)==76&&offsetof(vorbis_block,totaluse)==80&&offsetof(vorbis_block,reap)==84&&sizeof(alloc_chain)==8,"native arena field/link ABI");ArenaCode code(argv[1]);unsigned short caller=word();int allocations=0,retirements=0;size_t compared=0;
    const int requests[4][8]={{0,1,7,8,9,15,16,17},{63,64,65,0,8,255,256,257},{4096,1,4095,0,16,4096,0,8},{1,1,1,1,1,1,1,1}};
    for(int capacity:{0,8,64,256})for(int position:{0,1,2})for(auto& sequence:requests){
        ArenaContext ac,bc,cc;int top=position==0?0:position==1?capacity/2:capacity;ArenaState a(ac,capacity,top),b(bc,capacity,top),c(cc,capacity,top);
        for(int cycle=0;cycle<2;cycle++){
            for(int request:sequence){a.validate(ac);b.validate(bc);c.validate(cc);ActiveArena=&ac;void* ap=code.allocate(a.block(),request);ActiveArena=&bc;void* bp=owned_public_arena_allocate(b.block(),request);ActiveArena=&cc;void* cp=independent_allocate(c.block(),request);ActiveArena=nullptr;
                require(ac.address(ap)==bc.address(bp)&&ac.address(ap)==cc.address(cp),"normalized returned arena offset/identity");
                for(auto pair:{std::make_pair(&ac,ap),std::make_pair(&bc,bp),std::make_pair(&cc,cp)}){auto extent=pair.first->address(pair.second);if(request)require(extent.first>0&&extent.second<=pair.first->records[extent.first-1].size&&(size_t)request<=pair.first->records[extent.first-1].size-extent.second,"complete returned arena write extent");}
                if(request){for(int i=0;i<request;i++){unsigned char value=(unsigned char)((allocations*13+i*7)&255);((unsigned char*)ap)[i]=value;((unsigned char*)bp)[i]=value;((unsigned char*)cp)[i]=value;}}
                compared+=compare_context(a,ac,b,bc);compare_context(a,ac,c,cc);compared+=8;allocations++;
            }
            ActiveArena=&ac;code.retire(a.block());ActiveArena=&bc;owned_public_arena_retire(b.block());ActiveArena=&cc;independent_retire(c.block());ActiveArena=nullptr;
            compared+=compare_context(a,ac,b,bc);compare_context(a,ac,c,cc);require(a.block()->localtop==0&&a.block()->totaluse==0&&a.block()->reap==nullptr,"complete arena ripcord counters");retirements++;
            require(word()==caller&&(__readeflags()&0x400)==0,"arena caller integer context unchanged");
        }
    }
    require(allocations==768&&retirements==96,"complete arena matrix");printf("{\"status\":\"PASS_SCOPED_BLOCK_ARENA_ORACLE\",\"allocationCases\":%d,\"retirementCases\":%d,\"comparedBytes\":%zu,\"auditedInstructions\":84,\"scope\":\"Only block allocation/ripcord with owned successful bounded callbacks, deferred physical frees/logical lifetimes and known fixture fill. Normalized state/payload/chain/return/order matches public and independent model. No original heap failure/live block init/full PCM/audio/Unity/production/C3.\"}\n",allocations,retirements,compared);return 0;
}catch(const std::exception& error){fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}

