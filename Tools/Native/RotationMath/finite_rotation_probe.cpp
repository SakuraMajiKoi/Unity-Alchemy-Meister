//Owned numeric behavior probe. No original executable loaded or executed.
#define main RotationFixtureMain
#include "rotation_math_probe.cpp"
#undef main
#include <cstring>
struct Row {float current[4],target[4];int elapsed,remaining,duration;};
static_assert(sizeof(Row)==44,"Numeric fixture stride");
static float coefficient(float current,float target,int elapsed,int remaining,int duration,bool angle){
 float ew,rw,dw,tp,cp,sum,reciprocal,result;
 const double pi=3.1415927410125732421875,divisor=180;
 __asm {
  fild elapsed
  fstp ew
  fild remaining
  fstp rw
  fild duration
  fstp dw
  fld target
  fmul ew
  fstp tp
  fld current
  fmul rw
  fstp cp
  fld cp
  fadd tp
  fstp sum
 }
 if(angle){__asm {
  fld sum
  fdiv dw
  fmul pi
  fdiv divisor
  fstp result
 }}else{__asm {
  fld1
  fdiv dw
  fstp reciprocal
  fld sum
  fmul reciprocal
  fstp result
 }}
 return result;
}
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;
 FILE *input=nullptr,*output=nullptr;if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 uint32_t count;if(fread(&count,4,1,input)!=1||count>1000000)return 4;
 unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 fwrite(&count,4,1,output);
 for(uint32_t n=0;n<count;n++){
  Row row;float result[25];if(fread(&row,sizeof(row),1,input)!=1)return 5;
  for(int p=0;p<4;p++)result[p]=coefficient(row.current[p],row.target[p],row.elapsed,row.remaining,row.duration,p==3);
  if(Sys4RotationPrimitives(result[0],result[1],result[2],result[3],result+4)!=0)return 6;
  matrix(result+9,result+4);if(fwrite(result,100,1,output)!=1)return 7;
 }
 __asm{fldcw saved}fclose(input);fclose(output);return 0;
}
