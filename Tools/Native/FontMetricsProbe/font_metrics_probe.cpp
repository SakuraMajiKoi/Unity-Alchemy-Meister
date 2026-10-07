// Owned ANSI GGO0/GetTextExtentPoint32A metric probe, no original code/process loaded.
#include <windows.h>
#include <cstdio>
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3&&argc!=4)return 2;
 if(argc==4&&!SetProcessDpiAwarenessContext(DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2))return 12;
 FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,input)!=1||count!=12)return 4;fwrite(&count,4,1,output);
 const MAT2 identity={{0,1},{0,0},{0,0},{0,1}};
 for(unsigned n=0;n<count;n++){
  LOGFONTA profile={};unsigned chars[18];if(fread(&profile,60,1,input)!=1||fread(chars,4,18,input)!=18)return 5;
  HDC dc=CreateICA("DISPLAY",nullptr,nullptr,nullptr);if(!dc)return 6;HFONT font=CreateFontIndirectA(&profile);if(!font)return 7;
  auto previous=SelectObject(dc,font);if(!previous||previous==HGDI_ERROR)return 8;
  TEXTMETRICA tm={};if(!GetTextMetricsA(dc,&tm))return 9;fwrite(&tm,56,1,output);
  for(auto ch:chars){
   GLYPHMETRICS gm={};auto result=GetGlyphOutlineA(dc,ch,0,&gm,0,nullptr,&identity);if(result==GDI_ERROR){fprintf(stderr,"font=%u char=%X GGO0 result=%u error=%u\n",n,ch,result,GetLastError());return 10;}
   // 404DA0 builds a terminated three-byte ANSI buffer before measuring strlen bytes.
   char text[3]={};int length=ch<256?1:2;text[0]=char(ch<256?ch:ch>>8);if(length==2)text[1]=char(ch);
   SIZE extent={};if(!GetTextExtentPoint32A(dc,text,text[1]?2:1,&extent))return 11;
   fwrite(&gm,20,1,output);fwrite(&extent,8,1,output);
  }
  SelectObject(dc,previous);DeleteObject(font);DeleteDC(dc);
 }
 fclose(input);fclose(output);return 0;
}
