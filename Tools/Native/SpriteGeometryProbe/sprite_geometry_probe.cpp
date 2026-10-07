#include <windows.h>
#include <cstdint>
#include <cstdio>
#include <cstring>
struct Input{int32_t rect[4],tw,th;float x,y,z;uint32_t argb;int32_t vx,vy,vw,vh;};
static float integer(int value){float r;__asm{fild value}__asm{fstp r}return r;}
static float inverse(int value){float r;__asm{fild value}__asm{fld1}__asm{fdivrp st(1),st(0)}__asm{fstp r}return r;}
static float product(int value,float factor){float r;__asm{fild value}__asm{fmul factor}__asm{fstp r}return r;}
static float add(float a,float b){float r;__asm{fld a}__asm{fadd b}__asm{fstp r}return r;}
static float sub(float a,float b){float r;__asm{fld a}__asm{fsub b}__asm{fstp r}return r;}
static float mul(float a,float b){float r;__asm{fld a}__asm{fmul b}__asm{fstp r}return r;}
static void raw(uint32_t* target,float value){memcpy(target,&value,4);}
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 uint32_t count;if(fread(&count,4,1,input)!=1||count>1000000)return 4;fwrite(&count,4,1,output);
 unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 for(uint32_t n=0;n<count;n++){
  Input row;uint32_t result[42]={};if(fread(&row,sizeof(row),1,input)!=1)return 5;
  float iw=inverse(row.tw),ih=inverse(row.th);float x=add(row.x,integer(row.rect[2]-row.rect[0])),y=add(row.y,integer(row.rect[3]-row.rect[1]));
  float u0=product(row.rect[0],iw),u1=product(row.rect[2],iw),v0=product(row.rect[1],ih),v1=product(row.rect[3],ih);
  for(int corner=0;corner<4;corner++){int at=corner*6;raw(result+at,corner>=2?x:row.x);raw(result+at+1,corner&1?y:row.y);raw(result+at+2,row.z);result[at+3]=row.argb;raw(result+at+4,corner>=2?u1:u0);raw(result+at+5,corner&1?v1:v0);}
  float ix=inverse(row.vw),iy=inverse(row.vh);
  raw(result+24,add(ix,ix));raw(result+29,mul(iy,-2));raw(result+34,1);raw(result+39,1);
  raw(result+36,sub(sub(mul(product(row.vx,ix),-2),ix),1));raw(result+37,add(mul(add(add(integer(row.vy),integer(row.vy)),1),iy),1));
  raw(result+40,iw);raw(result+41,ih);if(fwrite(result,sizeof(result),1,output)!=1)return 6;
 }
 __asm{fldcw saved}fclose(input);fclose(output);return 0;
}
