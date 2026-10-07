// Owned163D0/52080/52320 sequence, original instructions never execute.
#define SYS4_COMPLETE_LAYOUT_LIBRARY
#include "../FontCompleteLayoutProbe/font_complete_layout_probe.cpp"
struct SizeInput {LayoutInput p;GLYPHMETRICS current;unsigned previousBox;};
struct SizeOutput {LOGFONTA primary,rotated;GLYPHMETRICS current;LayoutOutput layout;};
static_assert(sizeof(SizeInput)==184&&sizeof(SizeOutput)==496,"Explicit size transition packets");
static int sizeRun(int argc,char** argv){
 if(argc!=3)return 2;FILE *in=nullptr,*out=nullptr;if(fopen_s(&in,argv[1],"rb")||fopen_s(&out,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,in)!=1||count!=128)return 4;fwrite(&count,4,1,out);
 auto dpi=SetThreadDpiAwarenessContext(DPI_AWARENESS_CONTEXT_UNAWARE);if(!dpi)return 5;unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 for(unsigned n=0;n<count;n++){
  SizeInput input;SizeOutput o={};if(fread(&input,sizeof input,1,in)!=1)return 6;
  auto p=input.p;o.primary=p.primary;o.rotated=p.rotated;o.current=input.current;o.primary.lfHeight=o.rotated.lfHeight=-p.size;
  if(p.aspect==0)o.primary.lfWidth=o.rotated.lfWidth=-(p.size/2);
  else{Input args={};args.previous=o.primary;args.size=args.requested=p.size;args.aspect=p.aspect;args.character=p.display;args.weight=p.weight;args.index=p.index;args.pitch=p.pitch;args.box=input.previousBox;args.output=1;args.geometry=o.current;Output result={};globalProbe(args,result);o.primary=result.record;o.current=result.geometry;}
  p.primary=o.primary;p.rotated=o.rotated;p.setSize=0;layoutProbe(p,o.layout);fwrite(&o,sizeof o,1,out);
 }
 __asm{fldcw saved}SetThreadDpiAwarenessContext(dpi);fclose(in);fclose(out);return 0;
}
#ifndef SYS4_SIZE_TRANSITION_LIBRARY
int main(int argc,char** argv){SetErrorMode(0x8003);try{return sizeRun(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned font size transition probe: %s\n",e.what());return 90;}}
#endif
