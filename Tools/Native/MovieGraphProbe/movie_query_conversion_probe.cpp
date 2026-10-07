// Independent numeric oracle: x87 multiply and SSE2 truncation. No game process,
// COM, assets, text, images or audio. Profiles explicit; startup selection unknown.
#include <cstdint>
#include <cstring>
#include <cmath>
#include <iostream>
#include <iomanip>
#include <vector>
#include <emmintrin.h>
#include <limits>
#define WIN32_LEAN_AND_MEAN
#include <windows.h>
static int fast(double seconds,unsigned short precision) {
    unsigned short oldControl,newControl;double product,scale=1000.0;
    __asm { fnstcw oldControl }
    newControl=(oldControl&~0x0300)|precision;
    __asm {
        fldcw newControl
        fld seconds
        fmul scale
        fstp product
        fldcw oldControl
    }
    return _mm_cvttsd_si32(_mm_set_sd(product));
}
static int fallback(double seconds,unsigned short precision) {
    unsigned short oldControl,newControl,productControl;double scale=1000.0;long long integral;
    __asm { fnstcw oldControl }
    // Independent truncation oracle for finite in-range fallback, not copied CRT.
    newControl=(oldControl&~0x0f00)|precision|0x0c00;
    productControl=(oldControl&~0x0f00)|precision;
    __asm {
        fldcw productControl
        fld seconds
        fmul scale
        fldcw newControl
        fistp integral
        fldcw oldControl
    }
    return static_cast<int>(integral);
}
int main() {
    unsigned short initialControl;
    __asm { fnstcw initialControl }
    std::cerr<<"feature_10="<<IsProcessorFeaturePresent(PF_XMMI64_INSTRUCTIONS_AVAILABLE)
        <<"\nx87_control=0x"<<std::hex<<initialControl<<std::dec<<"\n";
    std::vector<double> cases={0.0,-0.0,.9970056,.7575394,.999,-.999,
        std::numeric_limits<double>::infinity(),-std::numeric_limits<double>::infinity(),std::numeric_limits<double>::quiet_NaN()};
    for(int n:{-2147483647,-1001,-1000,-999,-1,0,1,999,1000,1001,2147483647}) {
        const double seconds=static_cast<double>(n)/1000.0;
        cases.push_back(seconds);cases.push_back(std::nextafter(seconds,INFINITY));cases.push_back(std::nextafter(seconds,-INFINITY));
    }
    cases.push_back(2147483648.0/1000.0);cases.push_back(-2147483648.0/1000.0);
    uint32_t seed=0x23e23f;
    for(int i=0;i<10000;++i){seed=seed*1664525u+1013904223u;const auto n=static_cast<int32_t>(seed);cases.push_back(static_cast<double>(n)/1000.0);}
    std::cout<<"secondsBits\tfast53\tfast64\tfallback53\tfallback64\n";
    for(double seconds:cases) {
        uint64_t bits;std::memcpy(&bits,&seconds,sizeof bits);
        std::cout<<std::hex<<std::setw(16)<<std::setfill('0')<<bits<<std::dec<<"\t"<<fast(seconds,0x0200)<<"\t"<<fast(seconds,0x0300)<<"\t"<<fallback(seconds,0x0200)<<"\t"<<fallback(seconds,0x0300)<<"\n";
    }
    return 0;
}
