// Owned arithmetic/SSE2 behavior probe. No original executable/code loaded or executed.
#include "native_text_trig.h"
#include <windows.h>
#include <cstdio>
#include <cmath>
#include <vector>
struct Offset {float angle,argument;double sine,cosine;int x,y;};
static_assert(sizeof(Offset)==32,"Explicit numeric offset packet");
static int coordinate(double trig,int radius){
 float value;const double half=0.5;
 __asm{fld trig}__asm{fimul radius}__asm{fstp value}
 if(value>0){__asm{fld value}__asm{fadd half}__asm{fstp value}}
 else if(value<0){__asm{fld value}__asm{fsub half}__asm{fstp value}}
 return static_cast<int>(value);
}
static int run(int argc,char** argv){
 if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,input)!=1||count>4096)return 4;fwrite(&count,4,1,output);
 unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 if((_mm_getcsr()&0x6000)!=0)return 5;
 const double eight=8,full=360,half=180,pi=3.141592653589793238462643383279502884;
 for(unsigned n=0;n<count;n++){
  int x,y;if(fread(&x,4,1,input)!=1||fread(&y,4,1,input)!=1||abs(x)>4096||abs(y)>4096||x+y<0)return 6;
  float sum,root,denominator,step;double rootDouble;
  __asm{fild y}__asm{fiadd x}__asm{fstp sum}
  rootDouble=std::sqrt(static_cast<double>(sum));
  __asm{fld rootDouble}__asm{fstp root}__asm{fld root}__asm{fmul eight}__asm{fstp denominator}
  __asm{fld denominator}__asm{fdivr full}__asm{fstp step}
  std::vector<Offset> values;float angle=0;
  do{
   double argument;__asm{fld angle}__asm{fmul half}__asm{fdiv pi}__asm{fstp argument}
   const double sine=Sine(argument),cosine=Cosine(argument);
   values.push_back({angle,static_cast<float>(argument),sine,cosine,coordinate(sine,x),coordinate(cosine,y)});
   if(values.size()>4096)return 7;
   __asm{fld angle}__asm{fadd step}__asm{fstp angle}
  }while(angle<360);
  unsigned length=static_cast<unsigned>(values.size());
  fwrite(&sum,4,1,output);fwrite(&root,4,1,output);fwrite(&denominator,4,1,output);fwrite(&step,4,1,output);fwrite(&length,4,1,output);
  fwrite(values.data(),sizeof(Offset),length,output);
 }
 __asm{fldcw saved}fclose(input);fclose(output);return 0;
}
int main(int argc,char** argv){SetErrorMode(0x8003);try{return run(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned ellipse probe: %s\n",e.what());return 90;}}
