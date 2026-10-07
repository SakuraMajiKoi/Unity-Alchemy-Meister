#include <windows.h>
#include <cstdint>
#include <cstdio>
#include <cstring>
struct Case {uint32_t words[32];int32_t width,height;};
static_assert(sizeof(Case)==136,"Retained numeric geometry fixture");
static float f(int v){float result;__asm {
fild v
fstp result
}return result;}
static float ratio(int n,int d){float a=f(n),b=f(d),result;__asm {
fld a
fdiv b
fstp result
}return result;}
static float exactRatio(int n,int d){float result;__asm {
fild n
fidiv d
fstp result
}return result;}
static bool precision53=false;
static int fitted(int integerSize,float factor){
 if(precision53){double product;__asm {
fild integerSize
fmul factor
fstp product
}return static_cast<int>(product);}
 float product;__asm {
fild integerSize
fmul factor
fstp product
}return static_cast<int>(product);}
static int reciprocalFitted(int integerSize,float factor){
 if(precision53){double reciprocal,product;__asm {
fld1
fdiv factor
fstp reciprocal
fld reciprocal
fimul integerSize
fstp product
}return static_cast<int>(product);}
 float reciprocal,product;__asm {
fld1
fdiv factor
fstp reciprocal
fld reciprocal
fimul integerSize
fstp product
}return static_cast<int>(product);}
static int center(int physical,int logical,float factor){
 float p=f(physical),l=f(logical);double half=.5;
 if(precision53){double product,difference,result;__asm {
fld l
fmul factor
fstp product
fld p
fsub product
fstp difference
fld difference
fmul half
fstp result
}return static_cast<int>(result);}
 float product,difference,result;__asm {
fld l
fmul factor
fstp product
fld p
fsub product
fstp difference
fld difference
fmul half
fstp result
}return static_cast<int>(result);}
static uint32_t raw(float value){uint32_t result;memcpy(&result,&value,4);return result;}
static void matrix(uint32_t* w,float sx,float sy){for(int n=0;n<16;n++)w[16+n]=n%5==0?0x3f800000:0;w[16]=raw(sx);w[21]=raw(sy);}
static int32_t signedWord(uint32_t v){int32_t result;memcpy(&result,&v,4);return result;}
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3&&argc!=4)return 2;precision53=argc==4&&strcmp(argv[3],"53")==0;
 FILE *input=nullptr,*output=nullptr;if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 uint32_t count;if(fread(&count,4,1,input)!=1||count>1000000)return 4;
 unsigned short saved,control=precision53?0x027f:0x007f;__asm {
fnstcw saved
fldcw control
}
 fwrite(&count,4,1,output);
 for(uint32_t n=0;n<count;n++){
  Case row;if(fread(&row,sizeof(row),1,input)!=1)return 5;auto w=row.words;
  if(w[4]==0){
   int ox=signedWord(w[2]-w[0])/2,oy=signedWord(w[3]-w[1])/2;
   w[10]=ox;w[11]=oy;w[12]=w[2]-uint32_t(ox)*2;w[13]=w[3]-uint32_t(oy)*2;w[14]=w[15]=raw(1);
  }else{
   matrix(w,1,1);w[5]=row.width;w[6]=row.height;int mode=signedWord(w[9]);
   if(mode>=0&&mode<=2){
    int lw=signedWord(w[0]),lh=signedWord(w[1]);int pw=row.width,ph=row.height;
    if(mode!=2){pw=lw;ph=lh;if(w[7]==0){float r=exactRatio(row.height,row.width);ph=fitted(lw,r);if(ph<lh){ph=lh;pw=reciprocalFitted(lh,r);}}}
    float sx=ratio(pw,lw),sy=ratio(ph,lh),mx=1,my=1;int ox=0,oy=0;
    if(mode==1){mx=ratio(row.width,lw);my=ratio(row.height,lh);}else if(mode==2){mx=sx;my=sy;}
    if(w[7]==0){if(sy>sx){oy=center(ph,lh,sx);sy=sx;if(mode!=0)my=mx;}else{ox=center(pw,lw,sy);sx=sy;if(mode!=0)mx=my;}}
    matrix(w,mx,my);w[2]=pw;w[3]=ph;w[10]=ox;w[11]=oy;w[12]=uint32_t(pw)-uint32_t(ox)*2;w[13]=uint32_t(ph)-uint32_t(oy)*2;w[14]=raw(sx);w[15]=raw(sy);
   }
  }
  if(fwrite(w,128,1,output)!=1)return 6;
 }
 __asm {fldcw saved}fclose(input);fclose(output);return 0;
}
