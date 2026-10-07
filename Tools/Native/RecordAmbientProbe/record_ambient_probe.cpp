//Owned arithmetic fixture; never executes original engine.
#define main finite_fixture_main
#include "../RecordColorAtlasProbe/record_color_atlas_probe.cpp"
#undef main
#define main rotation_fixture_main
#include "../RotationMath/rotation_math_probe.cpp"
#undef main
struct AmbientInput {Input finite;uint32_t previous;};
static float blend(float current,float target,int weight,int remaining,int period){
 float a,b,sum,inverse,result,w,r;
 __asm {
  fild weight
  fstp w
  fld w
  fmul target
  fstp a
  fild remaining
  fstp r
  fld r
  fmul current
  fstp b
  fld b
  fadd a
  fstp sum
  fild period
  fld1
  fdivrp st(1),st(0)
  fstp inverse
  fld inverse
  fmul sum
  fstp result
 }
 return result;
}
static uint32_t elapsed(uint32_t* w,int at,uint32_t clock){if(!w[at/4])w[at/4]=clock;return clock-w[at/4];}
static uint32_t triangle(uint32_t value,uint32_t period){uint32_t phase=value%period;if(phase>=period/2)phase=period-phase;return phase*2;}
static void ambient(const AmbientInput& in,uint32_t* out){
 evaluate(in.finite,out);auto w=out;uint32_t* matrices=out+192;float primitives[5],radians=0;
 for(int i=0;i<48;i++)matrices[i]=(i%16)%5==0?0x3f800000:0;
 memset(out+240,0,24);if(!(w[0]&4))return;
 uint32_t period=w[0x220/4];
 if(signedWord(period)>0){uint32_t weight=triangle(elapsed(w,0x20c,in.finite.clock),period),remaining=period-weight,color=0;
  for(int shift=0;shift<32;shift+=8){uint32_t numerator=((out[185]>>shift)&255)*remaining+((w[0x240/4]>>shift)&255)*weight;color|=((numerator/period)&255)<<shift;}
  out[185]=color;out[190]=1;
 }
 for(int kind=0;kind<2;kind++){
  int start=kind?0x218:0x210,at=kind?0x22c:0x224,targetAt=kind?0x290:0x250,outputAt=kind?32:0;
  period=w[at/4];if(signedWord(period)<=0)continue;uint32_t weight=triangle(elapsed(w,start,in.finite.clock),period);
  for(int n=0;n<16;n++){float target;memcpy(&target,w+targetAt/4+n,4);float value=blend(n%5==0?1.f:0.f,target,signedWord(weight),signedWord(period-weight),signedWord(period));memcpy(matrices+outputAt+n,&value,4);}
  out[190]=1;
 }
 period=w[0x228/4];
 if(signedWord(period)>0){uint32_t product=(elapsed(w,0x214,in.finite.clock)%period)*360;int degrees=int(product/period);double pi=3.1415927410125732421875,divisor=180;
  __asm {fild degrees}__asm {fmul pi}__asm {fdiv divisor}__asm {fstp radians}
  float axis[3];memcpy(axis,w+0x244/4,12);if(Sys4RotationPrimitives(axis[0],axis[1],axis[2],radians,primitives)!=0)throw 1;
  float rotation[16];matrix(rotation,primitives);memcpy(matrices+16,rotation,64);memcpy(out+240,&radians,4);memcpy(out+241,primitives,20);out[190]=1;
 }
 period=w[0x230/4];
 if(signedWord(period)>0){uint32_t time=elapsed(w,0x21c,in.finite.clock),frame=(time/period)%w[0x238/4];offset(out+186,w,signedWord(frame));
  if(frame!=((in.previous-w[0x21c/4])/period)%w[0x238/4])out[190]=1;
 }
}
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 uint32_t count;if(fread(&count,4,1,input)!=1||count>1000000)return 4;fwrite(&count,4,1,output);
 unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 for(uint32_t n=0;n<count;n++){AmbientInput row;uint32_t result[246];if(fread(&row,sizeof(row),1,input)!=1)return 5;ambient(row,result);if(fwrite(result,sizeof(result),1,output)!=1)return 6;}
 __asm{fldcw saved}fclose(input);fclose(output);return 0;
}
