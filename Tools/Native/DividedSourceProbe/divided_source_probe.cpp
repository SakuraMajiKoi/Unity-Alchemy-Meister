#define Input GeometryInput
#define main GeometryProbeMain
#include "../SpriteGeometryProbe/sprite_geometry_probe.cpp"
#undef main
#undef Input
struct DividedInput {int32_t width,height,division,rect[4];float x,y,z;uint32_t argb;int32_t dimensions[32];};
static_assert(sizeof(DividedInput)==172,"Divided fixture ABI");
static float advance(int delta,float value){float result;__asm{fild delta}__asm{fadd value}__asm{fstp result}return result;}
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 uint32_t count;if(fread(&count,4,1,input)!=1||count>1000000)return 4;fwrite(&count,4,1,output);
 unsigned short saved,control=0x007f;__asm{fnstcw saved}__asm{fldcw control}
 for(uint32_t n=0;n<count;n++){
  DividedInput v;uint32_t result[513]={};if(fread(&v,sizeof(v),1,input)!=1||v.division<=0)return 5;
  int columns=v.width/v.division+(v.width%v.division!=0),firstX=v.rect[0]/v.division,firstY=v.rect[1]/v.division;
  int lastX=v.rect[2]/v.division+(v.rect[2]%v.division!=0),lastY=v.rect[3]/v.division+(v.rect[3]%v.division!=0);
  float y=v.y;
  for(int row=firstY;row<lastY;row++){
   int top=row==firstY?v.rect[1]%v.division:0,bottom=row==lastY-1&&v.rect[3]%v.division?v.rect[3]%v.division:v.division;
   float x=v.x;
   for(int column=firstX;column<lastX;column++){
    int left=column==firstX?v.rect[0]%v.division:0,right=column==lastX-1&&v.rect[2]%v.division?v.rect[2]%v.division:v.division;
    int tile=row*columns+column,index=result[0]++;if(index>=16||tile>=16)return 6;
    auto* target=result+1+index*32;target[0]=tile;target[1]=left;target[2]=top;target[3]=right;target[4]=bottom;raw(target+5,x);raw(target+6,y);raw(target+7,0);
    float iw=inverse(v.dimensions[2*tile]),ih=inverse(v.dimensions[2*tile+1]),xr=advance(right-left,x),yb=advance(bottom-top,y);
    float u0=product(left,iw),u1=product(right,iw),v0=product(top,ih),v1=product(bottom,ih);
    for(int corner=0;corner<4;corner++){auto* q=target+8+corner*6;raw(q,corner>=2?xr:x);raw(q+1,corner&1?yb:y);raw(q+2,0);q[3]=v.argb;raw(q+4,corner>=2?u1:u0);raw(q+5,corner&1?v1:v0);}
    x=advance(right-left,x);
   }
   y=advance(bottom-top,y);
  }
  if(fwrite(result,sizeof(result),1,output)!=1)return 7;
 }
 __asm{fldcw saved}fclose(input);fclose(output);return 0;
}
