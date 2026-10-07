#include <windows.h>
#include <cstdint>
#include <cstdio>
#include <cstring>
struct Case {uint32_t x,y,z;int32_t kind,outer,selected,flag,mode,ox,oy;uint32_t sx,sy;};
static_assert(sizeof(Case)==48,"Numeric window fixture");
static float axis(float pivot,float factor,int integerOffset,int branch) {
 float product,result;
 if(branch==1){__asm {
fld factor
fmul pivot
fstp product
fld product
fiadd integerOffset
fstp result
}}
 else if(branch==2){__asm {
fild integerOffset
fdiv factor
fadd pivot
fstp result
}}
 else{__asm {
fild integerOffset
fadd pivot
fstp result
}}
 return result;
}
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;
 FILE *input=nullptr,*output=nullptr;if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 uint32_t count;if(fread(&count,4,1,input)!=1||count>1000000)return 4;
 unsigned short saved,control=0x007f;__asm {
fnstcw saved
fldcw control
}
 fwrite(&count,4,1,output);
 for(uint32_t n=0;n<count;n++){
  Case row;if(fread(&row,48,1,input)!=1)return 5;float xyz[3],sx,sy;
  memcpy(xyz,&row.x,12);memcpy(&sx,&row.sx,4);memcpy(&sy,&row.sy,4);
  if(row.outer==0&&(row.selected<0||(row.mode==1&&row.selected==38))){
   if(row.flag!=0){row.ox=row.oy=0;sx=sy=1;}
   int branch=row.mode==2?(row.kind>=20&&row.kind<30?1:2):0;
   xyz[0]=axis(xyz[0],sx,row.ox,branch);xyz[1]=axis(xyz[1],sy,row.oy,branch);
  }
  if(fwrite(xyz,12,1,output)!=1)return 6;
 }
 __asm {fldcw saved}fclose(input);fclose(output);return 0;
}
