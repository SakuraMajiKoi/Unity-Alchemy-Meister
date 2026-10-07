#include <windows.h>
#include <cstdint>
#include <cstdio>
#include <cstring>
//Clean-room numeric478A40 record initialization, never original process/code.
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 uint32_t count;if(fread(&count,4,1,input)!=1||count>1000000)return 4;fwrite(&count,4,1,output);
 for(uint32_t n=0;n<count;n++){
  uint32_t words[186];if(fread(words,740,1,input)!=1)return 5;
  memset(words,0,740);words[24]=words[25]=words[144]=0xffffffff;
  const unsigned matrices[]={27,43,59,75,91,107,148,164};
  for(unsigned start:matrices)for(unsigned diagonal=0;diagonal<4;diagonal++)words[start+5*diagonal]=0x3f800000;
  words[185]=1;if(fwrite(words,sizeof(words),1,output)!=1)return 6;
 }
 fclose(input);fclose(output);return 0;
}
