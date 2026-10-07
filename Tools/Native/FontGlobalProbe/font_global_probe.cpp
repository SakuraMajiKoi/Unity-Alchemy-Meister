// Own52080 wrapper composed with owned51340/51910 helper; no original code execution.
#define main font_aspect_unused_main
#include "../FontAspectProbe/font_aspect_probe.cpp"
#undef main
static void globalProbe(const Input& p,Output& o){
 o.record=p.previous;o.geometry=o.reference=p.geometry;
 HDC dc=CreateICA("DISPLAY",nullptr,nullptr,nullptr);if(!dc)throw std::runtime_error("global DC");auto stock=GetCurrentObject(dc,OBJ_FONT);
 LOGFONTA lf={};lf.lfHeight=-p.size;lf.lfWidth=-(p.size/2);lf.lfWeight=p.weight;lf.lfCharSet=1;strcpy_s(lf.lfFaceName,32,NATIVE_REFERENCE);
 auto font=CreateFontIndirectA(&lf);if(!font)throw std::runtime_error("global reference font");SelectObject(dc,font);if(!GetTextMetricsA(dc,&o.referenceTM))throw std::runtime_error("global reference TM");
 MAT2 matrix={{0,1},{0,0},{0,0},{0,1}};if(GetGlyphOutlineA(dc,0x8c83,0,&o.referenceGM,0,nullptr,&matrix)==GDI_ERROR)throw std::runtime_error("global reference GM");SelectObject(dc,stock);DeleteObject(font);DeleteDC(dc);
 bool special=!strcmp(p.previous.lfFaceName,NATIVE_IPA1)||!strcmp(p.previous.lfFaceName,NATIVE_IPA2);
 //Input.character is displayAspectMode in this wrapper fixture.
 if(p.character==0&&(p.index<0||((p.pitch&1)&&!special))){o.record.lfWidth=o.record.lfHeight/2;o.geometry=o.referenceGM;o.branch=6;o.restored=1;return;}
 Input local=p;local.character=0x8c83;local.output=1;local.reference=p.geometry;memset(&local.previous,0,sizeof local.previous);local.previous.lfHeight=-p.size;local.previous.lfWeight=p.weight;local.previous.lfCharSet=1;strcpy_s(local.previous.lfFaceName,32,p.previous.lfFaceName);
 Output h={};probe(local,h);o.record.lfHeight=h.record.lfHeight;o.record.lfWidth=h.record.lfWidth;o.initialTM=h.initialTM;o.initialGM=h.initialGM;o.adjustedTM=h.adjustedTM;o.adjustedGM=h.adjustedGM;o.geometry=h.geometry;o.reference=h.reference;o.branch=h.branch;o.restored=h.restored;
}
static int globalRun(int argc,char** argv){
 if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,input)!=1||count!=128)return 4;fwrite(&count,4,1,output);
 auto dpi=SetThreadDpiAwarenessContext(DPI_AWARENESS_CONTEXT_UNAWARE);if(!dpi)return 5;unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 for(unsigned n=0;n<count;n++){Input p;Output o={};if(fread(&p,sizeof p,1,input)!=1)return 6;globalProbe(p,o);fwrite(&o,sizeof o,1,output);}
 __asm{fldcw saved}SetThreadDpiAwarenessContext(dpi);fclose(input);fclose(output);return 0;
}
#ifndef SYS4_GLOBAL_PROBE_LIBRARY
int main(int argc,char** argv){SetErrorMode(0x8003);try{return globalRun(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned global font probe: %s\n",e.what());return 90;}}
#endif
