extern "C" {
#include "codebook.h"
}
#include "book407_packet_helpers.h"
#include "book_audit407.h"
extern "C" long owned_book_packed(codebook*,oggpack_buffer*);
static uint32_t reverse_reference(uint32_t value){uint32_t result=0;for(int bit=0;bit<32;bit++){result=(result<<1)|(value&1);value>>=1;}return result;}
struct BookCode {
    void* code=nullptr;
    static constexpr unsigned Start=0x549520;
    static constexpr size_t Length=0x551141-Start;
    ~BookCode(){if(code)VirtualFree(code,0,MEM_RELEASE);}
    void* entry(unsigned address){require(address>=Start&&address-Start<Length,"owned book entry");return (char*)code+address-Start;}
    BookCode(const wchar_t* path,PacketCode& packet){
        std::ifstream file(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(file.good(),"immutable original read");auto size=file.tellg();require(size>0&&size<64*1024*1024,"bounded original file");
        std::vector<unsigned char> bytes((size_t)size);file.seekg(0);file.read(reinterpret_cast<char*>(bytes.data()),size);require(file.good()&&sha256(bytes.data(),bytes.size())==OriginalHash,"complete original identity");
        for(const auto& s:BookSpans)require(s.start>=Start&&s.start-Start+s.length<=Length&&s.raw+s.length<=bytes.size()&&sha256(bytes.data()+s.raw,s.length)==s.hash,"complete book fragment identity");
        code=VirtualAlloc(nullptr,Length,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);require(code!=nullptr,"owned book code allocation");
        try {
            memset(code,0xcc,Length);for(const auto& s:BookSpans)memcpy((char*)code+s.start-Start,bytes.data()+s.raw,s.length);
            for(const auto& c:BookCalls){size_t offset=c.instruction-Start+c.displacement;require(offset+4<=Length,"book call relocation bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);require((uint32_t)(c.instruction+c.displacement+4+prior)==c.target,"original book dependency operand");
                void* target=nullptr;if(c.target==0x549520||c.target==0x550ff0)target=entry(c.target);else if(c.target==0x56e930||c.target==0x56e9e0)target=(char*)packet.code+c.target-PacketCode::Start;
                require(target!=nullptr,"only audited book and packet dependencies");uint32_t replacement=(uint32_t)((uintptr_t)target-((uintptr_t)code+offset+4));memcpy((char*)code+offset,&replacement,4);
            }
            DWORD prior;require(VirtualProtect(code,Length,PAGE_EXECUTE_READ,&prior)&&FlushInstructionCache(GetCurrentProcess(),code,Length),"audited book RX");
        }catch(...){VirtualFree(code,0,MEM_RELEASE);code=nullptr;throw;}
    }
    unsigned reverse(unsigned value){void* target=entry(0x549520);unsigned result;__asm { mov ecx,value } __asm { mov edi,target } __asm { call edi } __asm { mov result,eax }return result;}
    long decode(codebook* book,oggpack_buffer* state,unsigned char* input,bool mapped){
        require(state->buffer==input&&state->ptr==input+state->endbyte&&state->endbyte>=0&&state->endbyte<=128&&state->endbit>=0&&state->endbit<=7&&state->storage>=0&&state->storage<=64,"known padded Huffman packet state");
        using Function=long(__cdecl*)(codebook*,oggpack_buffer*);return ((Function)entry(mapped?0x551120:0x550ff0))(book,state);
    }
};
template<class T> struct Guarded {
    std::vector<T> data,before;size_t count;
    Guarded(const T* source,size_t length):data(length+Guard*2),count(length){memset(data.data(),0xa5,data.size()*sizeof(T));memcpy(data.data()+Guard,source,length*sizeof(T));before=data;}
    T* pointer(){return data.data()+Guard;}
    void check(){require(data==before,"immutable guarded Huffman table");}
};
struct BookFixture {
    codebook initialized{},owned{};static_codebook source{};
    Guarded<ogg_uint32_t> codes,first;
    Guarded<int> indices;
    Guarded<char> lengths;
    static codebook initialize(std::vector<long>& list){static_codebook source{};source.dim=1;source.entries=(long)list.size();source.lengthlist=list.data();source.maptype=0;codebook result{};require(vorbis_book_init_decode(&result,&source)==0,"public-owned fixture initialization");return result;}
    explicit BookFixture(std::vector<long>& list):initialized(initialize(list)),codes(initialized.codelist,initialized.used_entries),first(initialized.dec_firsttable,1u<<initialized.dec_firsttablen),indices(initialized.dec_index,initialized.used_entries),lengths(initialized.dec_codelengths,initialized.used_entries){
        owned=initialized;owned.codelist=codes.pointer();owned.dec_firsttable=first.pointer();owned.dec_index=indices.pointer();owned.dec_codelengths=lengths.pointer();
        require(owned.used_entries>=1&&owned.used_entries<=64&&owned.entries>=owned.used_entries&&owned.entries<=64&&owned.dec_firsttablen>=5&&owned.dec_firsttablen<=8&&owned.dec_maxlength>=1&&owned.dec_maxlength<=32,"bounded owned Huffman dimensions");
        for(int i=0;i<owned.used_entries;i++){require(owned.dec_codelengths[i]>=1&&owned.dec_codelengths[i]<=32&&owned.dec_index[i]>=0&&owned.dec_index[i]<owned.entries,"bounded code lengths/original entry indices");if(i)require(owned.codelist[i-1]<owned.codelist[i],"strict sorted codewords");}
        for(size_t i=0;i<first.count;i++){uint32_t value=owned.dec_firsttable[i];if(value&0x80000000){int lo=(value>>15)&0x7fff,hi=owned.used_entries-(value&0x7fff);require(lo>=0&&lo<hi&&hi<=owned.used_entries,"bounded fallback hint interval");}else require(value>=1&&value<=(unsigned)owned.used_entries,"bounded direct hint entry");}
    }
    void check(){codes.check();first.check();indices.check();lengths.check();}
    ~BookFixture(){vorbis_book_clear(&initialized);}
};
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable original path required");PacketCode packet(argv[1]);BookCode code(argv[1],packet);unsigned short caller=word();int cases=0,reversals=0,rejectedValid=0;size_t compared=0;
    static_assert(sizeof(codebook)==44&&offsetof(codebook,codelist)==20&&offsetof(codebook,dec_index)==24&&offsetof(codebook,dec_codelengths)==28&&offsetof(codebook,dec_firsttable)==32&&offsetof(codebook,dec_firsttablen)==36&&offsetof(codebook,dec_maxlength)==40,"native Huffman ABI");
    for(unsigned value=0;value<65536;value++){require(code.reverse(value)==reverse_reference(value),"independent32bit reversal");reversals++;compared+=4;}
    for(unsigned shift=16;shift<32;shift++){unsigned value=1u<<shift;for(unsigned sample:{value-1,value,value+1}){require(code.reverse(sample)==reverse_reference(sample),"high-bit reversal boundaries");reversals++;compared+=4;}}
    std::vector<std::vector<long>> lists={{1},{1,2,3,3},std::vector<long>(16,4),{0,2,0,2,0,2,0,2},std::vector<long>(64,6),{}, {}};
    for(int length=1;length<12;length++)lists[5].push_back(length);lists[5].push_back(12);lists[5].push_back(12);
    for(int length=1;length<32;length++)lists[6].push_back(length);lists[6].push_back(32);lists[6].push_back(32);
    for(auto& list:lists){BookFixture fixture(list);
        auto compare=[&](std::array<unsigned char,192+Guard*2>& input,int storage,int endbyte,int endbit,bool mapped,int validPacked){
            auto before=input;unsigned char* buffer=input.data()+Guard;
            std::array<uint32_t,5+Guard*2> original,candidate;original.fill(Canary);candidate.fill(Canary);
            auto* native=(oggpack_buffer*)(original.data()+Guard);auto* publicState=(oggpack_buffer*)(candidate.data()+Guard);
            native->buffer=buffer;native->ptr=buffer+endbyte;native->endbyte=endbyte;native->endbit=endbit;native->storage=storage;*publicState=*native;
            codebook known=fixture.owned;
            long actual=code.decode(&fixture.owned,native,buffer,mapped),expected=mapped?vorbis_book_decode(&fixture.owned,publicState):owned_book_packed(&fixture.owned,publicState);
            require(actual==expected,"native/public packed or original Huffman entry");require(memcmp(original.data(),candidate.data(),sizeof(original))==0,"complete guarded Huffman cursor state");
            require(memcmp(&known,&fixture.owned,sizeof(known))==0,"immutable owned codebook fields");fixture.check();require(input==before,"immutable guarded Huffman input");
            for(size_t i=0;i<original.size();i++)if(i<Guard||i>=Guard+5)require(original[i]==Canary,"Huffman state canary");
            if(validPacked>=0){if(actual<0)rejectedValid++;else {require(actual==(mapped?fixture.owned.dec_index[validPacked]:validPacked),"independent authored owned codeword entry");int consumed=fixture.owned.dec_codelengths[validPacked];require(native->endbyte==endbyte+(endbit+consumed)/8&&native->endbit==((endbit+consumed)&7),"owned encoded codeword consumed length");}}
            require(word()==caller&&(__readeflags()&0x400)==0,"caller integer Huffman controls");cases++;compared+=sizeof(original)+4;
        };
        for(int pattern=0;pattern<4;pattern++){std::array<unsigned char,192+Guard*2> input;input.fill(0xa5);for(int i=0;i<192;i++)input[Guard+i]=(unsigned char)(pattern==0?0:pattern==1?255:pattern==2?(i&1?0xaa:0x55):((i*73+19)^((i>>1)*29)));
            for(int storage:{0,1,2,3,4,8,16,64})for(int endbyte:{0,1,3,7,8})for(int endbit=0;endbit<8;endbit++)for(bool mapped:{false,true})compare(input,storage,endbyte,endbit,mapped,-1);
        }
        for(int packed=0;packed<fixture.owned.used_entries;packed++)for(int endbit=0;endbit<8;endbit++){
            std::array<unsigned char,192+Guard*2> input;input.fill(0xa5);memset(input.data()+Guard,0,192);uint32_t word=reverse_reference(fixture.owned.codelist[packed]);int length=fixture.owned.dec_codelengths[packed];
            for(int bit=0;bit<length;bit++)if((word>>bit)&1)input[Guard+(endbit+bit)/8]|=1u<<((endbit+bit)&7);
            for(bool mapped:{false,true})compare(input,8,0,endbit,mapped,packed);
        }
    }
    require(cases==20080&&reversals==65584,"complete seven-book workload");
    printf("{\"status\":\"PASS_SCOPED_HUFFMAN_ENTRY_ORACLE\",\"entryCases\":%d,\"reverseCases\":%d,\"validEncodedRejected\":%d,\"comparedBytes\":%zu,\"callerCW\":%u,\"auditedInstructions\":172,\"scope\":\"Only native packed/original entry and reversal with reviewed packet look/advance and bounded public-owned guarded setup tables, sparse and EOF fixtures. Rejected valid owned codewords counted, not synthesized success. No original setup/allocator/live init/vector/floor/residue/PCM/audio/Unity/production/C3.\"}\n",cases,reversals,rejectedValid,compared,caller);return 0;
}catch(const std::exception& error){fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
