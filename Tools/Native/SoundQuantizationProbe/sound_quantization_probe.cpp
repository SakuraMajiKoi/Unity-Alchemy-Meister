// Independent owned x87 PCM conversion oracle; no original code or assets.
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
#include <emmintrin.h>
#include <cstdint>
#include <cstring>
#include <fstream>
#include <iostream>
#include <vector>

static int convert(float sample, unsigned short precision, bool fallback) {
    unsigned short saved, productControl, truncControl;
    double scale=32767.0, product;
    long long integral;
    __asm { fnstcw saved }
    productControl=(saved&~0x0f00)|precision|0x3f;
    truncControl=productControl|0x0c00;
    if(fallback){
        __asm {
            fldcw productControl
            fld sample
            fmul scale
            fldcw truncControl
            fistp integral
            fldcw saved
        }
        return static_cast<int>(integral);
    }
    __asm {
        fldcw productControl
        fld sample
        fmul scale
        fstp product
        fldcw saved
    }
    return _mm_cvttsd_si32(_mm_set_sd(product));
}
static DWORD WINAPI worker(void* value){
    unsigned short control;
    __asm { fnstcw control }
    *static_cast<unsigned short*>(value)=control;
    return 0;
}
int wmain(int argc,wchar_t** argv){
    SetErrorMode(0x8003);
    if(argc!=2)return 2;
    unsigned short saved,creator,child=0;
    __asm { fnstcw saved }
    creator=(saved&~0x0f00)|0x3f;
    __asm { fldcw creator }
    HANDLE thread=CreateThread(nullptr,0,worker,&child,0,nullptr);
    if(!thread||WaitForSingleObject(thread,1000)!=WAIT_OBJECT_0){
        std::cerr<<"Owned FPU worker failed retirement.\n";
        TerminateProcess(GetCurrentProcess(),3);
    }
    CloseHandle(thread);
    __asm { fldcw saved }
    std::vector<uint32_t> cases={0,0x80000000,1,0x80000001,0x3f000000,0xbf000000,
        0x3f800000,0xbf800000,0x40000000,0xc0000000,0x47000000,0xc7000000};
    for(uint32_t raw=0x3f7ff000;raw<0x3f802000;++raw){cases.push_back(raw);cases.push_back(raw|0x80000000);}
    uint32_t fixtureSeed=0x37032767;
    for(int i=0;i<32768;++i){fixtureSeed=fixtureSeed*1664525u+1013904223u;
        uint32_t raw=(fixtureSeed&0x7fffffff)%0x47000001;
        cases.push_back(raw);cases.push_back(raw|0x80000000);}
    std::ofstream out(argv[1],std::ios::binary);
    if(!out)return 2;
    const uint32_t header[]={0x50513453,static_cast<uint32_t>(cases.size()),creator,child};
    out.write(reinterpret_cast<const char*>(header),sizeof header);
    for(uint32_t raw:cases){float sample;std::memcpy(&sample,&raw,4);
        out.write(reinterpret_cast<const char*>(&raw),4);
        for(bool fallback:{false,true})for(unsigned short precision:{0u,0x200u,0x300u}){
            const int result=convert(sample,precision,fallback);
            out.write(reinterpret_cast<const char*>(&result),4);
        }
    }
    out.close();if(!out)return 2;
    std::cout<<"PASS: owned x87 PCM oracle "<<cases.size()<<" samples; creator="<<creator<<" worker="<<child<<".\n";
    return 0;
}
