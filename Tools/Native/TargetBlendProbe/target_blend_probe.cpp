#include <windows.h>
#include <d3d9.h>
#include <cstdint>
#include <fstream>
#include <iostream>
#include <stdexcept>
#include <string>
#include <vector>
#include "target_quad.h"
#include "target_texture_dimensions.h"
#include "target_device_scene.h"

// Owned synthetic D3D9 fixture only. No original executable/assets/input/audio.
// Native004A7314 disables separate alpha and uses SRCALPHA/INVSRCALPHA;
//0047DAC0 selector1 changes destination factor to ONE. Native Sprite projection
// supplies the D3D9 half-pixel placement and linear/clamp sampler.
template<class T> struct Com {
    T* p=nullptr; ~Com(){if(p)p->Release();}
    T** put(){return &p;} T* operator->(){return p;}
};
void hr(HRESULT value,const char* operation){if(FAILED(value))throw std::runtime_error(
    std::string(operation)+" HRESULT="+std::to_string(static_cast<long>(value)));}
using Vertex=target_raster::Vertex;
struct NativeShapeVertex{float x,y,z;DWORD color;float u,v;};
#include "target_range_replay.h"
int wmain(int argc,wchar_t** argv){
    HWND window=nullptr;
    try{
        if(argc!=2&&argc!=3)throw std::runtime_error("Usage: target_blend_probe <output-directory> [reviewed-range-packet]");
        window=CreateWindowExW(0,L"STATIC",L"Owned numeric target probe",WS_OVERLAPPED,
            0,0,32,32,nullptr,nullptr,GetModuleHandleW(nullptr),nullptr);
        if(!window)throw std::runtime_error("Owned hidden window creation failed");
        Com<IDirect3D9> d3d;d3d.p=Direct3DCreate9(D3D_SDK_VERSION);
        if(!d3d.p)throw std::runtime_error("Direct3DCreate9 failed");
        D3DPRESENT_PARAMETERS pp{};pp.Windowed=TRUE;pp.SwapEffect=D3DSWAPEFFECT_DISCARD;
        pp.hDeviceWindow=window;pp.BackBufferWidth=32;pp.BackBufferHeight=32;
        pp.BackBufferFormat=D3DFMT_UNKNOWN;pp.PresentationInterval=D3DPRESENT_INTERVAL_IMMEDIATE;
        Com<IDirect3DDevice9> device;
        hr(d3d->CreateDevice(D3DADAPTER_DEFAULT,D3DDEVTYPE_HAL,window,
            D3DCREATE_SOFTWARE_VERTEXPROCESSING|D3DCREATE_FPU_PRESERVE,&pp,device.put()),"CreateDevice");
        target_raster::DeviceScene scene{0,0,0};int begins=0,ends=0;
        auto physicalBegin=[&](){begins++;return device->BeginScene();};
        auto physicalEnd=[&](){ends++;return device->EndScene();};
        if(!scene.begin(physicalBegin)||!scene.begin(physicalBegin)||!scene.begin(physicalBegin)||
            scene.active!=1||scene.nesting!=2||begins!=1||
            !scene.end(physicalEnd)||scene.active!=1||scene.nesting!=1||ends!=0||
            !scene.end(physicalEnd)||scene.active!=1||scene.nesting!=0||ends!=0||
            !scene.end(physicalEnd)||scene.active!=0||scene.ended!=1||ends!=1||scene.end(physicalEnd))
            throw std::runtime_error("Owned native-shaped device nesting failed");
        std::ofstream sceneReport(std::wstring(argv[1])+L"/device-scene.json");
        sceneReport<<"{\"begins\":"<<begins<<",\"ends\":"<<ends<<",\"active\":"<<scene.active
            <<",\"nesting\":"<<scene.nesting<<",\"ended\":"<<scene.ended<<"}";
        sceneReport.close();if(!sceneReport)throw std::runtime_error("Device scene report failed");
        D3DCAPS9 caps{};hr(device->GetDeviceCaps(&caps),"GetDeviceCaps");
        // Reached13366/13367 images at authored128 division plus197 target.
        // Query actual allocation dimensions; never use requested sizes as UV
        // divisors without this proof. No original image payload is loaded.
        const UINT requests[][2]={{128,128},{76,128},{128,54},{76,54},
            {8,128},{128,28},{8,28},{64,512}};
        std::ofstream allocation(std::wstring(argv[1])+L"/allocation.json");
        allocation<<"{\"textureCaps\":"<<caps.TextureCaps
            <<",\"maxWidth\":"<<caps.MaxTextureWidth<<",\"maxHeight\":"<<caps.MaxTextureHeight
            <<",\"maxAspectRatio\":"<<caps.MaxTextureAspectRatio<<",\"requests\":[";
        for(unsigned index=0;index<std::size(requests);index++){
            const auto expected=target_raster::source_dimensions(requests[index][0],requests[index][1],caps);
            const bool isTarget=index==std::size(requests)-1;
            Com<IDirect3DTexture9> child;
            hr(device->CreateTexture(expected.width,expected.height,1,isTarget?D3DUSAGE_RENDERTARGET:0,
                D3DFMT_A8R8G8B8,isTarget?D3DPOOL_DEFAULT:D3DPOOL_MANAGED,child.put(),nullptr),"bounded allocation");
            D3DSURFACE_DESC desc{};hr(child->GetLevelDesc(0,&desc),"bounded GetLevelDesc");
            if(desc.Width!=expected.width||desc.Height!=expected.height||desc.Format!=D3DFMT_A8R8G8B8)
                throw std::runtime_error("Bounded texture allocation differs from normalized request");
            if(index)allocation<<",";
            allocation<<"{\"requestedWidth\":"<<requests[index][0]<<",\"requestedHeight\":"<<requests[index][1]
                <<",\"actualWidth\":"<<desc.Width<<",\"actualHeight\":"<<desc.Height
                <<",\"format\":"<<desc.Format<<",\"usage\":"<<desc.Usage<<",\"pool\":"<<desc.Pool<<"}";
        }
        allocation<<"]}";allocation.close();if(!allocation)throw std::runtime_error("Allocation report write failed");
        Com<IDirect3DTexture9> source,target;
        hr(device->CreateTexture(256,1,1,0,D3DFMT_A8R8G8B8,D3DPOOL_MANAGED,source.put(),nullptr),"source");
        hr(device->CreateTexture(256,256,1,D3DUSAGE_RENDERTARGET,D3DFMT_A8R8G8B8,
            D3DPOOL_DEFAULT,target.put(),nullptr),"target");
        D3DLOCKED_RECT locked{};hr(source->LockRect(0,&locked,nullptr,0),"source lock");
        for(int x=0;x<256;x++)reinterpret_cast<DWORD*>(locked.pBits)[x]=
            (static_cast<DWORD>(x)<<24)|0x0064c832;
        hr(source->UnlockRect(0),"source unlock");
        Com<IDirect3DSurface9> targetSurface,initial,readback;
        hr(target->GetSurfaceLevel(0,targetSurface.put()),"target surface");
        hr(device->CreateOffscreenPlainSurface(256,256,D3DFMT_A8R8G8B8,D3DPOOL_SYSTEMMEM,
            initial.put(),nullptr),"initial");
        hr(device->CreateOffscreenPlainSurface(256,256,D3DFMT_A8R8G8B8,D3DPOOL_SYSTEMMEM,
            readback.put(),nullptr),"readback");
        hr(initial->LockRect(&locked,nullptr,0),"initial lock");
        for(int y=0;y<256;y++)for(int x=0;x<256;x++)
            reinterpret_cast<DWORD*>(static_cast<uint8_t*>(locked.pBits)+y*locked.Pitch)[x]=
                (static_cast<DWORD>(y)<<24)|0x00142850;
        hr(initial->UnlockRect(),"initial unlock");
        hr(device->SetRenderTarget(0,targetSurface.p),"SetRenderTarget");
        D3DVIEWPORT9 viewport{0,0,256,256,0,1};hr(device->SetViewport(&viewport),"viewport");
        hr(device->SetFVF(D3DFVF_XYZRHW|D3DFVF_DIFFUSE|D3DFVF_TEX1),"FVF");
        hr(device->SetTexture(0,source.p),"texture");
        hr(device->SetRenderState(D3DRS_ZENABLE,FALSE),"z");
        hr(device->SetRenderState(D3DRS_CULLMODE,D3DCULL_NONE),"cull");
        hr(device->SetRenderState(D3DRS_LIGHTING,FALSE),"lighting");
        hr(device->SetRenderState(D3DRS_ALPHABLENDENABLE,TRUE),"blend enable");
        hr(device->SetRenderState(D3DRS_SEPARATEALPHABLENDENABLE,FALSE),"separate alpha");
        hr(device->SetRenderState(D3DRS_SRCBLEND,D3DBLEND_SRCALPHA),"source blend");
        hr(device->SetRenderState(D3DRS_BLENDOP,D3DBLENDOP_ADD),"blend op");
        hr(device->SetRenderState(D3DRS_ALPHATESTENABLE,FALSE),"alpha test");
        hr(device->SetRenderState(D3DRS_SRGBWRITEENABLE,FALSE),"sRGB write");
        for(auto state:{D3DSAMP_MINFILTER,D3DSAMP_MAGFILTER})
            hr(device->SetSamplerState(0,state,D3DTEXF_LINEAR),"linear filter");
        hr(device->SetSamplerState(0,D3DSAMP_MIPFILTER,D3DTEXF_NONE),"mip filter");
        hr(device->SetSamplerState(0,D3DSAMP_ADDRESSU,D3DTADDRESS_CLAMP),"clamp U");
        hr(device->SetSamplerState(0,D3DSAMP_ADDRESSV,D3DTADDRESS_CLAMP),"clamp V");
        hr(device->SetSamplerState(0,D3DSAMP_SRGBTEXTURE,FALSE),"sRGB texture");
        for(auto state:{D3DTSS_COLOROP,D3DTSS_ALPHAOP})
            hr(device->SetTextureStageState(0,state,D3DTOP_MODULATE),"modulate");
        for(auto state:{D3DTSS_COLORARG1,D3DTSS_ALPHAARG1})
            hr(device->SetTextureStageState(0,state,D3DTA_TEXTURE),"texture argument");
        for(auto state:{D3DTSS_COLORARG2,D3DTSS_ALPHAARG2})
            hr(device->SetTextureStageState(0,state,D3DTA_DIFFUSE),"diffuse argument");
        hr(device->SetTextureStageState(1,D3DTSS_COLOROP,D3DTOP_DISABLE),"stage1");
        Vertex vertices[]={{-.5f,-.5f,0,1,0xffffffff,0,0},{255.5f,-.5f,0,1,0xffffffff,1,0},
            {-.5f,255.5f,0,1,0xffffffff,0,1},{255.5f,255.5f,0,1,0xffffffff,1,1}};
        for(int mode=0;mode<2;mode++){
            hr(device->UpdateSurface(initial.p,nullptr,targetSurface.p,nullptr),"initial upload");
            hr(device->SetRenderState(D3DRS_DESTBLEND,mode?D3DBLEND_ONE:D3DBLEND_INVSRCALPHA),"destination blend");
            hr(device->BeginScene(),"BeginScene");
            hr(device->DrawPrimitiveUP(D3DPT_TRIANGLESTRIP,2,vertices,sizeof(Vertex)),"draw");
            hr(device->EndScene(),"EndScene");
            hr(device->GetRenderTargetData(targetSurface.p,readback.p),"readback copy");
            hr(readback->LockRect(&locked,nullptr,D3DLOCK_READONLY),"readback lock");
            std::vector<uint8_t> rgba(256*256*4);
            for(int y=0;y<256;y++)for(int x=0;x<256;x++){
                auto value=reinterpret_cast<DWORD*>(static_cast<uint8_t*>(locked.pBits)+y*locked.Pitch)[x];
                auto index=(y*256+x)*4;
                rgba[index]=value>>16;rgba[index+1]=value>>8;rgba[index+2]=value;rgba[index+3]=value>>24;
            }
            hr(readback->UnlockRect(),"readback unlock");
            std::wstring path=std::wstring(argv[1])+L"/blend-mode"+std::to_wstring(mode)+L".rgba";
            std::ofstream out(path,std::ios::binary);out.write(reinterpret_cast<char*>(rgba.data()),rgba.size());
            if(!out)throw std::runtime_error("Numeric output write failed");
            std::cout<<"mode="<<mode<<" alpha_pairs=65536 separate_alpha=0 src_blend=5 dst_blend="
                <<(mode?2:6)<<" clear_argb=0\n";
        }
        // Independent geometric fixtures use exact quarter/half texel values.
        // Keep the original alpha-pair outputs unchanged for existing proofs.
        Com<IDirect3DTexture9> pattern;
        hr(device->CreateTexture(4,4,1,0,D3DFMT_A8R8G8B8,D3DPOOL_MANAGED,
            pattern.put(),nullptr),"pattern");
        hr(pattern->LockRect(0,&locked,nullptr,0),"pattern lock");
        for(int y=0;y<4;y++)for(int x=0;x<4;x++)
            reinterpret_cast<DWORD*>(static_cast<uint8_t*>(locked.pBits)+y*locked.Pitch)[x]=
                0xff000000u|((x*40)<<16)|((y*40)<<8)|((x+y)*20);
        hr(pattern->UnlockRect(0),"pattern unlock");
        hr(device->SetTexture(0,pattern.p),"pattern texture");
        const target_raster::Quad fixtures[]={
            {8,8,1,0,0,1,0,0,4,4,0xffffffff},
            {8.5f,8.5f,1,0,0,1,0,0,4,4,0xffffffff},
            {8.25f,8.75f,1,0,0,1,0,0,4,4,0xffffffff},
            {8,8,2,0,0,2,0,0,4,4,0xffffffff},
            {20,8,0,1,-1,0,0,0,4,4,0xffffffff},
            {20,8,-1,0,0,1,0,0,4,4,0xffffffff},
            {8,8,1,0,0,1,-1,-1,6,6,0xffffffff},
            {-2,-1,1,0,0,1,0,0,4,4,0xffffffff},
            {8,8,1,0,0,1,0,0,4,4,0x80ffffff},
            {8,8,1,0,0,1,0,0,4,4,0x80ffffff},
            {16.125f,16.375f,.8660254f,.5f,-.5f,.8660254f,0,0,4,4,0xffffffff},
            {16.125f,16.375f,.70710677f,.70710677f,-.70710677f,.70710677f,0,0,4,4,0xffffffff},
            {16.125f,16.375f,.25f,.625f,-1.25f,.5f,0,0,4,4,0xffffffff}};
        for(unsigned fixture=0;fixture<std::size(fixtures);fixture++){
          for(unsigned pipeline=0;pipeline<2;pipeline++){
            hr(device->Clear(0,nullptr,D3DCLEAR_TARGET,0,1,0),"transparent clear");
            hr(device->SetRenderState(D3DRS_DESTBLEND,fixture==9?D3DBLEND_ONE:D3DBLEND_INVSRCALPHA),"fixture blend");
            auto quad=target_raster::vertices(fixtures[fixture],4,4);
            const auto& q=fixtures[fixture];
            NativeShapeVertex local[4];
            for(unsigned corner=0;corner<4;corner++)local[corner]={
                (corner&1)?static_cast<float>(q.width):0,
                (corner&2)?static_cast<float>(q.height):0,0,q.argb,quad[corner].u,quad[corner].v};
            if(pipeline){
                // Separate fixed-function projection follows recovered Sprite
                // conventions; compare against the flattened 2D candidate.
                D3DMATRIX world{},view{},projection{};
                world._11=q.m11;world._12=q.m12;world._21=q.m21;world._22=q.m22;
                world._33=1;world._41=q.left;world._42=q.top;world._44=1;
                view._11=view._22=view._33=view._44=1;
                projection._11=2.0f/256;projection._22=-2.0f/256;
                projection._33=projection._44=1;
                projection._41=-1.0f-1.0f/256;projection._42=1.0f+1.0f/256;
                hr(device->SetTransform(D3DTS_WORLD,&world),"native-shaped world");
                hr(device->SetTransform(D3DTS_VIEW,&view),"native-shaped view");
                hr(device->SetTransform(D3DTS_PROJECTION,&projection),"native-shaped projection");
            }
            hr(device->SetFVF((pipeline?D3DFVF_XYZ:D3DFVF_XYZRHW)|D3DFVF_DIFFUSE|D3DFVF_TEX1),"fixture FVF");
            hr(device->BeginScene(),"fixture begin");
            for(unsigned draw=0;draw<((fixture==8||fixture==9)?2u:1u);draw++)
                hr(device->DrawPrimitiveUP(D3DPT_TRIANGLESTRIP,2,
                    pipeline?static_cast<void*>(local):static_cast<void*>(quad.data()),
                    pipeline?sizeof(NativeShapeVertex):sizeof(Vertex)),"fixture draw");
            hr(device->EndScene(),"fixture end");
            hr(device->GetRenderTargetData(targetSurface.p,readback.p),"fixture readback");
            hr(readback->LockRect(&locked,nullptr,D3DLOCK_READONLY),"fixture lock");
            std::vector<uint8_t> rgba(256*256*4);
            for(int y=0;y<256;y++)for(int x=0;x<256;x++){
                auto value=reinterpret_cast<DWORD*>(static_cast<uint8_t*>(locked.pBits)+y*locked.Pitch)[x];
                auto index=(y*256+x)*4;
                rgba[index]=value>>16;rgba[index+1]=value>>8;rgba[index+2]=value;rgba[index+3]=value>>24;
            }
            hr(readback->UnlockRect(),"fixture unlock");
            std::ofstream out(std::wstring(argv[1])+(pipeline?L"/native-shape-":L"/quad-")+std::to_wstring(fixture)+L".rgba",std::ios::binary);
            out.write(reinterpret_cast<char*>(rgba.data()),rgba.size());
            if(!out)throw std::runtime_error("Quad numeric output write failed");
            std::cout<<"quad="<<fixture<<" clear_argb=0 linear_clamp=1\n";
          }
        }
        //00489DF0/222 does not clear a selected target. Split scene boundaries
        // must retain both earlier alpha-blended writes and untouched pixels.
        const target_raster::Quad incrementalQuads[]={
            {8.25f,8.75f,2,0,0,2,0,0,4,4,0x80ffffff},
            {10.75f,9.25f,2,0,0,2,0,0,4,4,0x80ffffff}};
        const wchar_t* incrementalNames[]={L"single",L"split",L"split-empty",L"split-cleared"};
        hr(device->SetTexture(0,pattern.p),"incremental pattern");
        hr(device->SetFVF(D3DFVF_XYZRHW|D3DFVF_DIFFUSE|D3DFVF_TEX1),"incremental FVF");
        hr(device->SetRenderState(D3DRS_DESTBLEND,D3DBLEND_INVSRCALPHA),"incremental blend");
        std::ofstream incrementalReport(std::wstring(argv[1])+L"/incremental-scenes.json");
        incrementalReport<<"[";
        for(unsigned variant=0;variant<4;variant++){
            hr(device->Clear(0,nullptr,D3DCLEAR_TARGET,0xff231947,1,0),"explicit initial clear");
            target_raster::DeviceScene retainedScene{0,0,0};unsigned begins=0,ends=0;
            auto begin=[&](){if(!retainedScene.begin([&](){begins++;return device->BeginScene();}))
                throw std::runtime_error("Incremental Begin failed");};
            auto end=[&](){if(!retainedScene.end([&](){ends++;return device->EndScene();}))
                throw std::runtime_error("Incremental End failed");};
            begin();
            for(unsigned draw=0;draw<2;draw++){
                if(draw&&variant){
                    end();
                    if(variant==3)hr(device->Clear(0,nullptr,D3DCLEAR_TARGET,0,1,0),"deliberately wrong implicit clear");
                    begin();
                }
                auto quad=target_raster::vertices(incrementalQuads[draw],4,4);
                hr(device->DrawPrimitiveUP(D3DPT_TRIANGLESTRIP,2,quad.data(),sizeof(Vertex)),"incremental draw");
            }
            end();
            if(variant==2){begin();end();}
            hr(device->GetRenderTargetData(targetSurface.p,readback.p),"incremental readback");
            hr(readback->LockRect(&locked,nullptr,D3DLOCK_READONLY),"incremental lock");
            std::vector<uint8_t> rgba(256*256*4);
            for(int y=0;y<256;y++)for(int x=0;x<256;x++){
                const auto value=reinterpret_cast<DWORD*>(static_cast<uint8_t*>(locked.pBits)+y*locked.Pitch)[x];
                const auto index=(y*256+x)*4;
                rgba[index]=value>>16;rgba[index+1]=value>>8;rgba[index+2]=value;rgba[index+3]=value>>24;
            }
            hr(readback->UnlockRect(),"incremental unlock");
            std::ofstream out(std::wstring(argv[1])+L"/incremental-"+incrementalNames[variant]+L".rgba",std::ios::binary);
            out.write(reinterpret_cast<char*>(rgba.data()),rgba.size());
            if(!out)throw std::runtime_error("Incremental output write failed");
            incrementalReport<<(variant?",":"")<<"{\"variant\":"<<variant<<",\"begins\":"<<begins
                <<",\"ends\":"<<ends<<",\"active\":"<<retainedScene.active<<",\"nesting\":"<<retainedScene.nesting<<"}";
        }
        incrementalReport<<"]";incrementalReport.close();
        if(!incrementalReport)throw std::runtime_error("Incremental scene report failed");
        // A divided source clamps each child independently. A whole-atlas
        // software sampler therefore cannot substitute for this owner.
        Com<IDirect3DTexture9> children[4];
        for(unsigned tile=0;tile<4;tile++){
            hr(device->CreateTexture(2,2,1,0,D3DFMT_A8R8G8B8,D3DPOOL_MANAGED,
                children[tile].put(),nullptr),"child allocation");
            hr(children[tile]->LockRect(0,&locked,nullptr,0),"child lock");
            for(unsigned y=0;y<2;y++)for(unsigned x=0;x<2;x++){
                const unsigned sx=x+(tile&1)*2,sy=y+(tile>>1)*2;
                reinterpret_cast<DWORD*>(static_cast<uint8_t*>(locked.pBits)+y*locked.Pitch)[x]=
                    0xff000000u|((sx*40)<<16)|((sy*40)<<8)|((sx+sy)*20);
            }
            hr(children[tile]->UnlockRect(0),"child unlock");
        }
        hr(device->Clear(0,nullptr,D3DCLEAR_TARGET,0,1,0),"divided clear");
        hr(device->SetFVF(D3DFVF_XYZRHW|D3DFVF_DIFFUSE|D3DFVF_TEX1),"divided FVF");
        hr(device->SetRenderState(D3DRS_DESTBLEND,D3DBLEND_INVSRCALPHA),"divided blend");
        hr(device->BeginScene(),"divided begin");
        for(unsigned tile=0;tile<4;tile++){
            const target_raster::Quad child={8.0f+(tile&1)*4,8.0f+(tile>>1)*4,
                2,0,0,2,0,0,2,2,0xffffffff};
            auto quad=target_raster::vertices(child,2,2);
            hr(device->SetTexture(0,children[tile].p),"divided texture");
            hr(device->DrawPrimitiveUP(D3DPT_TRIANGLESTRIP,2,quad.data(),sizeof(Vertex)),"divided draw");
        }
        hr(device->EndScene(),"divided end");
        hr(device->GetRenderTargetData(targetSurface.p,readback.p),"divided readback");
        hr(readback->LockRect(&locked,nullptr,D3DLOCK_READONLY),"divided readback lock");
        std::vector<uint8_t> divided(256*256*4);
        for(int y=0;y<256;y++)for(int x=0;x<256;x++){
            auto value=reinterpret_cast<DWORD*>(static_cast<uint8_t*>(locked.pBits)+y*locked.Pitch)[x];
            auto index=(y*256+x)*4;
            divided[index]=value>>16;divided[index+1]=value>>8;divided[index+2]=value;divided[index+3]=value>>24;
        }
        hr(readback->UnlockRect(),"divided readback unlock");
        std::ofstream dividedOut(std::wstring(argv[1])+L"/divided.rgba",std::ios::binary);
        dividedOut.write(reinterpret_cast<char*>(divided.data()),divided.size());
        if(!dividedOut)throw std::runtime_error("Divided numeric output write failed");
        if(argc==3)replay_target_ranges(device.p,argv[2],argv[1]);
        DestroyWindow(window);window=nullptr;return 0;
    }catch(const std::exception& ex){if(window)DestroyWindow(window);std::cerr<<ex.what()<<"\n";return 1;}
}
