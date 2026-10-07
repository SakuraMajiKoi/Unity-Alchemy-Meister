#include <windows.h>
#include <cstdint>
#include <cstdio>
#include <cstring>
struct Input{uint32_t words[185],clock,force;};
static_assert(sizeof(Input)==748,"Raw record input contract");
static int32_t signedWord(uint32_t value){int32_t result;memcpy(&result,&value,4);return result;}
static void offset(uint32_t* rect,const uint32_t* w,int32_t frame){
 int32_t columns=signedWord(w[0x23c/4]);
 uint32_t dx=(w[4]-w[2])*uint32_t(frame%columns);
 uint32_t dy=(w[5]-w[3])*uint32_t(frame/columns);
 rect[0]+=dx;rect[2]+=dx;rect[1]+=dy;rect[3]+=dy;
}
static void evaluate(const Input& in,uint32_t* out){
 memcpy(out,in.words,740);auto w=out;uint32_t color=w[0x60/4],rect[4];memcpy(rect,w+2,16);
 uint32_t pending=0,dirty=0;
 if(w[0]&2){
  if(!w[0x34/4])w[0x34/4]=in.clock;
  bool force=in.force==1&&!(w[0x2d0/4]&1),finite=false;
  uint32_t duration=w[0x4c/4],delayed=w[0x34/4]+w[0x38/4],end=delayed+duration;
  if(signedWord(duration)>0){
   if(in.clock<end&&!force){
    if(in.clock>delayed){uint32_t elapsed=in.clock-delayed,remaining=end-in.clock; color=0;
     for(int shift=0;shift<32;shift+=8){uint32_t numerator=((w[0x60/4]>>shift)&255)*remaining+((w[0x64/4]>>shift)&255)*elapsed;
      color|=((numerator/duration)&255)<<shift;}}
    finite=true;
   }else{w[0x38/4]=w[0x4c/4]=0;w[0x60/4]=w[0x64/4];w[0x64/4]=0xffffffff;color=w[0x60/4];}
  }
  duration=w[0x5c/4];delayed=w[0x34/4]+w[0x48/4];end=delayed+duration;
  if(signedWord(duration)>0){
   if(in.clock<end&&!force){
    if(in.clock>delayed)offset(rect,w,signedWord(((in.clock-delayed)*w[0x238/4])/duration));
    else if(!(w[0x234/4]&2)){rect[2]=rect[0];rect[3]=rect[1];}
    finite=true;
   }else{w[0x48/4]=w[0x5c/4]=0;
    if(w[0x234/4]&1)offset(rect,w,signedWord(w[0x238/4]-1));else{rect[2]=rect[0];rect[3]=rect[1];}
    memcpy(w+2,rect,16);}
  }
  if(!finite){w[0]&=~2u;w[0x2d0/4]&=~1u;w[0x34/4]=0;}
  dirty=1;pending=finite&&!(w[0x2d0/4]&1);
 }
 out[185]=color;memcpy(out+186,rect,16);out[190]=dirty;out[191]=pending;
}
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 uint32_t count;if(fread(&count,4,1,input)!=1||count>1000000)return 4;fwrite(&count,4,1,output);
 for(uint32_t n=0;n<count;n++){Input row;uint32_t words[192];if(fread(&row,sizeof(row),1,input)!=1)return 5;evaluate(row,words);if(fwrite(words,sizeof(words),1,output)!=1)return 6;}
 fclose(input);fclose(output);return 0;
}
