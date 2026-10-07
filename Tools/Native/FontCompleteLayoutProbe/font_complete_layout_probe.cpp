// Owned52320 raw layout/reference/calibration composition. No original code loaded.
#define SYS4_GLOBAL_PROBE_LIBRARY
#include "../FontGlobalProbe/font_global_probe.cpp"
struct LayoutInput {LOGFONTA primary,rotated;int size,setSize,b61c,display,aspect,weight,index,pitch;float sx,sy;};
struct LayoutOutput {LOGFONTA records[4];int fields[5];TEXTMETRICA referenceTM;GLYPHMETRICS referenceGM,currentGM;};
static_assert(sizeof(LayoutInput)==160&&sizeof(LayoutOutput)==356,"Explicit complete font layout packets");
static int scaledHeight(int height,float y){const double half=0.5;double v;__asm{fild height}__asm{fmul y}__asm{fadd half}__asm{fstp v}return static_cast<int>(v);}
static int scaledWidth(int width,float y,float x){double v;__asm{fild width}__asm{fdiv y}__asm{fmul x}__asm{fstp v}return static_cast<int>(v);}
static void layoutProbe(const LayoutInput& p,LayoutOutput& o){
 auto &a=o.records[0];auto &r=o.records[1];auto &ref=o.records[2];auto &scaled=o.records[3];a=p.primary;r=p.rotated;
 if(p.setSize)a.lfWidth=r.lfWidth=-(p.size/2);a.lfHeight=r.lfHeight=-p.size;
 ref.lfHeight=-p.size;ref.lfWidth=-(p.size/2);ref.lfWeight=a.lfWeight;ref.lfCharSet=1;strcpy_s(ref.lfFaceName,32,NATIVE_REFERENCE);
 auto dc=CreateICA("DISPLAY",nullptr,nullptr,nullptr);if(!dc)throw std::runtime_error("complete DC");auto stock=GetCurrentObject(dc,OBJ_FONT);auto f=CreateFontIndirectA(&ref);if(!f)throw std::runtime_error("complete reference");SelectObject(dc,f);
 if(!GetTextMetricsA(dc,&o.referenceTM))throw std::runtime_error("complete TM");MAT2 matrix={{0,1},{0,0},{0,0},{0,1}};
 if(GetGlyphOutlineA(dc,0x8c83,0,&o.referenceGM,0,nullptr,&matrix)==GDI_ERROR)throw std::runtime_error("complete GM");SelectObject(dc,stock);DeleteObject(f);DeleteDC(dc);o.currentGM=o.referenceGM;
 auto calibrate=[&](LOGFONTA& raw,int local){Input args={};args.previous=raw;args.size=local;args.requested=p.size;args.aspect=p.aspect;args.character=p.display;args.weight=p.weight;args.index=p.index;args.pitch=p.pitch;args.box=o.referenceGM.gmBlackBoxX;args.output=1;args.geometry=o.currentGM;Output result={};globalProbe(args,result);raw=result.record;o.currentGM=result.geometry;};
 if(p.aspect)calibrate(a,p.size);scaled=a;
 if(p.b61c==0){scaled.lfHeight=scaledHeight(a.lfHeight,p.sy);scaled.lfWidth=scaled.lfHeight/2;if(p.aspect){int local=scaledHeight(p.size,p.sy);if(local<1||local>4096)throw std::runtime_error("scaled local domain");scaled.lfWidth=0;calibrate(scaled,local);}if(p.display==1&&p.sx!=p.sy)scaled.lfWidth=scaledWidth(scaled.lfWidth,p.sy,p.sx);}
 o.fields[0]=a.lfWidth;o.fields[1]=scaled.lfWidth;o.fields[2]=scaled.lfHeight;int extent=a.lfHeight/4-1;int rotated=r.lfHeight/4*4+4;if(rotated<0)rotated=-rotated;o.fields[3]=extent*extent*16;o.fields[4]=rotated*rotated*4;
}
static int completeRun(int argc,char** argv){
 if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,input)!=1||count!=128)return 4;fwrite(&count,4,1,output);
 auto dpi=SetThreadDpiAwarenessContext(DPI_AWARENESS_CONTEXT_UNAWARE);if(!dpi)return 5;unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 for(unsigned n=0;n<count;n++){LayoutInput p;LayoutOutput o={};if(fread(&p,sizeof p,1,input)!=1)return 6;layoutProbe(p,o);fwrite(&o,sizeof o,1,output);}
 __asm{fldcw saved}SetThreadDpiAwarenessContext(dpi);fclose(input);fclose(output);return 0;
}
#ifndef SYS4_COMPLETE_LAYOUT_LIBRARY
int main(int argc,char** argv){SetErrorMode(0x8003);try{return completeRun(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned complete font layout probe: %s\n",e.what());return 90;}}
#endif
