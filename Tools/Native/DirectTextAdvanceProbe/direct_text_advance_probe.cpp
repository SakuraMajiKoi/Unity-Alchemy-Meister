// Owned direct35598=0 advance branches from45E4E0/460250; no original execution.
#include <windows.h>
#include <cstdio>
#include <stdexcept>
struct Input {int aspect,effect,character,blank,glyph,reference,config,extent,size;};
static_assert(sizeof(Input)==36,"Explicit direct advance packet");
static int resolve(const Input& p){
 if(p.blank){if(p.config==1&&(p.effect==0||p.aspect<=1))return p.extent;return (p.effect==0?static_cast<short>(p.reference):p.size)/(p.character<256?2:1);}
 if(!p.blank&&(p.effect==0||p.aspect==0))return static_cast<short>(p.glyph);
 int reference=static_cast<short>(p.reference);float divisor=p.character<256?2.0f:1.0f;double half=0.5,value;
 __asm{fild reference}__asm{fdiv divisor}__asm{fadd half}__asm{fstp value}
 return static_cast<int>(value);
}
static int run(int argc,char** argv){
 if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,input)!=1||count!=4096)return 4;fwrite(&count,4,1,output);
 unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 for(unsigned n=0;n<count;n++){Input p;if(fread(&p,sizeof p,1,input)!=1)return 5;int result=resolve(p);fwrite(&result,4,1,output);}
 __asm{fldcw saved}fclose(input);fclose(output);return 0;
}
int main(int argc,char** argv){SetErrorMode(0x8003);try{return run(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned direct text advance probe: %s\n",e.what());return 90;}}
