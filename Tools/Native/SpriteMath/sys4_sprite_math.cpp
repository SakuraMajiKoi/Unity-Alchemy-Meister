#include <cstdint>
#include <cmath>
#include <xmmintrin.h>
extern "C" __declspec(dllexport) int Sys4SpriteMathAbi(){return 1;}
//Only hardware reciprocal estimate; caller retains native refinement/order.
extern "C" __declspec(dllexport) int Sys4SpriteReciprocalEstimate(float value,float* output){
 if(!output||!std::isfinite(value)||value==0||std::fpclassify(value)==FP_SUBNORMAL)return -1;
 if((_mm_getcsr()&0x6000)!=0)return -2;
 *output=_mm_cvtss_f32(_mm_rcp_ps(_mm_set1_ps(value)));
 return std::isfinite(*output)?0:-3;
}
