#include <windows.h>
#include <intrin.h>
#include <xmmintrin.h>
#include <cstdint>
#include <cstdio>
#include <cstring>

//Owned transcription of004F91CE, never loads original code.
static void multiply(float* output,const float* left,const float* right) {
    __m128 b0=_mm_loadu_ps(right),b1=_mm_loadu_ps(right+4),b2=_mm_loadu_ps(right+8),b3=_mm_loadu_ps(right+12);
    __m128 result[4];
    for(int row=0;row<4;row++) {
        __m128 p0=_mm_mul_ps(_mm_set1_ps(left[4*row]),b0),p1=_mm_mul_ps(_mm_set1_ps(left[4*row+1]),b1);
        __m128 p2=_mm_mul_ps(_mm_set1_ps(left[4*row+2]),b2),p3=_mm_mul_ps(_mm_set1_ps(left[4*row+3]),b3);
        result[row]=(row==0||row==3)?_mm_add_ps(_mm_add_ps(p0,p1),_mm_add_ps(p2,p3)):
            _mm_add_ps(_mm_add_ps(_mm_add_ps(p0,p1),p2),p3);
    }
    for(int row=0;row<4;row++)_mm_storeu_ps(output+4*row,result[row]);
}
int main(int argc,char** argv) {
    SetErrorMode(SEM_FAILCRITICALERRORS|SEM_NOGPFAULTERRORBOX|SEM_NOOPENFILEERRORBOX);
    if(argc!=3)return 2;
    int cpu[4];__cpuid(cpu,1);
    printf("cpuid1_edx=%08X pf3dnow=%d pfsse=%d pfsse2=%d mxcsr=%08X\n",cpu[3],IsProcessorFeaturePresent(7),IsProcessorFeaturePresent(6),IsProcessorFeaturePresent(10),_mm_getcsr());
    if(!(cpu[3]&(1<<25)))return 3;
    FILE* input=nullptr;FILE* output=nullptr;
    if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 4;
    uint32_t count;if(fread(&count,4,1,input)!=1||count>100000)return 5;
    auto saved=_mm_getcsr();_mm_setcsr(0x1f80);
    fwrite(&count,4,1,output);
    for(uint32_t row=0;row<count;row++) {
        float left[16],right[16],result[16],aliasLeft[16],aliasRight[16];
        if(fread(left,64,1,input)!=1||fread(right,64,1,input)!=1)return 6;
        multiply(result,left,right);
        memcpy(aliasLeft,left,64);memcpy(aliasRight,right,64);
        multiply(aliasLeft,aliasLeft,right);multiply(aliasRight,left,aliasRight);
        if(memcmp(result,aliasLeft,64)||memcmp(result,aliasRight,64))return 7;
        if(fwrite(result,64,1,output)!=1)return 8;
    }
    _mm_setcsr(saved);if(_mm_getcsr()!=saved)return 9;
    fclose(input);fclose(output);return 0;
}
