#include <windows.h>
#include <cstdint>
#include <cstdio>
#include <cstring>
#include <initializer_list>
struct Command {uint32_t opcode;int32_t args[5];};
static_assert(sizeof(Command)==24,"Numeric prefix contract");
static uint32_t record[185];static int32_t first,count;
static uint32_t raw(float value){uint32_t result;memcpy(&result,&value,4);return result;}
static void identity(int offset){for(int n=0;n<16;n++)record[offset/4+n]=n%5==0?0x3f800000:0;}
static void reset(){memset(record,0,sizeof(record));record[0x60/4]=record[0x64/4]=record[0x240/4]=0xffffffff;
 for(int at:{0x6c,0xac,0xec,0x12c,0x16c,0x1ac,0x250,0x290})identity(at);first=count=0;}
static float numeric(int value,bool percent){float converted,result;double divisor=100;
 __asm {
  fild value
  fstp converted
 }
 if(percent){__asm {
  fld converted
  fdiv divisor
  fstp result
 }}else result=converted;
 return result;}
static void matrix(int at,const int32_t* xyz,bool scale){identity(at);
 for(int n=0;n<3;n++)record[at/4+(scale?5*n:12+n)]=raw(numeric(xyz[n],scale));record[0x68/4]=1;}
int main(int argc,char** argv){SetErrorMode(0x8003);if(argc!=3)return 2;
 FILE *input=nullptr,*output=nullptr;if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 uint32_t commands;if(fread(&commands,4,1,input)!=1||commands>1000000)return 4;
 unsigned short saved,control=0x007f;__asm {
  fnstcw saved
  fldcw control
 }
 reset();for(uint32_t n=0;n<commands;n++){Command row;if(fread(&row,24,1,input)!=1)return 5;
  switch(row.opcode){
   case 0x229:reset();first=row.args[0];count=row.args[1];for(int k=0;k<3;k++)record[6+k]=raw(numeric(row.args[2+k],false));break;
   case 0x22a:matrix(0x6c,row.args,true);break;
   case 0x22c:matrix(0x16c,row.args,false);break;
   case 0x22d:case 0x22f:{bool scale=row.opcode==0x22d;record[0]|=2;record[0x34/4]=0;
    record[(scale?0x3c:0x44)/4]=row.args[0];record[(scale?0x50:0x58)/4]=row.args[1];matrix(scale?0xac:0x1ac,row.args+2,scale);break;}
   default:return 6;
  }
 }
 __asm {fldcw saved}
 if(record[0]&2)return 7;uint32_t words=187;fwrite(&words,4,1,output);fwrite(&first,4,1,output);fwrite(&count,4,1,output);fwrite(record,sizeof(record),1,output);
 fclose(input);fclose(output);return 0;
}
