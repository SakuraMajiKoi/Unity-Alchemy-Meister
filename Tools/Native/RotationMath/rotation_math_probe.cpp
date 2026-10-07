#include <windows.h>
#include <cstdio>
#include <cstdint>
extern "C" unsigned int sys4_x87_controlword(){unsigned short value;__asm{fnstcw value}return value;}
extern "C" void sys4_x87_sincos(float radians,float* output){
 __asm {
  mov eax,output
  fld radians
  fsincos
  fstp dword ptr [eax+4]
  fstp dword ptr [eax]
 }
}
#include "sys4_rotation_math.cpp"
static float mul(float x,float y){volatile float value=x*y;return value;}
static float add(float x,float y){volatile float value=x+y;return value;}
static float sub(float x,float y){volatile float value=x-y;return value;}
static void matrix(float* m,const float* p){
 float a=p[0],b=p[1],c=p[2],s=p[3],co=p[4],d=sub(1,co);
 float ab=mul(mul(b,a),d),bc=mul(mul(b,c),d),ca=mul(mul(c,a),d);
 m[0]=add(mul(mul(a,a),d),co);m[1]=add(ab,mul(c,s));m[2]=sub(ca,mul(b,s));m[3]=0;
 m[4]=sub(ab,mul(c,s));m[5]=add(mul(mul(b,b),d),co);m[6]=add(mul(a,s),bc);m[7]=0;
 m[8]=add(mul(b,s),ca);m[9]=sub(bc,mul(a,s));m[10]=add(mul(mul(c,c),d),co);
 m[11]=m[12]=m[13]=m[14]=0;m[15]=1;
}
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;
 FILE *input=nullptr,*output=nullptr;if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 uint32_t count;if(fread(&count,4,1,input)!=1||count>1000000)return 4;
 unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 fwrite(&count,4,1,output);
 for(uint32_t n=0;n<count;n++){
  float row[4],result[22];if(fread(row,16,1,input)!=1)return 5;
  float degrees=row[3],radians;double pi=3.1415927410125732421875,divisor=180;
  __asm {
   fld degrees
   fmul pi
   fdiv divisor
   fstp radians
  }
  result[0]=radians;
  if(Sys4RotationPrimitives(row[0],row[1],row[2],radians,result+1)!=0)return 6;
  matrix(result+6,result+1);if(fwrite(result,88,1,output)!=1)return 7;
 }
 __asm{fldcw saved}
 fclose(input);fclose(output);return 0;
}
