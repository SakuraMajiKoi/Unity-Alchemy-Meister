// Complete native PCM owner on explicitly synthetic prepared graphs only.
// Frozen425 prefix contains owned helpers, not proprietary byte payloads.
#define NOMINMAX
#include "trunc425_helpers.h"
#include "owner_audit427.h"
#include <cstdarg>
#include <algorithm>
#include <array>
static void callback_require(bool ok,const char* message){if(!ok){fprintf(stderr,"FAIL callback: %s\n",message);fflush(stderr);TerminateProcess(GetCurrentProcess(),4);}}
static int __cdecl rejected_route(){fputs("FAIL: forbidden unprepared source route\n",stderr);fflush(stderr);TerminateProcess(GetCurrentProcess(),5);return 0;}
struct Region{
    unsigned char* base=nullptr;unsigned char* data=nullptr;size_t rounded=0,bytes=0,page=0;
    explicit Region(size_t length):bytes(length){SYSTEM_INFO si;GetSystemInfo(&si);page=si.dwPageSize;rounded=((bytes+64+page-1)/page)*page;
        base=static_cast<unsigned char*>(VirtualAlloc(nullptr,rounded+2*page,MEM_RESERVE,PAGE_NOACCESS));require(base!=nullptr,"region reserve");
        auto p=VirtualAlloc(base+page,rounded,MEM_COMMIT,PAGE_READWRITE);require(p==base+page,"region commit");memset(p,0xCC,rounded);data=base+page+32;}
    ~Region(){if(base)VirtualFree(base,0,MEM_RELEASE);}
    Region(const Region&)=delete;Region& operator=(const Region&)=delete;
    void guards()const{auto p=base+page;for(size_t i=0;i<rounded;i++)if(i<32||i>=32+bytes)require(p[i]==0xCC,"region boundaries");}
    void readonly(){DWORD before;require(VirtualProtect(base+page,rounded,PAGE_READONLY,&before)!=0,"region readonly");}
};
static int diagnosticEvents=0,diagnosticSequence=0,expectedSequence=0;static char* diagnosticBuffer=nullptr;
static int __cdecl owned_format(char* destination,const char* opaqueFormat,...){
    callback_require(diagnosticEvents==0&&reinterpret_cast<uintptr_t>(opaqueFormat)==0x57E9D4,"opaque native format identity/order");
    va_list args;va_start(args,opaqueFormat);int sequence=va_arg(args,int);va_end(args);
    callback_require(sequence==expectedSequence,"native sequence.low diagnostic operand");
    MEMORY_BASIC_INFORMATION dst{},stack{};uintptr_t stackAddress;__asm{mov stackAddress,esp}
    callback_require(VirtualQuery(destination,&dst,sizeof(dst))==sizeof(dst)&&VirtualQuery(reinterpret_cast<void*>(stackAddress),&stack,sizeof(stack))==sizeof(stack),"diagnostic stack query");
    callback_require(dst.AllocationBase==stack.AllocationBase&&dst.State==MEM_COMMIT&&dst.Protect==PAGE_READWRITE&&reinterpret_cast<uintptr_t>(destination)+256<=reinterpret_cast<uintptr_t>(dst.BaseAddress)+dst.RegionSize,"native local256 buffer range");
    // Empty marker is owned callback output, never a substitute for native text.
    destination[0]='\0';diagnosticBuffer=destination;diagnosticSequence=sequence;diagnosticEvents=1;return 0;
}
static void WINAPI owned_debug(const char* value){callback_require(diagnosticEvents==1&&value==diagnosticBuffer&&value[0]=='\0',"owned diagnostic callback pair");diagnosticEvents=2;}
static BOOL WINAPI owned_read_file(HANDLE,LPVOID,DWORD,LPDWORD,LPOVERLAPPED){rejected_route();return FALSE;}
struct OwnerCode{
    Code conversion;Page root{813},pcm{133},cookieCheck{15},cookieSnapshot{4},factor{8},imports{12};void* rootEntry;
    explicit OwnerCode(const wchar_t* path):conversion(path){
        std::ifstream f(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(f.good(),"owner input read");auto n=f.tellg();require(n>0&&n<64*1024*1024,"owner input bounds");std::vector<unsigned char> b(static_cast<size_t>(n));f.seekg(0);f.read(reinterpret_cast<char*>(b.data()),n);require(f.good()&&sha256(b.data(),b.size())=="977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4","owner input identity");
        auto copy=[&](auto s,unsigned char* dst){require(s.raw+s.length<=b.size()&&sha256(b.data()+s.raw,s.length)==s.hash,"native owner/helper span hash");memcpy(dst,b.data()+s.raw,s.length);};
        require(sizeof(OwnerSpans)/sizeof(OwnerSpans[0])==1&&OwnerSpans[0].start==0x46D9F0&&OwnerSpans[0].length==813,"complete owner extent");copy(OwnerSpans[0],root.data);
        for(const auto& s:PCMSpans){require(s.start>=0x548280&&s.start-0x548280+s.length<=133,"PCM helper extent");copy(s,pcm.data+s.start-0x548280);}
        require(CookieCheck.start==0x556EAE&&CookieCheck.length==15&&CookieSnapshot.address==0x5C6750&&CookieSnapshot.length==4,"cookie snapshot/helper provenance");copy(CookieCheck,cookieCheck.data);copy(CookieSnapshot,cookieSnapshot.data+32);
        size_t snapshots=0;for(const auto& c:OwnerConstants){if(c.address==0x57E9F0){require(c.length==8,"factor size");copy(c,factor.data+32);double value;memcpy(&value,factor.data+32,8);require(value==32767.0,"authored factor");snapshots++;}else{require(c.address==CookieSnapshot.address&&c.raw==CookieSnapshot.raw&&c.length==CookieSnapshot.length&&std::string(c.hash)==CookieSnapshot.hash,"same root/helper cookie snapshot");snapshots++;}}
        require(snapshots==2,"complete global snapshots");
        auto absolute=[&](unsigned char* where,unsigned old,void* target){uint32_t value;memcpy(&value,where,4);require(value==old,"old absolute operand");memcpy(where,&target,4);};
        absolute(cookieCheck.data+CookieReadOffset,0x5C6750,cookieSnapshot.data+32);
        auto relative=[&](unsigned char* instruction,unsigned instructionAddress,size_t disp,unsigned old,void* target){require(disp==1||disp==2,"relative operand offset");uint32_t encoded;memcpy(&encoded,instruction+disp,4);require(instructionAddress+static_cast<unsigned>(disp+4)+encoded==old,"original relative call/branch identity");uint32_t replacement=static_cast<uint32_t>(reinterpret_cast<uintptr_t>(target)-reinterpret_cast<uintptr_t>(instruction+disp+4));memcpy(instruction+disp,&replacement,4);};
        size_t failures=0;for(const auto& x:CookieBranches){require(x.instruction>=0x556EAE&&x.instruction<0x556EBD&&x.target==0x55DEBC,"cookie failure branch");relative(cookieCheck.data+x.instruction-0x556EAE,x.instruction,x.displacement,x.target,reinterpret_cast<void*>(rejected_route));failures++;}require(failures==1,"complete cookie branch relocation");
        size_t readCount=0;for(const auto& x:OwnerReads){require(x.instruction>=0x46D9F0&&x.instruction-0x46D9F0+x.displacement+4<=813,"root global relocation range");void* target=x.address==0x5C6750?cookieSnapshot.data+32:x.address==0x57E9F0?factor.data+32:nullptr;require(target!=nullptr,"root only audited globals");absolute(root.data+x.instruction-0x46D9F0+x.displacement,x.address,target);readCount++;}require(readCount==2,"complete root global relocations");
        size_t calls=0;for(const auto& x:OwnerCalls){void* target=reinterpret_cast<void*>(rejected_route);
            if(x.target==0x5482E0)target=pcm.data+0x60;else if(x.target==0x548280)target=pcm.data;else if(x.target==0x557C30)target=conversion.entry;else if(x.target==0x556EAE)target=cookieCheck.data;
            require(x.instruction>=0x46D9F0&&x.instruction-0x46D9F0+5<=813&&root.data[x.instruction-0x46D9F0]==0xE8,"root call range/opcode");relative(root.data+x.instruction-0x46D9F0,x.instruction,x.displacement,x.target,target);calls++;}require(calls==17,"all direct calls redirected");
        void* callbacks[]={reinterpret_cast<void*>(owned_debug),reinterpret_cast<void*>(owned_read_file),reinterpret_cast<void*>(owned_format)};memcpy(imports.data+32,callbacks,12);
        size_t imported=0;for(const auto& x:OwnerImports){int slot=x.address==0x5740F0?0:x.address==0x574210?1:x.address==0x574320?2:-1;require(slot>=0&&x.instruction>=0x46D9F0&&x.instruction-0x46D9F0+6<=813,"root import range");auto p=root.data+x.instruction-0x46D9F0;require(p[0]==0xFF&&p[1]==0x15&&x.displacement==2,"audited import opcode");absolute(p+x.displacement,x.address,imports.data+32+slot*4);imported++;}require(imported==4,"all imports redirected");
        cookieSnapshot.protect(PAGE_READONLY);factor.protect(PAGE_READONLY);imports.protect(PAGE_READONLY);
        for(Page* p:{&root,&pcm,&cookieCheck}){p->protect(PAGE_EXECUTE_READ);require(FlushInstructionCache(GetCurrentProcess(),p->data,p->size)!=0,"owner helper code publication");}rootEntry=root.data;
    }
};
static void put32(unsigned char* base,size_t offset,uint32_t value){memcpy(base+offset,&value,4);}
static uint32_t get32(const unsigned char* base,size_t offset){uint32_t value;memcpy(&value,base+offset,4);return value;}
struct Fixture{
    static constexpr size_t OwnerBytes=0x270C;
    Region owner{OwnerBytes},info{32},table,returned,samples0,samples1;
    int channels,current,already,prior,capacity;std::vector<unsigned char> input0,input1;
    Fixture(int ch,int frames,int used,int previous,int cap,int shape):table(ch*4),returned(ch*4),samples0(frames*4),samples1(frames*4),channels(ch),current(frames),already(used),prior(previous),capacity(cap){
        require((ch==1||ch==2)&&frames>0&&frames<=4096&&used>=0&&previous>=0&&used+previous<frames&&cap>0&&cap<=4096/ch,"prepared PCM fixture bounds");
        memset(info.data,0,32);put32(info.data,4,ch);memset(owner.data+0x25C0,0,32);put32(owner.data,0x25C4,ch);
        memset(owner.data+0x25F0,0,112);put32(owner.data,0x25F4,static_cast<uint32_t>(reinterpret_cast<uintptr_t>(info.data)));put32(owner.data,0x25F8,static_cast<uint32_t>(reinterpret_cast<uintptr_t>(table.data)));put32(owner.data,0x25FC,static_cast<uint32_t>(reinterpret_cast<uintptr_t>(returned.data)));put32(owner.data,0x2600,frames);put32(owner.data,0x2604,frames);put32(owner.data,0x2608,used);
        put32(owner.data,0x2630,0x42700000+shape);put32(owner.data,0x2634,0);
        put32(owner.data,0x2408,cap);put32(owner.data,0x26D0,0);put32(owner.data,0x26D4,1);put32(owner.data,0x26D8,previous);put32(owner.data,0x26DC,0x42742742);
        const uint32_t pattern[]={0,0x80000000,0x3F000000,0xBF000000,0x3F800000,0xBF800000,0x3F800100,0xBF800100,0x40000000,0xC0000000,0x47000000,0xC7000000,1,0x80000001};
        for(int c=0;c<ch;c++){auto data=c?samples1.data:samples0.data;put32(table.data,c*4,static_cast<uint32_t>(reinterpret_cast<uintptr_t>(data)));put32(returned.data,c*4,0x42742742);
            for(int i=0;i<frames;i++){uint32_t raw=shape==0?pattern[(i+c)%6]:shape==1?pattern[(i+c)%14]:((static_cast<uint32_t>(i)*1664525u+static_cast<uint32_t>(c)*1013904223u)&0x807FFFFFu)|0x3F000000;put32(data,i*4,raw);}}
        input0.assign(samples0.data,samples0.data+frames*4);input1.assign(samples1.data,samples1.data+frames*4);samples0.readonly();samples1.readonly();table.readonly();info.readonly();
    }
    void guards(){owner.guards();info.guards();table.guards();returned.guards();samples0.guards();samples1.guards();require(memcmp(samples0.data,input0.data(),input0.size())==0&&memcmp(samples1.data,input1.data(),input1.size())==0,"immutable PCM samples");}
};
static int call_owner(void* function,unsigned char* owner,unsigned short cw){
    __declspec(align(16)) unsigned char saved[512];unsigned mx=0x1F80,afterMx;unsigned short afterCw,status;int result;
    __asm{
        fxsave saved
        fninit
        fldcw cw
        ldmxcsr mx
        mov ecx,owner
        call function
        mov result,eax
        fnstcw afterCw
        fnstsw status
        stmxcsr afterMx
        fxrstor saved
    }
    require(afterCw==cw&&(status&0x3800)==0&&(afterMx&~0x3Fu)==mx,"owner preserves empty x87 stack/CW/MXCSR");return result;
}
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2&&IsProcessorFeaturePresent(PF_XMMI64_INSTRUCTIONS_AVAILABLE)!=FALSE,"native32 owned host/source");OwnerCode code(argv[1]);unsigned host=code.conversion.initialize(0);size_t cases=0,frames=0,comparedBytes=0,clippedCases=0,eofCases=0;std::vector<unsigned char> complete;
    for(int mode:{1,2}){require(code.conversion.initialize(mode)==static_cast<unsigned>(mode-1),"labelled conversion dispatch");
        for(int bits:{24,53,64})for(int ch:{1,2})for(int count:{1,2,7,64,512,2048,4096})for(int prior:{0,1})for(int capped:{0,1})for(int shape:{0,1,2}){
            int used=count>2?1:0;if(used+prior>=count)continue;int capacity=std::min(4096/ch,capped?7:4096/ch);Fixture f(ch,count,used,prior,capacity,shape);auto before=std::vector<unsigned char>(f.owner.data,f.owner.data+Fixture::OwnerBytes);auto expected=before;int first=used+prior,n=std::min(count-first,capacity);bool clipped=false;unsigned short cw=bits==24?0x007F:bits==53?0x027F:0x037F;
            put32(expected.data(),0x2608,first);put32(expected.data(),0x26D8,n);put32(expected.data(),0x26DC,n*ch*2);put32(expected.data(),0x26D4,1);
            for(int c=0;c<ch;c++)for(int i=0;i<n;i++){float sample;memcpy(&sample,(c?f.samples1.data:f.samples0.data)+(first+i)*4,4);int value=reference_convert(sample,cw,false),second=reference_convert(sample,cw,true);require(value==second,"independent reference routes");clipped|=value>32767||value<-32768;short out=static_cast<short>(std::clamp(value,-32768,32767));memcpy(expected.data()+0x408+(i*ch+c)*2,&out,2);}
            diagnosticEvents=0;diagnosticBuffer=nullptr;expectedSequence=static_cast<int>(get32(f.owner.data,0x2630));require(call_owner(code.rootEntry,f.owner.data,cw)==1,"prepared PCM owner return");f.guards();
            require(memcmp(f.owner.data,expected.data(),Fixture::OwnerBytes)==0,"complete PCM owner/output state versus independent model");
            for(int c=0;c<ch;c++)require(get32(f.returned.data,c*4)==static_cast<uint32_t>(reinterpret_cast<uintptr_t>((c?f.samples1.data:f.samples0.data)+first*4)),"native PCM pointer publication");
            require(diagnosticEvents==(clipped?2:0)&&(!clipped||diagnosticSequence==expectedSequence),"clip callback ownership/order");clippedCases+=clipped;cases++;frames+=n;comparedBytes+=Fixture::OwnerBytes+ch*4;complete.insert(complete.end(),f.owner.data+0x408,f.owner.data+0x408+n*ch*2);
        }
        // EOF bypass: no PCM/source/diagnostic callback and no invented output.
        for(int bits:{24,53,64}){Region owner(Fixture::OwnerBytes);put32(owner.data,0x26D4,0);put32(owner.data,0x26D0,1);put32(owner.data,0x26DC,0x42742742);auto expected=std::vector<unsigned char>(owner.data,owner.data+Fixture::OwnerBytes);put32(expected.data(),0x26DC,0);diagnosticEvents=0;
            require(call_owner(code.rootEntry,owner.data,bits==24?0x007F:bits==53?0x027F:0x037F)==1,"already EOF owner return");owner.guards();require(memcmp(owner.data,expected.data(),Fixture::OwnerBytes)==0&&diagnosticEvents==0,"EOF only clears publication length");eofCases++;comparedBytes+=Fixture::OwnerBytes;}
    }
    code.cookieSnapshot.guards(32,4);code.factor.guards(32,8);code.imports.guards(32,12);
    printf("{\"status\":\"PASS_SCOPED_NATIVE_PCM_OWNER_ORACLE\",\"cases\":%zu,\"frames\":%zu,\"clippedCases\":%zu,\"eofCases\":%zu,\"comparedBytes\":%zu,\"pcmBytes\":%zu,\"pcmSha256\":\"%s\",\"hostRawBool\":%u,\"ownerInstructions\":209,\"scope\":\"Complete native PCM owner on guarded synthetic prepared graphs, native read/retrieval/truncation/cookie leaves; two dispatch fixtures, nearest24/53/64, mono/stereo, prior consumption/caps/clipping and EOF. All alternate source routes trap; diagnostic format ID/sequence/callback order only, no text parity. No native constructors/live context/complete asset decoding/audio/persistence/Unity/production/C3.\"}\n",cases,frames,clippedCases,eofCases,comparedBytes,complete.size(),sha256(complete.data(),complete.size()).c_str(),host);return 0;
}catch(const std::exception& e){fprintf(stderr,"FAIL: %s\n",e.what());return 1;}}
