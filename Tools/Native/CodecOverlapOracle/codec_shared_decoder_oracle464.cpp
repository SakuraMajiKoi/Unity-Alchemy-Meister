// Actual shared decode root and complete populated graph retirement.
#include <cstddef>
extern "C" {
#include "mdct.h"
}
static void* allocate463(bool,size_t,size_t);
static void* zeroRecord464(void*,int,size_t);
static void sortBook464(void*,size_t,size_t,int(__cdecl*)(const void*,const void*));
#include "header460_helpers.h"
#include "decoder_clear_audit462.h"
#include "shared_init_audit464.h"
extern "C" {
#include "smallft.h"
#include "bitrate.h"
#include "window.h"
}
#include <cmath>
static const char* OriginalHash="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4";
#include "trig_audit393.h"
#include "trig463_helpers.h"
struct Allocation464{bool zero;size_t count,width;void*p;};
static std::vector<Allocation464>journal464;
static void* allocate463(bool zero,size_t count,size_t width){
    reject(count&&width&&count<=1048576/width,"shared bounded positive allocation");
    void*p=add(count*width)->pointer();journal464.push_back({zero,count,width,p});
    // Defined allocator poison is fixture provenance; native malloc remains unknown.
    memset(p,zero?0:0xA7,count*width);return p;
}
static void* zeroRecord464(void*p,int value,size_t n){
    reject(value==0&&(n==44||n==52||n==1312),"shared typed record zero size");bool found=false;
    for(auto&a:allocations){uintptr_t at=(uintptr_t)p,base=(uintptr_t)a->pointer();
        bool typed=n==44?(a->size==44&&at==base)||(a->size==132&&(at-base)%44==0):a->size==n&&at==base;
        if(!a->freed&&typed&&at>=base&&at+n<=base+a->size)found=true;}
    reject(found,"typed record belongs to live arena range");return memset(p,value,n);
}
static void sortBook464(void*p,size_t count,size_t width,int(__cdecl*compare)(const void*,const void*)){
    reject(count==1&&width==4&&(void*)compare==rootComparator,"fixture exact book sort ABI/comparator/count");
    MEMORY_BASIC_INFORMATION target{},caller{};unsigned marker=0;
    reject(VirtualQuery(p,&target,sizeof(target))==sizeof(target)&&VirtualQuery(&marker,&caller,sizeof(caller))==sizeof(caller)&&target.AllocationBase==caller.AllocationBase&&target.Protect==PAGE_READWRITE&&(uintptr_t)p+4<=(uintptr_t)target.BaseAddress+target.RegionSize,"book sort within owned committed stack");
    reject(*(void**)p==outputAllocation&&owned_word(*(void**)p),"book sort points to actual canonical allocation");qsort(p,count,width,compare);
}
namespace Mdct464 {
#include "mdct_audit398.h"
#include "mdct463_helpers.h"
}
namespace Window464 {
#include "window_audit396.h"
#include "window463_helpers.h"
}
#include "public_floor446_layout.h"
#include "floor_lookup_audit446.h"
#include "floor464_helpers.h"
#include "public_residue448_layout.h"
#include "residue_lookup_audit448.h"
#include "residue464_helpers.h"
#include "clear462_helpers.h"

static Mdct464::MdctConstructionCode*math464=nullptr;
static Window464::WindowConstructionCode*window464=nullptr;
static FloorCode446*floor464=nullptr;static ResidueCode448*residue464=nullptr;
static size_t mdctCalls464=0,windowCalls464=0,floorCalls464=0,residueCalls464=0;
static void __cdecl mdctInit464(mdct_lookup*p,int n){
    reject(n==(mdctCalls464==0?256:2048)&&mdctCalls464<2,"shared ordered MDCT sizes");mdctCalls464++;
    Mdct464::activeN=n;Mdct464::activeBitrev=nullptr;Mdct464::activeCoefficients=nullptr;
    Mdct464::allocationCalls=Mdct464::logCalls=Mdct464::floorCalls=Mdct464::truncCalls=Mdct464::cosCalls=Mdct464::sinCalls=0;
    ((void(__cdecl*)(mdct_lookup*,int))math464->entry(0x54FB10))(p,n);
    reject(Mdct464::allocationCalls==2&&Mdct464::logCalls==2&&Mdct464::floorCalls==1&&Mdct464::truncCalls==1&&Mdct464::cosCalls==5*n/8&&Mdct464::sinCalls==5*n/8,"shared actual MDCT callback counts");
}
static float* __cdecl windowInit464(int type,int n){
    reject(type==0&&n==(windowCalls464==0?128:1024)&&windowCalls464<2,"shared ordered native windows");windowCalls464++;
    Window464::activeLeft=n;Window464::activeWindow=nullptr;Window464::allocationCalls=Window464::freeCalls=Window464::sineCalls=0;
    float*p=window464->entry()(type,n);reject(p&&Window464::allocationCalls==1&&Window464::freeCalls==0&&Window464::sineCalls==2*n,"shared window callback counts");return p;
}
static void* __cdecl floorInit464(vorbis_dsp_state*vd,void*info){
    source446=(vorbis_info_floor1*)info;posts446=2;
    for(int i=0;i<source446->partitions;i++)posts446+=source446->class_dim[source446->partitionclass[i]];
    sorts446=zeroes446=frees446=allocations446=0;floorCalls464++;
    return ((void*(__cdecl*)(void*,void*))floor464->look.data)(vd,info);
}
static void* __cdecl residueInit464(vorbis_dsp_state*vd,void*info){
    residueCalls464++;return ((void*(__cdecl*)(void*,void*))residue464->look.data)(vd,info);
}
static void* __cdecl sharedMalloc464(size_t n){return allocate463(false,n,1);}
static void* __cdecl sharedCalloc464(size_t n,size_t w){return allocate463(true,n,w);}

struct SharedCode464{
    HeaderCode460&header;Page root{0x3A0},wrapper{44},registry{256};std::string rootHash,wrapperHash,registryHash;
    unsigned char*address(unsigned v){if(v>=0x547630&&v<0x5479D0)return root.data+v-0x547630;if(v>=0x547C10&&v<0x547C3C)return wrapper.data+v-0x547C10;throw std::runtime_error("shared address outside audited extent");}
    explicit SharedCode464(const wchar_t*path,HeaderCode460&h):header(h){
        std::ifstream f(std::filesystem::path(path),std::ios::binary|std::ios::ate);auto n=f.tellg();require(n>0&&n<64*1024*1024,"shared immutable image extent");std::vector<unsigned char>b((size_t)n);f.seekg(0);f.read((char*)b.data(),n);require(f.good()&&sha256(b.data(),b.size())==OriginalHash,"shared original image identity");
        memset(root.data,0xCC,0x3A0);for(auto s:SharedSpans464){require(s.raw+s.length<=b.size()&&sha256(b.data()+s.raw,s.length)==s.hash,"shared full fragment identity");memcpy(address(s.start),b.data()+s.raw,s.length);}
        memset(registry.data,0,256);
        for(unsigned i=0;i<5;i++){void*desc=registry.data+32+i*32;memcpy(registry.data+i*4,&desc,4);void*callback=i==0?(void*)unsupported462:i==1?(void*)floorInit464:(void*)residueInit464;memcpy((unsigned char*)desc+8,&callback,4);}
        for(auto g:SharedGlobals464){auto p=address(g.instruction);unsigned old;memcpy(&old,p+g.displacement,4);require(old==g.address&&(old==0x5BFDD0||old==0x5BFDD8),"shared exact floor/residue table relocation");void*t=registry.data+(old==0x5BFDD0?0:8);memcpy(p+g.displacement,&t,4);}
        for(auto c:SharedCalls464){auto p=address(c.instruction);unsigned old;memcpy(&old,p+c.displacement,4);require(c.displacement==1&&p[0]==0xE8&&c.instruction+5+old==c.target,"shared audited call operand");void*t=nullptr;
            switch(c.target){
                case 0x547630:t=address(c.target);break;
                case 0x556A50:t=(void*)memset462;break;
                case 0x55CA45:t=(void*)sharedCalloc464;break;
                case 0x55C713:t=(void*)sharedMalloc464;break;
                case 0x5542C0:t=header.address(c.target);break;
                case 0x54FB10:t=(void*)mdctInit464;break;
                case 0x54F880:t=(void*)windowInit464;break;
                case 0x5495A0:t=header.root.address(c.target);break;
                case 0x549430:t=header.root.integers.address(c.target);break;
                case 0x5494C0:case 0x54A910:case 0x54F800:t=(void*)unsupported462;break;
            }
            require(t,"shared unclassified dependency forbidden");unsigned rel=(unsigned)((uintptr_t)t-(uintptr_t)(p+5));memcpy(p+1,&rel,4);
        }
        rootHash=sha256(root.data,0x3A0);wrapperHash=sha256(wrapper.data,44);registryHash=sha256(registry.data,256);
        registry.protect(PAGE_READONLY);root.protect(PAGE_EXECUTE_READ);wrapper.protect(PAGE_EXECUTE_READ);
        require(FlushInstructionCache(GetCurrentProcess(),root.data,0x3A0)&&FlushInstructionCache(GetCurrentProcess(),wrapper.data,44),"shared RX publication");
    }
    int initialize(vorbis_dsp_state*dsp,vorbis_info*vi){return ((int(__cdecl*)(vorbis_dsp_state*,vorbis_info*))wrapper.data)(dsp,vi);}
    void guards(){require(sha256(root.data,0x3A0)==rootHash&&sha256(wrapper.data,44)==wrapperHash&&sha256(registry.data,256)==registryHash,"shared code/registry immutable");root.guards(0,0x3A0);wrapper.guards(0,44);registry.guards(0,256);}
};
static size_t compare464(const void*n,const void*p,size_t bytes,std::vector<unsigned char>&t){require(n&&p&&memcmp(n,p,bytes)==0,"complete native/public graph bytes");auto b=(const unsigned char*)n;t.insert(t.end(),b,b+bytes);return bytes*2;}
static size_t graph464(vorbis_dsp_state*n,vorbis_dsp_state*p,std::vector<unsigned char>&t){
    size_t bytes=0;auto nd=*n,pd=*p;nd.vi=pd.vi=nullptr;nd.pcm=pd.pcm=nullptr;nd.pcmret=pd.pcmret=nullptr;nd.backend_state=pd.backend_state=nullptr;
    bytes+=compare464(&nd,&pd,112,t);require(n->analysisp==0&&n->pcm_storage==2048&&n->centerW==1024&&n->pcm_current==1024&&n->pcm_returned==-1&&n->granulepos==-1&&n->sequence==-1&&n->lW==0&&n->W==0,"shared independent decode DSP scalar model");
    auto*nci=(codec_setup_info*)n->vi->codec_setup,*pci=(codec_setup_info*)p->vi->codec_setup;
    auto normalizedSetup=*nci,publicSetup=*pci;normalizeSetup460(normalizedSetup);normalizeSetup460(publicSetup);
    bytes+=compare464(&normalizedSetup,&publicSetup,3704,t);
    auto ni=*n->vi,pi=*p->vi;ni.codec_setup=pi.codec_setup=nullptr;bytes+=compare464(&ni,&pi,32,t);
    auto*nb=(backend_lookup_state*)n->backend_state,*pb=(backend_lookup_state*)p->backend_state;auto nn=*nb,pp=*pb;
    for(int i=0;i<2;i++){nn.window[i]=pp.window[i]=nullptr;nn.transform[i]=pp.transform[i]=nullptr;}
    nn.flr=pp.flr=nullptr;nn.residue=pp.residue=nullptr;bytes+=compare464(&nn,&pp,184,t);
    require(nb->modebits==(nci->modes==1?0:1)&&!nb->ve&&!nb->psy&&!nb->psy_g_look,"independent modebits/decode-only backend owners");
    for(int i=0;i<2;i++){int size=i?2048:256;auto*nm=(mdct_lookup*)nb->transform[i][0],*pm=(mdct_lookup*)pb->transform[i][0];auto nl=*nm,pl=*pm;nl.trig=pl.trig=nullptr;nl.bitrev=pl.bitrev=nullptr;bytes+=compare464(&nl,&pl,20,t)+compare464(nm->trig,pm->trig,size*5,t)+compare464(nm->bitrev,pm->bitrev,size,t)+compare464(nb->window[i],pb->window[i],size*2,t);}
    for(int i=0;i<n->vi->channels;i++){bytes+=compare464(n->pcm[i],p->pcm[i],8192,t);for(int j=0;j<2048;j++)require(n->pcm[i][j]==0,"independent initial PCM zero model");}
    require(n->pcmret&&p->pcmret,"return-pointer allocation exists; contents intentionally not compared");
    for(int i=0;i<n->vi->channels*4;i++)require(((unsigned char*)n->pcmret)[i]==0xA7,"native preserves explicitly poisoned allocator bytes until PCM-output owner");
    for(int i=0;i<nci->books;i++){
        require(!nci->book_param[i]&&!pci->book_param[i],"shared root consumes/destroys every static book slot");auto*nc=&nci->fullbooks[i],*pc=&pci->fullbooks[i];auto nn=*nc,pp=*pc;
        nn.valuelist=pp.valuelist=nullptr;nn.codelist=pp.codelist=nullptr;nn.dec_index=pp.dec_index=nullptr;nn.dec_codelengths=pp.dec_codelengths=nullptr;nn.dec_firsttable=pp.dec_firsttable=nullptr;
        bytes+=compare464(&nn,&pp,44,t)+compare464(nc->codelist,pc->codelist,4,t)+compare464(nc->dec_index,pc->dec_index,4,t)+compare464(nc->dec_codelengths,pc->dec_codelengths,1,t)+compare464(nc->dec_firsttable,pc->dec_firsttable,128,t);
        require(nc->entries==1&&nc->used_entries==1&&nc->dim==1&&nc->dec_firsttablen==5&&nc->dec_maxlength==1&&nc->c==nullptr&&nc->codelist[0]==0&&nc->dec_index[0]==0&&nc->dec_codelengths[0]==1,"independent single-entry decoded-book relations");
        if(i)bytes+=compare464(nc->valuelist,pc->valuelist,4,t);else require(!nc->valuelist&&!pc->valuelist,"map0 has no values");
    }
    for(int i=0;i<nci->floors;i++){auto*nl=(vorbis_look_floor1*)nb->flr[i],*pl=(vorbis_look_floor1*)pb->flr[i];require(nl->vi==nci->floor_param[i]&&pl->vi==pci->floor_param[i],"floor lookup retains real parsed info");auto nn=*nl,pp=*pl;nn.vi=pp.vi=nullptr;bytes+=compare464(&nn,&pp,1312,t);}
    for(int i=0;i<nci->residues;i++){auto*nl=(vorbis_look_residue0*)nb->residue[i],*pl=(vorbis_look_residue0*)pb->residue[i];require(nl->info==nci->residue_param[i]&&nl->fullbooks==nci->fullbooks&&nl->phrasebook==nci->fullbooks,"residue lookup retains actual parsed/decoded owners");auto nn=*nl,pp=*pl;nn.info=pp.info=nullptr;nn.fullbooks=pp.fullbooks=nullptr;nn.phrasebook=pp.phrasebook=nullptr;nn.partbooks=pp.partbooks=nullptr;nn.decodemap=pp.decodemap=nullptr;bytes+=compare464(&nn,&pp,44,t);require(nl->parts==1&&nl->partvals==1&&nl->stages==1&&nl->partbooks[0][0]==nci->fullbooks+1,"independent residue stage/fullbook binding");bytes+=compare464(nl->decodemap[0],pl->decodemap[0],4,t);}
    return bytes;
}
static std::vector<void*> retirement464(vorbis_dsp_state*n){
    std::vector<void*>e;auto*ci=(codec_setup_info*)n->vi->codec_setup;auto*b=(backend_lookup_state*)n->backend_state;
    e.push_back(b->window[0]);e.push_back(b->window[1]);
    for(int i=0;i<2;i++){auto*m=(mdct_lookup*)b->transform[i][0];e.push_back(m->trig);e.push_back(m->bitrev);e.push_back(m);e.push_back(b->transform[i]);}
    for(int i=0;i<ci->floors;i++)e.push_back(b->flr[i]);e.push_back(b->flr);
    for(int i=0;i<ci->residues;i++){auto*l=(vorbis_look_residue0*)b->residue[i];for(int j=0;j<l->parts;j++)if(l->partbooks[j])e.push_back(l->partbooks[j]);e.push_back(l->partbooks);for(int j=0;j<l->partvals;j++)e.push_back(l->decodemap[j]);e.push_back(l->decodemap);e.push_back(l);}e.push_back(b->residue);
    for(int i=0;i<n->vi->channels;i++)e.push_back(n->pcm[i]);e.push_back(n->pcm);e.push_back(n->pcmret);e.push_back(b);
    for(int i=0;i<ci->modes;i++)e.push_back(ci->mode_param[i]);for(int i=0;i<ci->maps;i++)e.push_back(ci->map_param[i]);for(int i=0;i<ci->floors;i++)e.push_back(ci->floor_param[i]);for(int i=0;i<ci->residues;i++)e.push_back(ci->residue_param[i]);
    for(int i=0;i<ci->books;i++){auto*c=&ci->fullbooks[i];if(c->valuelist)e.push_back(c->valuelist);e.push_back(c->codelist);e.push_back(c->dec_index);e.push_back(c->dec_codelengths);e.push_back(c->dec_firsttable);}e.push_back(ci->fullbooks);e.push_back(ci);return e;
}
static void allocationsModel464(int channels,int objects){
    struct Row{bool zero;size_t n,w;};std::vector<Row>e={{true,1,184},{true,1,4},{true,1,4},{true,1,20},{true,1,20},{false,256,1},{false,1280,1},{false,2048,1},{false,10240,1},{true,128,4},{true,1024,4},{true,3,44}};
    for(int i=0;i<3;i++){e.push_back({false,4,1});e.push_back({false,4,1});if(i)e.push_back({true,1,4});e.push_back({false,4,1});e.push_back({false,1,1});e.push_back({true,32,4});}
    e.push_back({false,(size_t)channels*4,1});e.push_back({false,(size_t)channels*4,1});for(int i=0;i<channels;i++)e.push_back({true,2048,4});
    e.push_back({true,(size_t)objects,4});e.push_back({true,(size_t)objects,4});for(int i=0;i<objects;i++)e.push_back({true,1,1312});
    for(int i=0;i<objects;i++){e.push_back({true,1,44});e.push_back({true,1,4});e.push_back({true,1,4});e.push_back({false,4,1});e.push_back({false,4,1});}
    require(e.size()==journal464.size(),"independent full shared allocation call count");for(size_t i=0;i<e.size();i++)require(e[i].zero==journal464[i].zero&&e[i].n==journal464[i].count&&e[i].w==journal464[i].width,"independent shared allocation kind/count/width/order");
}
int wmain(int argc,wchar_t**argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable shared image argument");HeaderCode460 header(argv[1]);TrigCode trig(argv[1]);Mdct464::MdctConstructionCode math(argv[1]);Window464::WindowConstructionCode window(argv[1]);FloorCode446 floor(argv[1]);ResidueCode448 residue(argv[1]);
    math464=&math;window464=&window;floor464=&floor;residue464=&residue;Mdct464::activeMath=&math;Mdct464::activeTrig=Window464::activeTrig=&trig;
    SharedCode464 shared(argv[1],header);ClearCode462 clear(argv[1],floor,residue);size_t cases=0,bytes=0;std::vector<unsigned char>transcript;
    for(int precision:{24,53}){Profile436 profile(precision);header.root.math.initialize(0,0,1);residue.math.initialize(0,0,1);
        for(int channels:{1,2,3})for(int type:{0,1,2})for(int objects:{1,2}){
            reset();journal464.clear();allocBytes460.clear();nullFrees460.clear();callocCalls460=mallocCalls460=memsetCalls460=0;floor0Probe460=false;zero462=nullFree462=0;
            mdctCalls464=windowCalls464=floorCalls464=residueCalls464=0;
            Page owner{32};auto*nvi=(vorbis_info*)(owner.data+32);setupNative460(header,nvi,channels);vorbis_info pvi{};setupPublic460(pvi,channels);
            auto f=fixture460(type,objects,objects);OwnedBookBuffer input(f.writer.bytes.size()+128);memset(input.data,0,f.writer.bytes.size()+128);memcpy(input.data,f.writer.bytes.data(),f.writer.bytes.size());input.protect(PAGE_READONLY);auto inputHash=sha256(input.data,f.writer.bytes.size());oggpack_buffer nr{},pr{};oggpack_readinit(&nr,input.data,(long)f.writer.bytes.size());oggpack_readinit(&pr,input.data,(long)f.writer.bytes.size());
            activeHeader460=&header;activeVi460=nvi;clearDirection460();require(nativeHeader460(header,nvi,&nr)==0&&owned_public_setup460(&pvi,&pr)==0,"actual complete native/public setup payload");activeVi460=nullptr;compareReader460(nr,pr);
            auto*nci=(codec_setup_info*)nvi->codec_setup,*pci=(codec_setup_info*)pvi.codec_setup;compareSetup460(*nci,*pci,f);require(allocBytes460==allocationModel460(objects,objects),"independent parsed setup allocations");
            nci->blocksizes[0]=pci->blocksizes[0]=256;nci->blocksizes[1]=pci->blocksizes[1]=2048;
            std::vector<std::vector<void*>>staticRetirement;
            for(int i=0;i<3;i++){auto*b=nci->book_param[i];std::vector<void*>e;if(b->quantlist)e.push_back(b->quantlist);e.push_back(b->lengthlist);e.push_back(b);staticRetirement.push_back(e);}
            auto expectedSetup=*nci;
            auto root=add(112);auto*n=(vorbis_dsp_state*)root->pointer();vorbis_dsp_state p{};
            require(shared.initialize(n,nvi)==0&&vorbis_synthesis_init(&p,&pvi)==0,"actual shared synthesis wrapper/public return");
            expectedSetup.fullbooks=nci->fullbooks;for(int i=0;i<3;i++)expectedSetup.book_param[i]=nullptr;
            require(memcmp(nci,&expectedSetup,3704)==0,"shared initialization changes only proven setup ownership fields");
            require(mdctCalls464==2&&windowCalls464==2&&floorCalls464==(size_t)objects&&residueCalls464==(size_t)objects,"shared genuine ordered constructor invocation counts");allocationsModel464(channels,objects);bytes+=graph464(n,&p,transcript);
            std::vector<void*>expected;size_t at=12;
            for(int i=0;i<3;i++){expected.push_back(journal464[at].p);at+=i?6:5;expected.insert(expected.end(),staticRetirement[i].begin(),staticRetirement[i].end());}
            require(freeOrder==expected&&expected.size()==11,"independent canonical/static quant-length-record destruction order");
            auto tail=retirement464(n);expected.insert(expected.end(),tail.begin(),tail.end());
            ((void(__cdecl*)(void*))clear.address(0x5479D0))(n);vorbis_dsp_clear(&p);bytes+=compare464(n,&p,112,transcript);
            require(zero462==3&&nullFree462==0,"shared initial DSP clear plus populated bitrate/DSP teardown zero counts");
            nativeClear460(header,nvi);vorbis_info_clear(&pvi);require(freeOrder==expected,"exact populated DSP and setup retirement order");
            require(!root->freed,"caller-owned DSP root retained");for(auto&a:allocations)if(a.get()!=root)require(a->freed,"every genuinely constructed decoder owner retired once");
            require(sha256(input.data,f.writer.bytes.size())==inputHash,"synthetic input immutable");require(cw436()==profile.cw&&(_mm_getcsr()&~0x3Fu)==0x1F80&&(flags460()&0x400)==0,"shared construction and teardown preserve explicit controls");
            owner.guards(32,32);input.guards(0,f.writer.bytes.size()+128);header.root.math.guards();residue.math.guards();cases++;
        }
    }
    shared.guards();clear.guards();header.guards();reset();printf("{\"status\":\"PASS_SCOPED_NATIVE_SHARED_DECODER_ORACLE\",\"cases\":%zu,\"comparedBytes\":%zu,\"outputSha256\":\"%s\",\"scope\":\"Actual native parsed setup, shared547630/wrapper547C10 with allocating MDCT/windows, decoded books, floor1/residue0-2 looks, PCM/backend and populated DSP/setup retirement; labelled channels1-3, sizes256/2048, counts1/2, nearest24/53/math0-policy0-conversion1. Full normalized owned records/arrays and independent allocation/free/scalar/binding models; pcmret contents retain fixture allocator poison and are not compared to undefined public bytes. Outer identification/dispatcher, floor0/encoding/allocator failure/real streams/live FPU-context/audio/persistence/Unity/production/C3 excluded.\"}\n",cases,bytes,sha256(transcript.data(),transcript.size()).c_str());return 0;
}catch(const std::exception&e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}}
