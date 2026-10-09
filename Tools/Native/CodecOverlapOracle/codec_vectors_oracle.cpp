#include "vector409_book_helpers.h"
#include "vector_audit409.h"
struct VectorCode {
    void* code=nullptr;void* table=nullptr;
    static constexpr unsigned Start=0x5513e0;
    static constexpr size_t Length=0x551832-Start;
    ~VectorCode(){if(code)VirtualFree(code,0,MEM_RELEASE);if(table)VirtualFree(table,0,MEM_RELEASE);}
    VectorCode(const wchar_t* path,BookCode& book,PacketCode& packet){
        std::ifstream file(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(file.good(),"immutable original read");auto size=file.tellg();require(size>0&&size<64*1024*1024,"bounded original file");
        std::vector<unsigned char> bytes((size_t)size);file.seekg(0);file.read(reinterpret_cast<char*>(bytes.data()),size);require(file.good()&&sha256(bytes.data(),bytes.size())==OriginalHash,"complete original identity");
        require(VectorJumpRaw+32<=bytes.size()&&sha256(bytes.data()+VectorJumpRaw,32)==VectorJumpHash,"complete original vector switch identity");
        for(const auto& s:VectorSpans)require(s.start>=Start&&s.start-Start+s.length<=Length&&s.raw+s.length<=bytes.size()&&sha256(bytes.data()+s.raw,s.length)==s.hash,"complete vector fragment identity");
        code=VirtualAlloc(nullptr,Length,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);table=VirtualAlloc(nullptr,32,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);
        if(!code||!table){if(code)VirtualFree(code,0,MEM_RELEASE);if(table)VirtualFree(table,0,MEM_RELEASE);code=table=nullptr;throw std::runtime_error("owned vector allocations");}
        try{
            memset(code,0xcc,Length);for(const auto& s:VectorSpans)memcpy((char*)code+s.start-Start,bytes.data()+s.raw,s.length);
            for(const auto& c:VectorCalls){size_t offset=c.instruction-Start+c.displacement;require(offset+4<=Length,"vector call bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);require((uint32_t)(c.instruction+c.displacement+4+prior)==c.target,"original vector call operand");
                void* target=nullptr;if(c.target==0x549520||c.target==0x550ff0)target=book.entry(c.target);else if(c.target==0x56e930||c.target==0x56e9e0)target=(char*)packet.code+c.target-PacketCode::Start;
                require(target!=nullptr,"only audited vector dependencies");uint32_t replacement=(uint32_t)((uintptr_t)target-((uintptr_t)code+offset+4));memcpy((char*)code+offset,&replacement,4);
            }
            for(size_t i=0;i<8;i++){uint32_t value;memcpy(&value,bytes.data()+VectorJumpRaw+i*4,4);require(value==VectorJumpTargets[i]&&value>=Start&&value-Start<Length,"audited switch target");((uint32_t*)table)[i]=(uint32_t)(uintptr_t)((char*)code+value-Start);}
            require(VectorJumpOperand+4<=Length,"vector switch operand bounds");uint32_t prior;memcpy(&prior,(char*)code+VectorJumpOperand,4);require(prior==0x5514f8,"original switch operand");uint32_t replacement=(uint32_t)(uintptr_t)table;memcpy((char*)code+VectorJumpOperand,&replacement,4);
            DWORD previous;require(VirtualProtect(table,32,PAGE_READONLY,&previous)&&VirtualProtect(code,Length,PAGE_EXECUTE_READ,&previous)&&FlushInstructionCache(GetCurrentProcess(),code,Length),"owned vector code/switch publication");
        }catch(...){VirtualFree(code,0,MEM_RELEASE);VirtualFree(table,0,MEM_RELEASE);code=table=nullptr;throw;}
    }
    long contiguous(codebook* book,float* out,oggpack_buffer* state,int count){
        require(book->dim>=1&&book->dim<=16&&count>=0&&count<=64,"bounded contiguous vector domain");
        using F=long(__cdecl*)(codebook*,float*,oggpack_buffer*,int);return ((F)code)(book,out,state,count);
    }
    long interleaved(codebook* book,float** out,int offset,int channels,oggpack_buffer* state,int count){
        require(book->dim>=1&&book->dim<=16&&count>=0&&count<=64&&offset>=0&&offset<=16&&channels>=1&&channels<=4,"bounded interleaved vector domain");
        using F=long(__cdecl*)(codebook*,float**,long,int,oggpack_buffer*,int);return ((F)((char*)code+0x551690-Start))(book,out,offset,channels,state,count);
    }
};
static constexpr int Samples=128;
using Outputs=std::array<std::array<float,Samples+Guard*2>,4>;
static long independent(codebook* book,Outputs& output,oggpack_buffer* state,int count,int channels,int offset,bool interleaved){
    const int start=interleaved?(offset/channels)*channels:0;
    const int limit=interleaved?((offset+count)/channels)*channels:count;
    for(int position=start;position<limit;){
        long entry=owned_book_packed(book,state);if(entry<0)return -1;
        require(entry<book->used_entries,"independent bounded packed entry");
        for(int component=0;component<book->dim;component++,position++){
            const int channel=interleaved?position%channels:0,index=interleaved?position/channels:position;
            require(index>=0&&index<Samples,"independent vector output extent");
            output[channel][Guard+index]+=book->valuelist[entry*book->dim+component];
        }
    }
    return 0;
}
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable original path required");PacketCode packet(argv[1]);BookCode book(argv[1],packet);VectorCode code(argv[1],book,packet);
    unsigned short caller=word();int contiguousCases=0,interleavedCases=0;size_t compared=0;
    std::vector<std::vector<long>> lists={{1,2,3,3},{0,2,0,2,0,2,0,2},std::vector<long>(16,4),{}};
    for(int length=1;length<12;length++)lists[3].push_back(length);lists[3].push_back(12);lists[3].push_back(12);
    for(auto& list:lists)for(int dim:{1,2,3,4,7,8,9,16}){
        BookFixture fixture(list);std::vector<float> values(fixture.owned.used_entries*dim);
        for(size_t i=0;i<values.size();i++){const float choices[]={0.0f,1.0f,-1.0f,0x1p-24f,0x1p-25f,1.0e10f,1.0e-10f,-0.25f};values[i]=choices[i%8];}
        Guarded<float> guarded(values.data(),values.size());fixture.owned.dim=dim;fixture.owned.valuelist=guarded.pointer();
        for(int bits:{24,53})for(int count:{0,1,3,8,17,64})for(int pattern=0;pattern<3;pattern++)for(int storage:{0,1,3,64})for(int alignment:{0,1,7}){
            auto compare=[&](bool interleaved,int channels,int offset){
                std::array<unsigned char,192+Guard*2> input;input.fill(0xa5);for(int i=0;i<192;i++)input[Guard+i]=(unsigned char)(pattern==0?0:pattern==1?255:((i*73+19)^((i>>1)*29)));auto inputBefore=input;
                Outputs native,candidate,reference;for(int channel=0;channel<4;channel++)for(size_t i=0;i<native[channel].size();i++){
                    if(i<Guard||i>=Guard+Samples){uint32_t raw=Canary;memcpy(&native[channel][i],&raw,4);}else native[channel][i]=(float)((int)((i+channel)%7)-3)/4.0f;
                }candidate=reference=native;
                std::array<uint32_t,5+Guard*2> a,b,c;a.fill(Canary);b.fill(Canary);c.fill(Canary);
                auto* na=(oggpack_buffer*)(a.data()+Guard);auto* nb=(oggpack_buffer*)(b.data()+Guard);auto* nc=(oggpack_buffer*)(c.data()+Guard);
                na->buffer=input.data()+Guard;na->ptr=na->buffer;na->endbyte=0;na->endbit=alignment;na->storage=storage;*nb=*nc=*na;
                codebook before=fixture.owned;long actual=0,expected=0,independentResult=0;
                trig_context(bits,[&]{
                    float* nativeChannels[4];float* candidateChannels[4];for(int channel=0;channel<4;channel++){nativeChannels[channel]=native[channel].data()+Guard;candidateChannels[channel]=candidate[channel].data()+Guard;}
                    if(interleaved){actual=code.interleaved(&fixture.owned,nativeChannels,offset,channels,na,count);expected=vorbis_book_decodevv_add(&fixture.owned,candidateChannels,offset,channels,nb,count);}
                    else{actual=code.contiguous(&fixture.owned,nativeChannels[0],na,count);expected=vorbis_book_decodev_add(&fixture.owned,candidateChannels[0],nb,count);}
                    independentResult=independent(&fixture.owned,reference,nc,count,channels,offset,interleaved);
                });
                require(actual==expected&&actual==independentResult,"native/public/independent vector return");
                require(memcmp(&native,&candidate,sizeof(native))==0&&memcmp(&native,&reference,sizeof(native))==0,"complete native/public/independent guarded vector output");
                require(a==b&&a==c,"complete guarded vector packet state");require(input==inputBefore,"immutable padded vector packet");
                require(memcmp(&before,&fixture.owned,sizeof(before))==0,"immutable vector codebook fields");fixture.check();guarded.check();
                for(size_t i=0;i<a.size();i++)if(i<Guard||i>=Guard+5)require(a[i]==Canary,"vector cursor canary");
                for(int channel=0;channel<4;channel++)for(size_t i=0;i<native[channel].size();i++)if(i<Guard||i>=Guard+Samples){uint32_t raw;memcpy(&raw,&native[channel][i],4);require(raw==Canary,"vector output canary");}
                require(word()==caller&&(__readeflags()&0x400)==0,"vector caller controls restored");
                compared+=sizeof(native)+sizeof(a)+4;if(interleaved)interleavedCases++;else contiguousCases++;
            };
            compare(false,1,0);for(int channels:{1,2,3,4})for(int offset:{0,1,16})compare(true,channels,offset);
        }
    }
    require(contiguousCases==13824&&interleavedCases==165888,"complete vector matrix");
    printf("{\"status\":\"PASS_SCOPED_CODEBOOK_VECTOR_ORACLE\",\"contiguousCases\":%d,\"interleavedCases\":%d,\"comparedBytes\":%zu,\"auditedInstructions\":282,\"scope\":\"Only contiguous/interleaved adds, public-owned guarded setup/value tables and pinned entry/packet dependencies. Full outputs/cursors and independent flattened indexing with explicit x8724/53. No strided add/stack helpers/original setup/full PCM/audio/Unity/production/C3.\"}\n",contiguousCases,interleavedCases,compared);return 0;
}catch(const std::exception& error){fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
