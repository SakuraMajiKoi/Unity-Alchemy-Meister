// Owned407260 numeric behavior, no original executable or process loaded.
#include <windows.h>
#include <cstdint>
#include <cstdio>
struct Input{int value,width,flags,x,extent;};
struct Output{int x,length;unsigned char bytes[32];};
static_assert(sizeof(Input)==20 && sizeof(Output)==40,"Numeric packets");
static Output format(Input p){
 Output out={};out.x=p.x;for(auto& b:out.bytes)b=0xc7;
 unsigned char scratch[32]={};bool plus=false;int reserve=0,last=p.width-1,first=0;
 if(p.value<0){p.value=int(0u-unsigned(p.value));reserve=1;last--;}
 else if(p.value>0&&(p.flags&8)){plus=true;reserve=1;last--;}
 else if(p.value==0&&(p.flags&0x30)){plus=(p.flags&0x10)!=0;reserve=1;last--;}
 for(int i=last;i>=0;i--){if(i==last||p.value||p.flags&1){scratch[i+reserve]=static_cast<unsigned char>('0'+p.value%10);first=i;}p.value/=10;}
 if(reserve)scratch[first]=last<0?'#':plus?'+':'-';
 bool half=(p.flags&0x10000)!=0;int product=int(unsigned(p.extent)*unsigned(first));
 int shift=p.flags&2?product/(half?4:2):p.flags&4?0:half?product/2:product;out.x=int(unsigned(p.x)+unsigned(shift));
 for(int i=first;scratch[i];i++){
  auto c=scratch[i];if(half)out.bytes[out.length++]=c;
  else{out.bytes[out.length++]=(c>='0'&&c<='Z'||c>='a'&&c<='z')?0x82:0x81;
   out.bytes[out.length++]=c=='-'?0x7c:c=='+'?0x7b:c=='#'?0x94:c>='0'&&c<='Z'?c+0x1f:c>='a'&&c<='z'?c+0x20:0x48;}
 }
 out.bytes[out.length]=0;return out;
}
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 unsigned count;if(fread(&count,4,1,input)!=1||count!=8192)return 4;fwrite(&count,4,1,output);
 for(unsigned n=0;n<count;n++){Input row;if(fread(&row,20,1,input)!=1)return 5;auto packet=format(row);if(fwrite(&packet,40,1,output)!=1)return 6;}
 fclose(input);fclose(output);return 0;
}
