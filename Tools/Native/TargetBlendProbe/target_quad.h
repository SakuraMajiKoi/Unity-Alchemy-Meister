#pragma once
#include <d3d9.h>
#include <array>
#include <cmath>
#include <stdexcept>

namespace target_raster {
// Clean-room static 2D inputs recovered from native00479170/004A7A7D.
// left/top already include the authored anchor transform. Texture dimensions
// are physical allocation dimensions, not the requested crop dimensions.
struct Quad {
    float left,top,m11,m12,m21,m22;
    int x,y,width,height;
    DWORD argb;
};
struct Vertex {float x,y,z,rhw;DWORD color;float u,v;};
inline std::array<Vertex,4> vertices(const Quad& q,unsigned textureWidth,unsigned textureHeight){
    if(!textureWidth||!textureHeight||q.width<0||q.height<0)
        throw std::invalid_argument("Invalid native target quad dimensions");
    for(float value:{q.left,q.top,q.m11,q.m12,q.m21,q.m22})
        if(!std::isfinite(value))throw std::invalid_argument("Nonfinite native target quad");
    std::array<Vertex,4> result{};
    for(unsigned corner=0;corner<4;corner++){
        const float dx=(corner&1)?static_cast<float>(q.width):0;
        const float dy=(corner&2)?static_cast<float>(q.height):0;
        // Native Sprite orthographic projection maps edges to D3D9 pixel
        // centers. Subtract half a pixel after the authored affine transform.
        result[corner]={q.left+dx*q.m11+dy*q.m21-.5f,
            q.top+dx*q.m12+dy*q.m22-.5f,0,1,q.argb,
            (static_cast<float>(q.x)+dx)/textureWidth,
            (static_cast<float>(q.y)+dy)/textureHeight};
    }
    return result;
}
}
