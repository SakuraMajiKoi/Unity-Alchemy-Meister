#include <windows.h>
#include <cstdio>
#include <cstdint>
#include <cstring>
struct Input{float x,y,z;int32_t source,outer,selected,flag,mode,ox,oy;float sx,sy;};
static_assert(sizeof(Input)==48,"Sprite position fixture");
static float add(float x,float delta){float result;__asm{fld x}__asm{fadd delta}__asm{fstp result}return result;}
static float divide(int delta,float factor){float result;__asm{fild delta}__asm{fdiv factor}__asm{fstp result}return result;}
static float integer(int x){float result;__asm{fild x}__asm{fstp result}return result;}
static float scale(float value,float factor){double half=.5;double converted;int result;float answer;
 __asm{fld factor}__asm{fmul value}__asm{fadd half}__asm{fstp converted}
 __asm{cvttsd2si eax,converted}__asm{mov result,eax}
 __asm{fild result}__asm{fstp answer}return answer;}
int main(int argc,char** argv){SetErrorMode(0x8003);if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 uint32_t count;if(fread(&count,4,1,input)!=1||count>100000)return 4;fwrite(&count,4,1,output);
 unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 for(uint32_t n=0;n<count;n++){Input v;if(fread(&v,48,1,input)!=1)return 5;
  if(v.outer==0){bool special=v.source>=20&&v.source<30;float sx=v.flag?1:v.sx,sy=v.flag?1:v.sy;
   if(v.selected>=0&&v.selected!=38){if(special){v.x=scale(v.x,sx);v.y=scale(v.y,sy);}}
   else{float ox=0,oy=0;if(v.mode!=1||v.selected>=0){int ix=v.flag?0:v.ox,iy=v.flag?0:v.oy;
    if(special){v.x=scale(v.x,sx);v.y=scale(v.y,sy);ox=integer(ix);oy=integer(iy);}
    else if(!v.flag){ox=divide(ix,sx);oy=divide(iy,sy);}}
    v.x=add(v.x,ox);v.y=add(v.y,oy);}}
  if(fwrite(&v,12,1,output)!=1)return 6;}
 __asm{fldcw saved}fclose(input);fclose(output);return 0;}
