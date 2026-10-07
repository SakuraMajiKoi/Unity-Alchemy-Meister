#pragma once
#include <d3d9.h>
#include <algorithm>
#include <cstdint>
#include <climits>
#include <stdexcept>

// Clean-room bounded contract from00490A22 via00490DD7/00490DFE:
// D3DRTYPE_TEXTURE, A8R8G8B8, one level, positive requested dimensions.
// This is not the general D3DX format/pool/mipmap requirement service.
namespace target_raster {
struct TextureDimensions { UINT width,height; };
inline TextureDimensions source_dimensions(UINT width,UINT height,const D3DCAPS9& caps) {
    if(!width||!height||!caps.MaxTextureWidth||!caps.MaxTextureHeight)
        throw std::invalid_argument("Positive bounded texture dimensions required");
    width=std::min<UINT>(width,caps.MaxTextureWidth);
    height=std::min<UINT>(height,caps.MaxTextureHeight);
    const UINT aspect=(caps.TextureCaps&D3DPTEXTURECAPS_SQUAREONLY)?1:caps.MaxTextureAspectRatio;
    if(aspect){
        width=static_cast<UINT>(std::min<std::uint64_t>(width,std::uint64_t(aspect)*height));
        height=static_cast<UINT>(std::min<std::uint64_t>(height,std::uint64_t(aspect)*width));
    }
    // One-level uncompressed conditional-NPOT textures bypass POW2 rounding.
    if((caps.TextureCaps&D3DPTEXTURECAPS_POW2)&&
       !(caps.TextureCaps&D3DPTEXTURECAPS_NONPOW2CONDITIONAL)){
        auto round=[](UINT value){UINT result=1;while(result<value){
            if(result>UINT_MAX/2)throw std::overflow_error("Texture dimension overflow");
            result*=2;}return result;};
        width=round(width);height=round(height);
    }
    return {width,height};
}
}
