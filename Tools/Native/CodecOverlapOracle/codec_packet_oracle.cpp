#include "packet404_helpers.h"
#include "packet_audit404.h"
extern "C" int owned_packet_bitwidth(unsigned);
struct PacketCode {
    void* code=nullptr;void* masks=nullptr;
    static constexpr unsigned Start=0x552a60;
    static constexpr size_t Length=0x56ead0-Start;
    ~PacketCode(){if(code)VirtualFree(code,0,MEM_RELEASE);if(masks)VirtualFree(masks,0,MEM_RELEASE);}
    explicit PacketCode(const wchar_t* path){
        std::ifstream file(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(file.good(),"immutable original read");auto size=file.tellg();require(size>0&&size<64*1024*1024,"bounded original file");
        std::vector<unsigned char> bytes((size_t)size);file.seekg(0);file.read(reinterpret_cast<char*>(bytes.data()),size);require(file.good()&&sha256(bytes.data(),bytes.size())==OriginalHash,"complete original identity");
        require(PacketLookupRaw+132<=bytes.size()&&sha256(bytes.data()+PacketLookupRaw,132)==PacketLookupHash,"complete packet mask identity");
        for(const auto& s:PacketSpans)require(s.start>=Start&&s.start-Start+s.length<=Length&&s.raw+s.length<=bytes.size()&&sha256(bytes.data()+s.raw,s.length)==s.hash,"complete packet fragment identity");
        code=VirtualAlloc(nullptr,Length,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);masks=VirtualAlloc(nullptr,132,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);
        if(!code||!masks){if(code)VirtualFree(code,0,MEM_RELEASE);if(masks)VirtualFree(masks,0,MEM_RELEASE);code=masks=nullptr;throw std::runtime_error("owned packet allocation");}
        try {
            memset(code,0xcc,Length);memcpy(masks,bytes.data()+PacketLookupRaw,132);
            for(int bits=0;bits<=32;bits++){uint32_t original;memcpy(&original,(char*)masks+bits*4,4);require(original==(uint32_t)((uint64_t(1)<<bits)-1),"all33 mask values");}
            for(const auto& s:PacketSpans)memcpy((char*)code+s.start-Start,bytes.data()+s.raw,s.length);
            for(const auto& r:PacketReads){size_t offset=r.instruction-Start+r.displacement;require(offset+4<=Length,"packet relocation bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);require(prior==0x5c7b38,"original indexed mask operand");uint32_t replacement=(uint32_t)(uintptr_t)masks;memcpy((char*)code+offset,&replacement,4);}
            DWORD prior;require(VirtualProtect(masks,132,PAGE_READONLY,&prior),"packet masks read-only");require(VirtualProtect(code,Length,PAGE_EXECUTE_READ,&prior)&&FlushInstructionCache(GetCurrentProcess(),code,Length),"audited packet code RX");
        }catch(...){VirtualFree(code,0,MEM_RELEASE);VirtualFree(masks,0,MEM_RELEASE);code=masks=nullptr;throw;}
    }
    int bitwidth(unsigned value){void* entry=code;int result;__asm { mov ecx,value } __asm { mov edi,entry } __asm { call edi } __asm { mov result,eax } return result;}
    long operation(int operation,oggpack_buffer* state,int bits,unsigned char* input){
        require(operation>=0&&operation<=2&&bits>=0&&bits<=32,"bounded packet operation/width");
        require(state&&state->buffer==input&&state->ptr==input+state->endbyte&&state->endbyte>=0&&state->endbyte<=128&&state->endbit>=0&&state->endbit<=7&&state->storage>=0&&state->storage<=64,"known bounded packet state");
        require(state->endbyte+5<192,"owned padding covers all byte reads/cursor movement");
        unsigned address=operation==0?0x56e930:operation==1?0x56ea10:0x56e9e0;
        void* entry=(char*)code+address-Start;
        if(operation==2){using Function=void(__cdecl*)(oggpack_buffer*,int);((Function)entry)(state,bits);return 0;}
        using Function=long(__cdecl*)(oggpack_buffer*,int);return ((Function)entry)(state,bits);
    }
};
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable original path required");PacketCode code(argv[1]);unsigned short caller=word();int operations=0,widths=0;size_t compared=132;
    static_assert(sizeof(oggpack_buffer)==20&&sizeof(long)==4,"native packet ABI");
    static_assert(offsetof(oggpack_buffer,endbyte)==0&&offsetof(oggpack_buffer,endbit)==4&&offsetof(oggpack_buffer,buffer)==8&&offsetof(oggpack_buffer,ptr)==12&&offsetof(oggpack_buffer,storage)==16,"native packet field offsets");
    auto width=[&](unsigned value){require(code.bitwidth(value)==owned_packet_bitwidth(value),"native/public unsigned bitwidth");widths++;compared+=4;};
    for(unsigned value=0;value<65536;value++)width(value);
    for(unsigned shift=16;shift<32;shift++){unsigned value=1u<<shift;width(value-1);width(value);width(value+1);}
    for(int pattern=0;pattern<4;pattern++){
        std::array<unsigned char,192+Guard*2> input;input.fill(0xa5);unsigned char* buffer=input.data()+Guard;
        for(int i=0;i<192;i++)buffer[i]=(unsigned char)(pattern==0?0:pattern==1?255:pattern==2?(i&1?0xaa:0x55):((i*73+19)^((i>>1)*29)));
        const auto unchanged=input;
        for(int storage:{0,1,2,3,4,5,16,64})for(int endbyte:{0,1,2,3,4,5,15,16,63,64,65})for(int endbit=0;endbit<8;endbit++)for(int bits=0;bits<=32;bits++)for(int operation=0;operation<3;operation++){
            std::array<uint32_t,5+Guard*2> original,candidate;original.fill(Canary);candidate.fill(Canary);
            auto* native=(oggpack_buffer*)(original.data()+Guard);auto* publicState=(oggpack_buffer*)(candidate.data()+Guard);
            native->buffer=buffer;native->ptr=buffer+endbyte;native->endbyte=endbyte;native->endbit=endbit;native->storage=storage;*publicState=*native;
            long actual=code.operation(operation,native,bits,buffer),expected=0;
            if(operation==0)expected=oggpack_look(publicState,bits);else if(operation==1)expected=oggpack_read(publicState,bits);else oggpack_adv(publicState,bits);
            require(actual==expected,"native/public packet result");require(memcmp(original.data(),candidate.data(),sizeof(original))==0,"complete guarded packet state equality");
            if(operation!=2){
                uint32_t bitwise=0;
                if(endbyte*8+endbit+bits>storage*8)bitwise=UINT32_MAX;
                else for(int bit=0;bit<bits;bit++){int position=endbyte*8+endbit+bit;bitwise|=uint32_t((buffer[position/8]>>(position&7))&1)<<bit;}
                require((uint32_t)actual==bitwise,"independent individual-bit packet result");
            }
            int consumed=operation==0?0:bits;
            require(native->endbyte==endbyte+(endbit+consumed)/8&&native->endbit==((endbit+consumed)&7)&&native->ptr==buffer+native->endbyte&&native->buffer==buffer&&native->storage==storage,"independent cursor progression including EOF");
            for(size_t i=0;i<original.size();i++)if(i<Guard||i>=Guard+5)require(original[i]==Canary,"packet state guard");
            require(input==unchanged,"immutable guarded packet bytes");
            require(word()==caller&&(__readeflags()&0x400)==0,"caller packet control state");
            operations++;compared+=sizeof(original)+(operation==2?0:4);
        }
    }
    require(widths==65584&&operations==278784,"complete packet workload");
    printf("{\"status\":\"PASS_SCOPED_PACKET_INTEGER_ORACLE\",\"packetCases\":%d,\"bitwidthCases\":%d,\"comparedBytes\":%zu,\"callerCW\":%u,\"auditedInstructions\":170,\"scope\":\"Only bounded native look/read/advance/bitwidth with exact file mask snapshot; complete guarded state/input versus publicOgg1.0, including EOF and zero-bit padded input. No whole packet/codebook/floor/residue/PCM/live init/audio/Unity/production/C3.\"}\n",operations,widths,compared,caller);return 0;
}catch(const std::exception& error){fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
