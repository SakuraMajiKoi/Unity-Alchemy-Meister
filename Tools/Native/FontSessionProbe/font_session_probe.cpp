// Owned prepared raw-font callback sequence. No original code/process/registry is used.
#define SYS4_SIZE_TRANSITION_LIBRARY
#include "../FontSizeTransitionProbe/font_size_transition_probe.cpp"
#include <vector>
struct FontOperation {int opcode,value;};
struct CatalogQuery {const char* faces[2];int indices[2],pitches[2],count;};
static FILE* textOutput=nullptr;
static void glyphSnapshot(const LayoutInput& p,const LayoutOutput& state){
 if(!textOutput)return;
 auto selected=state.records[0];auto reference=state.currentGM;int branch=0,calibrated=p.aspect!=0;
 if(calibrated){Input args={};args.previous=selected;args.size=args.requested=p.size;args.aspect=p.aspect;args.character=0x30;args.weight=p.weight;args.index=p.index;args.pitch=p.pitch;args.box=state.referenceGM.gmBlackBoxX;args.reference=reference;Output result={};probe(args,result);selected=result.record;reference=result.reference;branch=result.branch;}
 HDC dc=CreateICA("DISPLAY",nullptr,nullptr,nullptr);if(!dc)throw std::runtime_error("text snapshot DC");auto stock=GetCurrentObject(dc,OBJ_FONT);auto base=CreateFontIndirectA(&state.records[0]);if(!base)throw std::runtime_error("base snapshot font");SelectObject(dc,base);TEXTMETRICA tm={};if(!GetTextMetricsA(dc,&tm))throw std::runtime_error("base snapshot metric");SelectObject(dc,stock);DeleteObject(base);
 auto font=CreateFontIndirectA(&selected);if(!font)throw std::runtime_error("glyph snapshot font");SelectObject(dc,font);MAT2 mat={{0,1},{0,0},{0,0},{0,1}};GLYPHMETRICS gm={};auto length=GetGlyphOutlineA(dc,0x30,5,&gm,0,nullptr,&mat);if(length==GDI_ERROR||length>16384)throw std::runtime_error("glyph snapshot bound");std::vector<unsigned char> bitmap(length);if(length&&GetGlyphOutlineA(dc,0x30,5,&gm,length,bitmap.data(),&mat)!=length)throw std::runtime_error("glyph snapshot length");SelectObject(dc,stock);DeleteObject(font);DeleteDC(dc);
 int header[5]={p.size,p.aspect,p.weight,tm.tmAscent,branch};fwrite(header,sizeof header,1,textOutput);fwrite(&reference,20,1,textOutput);fwrite(&gm,20,1,textOutput);fwrite(&length,4,1,textOutput);if(length)fwrite(bitmap.data(),length,1,textOutput);
}
static int CALLBACK catalogCallback(const LOGFONTA* font,const TEXTMETRICA*,DWORD type,LPARAM data){
 auto& q=*reinterpret_cast<CatalogQuery*>(data);
 if(type!=1&&font->lfCharSet==128&&font->lfFaceName[0]!='@'){
  for(int n=0;n<2;n++)if(q.indices[n]<0&&!strcmp(q.faces[n],font->lfFaceName)){q.indices[n]=q.count;q.pitches[n]=font->lfPitchAndFamily;}q.count++;
 }return 1;
}
static int sessionRun(int argc,char** argv){
 if(argc!=3&&argc!=4)return 2;FILE *in=nullptr,*out=nullptr;if(fopen_s(&in,argv[1],"rb")||fopen_s(&out,argv[2],"wb"))return 3;
 if(argc==4&&fopen_s(&textOutput,argv[3],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,in)!=1||count!=32)return 4;fwrite(&count,4,1,out);
 auto dpi=SetThreadDpiAwarenessContext(DPI_AWARENESS_CONTEXT_UNAWARE);if(!dpi)return 5;unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 const char mincho[]={char(0x82),char(0x6c),char(0x82),char(0x72),' ',char(0x96),char(0xbe),char(0x92),char(0xa9),0};
 CatalogQuery catalog={{mincho,NATIVE_REFERENCE},{-1,-1},{0,0},0};HDC dc=CreateICA("DISPLAY",nullptr,nullptr,nullptr);if(!dc)throw std::runtime_error("session DC");LOGFONTA query={};query.lfCharSet=128;query.lfOutPrecision=8;
 EnumFontFamiliesExA(dc,&query,catalogCallback,reinterpret_cast<LPARAM>(&catalog),0);DeleteDC(dc);if(catalog.indices[0]<0||catalog.indices[1]<0)throw std::runtime_error("known native catalog families missing");
 for(unsigned sequence=0;sequence<count;sequence++){
  LayoutInput p={};p.size=24;p.b61c=1;p.sx=p.sy=1;p.index=catalog.indices[0];p.pitch=catalog.pitches[0];p.primary.lfHeight=-24;p.primary.lfWidth=-12;p.primary.lfCharSet=1;strcpy_s(p.primary.lfFaceName,32,mincho);
  p.rotated=p.primary;p.rotated.lfEscapement=p.rotated.lfOrientation=2700;sprintf_s(p.rotated.lfFaceName,32,"@%s",mincho);LayoutOutput current={};layoutProbe(p,current);fwrite(&current,sizeof current,1,out);glyphSnapshot(p,current);
  for(int step=0;step<16;step++){
   FontOperation op;if(fread(&op,sizeof op,1,in)!=1)return 6;p.primary=current.records[0];p.rotated=current.records[1];
   if(op.opcode==0x75){p.size=op.value;p.primary.lfHeight=p.rotated.lfHeight=-p.size;
    if(p.aspect==0)p.primary.lfWidth=p.rotated.lfWidth=-(p.size/2);
    else{Input args={};args.previous=p.primary;args.size=args.requested=p.size;args.aspect=p.aspect;args.character=p.display;args.weight=p.weight;args.index=p.index;args.pitch=p.pitch;args.box=current.referenceGM.gmBlackBoxX;args.output=1;args.geometry=current.currentGM;Output result={};globalProbe(args,result);p.primary=result.record;}
   }else if(op.opcode==0x2bd){p.weight=op.value?700:0;p.primary.lfWeight=p.weight;}
   else if(op.opcode==0x2db)p.aspect=op.value;
   else if(op.opcode==0x1a5){if(op.value<0||op.value>1)return 7;p.index=catalog.indices[op.value];p.pitch=catalog.pitches[op.value];p.primary.lfHeight=p.rotated.lfHeight=-p.size;p.primary.lfWidth=p.rotated.lfWidth=-(p.size/2);strcpy_s(p.primary.lfFaceName,32,catalog.faces[op.value]);sprintf_s(p.rotated.lfFaceName,32,"@%s",catalog.faces[op.value]);}
   else if(op.opcode!=0x76&&op.opcode!=0x77&&op.opcode!=0x78)return 8;
   LayoutOutput next={};layoutProbe(p,next);current=next;fwrite(&current,sizeof current,1,out);glyphSnapshot(p,current);
  }
 }
 __asm{fldcw saved}SetThreadDpiAwarenessContext(dpi);fclose(in);fclose(out);if(textOutput)fclose(textOutput);return 0;
}
int main(int argc,char** argv){SetErrorMode(0x8003);try{return sessionRun(argc,argv);}catch(const std::exception& e){fprintf(stderr,"Owned font session probe: %s\n",e.what());return 90;}}
