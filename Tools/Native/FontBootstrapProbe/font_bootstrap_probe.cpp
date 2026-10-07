// Owned58C10 pre-rebuild record transcription. No original code loaded/executed.
#include <windows.h>
#include <cstdio>
#include <cstring>
#include <stdexcept>
#include "constants.h"
struct Input {LOGFONTA previous;char face[32];};
struct Output {LOGFONTA records[4];int scalar[8];};
static_assert(sizeof(Input)==92&&sizeof(Output)==272,"Explicit bootstrap packets");
static int run(int argc,char** argv){
 if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,input)!=1||count!=64)return 4;fwrite(&count,4,1,output);
 for(unsigned n=0;n<count;n++){
  Input p;Output o={};if(fread(&p,sizeof p,1,input)!=1)return 5;
  auto &a=o.records[0];a=p.previous;memset(&a,0,28);a.lfHeight=-24;a.lfWidth=-12;a.lfCharSet=1;
  if(strcpy_s(a.lfFaceName,32,p.face))return 6;
  auto &b=o.records[1];b=a;b.lfHeight=-8;b.lfWidth=-4;if(strcpy_s(b.lfFaceName,32,NATIVE_REFERENCE))return 7;
  auto &c=o.records[2];c=a;c.lfEscapement=c.lfOrientation=2700;if(sprintf_s(c.lfFaceName,32,NATIVE_VERTICAL_FORMAT,p.face)<0)return 8;
  auto &d=o.records[3];d=b;d.lfEscapement=d.lfOrientation=2700;
  int scalar[]={6,24,8,0xffffff,0,0,1,0};memcpy(o.scalar,scalar,sizeof scalar);fwrite(&o,sizeof o,1,output);
 }
 fclose(input);fclose(output);return 0;
}
int main(int argc,char** argv){SetErrorMode(0x8003);try{return run(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned bootstrap probe: %s\n",e.what());return 90;}}
