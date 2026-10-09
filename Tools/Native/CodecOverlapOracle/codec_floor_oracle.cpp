#include "floor401_helpers.h"
#include "floor_audit401.h"
extern "C" {
int owned_floor_point(int,int,int,int,int);
void owned_floor_line(int,int,int,int,float*);
const float* owned_floor_lookup(void);
}
struct FloorCode {
    void* code=nullptr;void* lookup=nullptr;
    static constexpr unsigned Start=0x554900;
    static constexpr size_t Length=0x554ad9-Start;
    ~FloorCode(){if(code)VirtualFree(code,0,MEM_RELEASE);if(lookup)VirtualFree(lookup,0,MEM_RELEASE);}
    explicit FloorCode(const wchar_t* path){
        std::ifstream file(std::filesystem::path(path),std::ios::binary|std::ios::ate);require(file.good(),"immutable original read");auto size=file.tellg();require(size>0&&size<64*1024*1024,"bounded original file");
        std::vector<unsigned char> bytes((size_t)size);file.seekg(0);file.read(reinterpret_cast<char*>(bytes.data()),size);require(file.good()&&sha256(bytes.data(),bytes.size())==OriginalHash,"complete original identity");
        require(FloorLookupRaw+1024<=bytes.size()&&sha256(bytes.data()+FloorLookupRaw,1024)==FloorLookupHash,"complete floor lookup file snapshot identity");
        for(const auto& s:FloorSpans)require(s.start>=Start&&s.start-Start+s.length<=Length&&s.raw+s.length<=bytes.size()&&sha256(bytes.data()+s.raw,s.length)==s.hash,"complete floor fragment identity");
        code=VirtualAlloc(nullptr,Length,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);lookup=VirtualAlloc(nullptr,1024,MEM_RESERVE|MEM_COMMIT,PAGE_READWRITE);
        if(!code||!lookup){if(code)VirtualFree(code,0,MEM_RELEASE);if(lookup)VirtualFree(lookup,0,MEM_RELEASE);code=lookup=nullptr;throw std::runtime_error("owned floor allocations");}
        try {
            memset(code,0xcc,Length);memcpy(lookup,bytes.data()+FloorLookupRaw,1024);
            require(memcmp(lookup,owned_floor_lookup(),1024)==0,"all native/public floor lookup bytes");
            for(const auto& s:FloorSpans)memcpy((char*)code+s.start-Start,bytes.data()+s.raw,s.length);
            for(const auto& r:FloorReads){size_t offset=r.instruction-Start+r.displacement;require(offset+4<=Length,"floor relocation bounds");uint32_t prior;memcpy(&prior,(char*)code+offset,4);require(prior==0x5c5df0,"original indexed floor lookup operand");uint32_t replacement=(uint32_t)(uintptr_t)lookup;memcpy((char*)code+offset,&replacement,4);}
            DWORD prior;require(VirtualProtect(lookup,1024,PAGE_READONLY,&prior),"floor snapshot read-only");require(VirtualProtect(code,Length,PAGE_EXECUTE_READ,&prior)&&FlushInstructionCache(GetCurrentProcess(),code,Length),"audited floor code RX");
        }catch(...){VirtualFree(code,0,MEM_RELEASE);VirtualFree(lookup,0,MEM_RELEASE);code=lookup=nullptr;throw;}
    }
    int point(int x0,int x1,int y0,int y1,int x){
        require(0<=x0&&x0<x1&&x1<=1024&&x0<=x&&x<=x1&&0<=y0&&y0<=65535&&0<=y1&&y1<=65535,"bounded point invocation");
        void* entry=code;int result;
        __asm { push x1 } __asm { push x0 } __asm { mov edi,entry }
        __asm { mov eax,y1 } __asm { mov edx,y0 } __asm { mov ecx,x }
        __asm { call edi } __asm { add esp,8 } __asm { mov result,eax }
        return result;
    }
    void line(int x0,int x1,int y0,int y1,float* samples){
        require(0<=x0&&x0<x1&&x1<=1024&&0<=y0&&y0<=255&&0<=y1&&y1<=255&&samples,"bounded line invocation");
        void* entry=(char*)code+0x554980-Start;
        __asm { push samples } __asm { push y0 } __asm { push x1 } __asm { push x0 }
        __asm { mov edi,entry } __asm { mov ecx,y1 } __asm { call edi } __asm { add esp,16 }
    }
};
int wmain(int argc,wchar_t** argv){SetErrorMode(0x8003);SetUnhandledExceptionFilter(owned_fault);try{
    require(argc==2,"immutable original path required");FloorCode code(argv[1]);unsigned short caller=word();int points=0,lines=0;size_t compared=1024;
    for(int bits:{24,53})for(int width:{1,2,3,4,5,7,8,15,128,1024})for(int x0:{0,1,16}){
        if(x0+width>1024)continue;int x1=x0+width;
        for(int y0:{0,1,255,32767,32768,32769,33023,65535})for(int y1:{0,1,255,32767,32768,32769,33023,65535})for(int x:{x0,x0+width/2,x1}){
            int original=0,candidate=0;trig_context(bits,[&]{original=code.point(x0,x1,y0,y1,x);candidate=owned_floor_point(x0,x1,y0,y1,x);});require(original==candidate,"native/public masked integer floor point");compared+=4;points++;
        }
        for(int y0:{0,1,2,63,127,254,255})for(int y1:{0,1,2,63,127,254,255}){
            std::array<float,2048+Guard*2> original,candidate;
            for(size_t i=0;i<original.size();i++){if(i<Guard||i>=Guard+2048){uint32_t raw=Canary;memcpy(&original[i],&raw,4);}else original[i]=(float)((int)(i%63)-31)/32.0f;}
            candidate=original;float* out=original.data()+Guard;
            trig_context(bits,[&]{code.line(x0,x1,y0,y1,out);owned_floor_line(x0,x1,y0,y1,candidate.data()+Guard);});
            require(memcmp(original.data(),candidate.data(),sizeof(original))==0,"complete guarded native/public floor line buffers");
            for(size_t i=0;i<original.size();i++)if(i<Guard||i>=Guard+2048){uint32_t raw;memcpy(&raw,&original[i],4);require(raw==Canary,"floor line boundary guard");}
            require(word()==caller&&(__readeflags()&0x400)==0,"caller floor numeric state restored");compared+=sizeof(original);lines++;
        }
    }
    require(points==10752&&lines==2744,"complete floor workload");
    printf("{\"status\":\"PASS_SCOPED_FLOOR_POINT_LINE_ORACLE\",\"pointCases\":%d,\"lineCases\":%d,\"comparedBytes\":%zu,\"callerCW\":%u,\"auditedInstructions\":167,\"scope\":\"Only bounded original point/line leaves with exact file LUT snapshot and explicit x8724/53 MXCSR1F80. Complete guarded arrays and masked point integers versus public1.0. No full floor/residue/synthesis/PCM/live initialization/audio/Unity/production/C3.\"}\n",points,lines,compared,caller);return 0;
}catch(const std::exception& error){fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
