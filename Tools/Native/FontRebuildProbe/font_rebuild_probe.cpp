// Owned GDI selection/lifetime transcription44FE00/52320; original code never loaded.
#include <windows.h>
#include <cstdio>
#include <cstring>
#include <stdexcept>
struct Input {unsigned flags;LOGFONTA previous[4],next[4];};
struct Output {TEXTMETRICA metrics[7];GLYPHMETRICS reference;int observations[8];};
static_assert(sizeof(Input)==484&&sizeof(Output)==444,"Explicit native font ownership packets");
static void metric(HDC dc,TEXTMETRICA& tm){if(!GetTextMetricsA(dc,&tm))throw std::runtime_error("metrics");}
static HFONT create(const LOGFONTA& lf){auto h=CreateFontIndirectA(&lf);if(!h)throw std::runtime_error("create font");return h;}
static void probe(const Input& p,Output& o){
 HDC dc=CreateICA("DISPLAY",nullptr,nullptr,nullptr);if(!dc)throw std::runtime_error("create DC");
 auto stock=GetCurrentObject(dc,OBJ_FONT);metric(dc,o.metrics[0]);
 HFONT primary=nullptr,rotated=nullptr,reference=nullptr,scaled=nullptr;
 if(p.flags&4){primary=create(p.previous[0]);SelectObject(dc,primary);}
 if(p.flags&2)rotated=create(p.previous[1]);
 if(p.flags&1)reference=create(p.previous[2]);
 if(p.flags&8)scaled=create(p.previous[3]);
 metric(dc,o.metrics[1]);
 auto captured=GetCurrentObject(dc,OBJ_FONT);
 o.observations[0]=captured==stock?0:captured==primary?1:-1;
 //44FE00: capture current; old reference disposal; reference query; restore current.
 if(reference){SelectObject(dc,stock);o.observations[1]=DeleteObject(reference)!=0;}
 reference=create(p.next[2]);SelectObject(dc,reference);metric(dc,o.metrics[2]);
 MAT2 identity={{0,1},{0,0},{0,0},{0,1}};
 if(GetGlyphOutlineA(dc,0x8c83,0,&o.reference,0,nullptr,&identity)==GDI_ERROR)throw std::runtime_error("reference GGO");
 SelectObject(dc,captured);
 //52320: intentionally selects old/null/deleted rotated before creation, never new rotated.
 if(rotated){SelectObject(dc,stock);o.observations[2]=DeleteObject(rotated)!=0;}
 auto displaced=SelectObject(dc,rotated);o.observations[3]=displaced==nullptr?0:displaced==HGDI_ERROR?-1:1;
 rotated=create(p.next[1]);
 auto observed=GetCurrentObject(dc,OBJ_FONT);o.observations[4]=observed==stock?0:observed==primary?1:-1;
 metric(dc,o.metrics[3]);
 auto restored=SelectObject(dc,displaced);o.observations[5]=restored==nullptr?0:restored==HGDI_ERROR?-1:1;
 //52320 tail: release old current/scaled; create replacements; bind current, save444.
 if(primary){SelectObject(dc,stock);o.observations[6]=DeleteObject(primary)!=0;}
 if(scaled)DeleteObject(scaled);
 primary=create(p.next[0]);scaled=create(p.next[3]);
 auto previous=SelectObject(dc,primary);o.observations[7]=previous==stock?0:1;metric(dc,o.metrics[4]);
 //Separate preparation diagnostics establish what newly created fonts would measure if selected.
 SelectObject(dc,rotated);metric(dc,o.metrics[5]);SelectObject(dc,scaled);metric(dc,o.metrics[6]);SelectObject(dc,primary);
 SelectObject(dc,stock);DeleteObject(primary);DeleteObject(rotated);DeleteObject(reference);DeleteObject(scaled);DeleteDC(dc);
}
static int run(int argc,char** argv){
 if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 auto dpi=SetThreadDpiAwarenessContext(DPI_AWARENESS_CONTEXT_UNAWARE);if(!dpi)return 4;
 unsigned count;if(fread(&count,4,1,input)!=1||count!=96)return 5;fwrite(&count,4,1,output);
 for(unsigned n=0;n<count;n++){Input p;Output o={};if(fread(&p,sizeof p,1,input)!=1)return 6;probe(p,o);fwrite(&o,sizeof o,1,output);}
 SetThreadDpiAwarenessContext(dpi);fclose(input);fclose(output);return 0;
}
int main(int argc,char** argv){SetErrorMode(0x8003);try{return run(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned font rebuild probe: %s\n",e.what());return 90;}}
