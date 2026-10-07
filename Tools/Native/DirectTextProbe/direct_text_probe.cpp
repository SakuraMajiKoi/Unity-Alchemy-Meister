// Owned GDI preparation only. Never loads or executes original instructions.
#define SYS4_DIRECT_GLYPH_LIBRARY
#include "../DirectGlyphProbe/direct_glyph_probe.cpp"
static int textRun(int argc,char** argv){
 if(argc!=3)return 2;FILE *in=nullptr,*out=nullptr;if(fopen_s(&in,argv[1],"rb")||fopen_s(&out,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,in)!=1||count!=128)return 4;fwrite(&count,4,1,out);
 auto dpi=SetThreadDpiAwarenessContext(DPI_AWARENESS_CONTEXT_UNAWARE);if(!dpi)return 5;unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 for(unsigned n=0;n<count;n++){
  DirectInput p;if(fread(&p,sizeof p,1,in)!=1||p.flag)return 6;
  HDC dc=CreateICA("DISPLAY",nullptr,nullptr,nullptr);if(!dc)throw std::runtime_error("text DC");auto stock=GetCurrentObject(dc,OBJ_FONT);
  auto f=CreateFontIndirectA(&p.primary);if(!f)throw std::runtime_error("base font");SelectObject(dc,f);TEXTMETRICA base={};if(!GetTextMetricsA(dc,&base))throw std::runtime_error("base TM");
  SIZE space={},full={};char ascii[2]={' ',0},wide[3]={char(0x81),char(0x40),0};
  if(!GetTextExtentPoint32A(dc,ascii,1,&space)||!GetTextExtentPoint32A(dc,wide,2,&full))throw std::runtime_error("blank extent");SelectObject(dc,stock);DeleteObject(f);
  LOGFONTA ref={};ref.lfHeight=-p.size;ref.lfWidth=-(p.size/2);ref.lfWeight=p.weight;ref.lfCharSet=1;strcpy_s(ref.lfFaceName,32,NATIVE_REFERENCE);
  f=CreateFontIndirectA(&ref);if(!f)throw std::runtime_error("reference font");SelectObject(dc,f);TEXTMETRICA tm={};GLYPHMETRICS gm={};MAT2 mat={{0,1},{0,0},{0,0},{0,1}};
  if(!GetTextMetricsA(dc,&tm)||GetGlyphOutlineA(dc,0x8c83,0,&gm,0,nullptr,&mat)==GDI_ERROR)throw std::runtime_error("reference metric");SelectObject(dc,stock);DeleteObject(f);
  int meta[5]={base.tmAscent,tm.tmAscent,gm.gmCellIncX,space.cx,full.cx};fwrite(meta,sizeof meta,1,out);
  unsigned chars[3]={static_cast<unsigned>(p.character),0x30,0x8c83};
  for(auto ch:chars){
   auto selected=p.primary;auto reference=p.reference;int branch=0,calibrated=p.aspect!=0&&ch<256;
   if(calibrated){Input args={};args.previous=selected;args.size=args.requested=p.size;args.aspect=p.aspect;args.character=ch;args.weight=p.weight;args.index=p.index;args.pitch=p.pitch;args.box=p.box;args.reference=reference;Output result={};probe(args,result);selected=result.record;reference=result.reference;branch=result.branch;}
   f=CreateFontIndirectA(&selected);if(!f)throw std::runtime_error("selected font");SelectObject(dc,f);GLYPHMETRICS glyph={};auto length=GetGlyphOutlineA(dc,ch,p.format,&glyph,0,nullptr,&mat);
   if(length==GDI_ERROR||length>16*1024*1024)throw std::runtime_error("glyph length");std::vector<unsigned char> bitmap(length);
   if(length&&GetGlyphOutlineA(dc,ch,p.format,&glyph,length,bitmap.data(),&mat)!=length)throw std::runtime_error("glyph bytes");SelectObject(dc,stock);DeleteObject(f);
   fwrite(&branch,4,1,out);fwrite(&selected,60,1,out);fwrite(&reference,20,1,out);fwrite(&glyph,20,1,out);fwrite(&calibrated,4,1,out);fwrite(&length,4,1,out);if(length)fwrite(bitmap.data(),length,1,out);
   for(auto b:bitmap){unsigned char shifted=static_cast<unsigned char>(static_cast<signed char>(b)>>2);fwrite(&shifted,1,1,out);}
  }
  DeleteDC(dc);
 }
 __asm{fldcw saved}SetThreadDpiAwarenessContext(dpi);fclose(in);fclose(out);return 0;
}
int main(int argc,char** argv){SetErrorMode(0x8003);try{return textRun(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned direct text probe: %s\n",e.what());return 90;}}
