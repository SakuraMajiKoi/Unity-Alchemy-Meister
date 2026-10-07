#include <windows.h>
#include <cstdio>
#include <cstring>
#include "sys4_sprite_math.cpp"
struct Input {float matrix[16];uint32_t vertices[120],count,threshold;};
static_assert(sizeof(Input)==552,"Sprite fixture input");
int main(int argc,char** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;
 if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
 uint32_t count;if(fread(&count,4,1,input)!=1||count>1000000)return 4;fwrite(&count,4,1,output);
 for(uint32_t n=0;n<count;n++){
  Input row;uint32_t result[160]={};if(fread(&row,sizeof(row),1,input)!=1||row.count>20||(row.threshold!=10&&row.threshold!=12))return 5;
  memcpy(result,row.vertices,480);uint32_t bulk=row.count>row.threshold?row.count&~3u:0;
  __m128 r0=_mm_loadu_ps(row.matrix),r1=_mm_loadu_ps(row.matrix+4),r2=_mm_loadu_ps(row.matrix+8),r3=_mm_loadu_ps(row.matrix+12);
  for(uint32_t point=0;point<row.count;point++){
   float xyz[3];memcpy(xyz,row.vertices+point*6,12);
   auto first=_mm_add_ps(_mm_mul_ps(_mm_set1_ps(xyz[0]),r0),_mm_mul_ps(_mm_set1_ps(xyz[1]),r1));
   auto third=_mm_mul_ps(_mm_set1_ps(xyz[2]),r2);
   auto sum=point<bulk?_mm_add_ps(_mm_add_ps(first,third),r3):_mm_add_ps(first,_mm_add_ps(third,r3));
   auto estimate=_mm_rcp_ps(sum);auto product=_mm_mul_ps(_mm_mul_ps(estimate,sum),estimate);
   auto refined=_mm_sub_ps(_mm_add_ps(estimate,estimate),product);
   auto w=_mm_shuffle_ps(refined,refined,0xff);auto transformed=_mm_mul_ps(sum,w);
   float values[4],estimates[4],summed[4];_mm_storeu_ps(values,transformed);_mm_storeu_ps(estimates,estimate);_mm_storeu_ps(summed,sum);
   memcpy(result+6*point,values,12);memcpy(result+120+point,summed+3,4);memcpy(result+140+point,estimates+3,4);
  }
  if(fwrite(result,sizeof(result),1,output)!=1)return 6;
 }
 fclose(input);fclose(output);return 0;
}
