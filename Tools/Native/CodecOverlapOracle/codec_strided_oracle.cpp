#include "strided411_book_helpers.h"
#include "strided_audit411.h"
#include <malloc.h>
// Grow only this owned process's current thread stack, then restore its pointer.
__declspec(noinline) static void grow_owned_stack(){volatile unsigned char* bytes=(volatile unsigned char*)_alloca(16384);for(int i=0;i<16384;i+=4096)bytes[i]=0;bytes[16383]=0;}
static void verify_owned_stack(){
    uintptr_t current;__asm { mov current,esp }
    require(current>=8192,"bounded owned stack address");uintptr_t cursor=current-8192;
    MEMORY_BASIC_INFORMATION first{};require(VirtualQuery((void*)current,&first,sizeof(first))==sizeof(first),"owned stack allocation identity");
    while(cursor<=current){MEMORY_BASIC_INFORMATION region{};require(VirtualQuery((void*)cursor,&region,sizeof(region))==sizeof(region),"owned stack page query");
        require(region.AllocationBase==first.AllocationBase&&region.State==MEM_COMMIT&&region.Protect==PAGE_READWRITE,"continuous committed writable owned stack, no guard");
        uintptr_t end=(uintptr_t)region.BaseAddress+region.RegionSize;require(end>cursor,"bounded stack page progress");cursor=end;
    }
}
struct StridedCode {
    void* code=nullptr;void* cookie=nullptr;
    static constexpr unsigned Start=0x551150;
    static constexpr size_t Length=0x55caa6-Start;
    ~StridedCode(){if(code)VirtualFree(code,0,MEM_RELEASE);if(cookie)VirtualFree(cookie,0,MEM_RELEASE);}
    void* entry(unsigned address){require(address>=Start&&address-Start<Length,"owned strided entry");return (char*)code+address-Start;}
    StridedCode(const wchar_t* path,BookCode& book,PacketCode& packet){
        std::ifstream file(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(file.good(),"immutable original read");auto size=file.tellg();require(size>0&&size<64*1024*1024,"bounded original file");
        std::vector<unsigned char> bytes((size_t)size);file.seekg(0);file.read(reinterpret_cast<char*>(bytes.data()),size);require(file.good()&&sha256(bytes.data(),bytes.size())==OriginalHash,"complete original identity");
        require(CookieRaw+4<=bytes.size()&&sha256(bytes.data()+CookieRaw,4)==CookieHash,"exact file cookie snapshot identity");
        for(const auto& s:StridedSpans)require(s.start>=Start&&s.start-Start+s.length<=Length&&s.raw+s.length<=bytes.size()&&sha256(bytes.data()+s.raw,s.length)==s.hash,"complete strided fragment identity");
        code=VirtualAlloc(nullptr,Length+16,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);cookie=VirtualAlloc(nullptr,4,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);
        if(!code||!cookie){if(code)VirtualFree(code,0,MEM_RELEASE);if(cookie)VirtualFree(cookie,0,MEM_RELEASE);code=cookie=nullptr;throw std::runtime_error("owned strided allocations");}
        try{
            memset(code,0xcc,Length+16);memcpy(cookie,bytes.data()+CookieRaw,4);for(const auto& s:StridedSpans)memcpy((char*)code+s.start-Start,bytes.data()+s.raw,s.length);
            for(const auto& r:StridedReads){size_t offset=r.instruction-Start+r.displacement;require(offset+4<=Length,"cookie operand bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);require(prior==0x5c6750,"original cookie operand");uint32_t replacement=(uint32_t)(uintptr_t)cookie;memcpy((char*)code+offset,&replacement,4);}
            for(const auto& c:StridedCalls){size_t offset=c.instruction-Start+c.displacement;require(offset+4<=Length,"strided call/jump bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);require((uint32_t)(c.instruction+c.displacement+4+prior)==c.target,"original strided dependency operand");
                void* target=nullptr;if(c.target==0x549520)target=book.entry(c.target);else if(c.target==0x56e930||c.target==0x56e9e0)target=(char*)packet.code+c.target-PacketCode::Start;
                else if(c.target==0x55ca90||c.target==0x556eae||c.target==0x556ec0)target=entry(c.target);else if(c.target==0x55debc)target=(char*)code+Length;
                require(target!=nullptr,"only audited strided dependencies or owned failure trap");uint32_t replacement=(uint32_t)((uintptr_t)target-((uintptr_t)code+offset+4));memcpy((char*)code+offset,&replacement,4);
            }
            DWORD previous;require(VirtualProtect(cookie,4,PAGE_READONLY,&previous)&&VirtualProtect(code,Length+16,PAGE_EXECUTE_READ,&previous)&&FlushInstructionCache(GetCurrentProcess(),code,Length+16),"owned strided code/cookie publication");
        }catch(...){VirtualFree(code,0,MEM_RELEASE);VirtualFree(cookie,0,MEM_RELEASE);code=cookie=nullptr;throw;}
    }
    long decode(codebook* book,float* output,oggpack_buffer* state,int count){
        require(book->dim>=1&&book->dim<=16&&count>=0&&count<=64,"bounded strided quotient/allocation domain");verify_owned_stack();
        using F=long(__cdecl*)(codebook*,float*,oggpack_buffer*,int);return ((F)code)(book,output,state,count);
    }
};
static long independent_strided(codebook* book,float* output,oggpack_buffer* state,int count){
    int step=count/book->dim;std::vector<int> entries;
    for(int i=0;i<step;i++){long entry=owned_book_packed(book,state);if(entry<0)return -1;require(entry<book->used_entries,"bounded independent strided entry");entries.push_back((int)entry);}
    for(int component=0;component<book->dim;component++)for(int i=0;i<step;i++)output[component*step+i]+=book->valuelist[entries[i]*book->dim+component];
    return 0;
}
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable original path required");PacketCode packet(argv[1]);BookCode book(argv[1],packet);StridedCode code(argv[1],book,packet);grow_owned_stack();
    unsigned short caller=word();int cases=0;size_t compared=0;
    std::vector<std::vector<long>> lists={{1,2,3,3},{0,2,0,2,0,2,0,2},std::vector<long>(16,4),{}};for(int length=1;length<12;length++)lists[3].push_back(length);lists[3].push_back(12);lists[3].push_back(12);
    for(auto& list:lists)for(int dim:{1,2,3,4,7,8,9,16}){
        BookFixture fixture(list);std::vector<float> values(fixture.owned.used_entries*dim);const float choices[]={0,1,-1,0x1p-24f,0x1p-25f,1.0e10f,1.0e-10f,-0.25f};for(size_t i=0;i<values.size();i++)values[i]=choices[i%8];
        Guarded<float> guarded(values.data(),values.size());fixture.owned.dim=dim;fixture.owned.valuelist=guarded.pointer();
        for(int bits:{24,53})for(int count:{0,1,3,8,17,64})for(int pattern=0;pattern<3;pattern++)for(int storage:{0,1,3,64})for(int alignment:{0,1,7}){
            std::array<unsigned char,192+Guard*2> input;input.fill(0xa5);for(int i=0;i<192;i++)input[Guard+i]=(unsigned char)(pattern==0?0:pattern==1?255:((i*73+19)^((i>>1)*29)));auto inputBefore=input;
            std::array<float,128+Guard*2> native,candidate,reference;for(size_t i=0;i<native.size();i++){if(i<Guard||i>=Guard+128){uint32_t raw=Canary;memcpy(&native[i],&raw,4);}else native[i]=(float)((int)(i%7)-3)/4.0f;}candidate=reference=native;auto beforeOutput=native;
            std::array<uint32_t,5+Guard*2> a,b,c;a.fill(Canary);b.fill(Canary);c.fill(Canary);auto* na=(oggpack_buffer*)(a.data()+Guard);auto* nb=(oggpack_buffer*)(b.data()+Guard);auto* nc=(oggpack_buffer*)(c.data()+Guard);
            na->buffer=input.data()+Guard;na->ptr=na->buffer;na->endbyte=0;na->endbit=alignment;na->storage=storage;*nb=*nc=*na;codebook before=fixture.owned;long actual=0,expected=0,independent=0;
            trig_context(bits,[&]{actual=code.decode(&fixture.owned,native.data()+Guard,na,count);expected=vorbis_book_decodevs_add(&fixture.owned,candidate.data()+Guard,nb,count);independent=independent_strided(&fixture.owned,reference.data()+Guard,nc,count);});
            require(actual==expected&&actual==independent,"native/public/independent strided return");require(memcmp(native.data(),candidate.data(),sizeof(native))==0&&memcmp(native.data(),reference.data(),sizeof(native))==0,"complete guarded strided output");require(a==b&&a==c,"complete guarded strided cursor state");
            if(actual<0)require(memcmp(native.data(),beforeOutput.data(),sizeof(native))==0,"strided EOF leaves complete output unchanged");
            require(input==inputBefore&&memcmp(&before,&fixture.owned,sizeof(before))==0,"immutable strided input/book fields");fixture.check();guarded.check();
            for(size_t i=0;i<a.size();i++)if(i<Guard||i>=Guard+5)require(a[i]==Canary,"strided cursor canary");for(size_t i=0;i<native.size();i++)if(i<Guard||i>=Guard+128){uint32_t raw;memcpy(&raw,&native[i],4);require(raw==Canary,"strided output canary");}
            require(word()==caller&&(__readeflags()&0x400)==0,"strided caller context restored");cases++;compared+=sizeof(native)+sizeof(a)+4;
        }
    }
    require(cases==13824,"complete strided matrix");printf("{\"status\":\"PASS_SCOPED_STRIDED_STACK_ORACLE\",\"cases\":%d,\"comparedBytes\":%zu,\"auditedInstructions\":267,\"scope\":\"Only strided add/aligned stack/probe/cookie check with same exact file cookie snapshot, owned failure trap and committed stack guards. Public-owned tables, complete outputs/cursors and independent strided indexing, explicit x8724/53. No native cookie initializer/live value/full PCM/audio/Unity/production/C3.\"}\n",cases,compared);return 0;
}catch(const std::exception& error){fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
