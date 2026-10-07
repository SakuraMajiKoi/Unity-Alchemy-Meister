#include <windows.h>
#include <cstdint>
#include <cstdio>
#include <cstring>
struct Input {int32_t rect[4],bounds[4];float xyz[3];int32_t expand,ox,oy;};
struct Output {int32_t rect[4];float xyz[3];uint32_t drawable;};
static float storedInt(int32_t value){float result;__asm{fild value}__asm{fstp result}return result;}
static float plus(float a,float b){float result;__asm{fld a}__asm{fadd b}__asm{fstp result}return result;}
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 uint32_t count;if(fread(&count,4,1,input)!=1||count>1000000)return 4;fwrite(&count,4,1,output);
 unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 for(uint32_t n=0;n<count;n++){
  Input row;Output result;if(fread(&row,sizeof(row),1,input)!=1)return 5;memcpy(result.rect,row.rect,16);memcpy(result.xyz,row.xyz,12);
  for(int axis=0;axis<2;axis++)if(row.rect[axis]<row.bounds[axis]){
   int32_t difference=int32_t(uint32_t(row.bounds[axis])-uint32_t(row.rect[axis]));float delta=storedInt(difference);result.rect[axis]=row.bounds[axis];
   for(int xyz=0;xyz<3;xyz++)result.xyz[xyz]=plus(xyz==axis?delta:0.f,result.xyz[xyz]);
  }
  for(int axis=2;axis<4;axis++)if(result.rect[axis]>row.bounds[axis])result.rect[axis]=row.bounds[axis];
  if(row.expand){result.rect[2]=int32_t(uint32_t(result.rect[2])+uint32_t(row.ox)*2);result.rect[3]=int32_t(uint32_t(result.rect[3])+uint32_t(row.oy)*2);}
  result.drawable=result.rect[0]<result.rect[2]&&result.rect[1]<result.rect[3];if(fwrite(&result,sizeof(result),1,output)!=1)return 6;
 }
 __asm{fldcw saved}fclose(input);fclose(output);return 0;
}
