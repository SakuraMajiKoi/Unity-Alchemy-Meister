#pragma once
#include <algorithm>
#include <memory>
#include <limits>

// Research-only packet; pixels retained by the effective VFS source owner.
// These static inputs deliberately do not simulate native device/view/queue
// ownership. Compare native-shaped and flattened raster pipelines only.
inline void replay_target_ranges(IDirect3DDevice9* device,const wchar_t* path,const wchar_t* output){
    std::ifstream input(path,std::ios::binary);
    if(!input)throw std::runtime_error("Range packet unavailable");
    auto read=[&](auto& value){input.read(reinterpret_cast<char*>(&value),sizeof(value));
        if(!input)throw std::runtime_error("Truncated range packet");};
    UINT magic,width,height,edge,targetWidth,targetHeight,frames;
    read(magic);read(width);read(height);read(edge);read(targetWidth);read(targetHeight);read(frames);
    if(magic!=0x3152544b||!width||!height||!edge||!targetWidth||!targetHeight||!frames)
        throw std::runtime_error("Range packet header invalid");
    const auto byteCount=std::uint64_t(width)*height*4;
    auto sourceStart=input.tellg();input.seekg(0,std::ios::end);auto total=input.tellg();input.seekg(sourceStart);
    if(byteCount>static_cast<std::uint64_t>(total-sourceStart))
        throw std::runtime_error("Range source bounds exceed packet");
    std::vector<std::uint8_t> pixels(static_cast<size_t>(byteCount));
    input.read(reinterpret_cast<char*>(pixels.data()),pixels.size());
    const UINT columns=1+(width-1)/edge,rows=1+(height-1)/edge;
    auto children=std::make_unique<Com<IDirect3DTexture9>[]>(std::uint64_t(columns)*rows);
    D3DCAPS9 caps{};hr(device->GetDeviceCaps(&caps),"range caps");
    for(UINT y=0;y<rows;y++)for(UINT x=0;x<columns;x++){
        const UINT childWidth=std::min<UINT>(edge,width-x*edge),childHeight=std::min<UINT>(edge,height-y*edge);
        const auto physical=target_raster::source_dimensions(childWidth,childHeight,caps);
        // Native padded upload is not recovered; never invent extra pixels.
        if(physical.width!=childWidth||physical.height!=childHeight)
            throw std::runtime_error("Native child padding remains unrecovered on this device");
        auto& child=children[y*columns+x];
        hr(device->CreateTexture(physical.width,physical.height,1,0,D3DFMT_A8R8G8B8,
            D3DPOOL_MANAGED,child.put(),nullptr),"range child");
        D3DSURFACE_DESC desc{};hr(child->GetLevelDesc(0,&desc),"range child desc");
        if(desc.Width!=physical.width||desc.Height!=physical.height)throw std::runtime_error("Range child allocation differs");
        D3DLOCKED_RECT locked{};hr(child->LockRect(0,&locked,nullptr,0),"range child lock");
        for(UINT cy=0;cy<childHeight;cy++)for(UINT cx=0;cx<childWidth;cx++){
            const auto offset=(std::uint64_t(y*edge+cy)*width+x*edge+cx)*4;
            auto row=reinterpret_cast<DWORD*>(static_cast<std::uint8_t*>(locked.pBits)+cy*locked.Pitch);
            row[cx]=(DWORD(pixels[offset+3])<<24)|(DWORD(pixels[offset])<<16)|
                (DWORD(pixels[offset+1])<<8)|pixels[offset+2];
        }
        hr(child->UnlockRect(0),"range child unlock");
    }
    Com<IDirect3DTexture9> target;
    hr(device->CreateTexture(targetWidth,targetHeight,1,D3DUSAGE_RENDERTARGET,D3DFMT_A8R8G8B8,
        D3DPOOL_DEFAULT,target.put(),nullptr),"range target");
    Com<IDirect3DSurface9> surface,readback;
    hr(target->GetSurfaceLevel(0,surface.put()),"range surface");
    hr(device->CreateOffscreenPlainSurface(targetWidth,targetHeight,D3DFMT_A8R8G8B8,
        D3DPOOL_SYSTEMMEM,readback.put(),nullptr),"range readback");
    hr(device->SetRenderTarget(0,surface.p),"range bind");
    D3DVIEWPORT9 viewport{0,0,targetWidth,targetHeight,0,1};hr(device->SetViewport(&viewport),"range viewport");
    struct Record{int object,x,y,w,h;DWORD argb;int blend;float left,top,m11,m12,m21,m22;};
    target_raster::DeviceScene scene{0,0,0};
    for(UINT frame=0;frame<frames;frame++){
        UINT clock,count;read(clock);read(count);
        std::vector<Record> records;
        for(UINT index=0;index<count;index++){
            Record r{};read(r.object);read(r.x);read(r.y);read(r.w);read(r.h);read(r.argb);read(r.blend);
            read(r.left);read(r.top);read(r.m11);read(r.m12);read(r.m21);read(r.m22);
            if(r.x<0||r.y<0||r.w<0||r.h<0||std::uint64_t(r.x)+r.w>width||std::uint64_t(r.y)+r.h>height||
                (r.blend!=0&&r.blend!=1)||(index&&r.object<=records.back().object))
                throw std::runtime_error("Range record order/bounds invalid");
            records.push_back(r);
        }
        for(UINT pipeline=0;pipeline<2;pipeline++){
            hr(device->Clear(0,nullptr,D3DCLEAR_TARGET,0,1,0),"range clear");
            if(!scene.begin([&](){return device->BeginScene();}))throw std::runtime_error("Range native-shaped begin failed");
            for(const auto& r:records){
                if(!r.w||!r.h)continue;
                hr(device->SetRenderState(D3DRS_DESTBLEND,r.blend?D3DBLEND_ONE:D3DBLEND_INVSRCALPHA),"range blend");
                const UINT right=r.x+r.w,bottom=r.y+r.h;
                for(UINT ty=r.y/edge;ty<1+(bottom-1)/edge;ty++)for(UINT tx=r.x/edge;tx<1+(right-1)/edge;tx++){
                    const UINT firstX=std::max<UINT>(r.x,tx*edge),firstY=std::max<UINT>(r.y,ty*edge);
                    const UINT lastX=std::min<UINT>(right,std::min<UINT>(width,(tx+1)*edge));
                    const UINT lastY=std::min<UINT>(bottom,std::min<UINT>(height,(ty+1)*edge));
                    const float dx=static_cast<float>(firstX-r.x),dy=static_cast<float>(firstY-r.y);
                    const target_raster::Quad q={r.left+dx*r.m11+dy*r.m21,r.top+dx*r.m12+dy*r.m22,
                        r.m11,r.m12,r.m21,r.m22,int(firstX-tx*edge),int(firstY-ty*edge),
                        int(lastX-firstX),int(lastY-firstY),r.argb};
                    auto& child=children[ty*columns+tx];D3DSURFACE_DESC desc{};
                    hr(child->GetLevelDesc(0,&desc),"range draw child desc");
                    const auto quad=target_raster::vertices(q,desc.Width,desc.Height);
                    NativeShapeVertex local[4];
                    for(UINT corner=0;corner<4;corner++)local[corner]={
                        (corner&1)?float(q.width):0,(corner&2)?float(q.height):0,0,q.argb,quad[corner].u,quad[corner].v};
                    if(pipeline){
                        D3DMATRIX world{},view{},projection{};
                        world._11=q.m11;world._12=q.m12;world._21=q.m21;world._22=q.m22;
                        world._33=1;world._41=q.left;world._42=q.top;world._44=1;
                        view._11=view._22=view._33=view._44=1;
                        projection._11=2.0f/targetWidth;projection._22=-2.0f/targetHeight;
                        projection._33=projection._44=1;
                        projection._41=-1.0f-1.0f/targetWidth;projection._42=1.0f+1.0f/targetHeight;
                        hr(device->SetTransform(D3DTS_WORLD,&world),"range world");
                        hr(device->SetTransform(D3DTS_VIEW,&view),"range view");
                        hr(device->SetTransform(D3DTS_PROJECTION,&projection),"range projection");
                    }
                    hr(device->SetFVF((pipeline?D3DFVF_XYZ:D3DFVF_XYZRHW)|D3DFVF_DIFFUSE|D3DFVF_TEX1),"range FVF");
                    hr(device->SetTexture(0,child.p),"range texture");
                    hr(device->DrawPrimitiveUP(D3DPT_TRIANGLESTRIP,2,pipeline?static_cast<const void*>(local):quad.data(),
                        pipeline?sizeof(NativeShapeVertex):sizeof(Vertex)),"range draw");
                }
            }
            if(!scene.end([&](){return device->EndScene();}))throw std::runtime_error("Range native-shaped end failed");
            hr(device->GetRenderTargetData(surface.p,readback.p),"range readback copy");
            D3DLOCKED_RECT locked{};hr(readback->LockRect(&locked,nullptr,D3DLOCK_READONLY),"range readback lock");
            std::vector<std::uint8_t> rgba(std::uint64_t(targetWidth)*targetHeight*4);
            for(UINT y=0;y<targetHeight;y++)for(UINT x=0;x<targetWidth;x++){
                const DWORD value=reinterpret_cast<DWORD*>(static_cast<std::uint8_t*>(locked.pBits)+y*locked.Pitch)[x];
                const auto offset=(std::uint64_t(y)*targetWidth+x)*4;
                rgba[offset]=value>>16;rgba[offset+1]=value>>8;rgba[offset+2]=value;rgba[offset+3]=value>>24;
            }
            hr(readback->UnlockRect(),"range readback unlock");
            std::ofstream file(std::wstring(output)+(pipeline?L"/range-native-":L"/range-flat-")+std::to_wstring(frame)+L".rgba",std::ios::binary);
            file.write(reinterpret_cast<char*>(rgba.data()),rgba.size());if(!file)throw std::runtime_error("Range output failed");
        }
    }
    if(input.peek()!=std::char_traits<char>::eof())throw std::runtime_error("Range packet has unconsumed bytes");
    std::ofstream manifest(std::wstring(output)+L"/range-replay.json");
    manifest<<"{\"frames\":"<<frames<<",\"width\":"<<targetWidth<<",\"height\":"<<targetHeight
        <<",\"sourceWidth\":"<<width<<",\"sourceHeight\":"<<height<<",\"divisionSize\":"<<edge<<"}";
    manifest.close();if(!manifest)throw std::runtime_error("Range manifest failed");
}
