// Owned direct51B70 + actual ANSI GGO bitmap query; original code never executes.
#define main font_aspect_unused_main
#include "../FontAspectProbe/font_aspect_probe.cpp"
#undef main
#include <vector>
struct DirectInput {LOGFONTA primary;int size,aspect,weight,index,pitch,box,flag,character,format;GLYPHMETRICS reference;};
static_assert(sizeof(DirectInput)==116,"Explicit direct glyph packet");
static int directRun(int argc,char** argv){
 if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,input)!=1||count!=128)return 4;fwrite(&count,4,1,output);
 auto dpi=SetThreadDpiAwarenessContext(DPI_AWARENESS_CONTEXT_UNAWARE);if(!dpi)return 5;unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 for(unsigned n=0;n<count;n++){
  DirectInput p;if(fread(&p,sizeof p,1,input)!=1)return 6;LOGFONTA selected=p.primary;auto reference=p.reference;
  int calibrated=p.flag==0&&p.aspect!=0&&p.character<256;
  if(calibrated){Input args={};args.previous=selected;args.size=args.requested=p.size;args.aspect=p.aspect;args.character=p.character;args.weight=p.weight;args.index=p.index;args.pitch=p.pitch;args.box=p.box;args.reference=reference;Output result={};probe(args,result);selected=result.record;reference=result.reference;}
  HDC dc=CreateICA("DISPLAY",nullptr,nullptr,nullptr);if(!dc)throw std::runtime_error("direct DC");auto stock=GetCurrentObject(dc,OBJ_FONT);auto f=CreateFontIndirectA(&selected);if(!f)throw std::runtime_error("direct font");SelectObject(dc,f);
  MAT2 matrix={{0,1},{0,0},{0,0},{0,1}};GLYPHMETRICS gm={};auto length=GetGlyphOutlineA(dc,p.character,p.format,&gm,0,nullptr,&matrix);
  if(length==GDI_ERROR||length>16*1024*1024)throw std::runtime_error("direct GGO bounds");std::vector<unsigned char> bitmap(length);
  if(length&&GetGlyphOutlineA(dc,p.character,p.format,&gm,length,bitmap.data(),&matrix)!=length)throw std::runtime_error("direct GGO changed");
  SelectObject(dc,stock);DeleteObject(f);DeleteDC(dc);
  fwrite(&selected,60,1,output);fwrite(&reference,20,1,output);fwrite(&gm,20,1,output);fwrite(&calibrated,4,1,output);fwrite(&length,4,1,output);if(length)fwrite(bitmap.data(),length,1,output);
  for(auto value:bitmap){signed char signedValue=static_cast<signed char>(value);unsigned char shifted=static_cast<unsigned char>(signedValue>>2);fwrite(&shifted,1,1,output);}
 }
 __asm{fldcw saved}SetThreadDpiAwarenessContext(dpi);fclose(input);fclose(output);return 0;
}
#ifndef SYS4_DIRECT_GLYPH_LIBRARY
int main(int argc,char** argv){SetErrorMode(0x8003);try{return directRun(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned direct glyph probe: %s\n",e.what());return 90;}}
#endif
