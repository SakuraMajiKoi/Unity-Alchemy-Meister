#pragma once
#include <cstdint>

// Recovered native00476EF0/00476F30. Explicit owner state; not a default
// engine initialization or a replacement for the queued graphics manager.
namespace target_raster {
struct DeviceScene {
    std::int32_t active,nesting,ended;
    template<class Begin> bool begin(Begin physical){
        if(active){nesting=static_cast<std::int32_t>(static_cast<std::uint32_t>(nesting)+1);return true;}
        active=physical()>=0?1:0;return active!=0;
    }
    template<class End> bool end(End physical){
        if(nesting>0){nesting--;return true;}
        if(!active)return false;
        active=0;physical();ended=1;return true;
    }
};
}
