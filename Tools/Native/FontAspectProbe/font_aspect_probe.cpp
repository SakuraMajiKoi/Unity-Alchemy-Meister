// Owned51340/51910/4FF60 transcription; original instructions never execute.
#include <windows.h>
#include <cstdio>
#include <cstring>
#include <stdexcept>
#include "constants.h"
struct Input {LOGFONTA previous;int size,requested,aspect,character,weight,index,pitch,box,output;GLYPHMETRICS geometry,reference;};
struct Output {LOGFONTA record;TEXTMETRICA referenceTM;GLYPHMETRICS referenceGM;TEXTMETRICA initialTM;GLYPHMETRICS initialGM;TEXTMETRICA adjustedTM;GLYPHMETRICS adjustedGM,geometry,reference;int branch,restored;};
static_assert(sizeof(Input)==136&&sizeof(Output)==336,"Explicit aspect packets");
static int ratio(int a,int b,int c){if(!b)throw std::runtime_error("zero denominator");double value;__asm{fild a}__asm{fidiv b}__asm{fimul c}__asm{fstp value}return static_cast<int>(value);}
static int halfRatio(unsigned a,unsigned b,int c){if(!b)throw std::runtime_error("zero denominator");float half;double value;const double h=0.5;__asm{fild a}__asm{fmul h}__asm{fstp half}__asm{fld half}__asm{fidiv b}__asm{fimul c}__asm{fstp value}return static_cast<int>(value);}
static void probe(const Input& p,Output& o){
 o.record=p.previous;o.geometry=p.geometry;o.reference=p.reference;
 if(p.aspect==2&&(p.index<0||(p.pitch&1))){o.record.lfWidth=p.size/2;o.restored=1;return;}
 if(p.aspect==1&&p.index<0&&p.character<256)throw std::runtime_error("native fatal vector policy");
 HDC dc=CreateICA("DISPLAY",nullptr,nullptr,nullptr);if(!dc)throw std::runtime_error("DC");auto stock=GetCurrentObject(dc,OBJ_FONT);HFONT current=nullptr;
 auto make=[&](bool reference,int height,int width){LOGFONTA lf={};lf.lfHeight=height;lf.lfWidth=width;lf.lfWeight=p.weight;lf.lfCharSet=1;strcpy_s(lf.lfFaceName,32,reference?NATIVE_REFERENCE:p.previous.lfFaceName);return lf;};
 auto select=[&](LOGFONTA lf,bool twice=false){current=CreateFontIndirectA(&lf);if(!current)throw std::runtime_error("font");SelectObject(dc,current);if(twice)SelectObject(dc,current);};
 auto retire=[&](){SelectObject(dc,stock);if(!DeleteObject(current))throw std::runtime_error("retire");current=nullptr;};
 auto tm=[&](TEXTMETRICA& t){if(!GetTextMetricsA(dc,&t))throw std::runtime_error("TM");};
 MAT2 identity={{0,1},{0,0},{0,0},{0,1}};
 auto gm=[&](unsigned code,GLYPHMETRICS& g){if(GetGlyphOutlineA(dc,code,0,&g,0,nullptr,&identity)==GDI_ERROR)throw std::runtime_error("GGO");};
 if(p.aspect==1){select(make(true,-p.size,-(p.size/2)));tm(o.referenceTM);gm(0x8c83,o.referenceGM);retire();}
 select(make(false,-p.size,0),p.aspect==1);tm(o.initialTM);if(p.aspect==1)gm(p.character,o.initialGM);retire();
 if(p.aspect==2){
  if(o.initialTM.tmHeight<=p.size){o.record.lfHeight=-p.size;o.record.lfWidth=-o.initialTM.tmAveCharWidth;o.branch=2;}
  else{int h=ratio(p.requested,o.initialTM.tmHeight,-p.size);select(make(false,h,0));gm(p.character,o.reference);tm(o.adjustedTM);if(p.output)gm(p.character,o.geometry);o.record.lfHeight=h;o.record.lfWidth=-o.adjustedTM.tmAveCharWidth;retire();o.branch=3;}
 }else{
  o.record.lfHeight=-p.size;o.record.lfWidth=-o.initialTM.tmAveCharWidth;
  bool special=!strcmp(p.previous.lfFaceName,NATIVE_IPA1)||!strcmp(p.previous.lfFaceName,NATIVE_IPA2);
  auto ascii=[&](){int h=ratio(p.size,o.referenceTM.tmHeight,-p.size);select(make(false,h,0));tm(o.adjustedTM);gm(p.character,o.adjustedGM);o.record.lfWidth=-o.adjustedTM.tmAveCharWidth;if((static_cast<unsigned>(p.box)>>1)<o.adjustedGM.gmBlackBoxX)o.record.lfWidth=halfRatio(o.referenceGM.gmBlackBoxX,o.adjustedGM.gmBlackBoxX,-o.adjustedTM.tmAveCharWidth);retire();};
  bool prop=p.index>=0&&(!(p.pitch&1)||special);
  if(prop){
   if(p.character<256)ascii();else o.record.lfWidth=static_cast<unsigned>(p.box)<=o.initialGM.gmBlackBoxX?ratio(p.box,o.initialGM.gmCellIncX,-o.initialTM.tmAveCharWidth):ratio(o.initialGM.gmBlackBoxX,o.referenceGM.gmCellIncX,-o.initialTM.tmAveCharWidth);
   if(p.output){select(o.record);gm(p.character,o.geometry);retire();}o.branch=4;
  }else{
   o.record.lfWidth=-(p.size/2);if(p.output)o.geometry=o.initialGM;if(p.character<256&&(!(p.pitch&1)||special))ascii();o.branch=5;
  }
 }
 o.restored=GetCurrentObject(dc,OBJ_FONT)==stock;DeleteDC(dc);
}
static int run(int argc,char** argv){
 if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,input)!=1||count!=128)return 4;fwrite(&count,4,1,output);
 auto dpi=SetThreadDpiAwarenessContext(DPI_AWARENESS_CONTEXT_UNAWARE);if(!dpi)return 5;unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 for(unsigned n=0;n<count;n++){Input p;Output o={};if(fread(&p,sizeof p,1,input)!=1)return 6;probe(p,o);fwrite(&o,sizeof o,1,output);}
 __asm{fldcw saved}SetThreadDpiAwarenessContext(dpi);fclose(input);fclose(output);return 0;
}
int main(int argc,char** argv){SetErrorMode(0x8003);try{return run(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned font aspect probe: %s\n",e.what());return 90;}}
