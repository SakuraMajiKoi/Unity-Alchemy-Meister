#include <windows.h>
#include <cstdint>
#include <cstdio>
#include <cstring>

//Owned arithmetic transcription only. Never load/run original engine.
struct Case {uint32_t current,target;int32_t elapsed,remaining,duration;};
static_assert(sizeof(Case)==20,"Packed numeric fixture contract");
static uint32_t blend(const Case& row) {
    float current,target,elapsedWeight,remainingWeight,targetProduct,currentProduct,sum,reciprocal,result;
    memcpy(&current,&row.current,4);memcpy(&target,&row.target,4);
    int elapsed=row.elapsed,remaining=row.remaining,duration=row.duration;
    __asm {
        fild elapsed
        fstp elapsedWeight
        fld target
        fmul elapsedWeight
        fstp targetProduct
        fild remaining
        fstp remainingWeight
        fld current
        fmul remainingWeight
        fstp currentProduct
        fld currentProduct
        fadd targetProduct
        fstp sum
        fld1
        fidiv duration
        fstp reciprocal
        fld sum
        fmul reciprocal
        fstp result
    }
    uint32_t bits;memcpy(&bits,&result,4);return bits;
}
int main(int argc,char** argv) {
    SetErrorMode(SEM_FAILCRITICALERRORS|SEM_NOGPFAULTERRORBOX|SEM_NOOPENFILEERRORBOX);
    if(argc!=3)return 2;
    FILE* input=nullptr;FILE* output=nullptr;
    if(fopen_s(&input,argv[1],"rb")||fopen_s(&output,argv[2],"wb"))return 3;
    uint32_t count=0;if(fread(&count,4,1,input)!=1||count>1000000)return 4;
    unsigned short saved,control=0x007f;
    __asm {
        fnstcw saved
        fldcw control
    }
    fwrite(&count,4,1,output);
    for(uint32_t index=0;index<count;index++) {
        Case row;if(fread(&row,sizeof(row),1,input)!=1)return 5;
        auto result=blend(row);if(fwrite(&result,4,1,output)!=1)return 6;
    }
    __asm {fldcw saved}
    fclose(input);fclose(output);return 0;
}
