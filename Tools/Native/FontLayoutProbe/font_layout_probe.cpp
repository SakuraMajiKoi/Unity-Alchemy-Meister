// Owned numeric transcription163D0/52320. Never loads original executable/code.
#include <windows.h>
#include <cstdio>
#include <cstring>
#include <stdexcept>
#include "font_layout_constants.h"
struct Input {int size,setSize,b61c,aspect;float sx,sy;unsigned char primary[60],rotated[60];};
struct Output {unsigned char records[240];int width,scaledWidth,scaledHeight,primaryBytes,rotatedBytes;};
static_assert(sizeof(Input)==144&&sizeof(Output)==260,"Explicit raw font packet");
static void put(unsigned char* p,int value){memcpy(p,&value,4);}
static int get(const unsigned char* p){int value;memcpy(&value,p,4);return value;}
static int scale(int height,float sy){double value;const double half=0.5;__asm{fild height}__asm{fmul sy}__asm{fadd half}__asm{fstp value}return static_cast<int>(value);}
static int aspectWidth(int width,float sy,float sx){double value;__asm{fild width}__asm{fdiv sy}__asm{fmul sx}__asm{fstp value}return static_cast<int>(value);}
static int run(int argc,char** argv){
 if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,input)!=1||count>4096)return 4;fwrite(&count,4,1,output);
 unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 for(unsigned n=0;n<count;n++){
  Input p;if(fread(&p,sizeof p,1,input)!=1||p.size<-4096||p.size>4096)return 5;
  Output o={};memcpy(o.records,p.primary,60);memcpy(o.records+60,p.rotated,60);
  const int height=-p.size;
  if(p.setSize){put(o.records+4,-(p.size/2));put(o.records+64,-(p.size/2));}
  put(o.records,height);put(o.records+60,height);
  put(o.records+120,height);put(o.records+124,-(p.size/2));put(o.records+136,get(p.primary+16));
  o.records[143]=1;memcpy(o.records+148,reference_face,sizeof reference_face);
  memcpy(o.records+180,o.records,60);
  if(p.b61c==0){const int h=scale(height,p.sy);int w=h/2;if(p.aspect==1&&p.sx!=p.sy)w=aspectWidth(w,p.sy,p.sx);put(o.records+180,h);put(o.records+184,w);}
  o.width=get(o.records+4);o.scaledWidth=get(o.records+184);o.scaledHeight=get(o.records+180);
  const int primaryExtent=height/4-1;int rotatedExtent=height/4*4+4;if(rotatedExtent<0)rotatedExtent=-rotatedExtent;
  o.primaryBytes=primaryExtent*primaryExtent*16;o.rotatedBytes=rotatedExtent*rotatedExtent*4;
  fwrite(&o,sizeof o,1,output);
 }
 __asm{fldcw saved}fclose(input);fclose(output);return 0;
}
int main(int argc,char** argv){SetErrorMode(0x8003);try{return run(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned font layout probe: %s\n",e.what());return 90;}}
