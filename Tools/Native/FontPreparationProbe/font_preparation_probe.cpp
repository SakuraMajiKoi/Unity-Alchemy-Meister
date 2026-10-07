// Owned selected-font/GDI byte probe. No original executable/code/process loaded.
#include <windows.h>
#include <cstdio>
#include <cstdint>
#include <vector>
static_assert(sizeof(LOGFONTA)==60 && sizeof(TEXTMETRICA)==56 && sizeof(GLYPHMETRICS)==20,"Native ANSI packets");
static void draw(std::uint32_t* pixels,const GLYPHMETRICS& gm,unsigned format,const std::vector<unsigned char>& bitmap){
 const unsigned stride=format==1?((gm.gmBlackBoxX+31)/32)*4:(gm.gmBlackBoxX+3)&~3u;
 for(unsigned y=0;y<gm.gmBlackBoxY;y++)for(unsigned x=0;x<gm.gmBlackBoxX;x++){
  unsigned a=format==1?((bitmap[y*stride+x/8]>>(7-x%8))&1)*255:unsigned(bitmap[y*stride+x])*255/(format==6?65:17);
  int px=9+gm.gmptGlyphOrigin.x+int(x),py=48-gm.gmptGlyphOrigin.y+int(y);
  if(!a||px<3||px>=61||py<2||py>=62)continue;
  auto& p=pixels[py*64+px];unsigned old=p>>24;std::uint32_t out=(old>a?old:a)<<24;
  for(int shift=0;shift<24;shift+=8){unsigned c=(0x2f72ca>>shift)&255;if(old&&a!=255)c=(((p>>shift)&255)*(255-a)+c*a)/255;out|=c<<shift;}p=out;
 }
}
static int probe(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,input)!=1||count!=12)return 4;fwrite(&count,4,1,output);
 const MAT2 identity={{0,1},{0,0},{0,0},{0,1}};
 for(unsigned f=0;f<count;f++){
  LOGFONTA lf={};unsigned chars[16];if(fread(&lf,60,1,input)!=1||fread(chars,4,16,input)!=16)return 5;
  HDC dc=CreateICA("DISPLAY",nullptr,nullptr,nullptr);if(!dc)return 6;
  HFONT font=CreateFontIndirectA(&lf);if(!font)return 7;auto previous=SelectObject(dc,font);if(!previous||previous==HGDI_ERROR)return 8;
  TEXTMETRICA tm={};if(!GetTextMetricsA(dc,&tm))return 9;fwrite(&tm,56,1,output);
  for(auto ch:chars)for(unsigned format: {1u,5u,6u}){
   GLYPHMETRICS gm={};DWORD length=GetGlyphOutlineA(dc,ch,format,&gm,0,nullptr,&identity);if(length==GDI_ERROR||length>16*1024*1024){fprintf(stderr,"font=%u char=%X format=%u length=%u error=%u\n",f,ch,format,length,GetLastError());return 10;}
   std::vector<unsigned char> bitmap(length);if(length){auto actual=GetGlyphOutlineA(dc,ch,format,&gm,length,bitmap.data(),&identity);if(actual!=length){fprintf(stderr,"font=%u char=%X format=%u required=%u actual=%u\n",f,ch,format,length,actual);return 11;}}
   fwrite(&gm,20,1,output);fwrite(&length,4,1,output);if(length)fwrite(bitmap.data(),length,1,output);
   std::uint32_t canvas[4096];for(unsigned p=0;p<4096;p++)canvas[p]=(p*29%256)|((p*13%256)<<8)|((p*7%256)<<16)|((p%4==0?0:p%4==1?1:p%4==2?127:255)<<24);
   if(length)draw(canvas,gm,format,bitmap);fwrite(canvas,sizeof(canvas),1,output);
  }
  SelectObject(dc,previous);DeleteObject(font);DeleteDC(dc);
 }
 fclose(input);fclose(output);return 0;
}

int main(int argc,char** argv){SetErrorMode(0x8003);int result=probe(argc,argv);if(result)fprintf(stderr,"owned probe exit=%d\n",result);return result;}
