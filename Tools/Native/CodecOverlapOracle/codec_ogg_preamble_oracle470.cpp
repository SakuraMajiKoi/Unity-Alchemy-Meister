// Private synthetic owner/resource proof; no original imports or installed saves.
#include "ogg469_helpers.h"
#include "owner_audit470.h"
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
static void WINAPI leave470(CRITICAL_SECTION*p){require(p==(CRITICAL_SECTION*)(record470()+0x434)&&depth470==1&&get470(record470(),0x42C)==0,"native release clears busy before unlock");events470.push_back(4);depth470--;LeaveCriticalSection(p);}
static DWORD WINAPI seek470(HANDLE h,LONG distance,PLONG high,DWORD method){require(h==(HANDLE)activeCursor470&&activeCursor470->open&&!high&&depth470==1,"owned memory cursor seek with native lock");require((method==FILE_BEGIN&&distance>=0)||(method==FILE_CURRENT&&distance==0),"bounded native resource cursor mode");events470.push_back(method==FILE_BEGIN?2:3);if(method==FILE_BEGIN){require(get470(record470(),0x42C)==1,"native acquire busy before seek");activeCursor470->current=(unsigned)distance;}return activeCursor470->current;}
static BOOL WINAPI close470(HANDLE h){require(h==(HANDLE)activeCursor470&&activeCursor470->open&&depth470==0&&get470(record470(),0x42C)==0,"native close follows optional busy release");events470.push_back(5);activeCursor470->open=false;return TRUE;}
static void WINAPI debug470(const char*){trap470();}
static DWORD WINAPI threadTrap470(){trap470();}
static void*__fastcall initSpy470(void*owner,void*,void*source,int index){require(owner&&source==activeSource470&&(unsigned)index==activeIndex470&&depth470==0,"rewind current-vtable initializer thiscall ABI");events470.push_back(6);initCalls470++;return (char*)owner+0x26E8;}
struct OwnerCode470{
    struct Region{unsigned start;size_t size;void*memory;};std::vector<Region>regions;
    Code469&ogg;void*data=nullptr;unsigned*base=nullptr,*sound=nullptr,*vt=nullptr,*identity=nullptr;unsigned*imports=nullptr;
    void*entry(unsigned address){for(auto&s:regions)if(address>=s.start&&address-s.start<s.size)return(char*)s.memory+address-s.start;return nullptr;}
    unsigned literal(unsigned value){if(value==0x574848)return(unsigned)(uintptr_t)base;if(value==0x57E988)return(unsigned)(uintptr_t)sound;if(value==0x57E9B4)return(unsigned)(uintptr_t)vt;if(value==0x5C7BC0)return(unsigned)(uintptr_t)identity;if(value==0x571A30||value==0x571A60)return(unsigned)(uintptr_t)&handler470;return(unsigned)(uintptr_t)identity;}
    OwnerCode470(const wchar_t*path,Code469&og):ogg(og){auto image=read(path,64*1024*1024);require(sha(image.data(),image.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4","owner image identity");
        // Keep each contiguous function family in a separate bounded RX region.
        for(auto pair:{std::pair<unsigned,unsigned>{0x4034C0,0x4034D7},{0x44E650,0x44E7CA},{0x44ED50,0x44EE0C},{0x46D7C0,0x46D9EA}}){auto*m=VirtualAlloc(nullptr,pair.second-pair.first,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);require(m,"owner private code allocation");memset(m,0xCC,pair.second-pair.first);regions.push_back({pair.first,pair.second-pair.first,m});}
        for(auto&s:OwnerSpans470){void*p=entry(s.start);require(p&&entry(s.start+(unsigned)s.length-1)&&s.raw+s.length<=image.size()&&sha(image.data()+s.raw,s.length)==s.hash,"complete audited owner/resource fragment");memcpy(p,image.data()+s.raw,s.length);}
        data=VirtualAlloc(nullptr,4096,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);require(data,"owned identities/imports");memset(data,0,4096);base=(unsigned*)data;sound=base+16;vt=base+32;identity=base+64;imports=base+80;
        for(int i=0;i<8;i++)vt[i]=(unsigned)(uintptr_t)&trap470;vt[1]=(unsigned)(uintptr_t)&initSpy470;
        require(CookieRaw470+4<=image.size()&&sha(image.data()+CookieRaw470,4)==CookieHash470,"native file cookie snapshot");memcpy(&cookie470,image.data()+CookieRaw470,4);*identity=cookie470;
        for(auto&c:OwnerCalls470){void*t=entry(c.target);if(!t&&c.target>=Code469::Start&&c.target<Code469::End)t=ogg.entry(c.target);if(!t&&c.target==0x556EAE)t=(void*)&cookieCheck470;if(!t)t=(void*)&trap470;auto*p=(unsigned char*)entry(c.instruction)+c.displacement;unsigned old;memcpy(&old,p,4);require(c.instruction+c.displacement+4+old==c.target,"native owner direct-call operand");unsigned replacement=(unsigned)((uintptr_t)t-((uintptr_t)p+4));memcpy(p,&replacement,4);}
        unsigned slot=0;for(auto&g:OwnerGlobals470){void*target=nullptr;if(g.address==0x5C6750)target=identity;else{require(slot<16,"bounded private imports");void*f=g.address==0x574228?(void*)&seek470:g.address==0x574078?(void*)&enter470:g.address==0x57407C?(void*)&leave470:g.address==0x57408C?(void*)&close470:g.address==0x5740F0?(void*)&debug470:g.address==0x5740BC?(void*)&threadTrap470:nullptr;require(f,"only explicitly bounded owned imports");imports[slot]=(unsigned)(uintptr_t)f;target=&imports[slot++];}auto*p=(unsigned char*)entry(g.instruction)+g.displacement;unsigned old;memcpy(&old,p,4);require(old==g.address,"native owner global operand");unsigned replacement=(unsigned)(uintptr_t)target;memcpy(p,&replacement,4);}
        for(auto&l:OwnerLiterals470){auto*p=(unsigned char*)entry(l.instruction)+l.displacement;unsigned old;memcpy(&old,p,4);require(old==l.value,"native owner literal operand");unsigned replacement=literal(l.value);memcpy(p,&replacement,4);}
        DWORD prior;require(VirtualProtect(data,4096,PAGE_READONLY,&prior),"owned identity/vtable/import read-only");for(auto&s:regions)require(VirtualProtect(s.memory,s.size,PAGE_EXECUTE_READ,&prior)&&FlushInstructionCache(GetCurrentProcess(),s.memory,s.size),"owner/resource RX publication");
    }
    ~OwnerCode470(){for(auto&s:regions)VirtualFree(s.memory,0,MEM_RELEASE);if(data)VirtualFree(data,0,MEM_RELEASE);}
    template<class R,class...A>R call(unsigned address,void*self,A...args){require(entry(address),"bounded native owner entry");using F=R(__thiscall*)(void*,A...);unsigned fs=fs470();if constexpr(std::is_void_v<R>){((F)entry(address))(self,args...);require(fs470()==fs,"native owner preserves FS chain");}else{R result=((F)entry(address))(self,args...);require(fs470()==fs,"native owner preserves FS chain");return result;}}
};
int wmain(int argc,wchar_t**argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(fault469);try{
    static_assert(sizeof(void*)==4&&sizeof(CRITICAL_SECTION)==24,"native32 owner lock ABI");require(argc==2,"immutable image only");Code469 ogg(argv[1]);OwnerCode470 code(argv[1],ogg);size_t cases=0,bytes=0,acquires=0,releases=0,rewinds=0,retirements=0;std::vector<unsigned char>transcript;
    for(unsigned index:{0u,2u})for(unsigned poison:{0xA7u,0xCDu})for(bool busy:{false,true}){
        records469.clear();events469.clear();events470.clear();depth470=0;Cursor470 cursor;activeCursor470=&cursor;activeIndex470=index;
        Record469 source(0x434+3*40),owner(0x270C);memset(owner.data(),poison,owner.size);activeSource470=(unsigned char*)source.data();auto*record=record470();put470(record,0x424,(unsigned)(uintptr_t)&cursor);put470(record,0x428,17);put470(record,0x42C,0);put470(record,0x430,32768);auto*lock=(CRITICAL_SECTION*)(record+0x434);InitializeCriticalSection(lock);
        syncRoot469=(char*)owner.data()+0x240C;streamRoot469=(char*)owner.data()+0x2428;
        auto expected=owner.raw;auto*ep=expected.data()+32;put470(ep,0,(unsigned)(uintptr_t)code.vt);put470(ep,4,(unsigned)(uintptr_t)code.identity);put470(ep,0x2708,0xFFFFFFFF);put470(ep,0x2408,4096);memset(ep+0x240C,0,28);put470(ep,0x26FC,0);put470(ep,0x26E0,0);
        require(code.call<void*>(0x46D840,owner.data())==owner.data()&&owner.raw==expected,"constructor exact write footprint; untouched storage stays unknown");require(records469.empty()&&events470.empty(),"constructor no buffer/resource acquisition");bytes+=owner.size;
        // Native cleanup before initialization must touch neither storage nor callbacks.
        code.call<void>(0x46D7C0,owner.data());require(owner.raw==expected&&events470.empty(),"uninitialized native cleanup guard");bytes+=owner.size;
        put470(owner.data(),0x2704,(unsigned)(uintptr_t)source.data());put470(owner.data(),0x2708,index);put470(owner.data(),0x2700,41);
        require(code.call<HANDLE>(0x44E650,source.data(),(int)index)==(HANDLE)&cursor&&cursor.current==17&&depth470==1&&get470(record,0x42C)==1&&events470==std::vector<unsigned>({1,2}),"actual native acquire lock/busy/cursor order");acquires++;cursor.current=83;
        require(code.call<int>(0x44E710,source.data(),(int)index)==1&&get470(record,0x428)==83&&depth470==0&&events470==std::vector<unsigned>({1,2,3,4}),"actual native release cursor/busy/unlock order");releases++;
        events470.clear();size_t previous=initCalls470;code.call<void*>(0x46D910,owner.data());require(cursor.current==41&&get470(record,0x428)==41&&depth470==0&&initCalls470==previous+1&&events470==std::vector<unsigned>({1,2,2,3,4,6}),"native rewind seek/release/current vtable dispatch");rewinds++;acquires++;releases++;
        // Allocate through actual native sync; destructor must own its retirement.
        char*buffer=ogg.call<char*>(0x546ED0,syncRoot469,4096);extent469(buffer,4096);require(records469.size()==1&&records469[0]->alive,"actual native sync buffer allocation");
        events470.clear();if(busy){code.call<HANDLE>(0x44E650,source.data(),(int)index);acquires++;cursor.current=113;events470.clear();}
        auto before=owner.raw;code.call<void>(0x46D970,owner.data());auto want=before;put470(want.data()+32,0,(unsigned)(uintptr_t)code.base);memset(want.data()+32+0x240C,0,28);
        require(owner.raw==want&&!cursor.open&&depth470==0&&get470(record,0x424)==0xFFFFFFFF&&get470(record,0x428)==0,"destructor exact writes and resource closure");require(events470==(busy?std::vector<unsigned>({3,4,5}):std::vector<unsigned>({5})),"destructor optional release precedes close");if(busy)releases++;
        require(records469.size()==1&&!records469[0]->alive&&events469.back().kind==2,"native destructor retires sync storage exactly once");retirements++;bytes+=owner.size+28;
        auto normalized=owner.raw;auto*result=normalized.data()+32;put470(result,0,0);put470(result,4,0);put470(result,0x2704,0);transcript.insert(transcript.end(),result,result+owner.size);transcript.insert(transcript.end(),(unsigned char*)events470.data(),(unsigned char*)events470.data()+events470.size()*4);
        source.guards();owner.guards();for(auto&r:records469)r->guards();DeleteCriticalSection(lock);cases++;
    }
    require(cases==8&&initCalls470==8&&acquires==20&&releases==20&&retirements==8,"complete preamble workload");
    printf("{\"status\":\"PASS_SCOPED_NATIVE_OGG_PREAMBLE_ORACLE\",\"cases\":%zu,\"acquires\":%zu,\"releases\":%zu,\"rewinds\":%zu,\"retirements\":%zu,\"comparedBytes\":%zu,\"outputSha256\":\"%s\",\"scope\":\"Actual native constructor unknown-byte write footprint, uninitialized cleanup guard, resource acquire/release/close with real owned Windows critical sections and bounded synthetic memory cursor, rewind current-vtable ABI spy, destructor sync buffer retirement and FS restoration. Valid acquired resources only; populated codec/native initialization, exception paths, original resource files/live audio, managed/Unity/production/C3 excluded.\"}\n",cases,acquires,releases,rewinds,retirements,bytes,sha(transcript.data(),transcript.size()).c_str());return 0;
}catch(const std::exception&e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}}
