#include <cstdint>
#include <cmath>
#include <xmmintrin.h>
extern "C" void sys4_x87_sincos(float radians,float* output);
extern "C" unsigned int sys4_x87_controlword();
extern "C" __declspec(dllexport) int Sys4RotationAbi(){return 1;}
extern "C" __declspec(dllexport) unsigned int Sys4RotationControlWord(){return sys4_x87_controlword();}
// Pure hardware primitives recovered from492E66 and SSE49304. No graphics/clock.
extern "C" __declspec(dllexport) int Sys4RotationPrimitives(float x,float y,float z,float radians,float* output){
 if(!output||!std::isfinite(x)||!std::isfinite(y)||!std::isfinite(z)||!std::isfinite(radians))return -1;
 if((_mm_getcsr()&0x6000)!=0)return -2;
 const __m128 a=_mm_set_ss(x),b=_mm_set_ss(y),c=_mm_set_ss(z);
 __m128 length=_mm_add_ss(_mm_add_ss(_mm_mul_ss(a,a),_mm_mul_ss(b,b)),_mm_mul_ss(c,c));
 float squared=_mm_cvtss_f32(length);if(!std::isfinite(squared))return -3;
 if(squared>=0x1p-46f){
  __m128 inverse=_mm_rsqrt_ss(length);
  __m128 product=_mm_mul_ss(_mm_mul_ss(inverse,length),inverse);
  __m128 half=_mm_mul_ss(inverse,_mm_set_ss(0.5f));
  __m128 refined=_mm_mul_ss(_mm_sub_ss(_mm_set_ss(3.0f),product),half);
  output[0]=_mm_cvtss_f32(_mm_mul_ss(a,refined));
  output[1]=_mm_cvtss_f32(_mm_mul_ss(b,refined));
  output[2]=_mm_cvtss_f32(_mm_mul_ss(c,refined));
 }else output[0]=output[1]=output[2]=0;
 sys4_x87_sincos(radians,output+3);return 0;
}
