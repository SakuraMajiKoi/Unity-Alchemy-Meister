// Owned EnumFontFamiliesExA/pruning transcription458040/455010. No original code execution.
#include <windows.h>
#include <cstdio>
#include <cstring>
#include <vector>
#include <stdexcept>
#include "font_catalog_constants.h"
struct Entry {char face[32];unsigned pitch;};
struct Input {int proportional,blocked,glyphPolicy;LOGFONTA current;};
static_assert(sizeof(Entry)==36&&sizeof(Input)==72,"Explicit ANSI metadata packets");
static int CALLBACK callback(const LOGFONTA* lf,const TEXTMETRICA*,DWORD type,LPARAM data){
 if(type!=1&&lf->lfCharSet==128&&lf->lfFaceName[0]!='@'){
  Entry value={};strcpy_s(value.face,lf->lfFaceName);value.pitch=lf->lfPitchAndFamily;
  reinterpret_cast<std::vector<Entry>*>(data)->push_back(value);
 }return 1;
}
static void query(const Input& p,std::vector<Entry>& result,unsigned& finalStock,const std::vector<std::vector<unsigned char>>* blocked=nullptr,const std::vector<unsigned>* glyphs=nullptr){
 HDC dc=CreateICA("DISPLAY",nullptr,nullptr,nullptr);if(!dc)throw std::runtime_error("DC");
 auto stock=GetCurrentObject(dc,OBJ_FONT);HFONT current=CreateFontIndirectA(&p.current);if(!current)throw std::runtime_error("current font");SelectObject(dc,current);
 LOGFONTA query={};query.lfCharSet=128;query.lfOutPrecision=8;
 EnumFontFamiliesExA(dc,&query,reinterpret_cast<FONTENUMPROCA>(callback),reinterpret_cast<LPARAM>(&result),0);
 if(result.empty())throw std::runtime_error("native empty-on-entry catalog policy unrecovered");
 for(size_t n=0;n<result.size();){
  const auto& e=result[n];bool erase=(p.blocked&1)&&strcmp(e.face,reinterpret_cast<const char*>(blocked0))==0;
  erase=erase||((p.blocked&2)&&strcmp(e.face,reinterpret_cast<const char*>(blocked1))==0);
  if(blocked)for(const auto& name:*blocked)erase=erase||strcmp(e.face,reinterpret_cast<const char*>(name.data()))==0;
  erase=erase||(p.proportional==0&&(!(e.pitch&1)||strcmp(e.face,reinterpret_cast<const char*>(special0))==0||strcmp(e.face,reinterpret_cast<const char*>(special1))==0));
  if(erase)result.erase(result.begin()+n);else n++;
 }
 MAT2 matrix={{0,1},{0,0},{0,0},{0,1}};
 if(result.empty())throw std::runtime_error("native empty-before-glyph catalog policy unrecovered");
 for(size_t n=0;n<result.size();){
  LOGFONTA lf={};lf.lfHeight=-64;lf.lfWidth=-32;lf.lfCharSet=1;strcpy_s(lf.lfFaceName,result[n].face);
  auto font=CreateFontIndirectA(&lf);if(!font)throw std::runtime_error("candidate font");SelectObject(dc,font);
  bool erase=false;
  if(glyphs)for(unsigned character:*glyphs){GLYPHMETRICS gm={};if(GetGlyphOutlineA(dc,character,0,&gm,0,nullptr,&matrix)==GDI_ERROR)throw std::runtime_error("candidate glyph failure policy unrecovered");erase=erase||(gm.gmBlackBoxX<2&&gm.gmBlackBoxY<2);}
  if(p.glyphPolicy){unsigned character=p.glyphPolicy==1?0x8c83:p.glyphPolicy==2?0x20:0x8140;GLYPHMETRICS gm={};if(GetGlyphOutlineA(dc,character,0,&gm,0,nullptr,&matrix)==GDI_ERROR)throw std::runtime_error("candidate glyph failure policy unrecovered");erase=gm.gmBlackBoxX<2&&gm.gmBlackBoxY<2;}
  SelectObject(dc,stock);DeleteObject(font);
  if(erase)result.erase(result.begin()+n);else n++;
 }
 finalStock=GetCurrentObject(dc,OBJ_FONT)==stock?1:0;
 SelectObject(dc,stock);DeleteObject(current);DeleteDC(dc);
}
static int run(int argc,char** argv){
 if(argc==4&&strcmp(argv[3],"--startup351")==0){
  FILE *input=nullptr,*output=nullptr;if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
  auto dpi=SetThreadDpiAwarenessContext(DPI_AWARENESS_CONTEXT_UNAWARE);if(!dpi)return 4;
  char magic[8];Input p={};unsigned count;
  if(fread(magic,8,1,input)!=1||memcmp(magic,"NCAT351\0",8)||fread(&p.proportional,4,1,input)!=1||fread(&p.current,60,1,input)!=1||fread(&count,4,1,input)!=1||count>65536)return 5;
  std::vector<std::vector<unsigned char>> blocked;for(unsigned n=0;n<count;n++){unsigned size;if(fread(&size,4,1,input)!=1||size>31)return 6;std::vector<unsigned char> name(size+1,0);if(fread(name.data(),1,size,input)!=size)return 6;blocked.push_back(name);}
  if(fread(&count,4,1,input)!=1||count>65536)return 7;std::vector<unsigned> glyphs(count);if(fread(glyphs.data(),4,count,input)!=count||fgetc(input)!=EOF)return 7;
  std::vector<Entry> entries;unsigned stock;query(p,entries,stock,&blocked,&glyphs);unsigned size=static_cast<unsigned>(entries.size());fwrite(&size,4,1,output);fwrite(&stock,4,1,output);fwrite(entries.data(),sizeof(Entry),entries.size(),output);
  SetThreadDpiAwarenessContext(dpi);fclose(input);fclose(output);return 0;
 }
 if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 auto dpi=SetThreadDpiAwarenessContext(DPI_AWARENESS_CONTEXT_UNAWARE);if(!dpi)return 4;
 unsigned count;if(fread(&count,4,1,input)!=1||count!=32)return 5;fwrite(&count,4,1,output);
 for(unsigned n=0;n<count;n++){Input p;if(fread(&p,sizeof p,1,input)!=1)return 6;std::vector<Entry> entries;unsigned stock;query(p,entries,stock);unsigned size=static_cast<unsigned>(entries.size());fwrite(&size,4,1,output);fwrite(&stock,4,1,output);fwrite(entries.data(),sizeof(Entry),entries.size(),output);}
 SetThreadDpiAwarenessContext(dpi);fclose(input);fclose(output);return 0;
}
int main(int argc,char** argv){SetErrorMode(0x8003);try{return run(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned font catalog probe: %s\n",e.what());return 90;}}
