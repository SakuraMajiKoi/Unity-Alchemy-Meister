// Private synthetic owner/resource proof; no original imports or installed saves.
#include "stream_setup466_helpers.h"
#undef min
#undef max
#include <ogg/ogg.h>
#include <cstdarg>
#include "ogg471_helpers.h"
#include "owner_audit471.h"
using Ogg471::Code469;
using Ogg471::Record469;
static std::string sha(const void*p,size_t n){return sha256((const unsigned char*)p,n);}
static std::vector<unsigned char>read(const wchar_t*p,size_t bound){return Ogg471::read(p,bound);}
#include <type_traits>
static unsigned cookie470=0;
[[noreturn]] static void trap470(){fputs("FAIL: excluded native owner/resource path\n",stderr);fflush(stderr);TerminateProcess(GetCurrentProcess(),3);__assume(0);}
static void __fastcall cookieCheck470(unsigned value){if(value!=cookie470)trap470();}
static EXCEPTION_DISPOSITION __cdecl handler470(EXCEPTION_RECORD*,void*,CONTEXT*,void*){trap470();}
static unsigned fs470(){unsigned value;
    __asm {
        mov eax,fs:[0]
        mov value,eax
    }
    return value;
}
static unsigned get470(const void*p,size_t at){unsigned v;memcpy(&v,(const char*)p+at,4);return v;}
static void put470(void*p,size_t at,unsigned v){memcpy((char*)p+at,&v,4);}
struct Cursor470{unsigned current=0;bool open=true;};
static Cursor470*activeCursor470=nullptr;static unsigned char*activeSource470=nullptr;static unsigned activeIndex470=0;
static std::vector<unsigned>events470;static int depth470=0;static size_t initCalls470=0;
static unsigned char*record470(){require(activeSource470&&activeIndex470<3,"owned synthetic source/index");return activeSource470+activeIndex470*40;}
static void WINAPI enter470(CRITICAL_SECTION*p){require(p==(CRITICAL_SECTION*)(record470()+0x434)&&depth470==0&&activeCursor470->open,"native acquire actual owned lock");EnterCriticalSection(p);depth470++;events470.push_back(1);}
static void observeRelease471();
static void WINAPI leave470(CRITICAL_SECTION*p){require(p==(CRITICAL_SECTION*)(record470()+0x434)&&depth470==1&&get470(record470(),0x42C)==0,"native release clears busy before unlock");observeRelease471();events470.push_back(4);depth470--;LeaveCriticalSection(p);}
static DWORD WINAPI seek470(HANDLE h,LONG distance,PLONG high,DWORD method){require(h==(HANDLE)activeCursor470&&activeCursor470->open&&!high&&depth470==1,"owned memory cursor seek with native lock");require((method==FILE_BEGIN&&distance>=0)||(method==FILE_CURRENT&&distance==0),"bounded native resource cursor mode");events470.push_back(method==FILE_BEGIN?2:3);if(method==FILE_BEGIN){require(get470(record470(),0x42C)==1,"native acquire busy before seek");activeCursor470->current=(unsigned)distance;}return activeCursor470->current;}
static BOOL WINAPI close470(HANDLE h){require(h==(HANDLE)activeCursor470&&activeCursor470->open&&depth470==0&&get470(record470(),0x42C)==0,"native close follows optional busy release");events470.push_back(5);activeCursor470->open=false;return TRUE;}
static void WINAPI debug470(const char*){trap470();}
static DWORD WINAPI threadTrap470(){trap470();}
static void*__fastcall initSpy470(void*owner,void*,void*source,int index){require(owner&&source==activeSource470&&(unsigned)index==activeIndex470&&depth470==0,"rewind current-vtable initializer thiscall ABI");events470.push_back(6);initCalls470++;return (char*)owner+0x26E8;}

extern "C" void* owned_block_create471(const wchar_t*);
extern "C" void owned_block_init471(void*,vorbis_dsp_state*,vorbis_block*);
extern "C" void owned_block_clear471(void*,vorbis_block*);
extern "C" void owned_block_destroy471(void*);
static HeaderCode460*header471=nullptr;static OuterCode465*outer471=nullptr;
static SharedCode464*shared471=nullptr;static ClearCode462*clear471=nullptr;
static void*block471=nullptr;static unsigned char*owner471=nullptr;
static Code469*ogg471=nullptr;static const std::vector<unsigned char>*input471=nullptr;
static std::vector<unsigned>codecEvents471;static std::vector<unsigned>readCounts471;
static bool initialization471=false;static unsigned initialReleaseReady471=99;
static unsigned priorHasPcm471=0;
static std::vector<Row466>sharedModel471;
static std::vector<void*>cleanupExpected471;
static BOOL WINAPI read471(HANDLE h,void*dst,DWORD requested,LPDWORD got,OVERLAPPED*overlap){
 require(h==(HANDLE)activeCursor470&&activeCursor470->open&&depth470==1&&!overlap&&got&&requested<=4096&&input471&&activeCursor470->current<=input471->size(),"native init bounded owned resource read");
 Ogg471::extent469(dst,requested);unsigned n=(unsigned)std::min((size_t)requested,input471->size()-activeCursor470->current);memcpy(dst,input471->data()+activeCursor470->current,n);activeCursor470->current+=n;*got=n;readCounts471.push_back(n);events470.push_back(7);return TRUE;
}
static int __cdecl format471(char*dst,const char*format,...){require(dst&&format,"opaque native diagnostic call");dst[0]=0;events470.push_back(8);return 0;}
static void WINAPI debug471(const char*){events470.push_back(9);}
static void __cdecl infoInit471(vorbis_info*vi){require(vi==(vorbis_info*)(owner471+0x25C0),"actual embedded info owner");codecEvents471.push_back(10);nativeInit460(*header471,vi);}
static void __cdecl commentInit471(vorbis_comment*vc){require(vc==(vorbis_comment*)(owner471+0x25E0),"actual embedded comment owner");codecEvents471.push_back(11);outer471->commentInit(vc);}
static int __cdecl headerIn471(vorbis_info*vi,vorbis_comment*vc,ogg_packet*op){require(vi==(vorbis_info*)(owner471+0x25C0)&&vc==(vorbis_comment*)(owner471+0x25E0)&&op==(ogg_packet*)(owner471+0x25A0),"same native embedded packet/header owners");Ogg471::extent469(op->packet,op->bytes);codecEvents471.push_back(12);activeHeader460=header471;activeVi460=vi;clearDirection460();int rc=outer471->dispatch(vi,vc,op);activeVi460=nullptr;require(rc==0,"owned valid native header returns success");return rc;}
static int __cdecl sharedInit471(vorbis_dsp_state*d,vorbis_info*vi){require(d==(vorbis_dsp_state*)(owner471+0x25F0)&&vi==(vorbis_info*)(owner471+0x25C0),"actual embedded DSP initialized from native headers");codecEvents471.push_back(13);mdctCalls464=windowCalls464=floorCalls464=residueCalls464=0;size_t start=journal464.size();int rc=shared471->initialize(d,vi);auto*ci=(codec_setup_info*)vi->codec_setup;require(mdctCalls464==2&&windowCalls464==2&&floorCalls464==(size_t)ci->floors&&residueCalls464==(size_t)ci->residues,"per-construction native ordered callback counts");require(journal464.size()-start==sharedModel471.size(),"independent per-initialization shared allocation count");for(size_t i=0;i<sharedModel471.size();i++){auto&e=sharedModel471[i];auto&a=journal464[start+i];require(e.zero==a.zero&&e.n==a.count&&e.w==a.width,"independent shared allocation kind/count/width/order");}return rc;}
static int __cdecl blockInit471(vorbis_dsp_state*d,vorbis_block*b){require(d==(vorbis_dsp_state*)(owner471+0x25F0)&&b==(vorbis_block*)(owner471+0x2660),"actual embedded block initialized from same native DSP");codecEvents471.push_back(14);owned_block_init471(block471,d,b);return 0;}
static int __cdecl blockClear471(vorbis_block*b){require(b==(vorbis_block*)(owner471+0x2660),"actual embedded block cleanup");auto*stream=(ogg_stream_state*)(owner471+0x2428);unsigned char zero[360]{};require(memcmp(stream,zero,360)==0,"native stream clear precedes block clear");codecEvents471.push_back(16);owned_block_clear471(block471,b);return 0;}
static void __cdecl dspClear471(vorbis_dsp_state*d){require(d==(vorbis_dsp_state*)(owner471+0x25F0),"same embedded DSP cleanup");codecEvents471.push_back(17);((void(__cdecl*)(void*))clear471->address(0x5479D0))(d);}
static void __cdecl commentClear471(vorbis_comment*vc){require(vc==(vorbis_comment*)(owner471+0x25E0),"same embedded comment cleanup");codecEvents471.push_back(18);outer471->commentClear(vc);}
static void __cdecl infoClear471(vorbis_info*vi){require(vi==(vorbis_info*)(owner471+0x25C0),"same embedded info cleanup");codecEvents471.push_back(19);nativeClear460(*header471,vi);require(freeOrder==cleanupExpected471,"complete native populated DSP/comments/setup retirement order");}
static void*codecTarget471(unsigned address){switch(address){
 case 0x5483D0:return(void*)&infoInit471;case 0x548340:return(void*)&commentInit471;case 0x5489F0:return(void*)&headerIn471;
 case 0x547C10:return(void*)&sharedInit471;case 0x5474A0:return(void*)&blockInit471;case 0x5475D0:return(void*)&blockClear471;
 case 0x5479D0:return(void*)&dspClear471;case 0x548360:return(void*)&commentClear471;case 0x548410:return(void*)&infoClear471;default:return nullptr;}}
struct OwnerCode471{
    struct Region{unsigned start;size_t size;void*memory;};std::vector<Region>regions;
    Code469&ogg;void*data=nullptr;unsigned*base=nullptr,*sound=nullptr,*vt=nullptr,*identity=nullptr;unsigned*imports=nullptr;
    void*entry(unsigned address){for(auto&s:regions)if(address>=s.start&&address-s.start<s.size)return(char*)s.memory+address-s.start;return nullptr;}
    unsigned literal(unsigned value){if(value==0x574848)return(unsigned)(uintptr_t)base;if(value==0x57E988)return(unsigned)(uintptr_t)sound;if(value==0x57E9B4)return(unsigned)(uintptr_t)vt;if(value==0x5C7BC0)return(unsigned)(uintptr_t)identity;if(value==0x571A30||value==0x571A60)return(unsigned)(uintptr_t)&handler470;return(unsigned)(uintptr_t)identity;}
    OwnerCode471(const wchar_t*path,Code469&og):ogg(og){auto image=read(path,64*1024*1024);require(sha(image.data(),image.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4","owner image identity");
        // Keep each contiguous function family in a separate bounded RX region.
        for(auto pair:{std::pair<unsigned,unsigned>{0x4034C0,0x4034D7},{0x44E650,0x44E7CA},{0x44ED50,0x44EE0C},{0x46D350,0x46D9EA}}){auto*m=VirtualAlloc(nullptr,pair.second-pair.first,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);require(m,"owner private code allocation");memset(m,0xCC,pair.second-pair.first);regions.push_back({pair.first,pair.second-pair.first,m});}
        for(auto&s:OwnerSpans470){void*p=entry(s.start);require(p&&entry(s.start+(unsigned)s.length-1)&&s.raw+s.length<=image.size()&&sha(image.data()+s.raw,s.length)==s.hash,"complete audited owner/resource fragment");memcpy(p,image.data()+s.raw,s.length);}
        data=VirtualAlloc(nullptr,4096,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);require(data,"owned identities/imports");memset(data,0,4096);base=(unsigned*)data;sound=base+16;vt=base+32;identity=base+64;imports=base+80;
        for(int i=0;i<8;i++)vt[i]=(unsigned)(uintptr_t)&trap470;vt[1]=(unsigned)(uintptr_t)entry(0x46D350);
        require(CookieRaw470+4<=image.size()&&sha(image.data()+CookieRaw470,4)==CookieHash470,"native file cookie snapshot");memcpy(&cookie470,image.data()+CookieRaw470,4);*identity=cookie470;
        for(auto&c:OwnerCalls470){void*t=entry(c.target);if(!t&&c.target>=Code469::Start&&c.target<Code469::End)t=ogg.entry(c.target);if(!t&&c.target==0x556EAE)t=(void*)&cookieCheck470;if(!t)t=codecTarget471(c.target);if(!t)t=(void*)&trap470;auto*p=(unsigned char*)entry(c.instruction)+c.displacement;unsigned old;memcpy(&old,p,4);require(c.instruction+c.displacement+4+old==c.target,"native owner direct-call operand");unsigned replacement=(unsigned)((uintptr_t)t-((uintptr_t)p+4));memcpy(p,&replacement,4);}
        unsigned slot=0;for(auto&g:OwnerGlobals470){void*target=nullptr;if(g.address==0x5C6750)target=identity;else{require(slot<64,"bounded private imports");void*f=g.address==0x574228?(void*)&seek470:g.address==0x574078?(void*)&enter470:g.address==0x57407C?(void*)&leave470:g.address==0x57408C?(void*)&close470:g.address==0x574210?(void*)&read471:g.address==0x574320?(void*)&format471:g.address==0x5740F0?(void*)&debug471:g.address==0x5740BC?(void*)&threadTrap470:nullptr;require(f,"only explicitly bounded owned imports");imports[slot]=(unsigned)(uintptr_t)f;target=&imports[slot++];}auto*p=(unsigned char*)entry(g.instruction)+g.displacement;unsigned old;memcpy(&old,p,4);require(old==g.address,"native owner global operand");unsigned replacement=(unsigned)(uintptr_t)target;memcpy(p,&replacement,4);}
        for(auto&l:OwnerLiterals470){auto*p=(unsigned char*)entry(l.instruction)+l.displacement;unsigned old;memcpy(&old,p,4);require(old==l.value,"native owner literal operand");unsigned replacement=literal(l.value);memcpy(p,&replacement,4);}
        DWORD prior;require(VirtualProtect(data,4096,PAGE_READONLY,&prior),"owned identity/vtable/import read-only");for(auto&s:regions)require(VirtualProtect(s.memory,s.size,PAGE_EXECUTE_READ,&prior)&&FlushInstructionCache(GetCurrentProcess(),s.memory,s.size),"owner/resource RX publication");
    }
    ~OwnerCode471(){for(auto&s:regions)VirtualFree(s.memory,0,MEM_RELEASE);if(data)VirtualFree(data,0,MEM_RELEASE);}
    template<class R,class...A>R call(unsigned address,void*self,A...args){require(entry(address),"bounded native owner entry");using F=R(__thiscall*)(void*,A...);unsigned fs=fs470();if constexpr(std::is_void_v<R>){((F)entry(address))(self,args...);require(fs470()==fs,"native owner preserves FS chain");}else{R result=((F)entry(address))(self,args...);require(fs470()==fs,"native owner preserves FS chain");return result;}}
};

static void observeRelease471(){if(initialization471&&codecEvents471.size()>=7){initialReleaseReady471=get470(owner471,0x26FC);require(initialReleaseReady471==0&&get470(owner471,0x26D4)==priorHasPcm471,"native release precedes ready/HasPCM publication");}}

struct PublicInitialization471{
    ogg_sync_state sync{};ogg_stream_state stream{};ogg_page page{};ogg_packet packet{};vorbis_info info{};vorbis_comment comment{};vorbis_dsp_state dsp{};vorbis_block block{};
    unsigned remaining=0,position=0;std::vector<unsigned>reads;
    void readInput(const std::vector<unsigned char>&data){auto*p=ogg_sync_buffer(&sync,4096);unsigned count=std::min(remaining,4096u);require(position+count<=data.size(),"public independent init input extent");memcpy(p,data.data()+position,count);position+=count;remaining-=count;reads.push_back(count);require(ogg_sync_wrote(&sync,count)==0,"public init sync commit");}
    void init(const std::vector<unsigned char>&data){remaining=(unsigned)data.size();position=0;reads.clear();require(ogg_sync_init(&sync)==0,"public independent sync init");readInput(data);require(ogg_sync_pageout(&sync,&page)==1&&ogg_stream_init(&stream,ogg_page_serialno(&page))==0,"public independent first page");vorbis_info_init(&info);vorbis_comment_init(&comment);require(ogg_stream_pagein(&stream,&page)>=0&&ogg_stream_packetout(&stream,&packet)==1&&vorbis_synthesis_headerin(&info,&comment,&packet)==0,"public independent first header");int headers=0;
        while(headers<2){int pageResult;while(headers<2&&(pageResult=ogg_sync_pageout(&sync,&page))!=0){if(pageResult<0)continue;require(ogg_stream_pagein(&stream,&page)>=0,"valid public secondary page");int packetResult;while(headers<2&&(packetResult=ogg_stream_packetout(&stream,&packet))!=0){require(packetResult>0&&vorbis_synthesis_headerin(&info,&comment,&packet)==0,"valid public secondary header");headers++;}}
            // Mandatory native refill remains even when header2 just completed.
            readInput(data);require(headers==2||reads.back()>0,"public finite complete header route");}
        preflight466(info);require(vorbis_synthesis_init(&dsp,&info)==0&&vorbis_block_init(&dsp,&block)==0,"independent public DSP/block construction");
    }
    void clear(){ogg_stream_clear(&stream);vorbis_block_clear(&block);vorbis_dsp_clear(&dsp);vorbis_comment_clear(&comment);vorbis_info_clear(&info);ogg_sync_clear(&sync);}
};
static void knownFootprint471(const std::vector<unsigned char>&before,const unsigned char*after){std::vector<bool>known(0x270C,false);
    for(auto interval:{std::pair<size_t,size_t>{0x2408,4},{0x240C,28},{0x2428,360},{0x2590,16},{0x25A0,32},{0x25C0,32},{0x25E0,16},{0x25F0,112},{0x2660,112},{0x26D0,8},{0x26E0,8},{0x26E8,18},{0x26FC,4},{0x2700,12}})for(size_t i=interval.first;i<interval.first+interval.second;i++)known[i]=true;
    for(size_t i=0;i<known.size();i++)if(!known[i])require(before[i]==after[i],"native initialization preserves untouched unknown caller storage");
}
int wmain(int argc,wchar_t**argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==6,"immutable original and four owned384 fixtures");HeaderCode460 header(argv[1]);OuterCode465 outer(argv[1],header);TrigCode trig(argv[1]);Mdct464::MdctConstructionCode math(argv[1]);Window464::WindowConstructionCode window(argv[1]);FloorCode446 floor(argv[1]);ResidueCode448 residue(argv[1]);math464=&math;window464=&window;floor464=&floor;residue464=&residue;Mdct464::activeMath=&math;Mdct464::activeTrig=Window464::activeTrig=&trig;SharedCode464 shared(argv[1],header);ClearCode462 clear(argv[1],floor,residue);
    header471=&header;outer471=&outer;shared471=&shared;clear471=&clear;block471=owned_block_create471(argv[1]);Code469 ogg(argv[1]);ogg471=&ogg;OwnerCode471 code(argv[1],ogg);size_t cases=0,bytes=0,initializations=0,books=0,inputReads=0,retirements=0;std::vector<unsigned char>transcript;
    for(int fixture=2;fixture<6;fixture++)for(int precision:{24,53}){auto encoded=read(argv[fixture],65536);auto prepared=packets466(argv[fixture]);vorbis_info safety{};vorbis_comment safetyComment{};vorbis_info_init(&safety);vorbis_comment_init(&safetyComment);for(int i=0;i<3;i++){auto op=prepared[i].metadata;op.packet=prepared[i].bytes.data();require(vorbis_synthesis_headerin(&safety,&safetyComment,&op)==0,"independent owned header safety preflight");}preflight466(safety);sharedModel471=model466((codec_setup_info*)safety.codec_setup,safety.channels);vorbis_comment_clear(&safetyComment);vorbis_info_clear(&safety);
        Profile436 profile(precision);header.root.math.initialize(0,0,1);residue.math.initialize(0,0,1);reset();journal464.clear();allocBytes460.clear();nullFrees460.clear();callocCalls460=mallocCalls460=memsetCalls460=0;floor0Probe460=false;zero462=nullFree462=0;Ogg471::records469.clear();Ogg471::events469.clear();events470.clear();codecEvents471.clear();readCounts471.clear();depth470=0;
        auto root=add(0x270C);owner471=(unsigned char*)root->pointer();Record469 source(0x434+3*40);Cursor470 cursor;activeCursor470=&cursor;activeSource470=(unsigned char*)source.data();activeIndex470=2;auto*record=record470();put470(record,0x424,(unsigned)(uintptr_t)&cursor);put470(record,0x428,0);put470(record,0x42C,0);put470(record,0x430,(unsigned)encoded.size());auto*lock=(CRITICAL_SECTION*)(record+0x434);InitializeCriticalSection(lock);input471=&encoded;Ogg471::syncRoot469=owner471+0x240C;Ogg471::streamRoot469=owner471+0x2428;
        require(code.call<void*>(0x46D840,owner471)==owner471,"actual native owner constructor");
        for(int pass=0;pass<2;pass++){
            codecEvents471.clear();events470.clear();readCounts471.clear();initialReleaseReady471=99;std::vector<unsigned char>before(owner471,owner471+0x270C);priorHasPcm471=get470(owner471,0x26D4);initialization471=true;
            if(pass==0)require(code.call<void*>(0x46D350,owner471,source.data(),2)==owner471+0x26E8,"actual native initialization format pointer");else code.call<void*>(0x46D910,owner471);
            initialization471=false;require(codecEvents471==(pass==0?std::vector<unsigned>({10,11,12,12,12,13,14}):std::vector<unsigned>({16,17,18,19,10,11,12,12,12,13,14})),"actual header/shared/block and rewind cleanup order");
            // Rewind's prior cleanup writes typed zero codec storage before
            // initialization. Other original unknown fields must stay untouched.
            knownFootprint471(before,owner471);require(initialReleaseReady471==0&&get470(owner471,0x26FC)==1&&get470(owner471,0x26D4)==0&&get470(owner471,0x26D0)==0&&get470(owner471,0x2704)==(unsigned)(uintptr_t)source.data()&&get470(owner471,0x2708)==2&&get470(owner471,0x2700)==0&&depth470==0,"native readiness/source publication after resource release");
            PublicInitialization471 publicState;publicState.init(encoded);auto*ni=(vorbis_info*)(owner471+0x25C0);auto*nc=(vorbis_comment*)(owner471+0x25E0);auto*nd=(vorbis_dsp_state*)(owner471+0x25F0);auto*nb=(vorbis_block*)(owner471+0x2660);require(get470(owner471,0x2408)==4096u/(unsigned)ni->channels&&get470(owner471,0x26E0)==publicState.remaining&&get470(owner471,0x26E4)==publicState.remaining&&cursor.current==publicState.position&&get470(record,0x428)==publicState.position&&readCounts471==publicState.reads&&readCounts471.size()>=2,"native mandatory refill/count/cursor/capacity versus independent public owner model");
            bytes+=Ogg471::compareSync469(*(ogg_sync_state*)(owner471+0x240C),publicState.sync)+Ogg471::compareStream469(*(ogg_stream_state*)(owner471+0x2428),publicState.stream);bytes+=compareInfo465(ni,&publicState.info,transcript)+compareComment465(nc,&publicState.comment,transcript);bytes+=graph466(nd,&publicState.dsp,transcript);auto actualBlock=*nb,expectedBlock=publicState.block;actualBlock.vd=expectedBlock.vd=nullptr;require(memcmp(&actualBlock,&expectedBlock,112)==0&&nb->vd==nd,"complete embedded native/public block initialized from same graph");bytes+=112;
            unsigned char format[18]{};unsigned short tag=1,channels=(unsigned short)ni->channels,bits=16,align=channels*2;memcpy(format,&tag,2);memcpy(format+2,&channels,2);unsigned rate=(unsigned)ni->rate,average=align*rate;memcpy(format+4,&rate,4);memcpy(format+8,&average,4);memcpy(format+12,&align,2);memcpy(format+14,&bits,2);require(memcmp(owner471+0x26E8,format,18)==0,"complete native PCM16 format fields");bytes+=18;books+=((codec_setup_info*)ni->codec_setup)->books;inputReads+=readCounts471.size();initializations++;
            cleanupExpected471=freeOrder;auto retire=retirement464(nd);auto*ci=(codec_setup_info*)ni->codec_setup;auto split=std::find(retire.begin(),retire.end(),ci->mode_param[0]);require(split!=retire.end(),"typed DSP/info retirement boundary");cleanupExpected471.insert(cleanupExpected471.end(),retire.begin(),split);auto comments=commentRetirement465(nc);cleanupExpected471.insert(cleanupExpected471.end(),comments.begin(),comments.end());cleanupExpected471.insert(cleanupExpected471.end(),split,retire.end());
            publicState.clear();
        }
        codecEvents471.clear();auto callerBefore=std::vector<unsigned char>(owner471,owner471+0x270C);code.call<void>(0x46D970,owner471);require(codecEvents471==std::vector<unsigned>({16,17,18,19})&&get470(owner471,0x26FC)==0&&!cursor.open&&get470(record,0x424)==0xFFFFFFFF&&get470(record,0x428)==0&&depth470==0,"actual populated destructor lifetime and close");
        auto expectedOwner=callerBefore;put470(expectedOwner.data(),0,(unsigned)(uintptr_t)code.base);put470(expectedOwner.data(),0x26FC,0);
        for(auto offset:{0x25C0u,0x25E0u,0x25F0u,0x2660u,0x240Cu,0x2428u}){size_t n=offset==0x25C0?32:offset==0x25E0?16:offset==0x25F0||offset==0x2660?112:offset==0x240C?28:360;memset(expectedOwner.data()+offset,0,n);for(size_t i=0;i<n;i++)require(owner471[offset+i]==0,"populated native typed codec/root retirement zero");bytes+=n;}require(memcmp(owner471,expectedOwner.data(),0x270C)==0,"complete populated destructor write footprint; frame/output/storage fields retained");bytes+=0x270C;
        for(auto&a:allocations){a->page->guards(32,a->size);if(a.get()!=root){require(a->freed,"all native header/shared allocations retire on rewind/destruction");retirements++;}}for(auto&a:Ogg471::records469){a->guards();require(!a->alive,"all Ogg stream/sync allocations retire once");retirements++;}require(!root->freed,"caller owner lifetime remains external");source.guards();DeleteCriticalSection(lock);require(cw436()==profile.cw&&(_mm_getcsr()&~0x3Fu)==0x1F80,"explicit native initialization profile preserved");cases++;
    }
    owned_block_destroy471(block471);outer.guards();shared.guards();clear.guards();header.guards();reset();require(cases==8&&initializations==16&&books==672,"complete actual owner initialization workload");
    printf("{\"status\":\"PASS_SCOPED_NATIVE_OGG_INITIALIZATION_ORACLE\",\"cases\":%zu,\"initializations\":%zu,\"decodedBooks\":%zu,\"reads\":%zu,\"retirements\":%zu,\"comparedBytes\":%zu,\"outputSha256\":\"%s\",\"scope\":\"Actual native owner constructor/resource acquire/header refill/Ogg pages/packets/native header/shared DSP/embedded block/PCM16 format/readiness/rewind/populated cleanup/destructor versus independent public1.0 on owned384 fixtures nearest24,53. Original imports/SEH/diagnostic text excluded; bounded synthetic memory cursor with real owned Windows critical sections. No audio packet decode/live context/audio/portable managed/persistence/Unity/production/C3 acceptance.\"}\n",cases,initializations,books,inputReads,retirements,bytes,sha(transcript.data(),transcript.size()).c_str());return 0;
}catch(const std::exception&e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}}
