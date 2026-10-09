// Owned read-only Windows API observation; no original instructions execute.
#include <windows.h>
#include <cstdio>
static_assert(PF_XMMI64_INSTRUCTIONS_AVAILABLE==10,"native0055E2EA feature index matches SDK");
int main(){
    SetErrorMode(0x8003);
    BOOL raw=IsProcessorFeaturePresent(PF_XMMI64_INSTRUCTIONS_AVAILABLE);
    std::printf("{\"status\":\"PASS_OWNED_WINDOWS_FEATURE_OBSERVATION\",\"featureIndex\":%u,\"rawBool\":%d,\"processBits\":%zu,\"scope\":\"Owned Kernel32 API observation only. No original CRT initializer/game/PE/audio/window/input/save/AppData execution or access. Not a live original global capture or canonical startup acceptance.\"}\n",(unsigned)PF_XMMI64_INSTRUCTIONS_AVAILABLE,(int)raw,sizeof(void*)*8);
    return 0;
}
