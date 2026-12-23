#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#include <d3d9.h>
#include <cstdint>
#include <memory>
#include <vector>
#include <map>
#include <algorithm>
#include <cstring>
#include <array>
#include "../TargetBlendProbe/target_quad.h"
#include "../TargetBlendProbe/target_texture_dimensions.h"
#include "../TargetBlendProbe/target_device_scene.h"

namespace {
// TEST ONLY, off by default: Direct3D 9Ex for automated players on a separate desktop, where plain Direct3D 9 cannot create a device.
// Built only by Tools/Automation/Build-TestRasterEx9.py under another identity. It never proves the shipped library.
#ifdef KAMIDORI_TEST_RASTER_EX9
#include "test_raster_ex9.h"
#define RASTER_DIRECT3D() testCreateDirect3D()
#define RASTER_DEVICE(type,parameters) testCreateDevice(context.api.p,type,context.window,context.creationFlags,parameters,context.device.put())
#define RASTER_PRESENT(device) testPresent(device)
#define RASTER_SOURCE_USAGE D3DUSAGE_DYNAMIC
#define RASTER_SOURCE_POOL D3DPOOL_DEFAULT // Ex has no managed pool
#define RASTER_CREATED_CONTENT(texture,height) check(testCreatedContent(texture,height));
#else
#define RASTER_DIRECT3D() Direct3DCreate9(D3D_SDK_VERSION)
#define RASTER_DEVICE(type,parameters) context.api.p->CreateDevice(D3DADAPTER_DEFAULT,type,context.window,context.creationFlags,parameters,context.device.put())
#define RASTER_PRESENT(device) device->Present(nullptr,nullptr,nullptr,nullptr)
#define RASTER_SOURCE_USAGE 0
#define RASTER_SOURCE_POOL D3DPOOL_MANAGED
#define RASTER_CREATED_CONTENT(texture,height) // As 0046B020: created in the managed pool, no clear.
#endif
thread_local int initializationStage=0;
struct Failure {HRESULT result;};
void check(HRESULT result){if(FAILED(result))throw Failure{result};}
template<class T> struct Com {
 T* p=nullptr;~Com(){if(p)p->Release();}
 T** put(){return &p;}
 Com()=default;Com(const Com&)=delete;Com& operator=(const Com&)=delete;
};
struct Child {Com<IDirect3DTexture9> texture;UINT width=0,height=0;};
struct Source {
 std::vector<std::unique_ptr<Child>> children;
 int logicalWidth=0,logicalHeight=0,division=0; // Diagnostic divided readback; drawing remains child-owned.
 std::vector<std::uint8_t> copyScratch; //Prepared ordinary alias snapshot; never grows during copy.
 bool writeLocked=false;bool renderTarget=false;D3DLOCKED_RECT writeRect{};
 ~Source(){if(writeLocked&&!children.empty())children[0]->texture.p->UnlockRect(0);}
};
struct Target {Com<IDirect3DTexture9> texture;Com<IDirect3DSurface9> surface,readback;UINT width=0,height=0;D3DFORMAT format=D3DFMT_A8R8G8B8;bool backbuffer=false;};
struct Effect {Com<IUnknown> object;};
template<class Fn> Fn effectMethod(IUnknown* effect,unsigned slot){return reinterpret_cast<Fn>((*reinterpret_cast<void***>(effect))[slot]);}
using CreateEffect=HRESULT(WINAPI*)(IDirect3DDevice9*,const void*,UINT,const void*,void*,DWORD,void*,IUnknown**,IUnknown**);
using EffectHandle=HRESULT(WINAPI*)(IUnknown*,const char*);
using EffectFloat=HRESULT(WINAPI*)(IUnknown*,const char*,float);
using EffectTexture=HRESULT(WINAPI*)(IUnknown*,const char*,IDirect3DBaseTexture9*);
using EffectBegin=HRESULT(WINAPI*)(IUnknown*,UINT*,DWORD);
using EffectPass=HRESULT(WINAPI*)(IUnknown*,UINT);
using EffectCall=HRESULT(WINAPI*)(IUnknown*);
struct FadeVertex{float x,y,z,rhw;DWORD color;float u0,v0,u1,v1;};
static_assert(sizeof(FadeVertex)==36,"Native shader quad stride");
struct Draw {
 std::uint64_t source;std::int32_t tile,x,y,width,height;
 float left,top,m11,m12,m21,m22;std::uint32_t argb;std::int32_t blend;
};
static_assert(sizeof(Draw)==64,"Managed draw ABI");
struct Context {
 HWND window=nullptr;Com<IDirect3D9> api;Com<IDirect3DDevice9> device;D3DCAPS9 caps{};
 Com<IDirect3DSurface9> nativeDepth;UINT depthWidth=0,depthHeight=0;IDirect3DSurface9* selectedSurface=nullptr;
 DWORD creationFlags=0;
 target_raster::DeviceScene scene{0,0,0};
 std::map<std::uint64_t,std::unique_ptr<Source>> sources;
 std::map<std::uint64_t,std::unique_ptr<Target>> targets;
 HMODULE effectRuntime=nullptr;
 std::map<std::uint64_t,std::unique_ptr<Effect>> effects;
 Com<IDirect3DStateBlock9> spriteState;
 // 669T: deferred sprite state restore. Consecutive sprite packets to the same destination keep the captured pre-sprite state block pending
 // instead of Apply+Capture per packet; every sprite packet still sets its full fixed state, and every other entry restores first
 // (managed Native getter -> sys4_target_sprite_restore), so each draw and each non-sprite call sees the same device state as before.
 bool spritePending=false;std::uint64_t spriteDestination=0;
 LARGE_INTEGER readGpu{},readCopy{}; // 669T diagnostic: last sys4_target_read GetRenderTargetData / lock+convert+unlock QPC ticks
 std::array<WORD,4096*6> spriteIndices{};
 ~Context(){effects.clear();targets.clear();sources.clear();if(nativeDepth.p){nativeDepth.p->Release();nativeDepth.p=nullptr;}if(device.p){device.p->Release();device.p=nullptr;}if(effectRuntime)FreeLibrary(effectRuntime);if(window)DestroyWindow(window);}
 void select(Target& target){
  check(device.p->SetTexture(0,nullptr)); // A sampled target may become the next destination.
  check(device.p->SetTexture(1,nullptr));
  check(device.p->SetRenderTarget(0,target.surface.p));selectedSurface=target.surface.p;
  D3DVIEWPORT9 viewport{0,0,target.width,target.height,0,1};check(device.p->SetViewport(&viewport));
 }
 Target& target(std::uint64_t key){auto it=targets.find(key);if(it==targets.end())throw Failure{E_INVALIDARG};return *it->second;}
};
template<class F> HRESULT guarded(F work){try{work();return S_OK;}catch(Failure error){return error.result;}catch(...){return E_FAIL;}}
struct NativeParameters {UINT width,height,format,count,multisample,quality,swapEffect,windowed,autoDepth,depthFormat,flags,refresh,interval;};
static_assert(sizeof(NativeParameters)==52,"Native presentation parameter words");
void initialize(Context& context,const NativeParameters* native=nullptr,int requestedDevice=0,int requestedVertex=0){
 initializationStage=1;
 context.window=CreateWindowExW(0,L"STATIC",L"Owned prepared target raster",WS_OVERLAPPED,0,0,32,32,nullptr,nullptr,GetModuleHandleW(nullptr),nullptr);
 if(!context.window)throw Failure{HRESULT_FROM_WIN32(GetLastError())};
 initializationStage=2;context.api.p=RASTER_DIRECT3D();if(!context.api.p)throw Failure{E_FAIL};
 D3DPRESENT_PARAMETERS parameters{};parameters.Windowed=TRUE;parameters.SwapEffect=D3DSWAPEFFECT_DISCARD;
 parameters.hDeviceWindow=context.window;parameters.BackBufferWidth=32;parameters.BackBufferHeight=32;
 parameters.BackBufferFormat=D3DFMT_UNKNOWN;parameters.PresentationInterval=D3DPRESENT_INTERVAL_IMMEDIATE;
 if(native){
  // Owned hidden window only. Fullscreen/window migration is a separate owner.
  if(native->windowed!=1||!native->width||!native->height||native->count!=1||native->multisample||native->quality||native->swapEffect!=3||native->autoDepth!=1||native->depthFormat!=80||native->flags!=1||native->refresh)throw Failure{E_INVALIDARG};
  parameters.BackBufferWidth=native->width;parameters.BackBufferHeight=native->height;parameters.BackBufferFormat=static_cast<D3DFORMAT>(native->format);
  parameters.BackBufferCount=native->count;parameters.SwapEffect=static_cast<D3DSWAPEFFECT>(native->swapEffect);
  parameters.EnableAutoDepthStencil=TRUE;parameters.AutoDepthStencilFormat=D3DFMT_D16;parameters.Flags=native->flags;parameters.PresentationInterval=native->interval;
 }
 initializationStage=3;HRESULT created=D3DERR_NOTAVAILABLE;
 // Native00477C20/00476E80 auto order: hardware, mixed, software. This
 // private host preserves its managed caller's FPU; explicit24 owns math.
 if(native){
  //476E80: native vertex1=HW,2=SW,other=MIXED; auto477C20 tries
  //HAL then REF, each HW then SW then MIXED. FPU_PRESERVE protects managed
  //caller; recovered PC24 arithmetic remains explicit in its numeric owner.
  const int firstDevice=requestedDevice?requestedDevice:1,lastDevice=requestedDevice?requestedDevice:2;
  for(int type=firstDevice;type<=lastDevice;++type){
   const int firstVertex=requestedVertex?requestedVertex:1,lastVertex=requestedVertex?requestedVertex:3;
   for(int vertex=firstVertex;vertex<=lastVertex;++vertex){
    const DWORD mode=vertex==1?D3DCREATE_HARDWARE_VERTEXPROCESSING:vertex==2?D3DCREATE_SOFTWARE_VERTEXPROCESSING:D3DCREATE_MIXED_VERTEXPROCESSING;
    context.creationFlags=mode|D3DCREATE_MULTITHREADED|D3DCREATE_FPU_PRESERVE;
    auto attempt=parameters;created=RASTER_DEVICE(type==1?D3DDEVTYPE_HAL:D3DDEVTYPE_REF,&attempt);
    if(created==S_OK)break;
    if(context.device.p){context.device.p->Release();context.device.p=nullptr;}
   }
   if(created==S_OK)break;
  }
 }else{
  for(DWORD mode:{D3DCREATE_HARDWARE_VERTEXPROCESSING,D3DCREATE_MIXED_VERTEXPROCESSING,D3DCREATE_SOFTWARE_VERTEXPROCESSING}){
   context.creationFlags=mode|D3DCREATE_MULTITHREADED|D3DCREATE_FPU_PRESERVE;
   created=RASTER_DEVICE(D3DDEVTYPE_HAL,&parameters);
   if(SUCCEEDED(created))break;
   if(context.device.p){context.device.p->Release();context.device.p=nullptr;}
  }
 }
 check(created);
 if(native){check(context.device.p->GetDepthStencilSurface(context.nativeDepth.put()));D3DSURFACE_DESC depth{};check(context.nativeDepth.p->GetDesc(&depth));context.depthWidth=depth.Width;context.depthHeight=depth.Height;}
 initializationStage=4;auto* device=context.device.p;check(device->GetDeviceCaps(&context.caps));
 initializationStage=5;
 for(auto pair:{std::pair<D3DRENDERSTATETYPE,DWORD>{D3DRS_ZENABLE,FALSE},{D3DRS_LIGHTING,FALSE},
  {D3DRS_CULLMODE,D3DCULL_NONE},{D3DRS_ALPHATESTENABLE,FALSE},{D3DRS_ALPHABLENDENABLE,TRUE},
  {D3DRS_SRCBLEND,D3DBLEND_SRCALPHA},{D3DRS_DESTBLEND,D3DBLEND_INVSRCALPHA},
  {D3DRS_SEPARATEALPHABLENDENABLE,FALSE},{D3DRS_SRGBWRITEENABLE,FALSE}})check(device->SetRenderState(pair.first,pair.second));
 initializationStage=6;
 for(auto pair:{std::pair<D3DTEXTURESTAGESTATETYPE,DWORD>{D3DTSS_COLOROP,D3DTOP_MODULATE},
  {D3DTSS_COLORARG1,D3DTA_TEXTURE},{D3DTSS_COLORARG2,D3DTA_DIFFUSE},
  {D3DTSS_ALPHAOP,D3DTOP_MODULATE},{D3DTSS_ALPHAARG1,D3DTA_TEXTURE},{D3DTSS_ALPHAARG2,D3DTA_DIFFUSE}})
  check(device->SetTextureStageState(0,pair.first,pair.second));
 check(device->SetTextureStageState(1,D3DTSS_COLOROP,D3DTOP_DISABLE));
 initializationStage=7;
 for(auto pair:{std::pair<D3DSAMPLERSTATETYPE,DWORD>{D3DSAMP_ADDRESSU,D3DTADDRESS_CLAMP},{D3DSAMP_ADDRESSV,D3DTADDRESS_CLAMP},
  {D3DSAMP_MINFILTER,D3DTEXF_LINEAR},{D3DSAMP_MAGFILTER,D3DTEXF_LINEAR},{D3DSAMP_MIPFILTER,D3DTEXF_NONE},{D3DSAMP_SRGBTEXTURE,FALSE}})
  check(device->SetSamplerState(0,pair.first,pair.second));
 initializationStage=8;check(device->SetFVF(D3DFVF_XYZRHW|D3DFVF_DIFFUSE|D3DFVF_TEX1));initializationStage=9;
}
}
#define API extern "C" __declspec(dllexport)
API int sys4_target_raster_abi(){return 2;}
API int sys4_target_sprite_vertices_abi(){return 2;}
API int sys4_target_source_write_abi(){return 1;}
API int sys4_target_source_zero_rows_abi(){return 1;}
API int sys4_target_source_copy_abi(){return 1;}
API int sys4_target_source_rect_copy_abi(){return 1;}
API int sys4_target_movie_rgb24_copy_abi(){return 1;}
API int sys4_target_created_source_abi(){return 1;}
API int sys4_target_source_glyph_abi(){return 1;}
API int sys4_target_initialization_stage(){return initializationStage;}
API int sys4_target_device_flags(Context* context){return context?static_cast<int>(context->creationFlags):0;}
API int sys4_target_native_device_profile_abi(){return 1;}
API int sys4_target_backbuffer_abi(){return 1;}
API HRESULT sys4_target_prepare_backbuffer(Context* c,std::uint64_t key,UINT* width,UINT* height,UINT* format){
 if(!c||!width||!height||!format)return E_POINTER;
 return guarded([&](){
  if(c->targets.count(key)||c->sources.count(key))throw Failure{E_INVALIDARG};
  auto target=std::make_unique<Target>();
  check(c->device.p->GetBackBuffer(0,0,D3DBACKBUFFER_TYPE_MONO,target->surface.put()));
  D3DSURFACE_DESC desc{};check(target->surface.p->GetDesc(&desc));
  if(desc.MultiSampleType!=D3DMULTISAMPLE_NONE||(desc.Format!=D3DFMT_A8R8G8B8&&desc.Format!=D3DFMT_X8R8G8B8))throw Failure{E_NOTIMPL};
  target->width=desc.Width;target->height=desc.Height;target->format=desc.Format;target->backbuffer=true;
  check(c->device.p->CreateOffscreenPlainSurface(desc.Width,desc.Height,desc.Format,D3DPOOL_SYSTEMMEM,target->readback.put(),nullptr));
  *width=desc.Width;*height=desc.Height;*format=static_cast<UINT>(desc.Format);c->targets.emplace(key,std::move(target));
 });
}
API HRESULT sys4_target_present_default(Context* c){return c?RASTER_PRESENT(c->device.p):E_POINTER;}
// 537: host warm-up outside frames. Moves each managed-pool source texture into video memory now (IDirect3DResource9::PreLoad), instead of at its first
// draw inside a frame. No pixels, draw state, selection or native-visible owner changes; render-target sources are DEFAULT pool (PreLoad has no effect).
API HRESULT sys4_target_preload_sources(Context* c,int* count){if(!c||!count)return E_POINTER;return guarded([&](){int n=0;for(auto& s:c->sources)for(auto& child:s.second->children)if(child->texture.p){child->texture.p->PreLoad();n++;}*count=n;});}
//477C20: adapter0/device454/adapter-format41C/usage0/TEXTURE3/X8R8G8B8(22).
// Caller supplies captured41C; negative capability HRESULT means464=0,
// not initialization failure. Device/caps queries remain setup work only.
API HRESULT sys4_target_native_device_profile(Context* c,UINT adapterFormat,UINT* shaderVersion,UINT* deviceType,HRESULT* opaqueResult){
 if(!c||!shaderVersion||!deviceType||!opaqueResult)return E_POINTER;
 return guarded([&](){
  D3DDEVICE_CREATION_PARAMETERS creation{};check(c->device.p->GetCreationParameters(&creation));
  D3DCAPS9 caps{};check(c->device.p->GetDeviceCaps(&caps));
  *shaderVersion=caps.PixelShaderVersion;*deviceType=static_cast<UINT>(creation.DeviceType);
  *opaqueResult=c->api.p->CheckDeviceFormat(0,creation.DeviceType,static_cast<D3DFORMAT>(adapterFormat),0,D3DRTYPE_TEXTURE,D3DFMT_X8R8G8B8);
 });
}
API HRESULT sys4_target_device_display_format(Context* c,UINT* format){
 if(!c||!format)return E_POINTER;
 return guarded([&](){D3DDISPLAYMODE mode{};check(c->device.p->GetDisplayMode(0,&mode));*format=static_cast<UINT>(mode.Format);});
}
API HRESULT sys4_target_create(Context** output){if(!output)return E_POINTER;*output=nullptr;return guarded([&](){auto context=std::make_unique<Context>();initialize(*context);*output=context.release();});}
API int sys4_target_native_parameters_abi(){return 1;}
API HRESULT sys4_target_adapter_display(Context* context,UINT* width,UINT* height,UINT* format){if(!context||!width||!height||!format)return E_POINTER;return guarded([&](){D3DDISPLAYMODE mode{};check(context->api.p->GetAdapterDisplayMode(0,&mode));*width=mode.Width;*height=mode.Height;*format=static_cast<UINT>(mode.Format);});}
API HRESULT sys4_target_create_native(const NativeParameters* parameters,int device,int vertex,Context** output){if(!output||!parameters)return E_POINTER;*output=nullptr;if(device<0||device>2||vertex<0||vertex>3)return E_INVALIDARG;return guarded([&](){auto context=std::make_unique<Context>();initialize(*context,parameters,device,vertex);*output=context.release();});}
API HRESULT sys4_target_native_parameters(Context* context,NativeParameters* output){if(!context||!output)return E_POINTER;return guarded([&](){Com<IDirect3DSwapChain9> chain;check(context->device.p->GetSwapChain(0,chain.put()));D3DPRESENT_PARAMETERS p{};check(chain.p->GetPresentParameters(&p));*output={p.BackBufferWidth,p.BackBufferHeight,static_cast<UINT>(p.BackBufferFormat),p.BackBufferCount,static_cast<UINT>(p.MultiSampleType),p.MultiSampleQuality,static_cast<UINT>(p.SwapEffect),static_cast<UINT>(p.Windowed),static_cast<UINT>(p.EnableAutoDepthStencil),static_cast<UINT>(p.AutoDepthStencilFormat),p.Flags,p.FullScreen_RefreshRateInHz,p.PresentationInterval};});}
API void sys4_target_destroy(Context* context){delete context;}
API HRESULT sys4_target_sprite_restore(Context* c){
 if(!c)return E_POINTER;
 return guarded([&](){if(c->spritePending){c->spritePending=false;check(c->spriteState.p->Apply());}});
}
API HRESULT sys4_target_read_timing(Context* c,long long* gpu,long long* copy){
 if(!c||!gpu||!copy)return E_POINTER;*gpu=c->readGpu.QuadPart;*copy=c->readCopy.QuadPart;return S_OK;
}
// Optional prepared Fade host. Installed D3DX24 interface slots follow reviewed
// method contracts; never original embedded compiler/vtable equivalence.
HRESULT prepareEffect(Context* c,std::uint64_t key,const void* bytes,int length,bool auxiliary){
 if(!c||!bytes||length<=0)return E_INVALIDARG;
 return guarded([&](){
  if(!c->effectRuntime){c->effectRuntime=LoadLibraryExW(L"d3dx9_24.dll",nullptr,LOAD_LIBRARY_SEARCH_SYSTEM32);if(!c->effectRuntime)throw Failure{HRESULT_FROM_WIN32(GetLastError())};}
  auto create=reinterpret_cast<CreateEffect>(GetProcAddress(c->effectRuntime,"D3DXCreateEffect"));if(!create)throw Failure{E_NOINTERFACE};
  auto effect=std::make_unique<Effect>();Com<IUnknown> errors;
  check(create(c->device.p,bytes,static_cast<UINT>(length),nullptr,nullptr,0,nullptr,effect->object.put(),errors.put()));
  if(auxiliary){
   check(effectMethod<EffectHandle>(effect->object.p,58)(effect->object.p,"SlideBlur"));
   check(effectMethod<EffectHandle>(effect->object.p,58)(effect->object.p,"ZoomBlur"));
  }else check(effectMethod<EffectHandle>(effect->object.p,58)(effect->object.p,"Fade"));
  c->effects[key]=std::move(effect);
 });
}
API HRESULT sys4_target_prepare_fade(Context* c,std::uint64_t key,const void* bytes,int length){return prepareEffect(c,key,bytes,length,false);}
API HRESULT sys4_target_prepare_auxiliary(Context* c,std::uint64_t key,const void* bytes,int length){return prepareEffect(c,key,bytes,length,true);}
API HRESULT sys4_target_select(Context* c,std::uint64_t key){if(!c)return E_POINTER;return guarded([&](){c->select(c->target(key));});}
API HRESULT sys4_target_fade(Context* c,std::uint64_t destination,std::uint64_t first,std::uint64_t second,std::uint64_t effectKey,float progress){
 if(!c||destination==first||destination==second||first==second)return E_INVALIDARG;
 return guarded([&](){
  auto& a=c->target(first);auto& b=c->target(second);auto& out=c->target(destination);
  auto found=c->effects.find(effectKey);if(found==c->effects.end()||!c->scene.active||a.width!=b.width||a.height!=b.height||!a.texture.p||!b.texture.p)throw Failure{E_INVALIDARG};
  auto* device=c->device.p;auto* effect=found->second->object.p;
  c->select(out);
  check(effectMethod<EffectHandle>(effect,58)(effect,"Fade"));
  check(effectMethod<EffectFloat>(effect,30)(effect,"Alpha",progress));
  check(effectMethod<EffectTexture>(effect,52)(effect,"Tex0",a.texture.p));
  check(effectMethod<EffectTexture>(effect,52)(effect,"Tex1",b.texture.p));
  UINT passes=0;check(effectMethod<EffectBegin>(effect,63)(effect,&passes,0));
  HRESULT work=S_OK;bool inPass=false;
  try{
   if(passes!=1)throw Failure{E_FAIL};
   for(UINT pass=0;pass<passes;pass++){
    check(effectMethod<EffectPass>(effect,64)(effect,pass));inPass=true;
    check(effectMethod<EffectCall>(effect,65)(effect));
    const float right=static_cast<float>(static_cast<double>(a.width)-0.5),bottom=static_cast<float>(static_cast<double>(a.height)-0.5);
    const FadeVertex vertices[]={{-.5f,-.5f,0,1,0xffffffff,0,0,0,0},{right,-.5f,0,1,0xffffffff,1,0,1,0},
     {-.5f,bottom,0,1,0xffffffff,0,1,0,1},{right,bottom,0,1,0xffffffff,1,1,1,1}};
    check(device->SetFVF(0x244));check(device->SetRenderState(D3DRS_ZENABLE,FALSE));check(device->SetRenderState(D3DRS_ZWRITEENABLE,FALSE));
    HRESULT draw=device->DrawPrimitiveUP(D3DPT_TRIANGLESTRIP,2,vertices,sizeof(FadeVertex));
    check(device->SetRenderState(D3DRS_ZENABLE,TRUE));check(device->SetRenderState(D3DRS_ZWRITEENABLE,TRUE));check(draw);
    check(effectMethod<EffectCall>(effect,66)(effect));inPass=false;
   }
  }catch(Failure error){work=error.result;}
  if(inPass)effectMethod<EffectCall>(effect,66)(effect);
  const HRESULT ended=effectMethod<EffectCall>(effect,67)(effect);check(work);check(ended);
 });
}
// Native type3 queue shader branch (00489314..0048944D): technique ZoomBlur (mode1:CenterU/CenterV/Length) or SlideBlur
// (mode0:Angle/Width/Height/Length) of the prepared auxiliary effect, Tex0 = source, full destination quad (481FF0),
// Begin(0) and the native loop over every returned pass with BeginPass/CommitChanges/EndPass. The effect declares no blend
// state, so ambient device state is left as current apart from the native ZENABLE/ZWRITEENABLE false->true toggles.
API int sys4_target_blur_abi(){return 1;}
static HRESULT blur(Context* c,std::uint64_t destination,std::uint64_t source,std::uint64_t effectKey,const char* technique,const char* const* names,const float* values,int count){
 if(!c||destination==source)return E_INVALIDARG;
 return guarded([&](){
  auto& in=c->target(source);auto& out=c->target(destination);
  auto found=c->effects.find(effectKey);if(found==c->effects.end()||!c->scene.active||!in.texture.p)throw Failure{E_INVALIDARG};
  auto* device=c->device.p;auto* effect=found->second->object.p;
  c->select(out);
  check(effectMethod<EffectHandle>(effect,58)(effect,technique));
  for(int i=0;i<count;i++)check(effectMethod<EffectFloat>(effect,30)(effect,names[i],values[i]));
  check(effectMethod<EffectTexture>(effect,52)(effect,"Tex0",in.texture.p));
  UINT passes=0;check(effectMethod<EffectBegin>(effect,63)(effect,&passes,0));
  HRESULT work=S_OK;bool inPass=false;
  try{
   for(UINT pass=0;pass<passes;pass++){
    check(effectMethod<EffectPass>(effect,64)(effect,pass));inPass=true;
    check(effectMethod<EffectCall>(effect,65)(effect));
    const float right=static_cast<float>(static_cast<double>(out.width)-0.5),bottom=static_cast<float>(static_cast<double>(out.height)-0.5);
    const FadeVertex vertices[]={{-.5f,-.5f,0,1,0xffffffff,0,0,0,0},{right,-.5f,0,1,0xffffffff,1,0,1,0},
     {-.5f,bottom,0,1,0xffffffff,0,1,0,1},{right,bottom,0,1,0xffffffff,1,1,1,1}};
    check(device->SetFVF(0x244));check(device->SetRenderState(D3DRS_ZENABLE,FALSE));check(device->SetRenderState(D3DRS_ZWRITEENABLE,FALSE));
    HRESULT draw=device->DrawPrimitiveUP(D3DPT_TRIANGLESTRIP,2,vertices,sizeof(FadeVertex));
    check(device->SetRenderState(D3DRS_ZENABLE,TRUE));check(device->SetRenderState(D3DRS_ZWRITEENABLE,TRUE));check(draw);
    check(effectMethod<EffectCall>(effect,66)(effect));inPass=false;
   }
  }catch(Failure error){work=error.result;}
  if(inPass)effectMethod<EffectCall>(effect,66)(effect);
  const HRESULT ended=effectMethod<EffectCall>(effect,67)(effect);check(work);check(ended);
 });
}
API HRESULT sys4_target_zoom_blur(Context* c,std::uint64_t destination,std::uint64_t source,std::uint64_t effectKey,float centerU,float centerV,float length){
 static const char* const names[]={"CenterU","CenterV","Length"};const float values[]={centerU,centerV,length};
 return blur(c,destination,source,effectKey,"ZoomBlur",names,values,3);
}
API HRESULT sys4_target_slide_blur(Context* c,std::uint64_t destination,std::uint64_t source,std::uint64_t effectKey,float angle,float width,float height,float length){
 static const char* const names[]={"Angle","Width","Height","Length"};const float values[]={angle,width,height,length};
 return blur(c,destination,source,effectKey,"SlideBlur",names,values,4);
}
API HRESULT sys4_target_fade_state(Context* c,std::uint32_t* flags){
 if(!c||!flags)return E_POINTER;
 return guarded([&](){
  DWORD z=0,write=0,mip0=0,mip1=0;Com<IDirect3DPixelShader9> shader;
  check(c->device.p->GetRenderState(D3DRS_ZENABLE,&z));check(c->device.p->GetRenderState(D3DRS_ZWRITEENABLE,&write));
  check(c->device.p->GetPixelShader(shader.put()));check(c->device.p->GetSamplerState(0,D3DSAMP_MIPFILTER,&mip0));check(c->device.p->GetSamplerState(1,D3DSAMP_MIPFILTER,&mip1));
  *flags=(z==TRUE?1:0)|(write==TRUE?2:0)|(!shader.p?4:0)|(mip0==D3DTEXF_NONE?8:0)|(mip1==D3DTEXF_NONE?16:0)|(c->scene.active?32:0)|(c->scene.nesting==0?64:0);
 });
}
API HRESULT sys4_target_begin(Context* c){if(!c)return E_POINTER;HRESULT result=S_OK;
 return c->scene.begin([&](){result=c->device.p->BeginScene();return result;})?S_OK:result;}
API HRESULT sys4_target_end(Context* c){if(!c)return E_POINTER;
 return c->scene.end([&](){return c->device.p->EndScene();})?S_OK:S_FALSE;}
API HRESULT sys4_target_prepare_source(Context* c,std::uint64_t key,int width,int height,int edge,const std::uint8_t* rgba,int length){
 if(!c||!rgba||width<=0||height<=0||edge<0||std::uint64_t(width)*height*4!=length)return E_INVALIDARG;
 return guarded([&](){
  auto previous=c->sources.find(key);if(previous!=c->sources.end()&&previous->second->writeLocked)throw Failure{D3DERR_INVALIDCALL};
  auto source=std::make_unique<Source>();const int columns=edge?1+(width-1)/edge:1,rows=edge?1+(height-1)/edge:1;
  source->logicalWidth=width;source->logicalHeight=height;source->division=edge;
  for(int row=0;row<rows;row++)for(int column=0;column<columns;column++){
   const int x=edge?column*edge:0,y=edge?row*edge:0,w=edge?std::min(edge,width-x):width,h=edge?std::min(edge,height-y):height;
   const auto physical=target_raster::source_dimensions(w,h,c->caps);
   // Padded native upload semantics remain unreviewed. Fail before adopting an approximation.
   if(physical.width!=w||physical.height!=h)throw Failure{D3DERR_NOTAVAILABLE};
   auto child=std::make_unique<Child>();
   check(c->device.p->CreateTexture(w,h,1,RASTER_SOURCE_USAGE,D3DFMT_A8R8G8B8,RASTER_SOURCE_POOL,child->texture.put(),nullptr));
   D3DSURFACE_DESC desc{};check(child->texture.p->GetLevelDesc(0,&desc));child->width=desc.Width;child->height=desc.Height;
   if(desc.Width!=w||desc.Height!=h)throw Failure{D3DERR_NOTAVAILABLE};
   D3DLOCKED_RECT locked{};check(child->texture.p->LockRect(0,&locked,nullptr,0));
   for(int cy=0;cy<h;cy++)for(int cx=0;cx<w;cx++){
    const auto* p=rgba+(std::uint64_t(y+cy)*width+x+cx)*4;
    reinterpret_cast<DWORD*>(static_cast<std::uint8_t*>(locked.pBits)+cy*locked.Pitch)[cx]=(DWORD(p[3])<<24)|(DWORD(p[0])<<16)|(DWORD(p[1])<<8)|p[2];
   }
   check(child->texture.p->UnlockRect(0));source->children.push_back(std::move(child));
  }
  if(!edge)source->copyScratch.resize(std::size_t(width)*height*4);
  c->sources[key]=std::move(source);
 });
}
// Optional private ordinary-source transport. Reuses the existing level0
// texture; native source-table/text/movie ownership is managed separately.
Source& ordinarySource(Context* c,std::uint64_t key){
 auto found=c->sources.find(key);
 if(found==c->sources.end()||found->second->children.size()!=1)throw Failure{E_INVALIDARG};
 return *found->second;
}
API HRESULT sys4_target_prepare_created_source(Context* c,std::uint64_t key,int width,int height){
 if(!c||width<=0||height<=0)return E_INVALIDARG;
 return guarded([&](){auto old=c->sources.find(key);if(old!=c->sources.end()&&old->second->writeLocked)throw Failure{D3DERR_INVALIDCALL};
  const auto physical=target_raster::source_dimensions(width,height,c->caps);
  if(physical.width!=width||physical.height!=height)throw Failure{D3DERR_NOTAVAILABLE};
  auto source=std::make_unique<Source>();auto child=std::make_unique<Child>();
  check(c->device.p->CreateTexture(width,height,1,RASTER_SOURCE_USAGE,D3DFMT_A8R8G8B8,RASTER_SOURCE_POOL,child->texture.put(),nullptr));
  D3DSURFACE_DESC desc{};check(child->texture.p->GetLevelDesc(0,&desc));
  if(desc.Width!=width||desc.Height!=height)throw Failure{D3DERR_NOTAVAILABLE};child->width=desc.Width;child->height=desc.Height;
  RASTER_CREATED_CONTENT(child->texture.p,height)
  source->copyScratch.resize(std::size_t(width)*height*4);
  source->children.push_back(std::move(child));c->sources[key]=std::move(source); //No LockRect, clear or upload.
 });
}
API HRESULT sys4_target_lock_source(Context* c,std::uint64_t key,int* pitch){
 if(!c||!pitch)return E_POINTER;
 return guarded([&](){auto& source=ordinarySource(c,key);if(source.writeLocked)throw Failure{D3DERR_INVALIDCALL};
  check(source.children[0]->texture.p->LockRect(0,&source.writeRect,nullptr,0));source.writeLocked=true;*pitch=source.writeRect.Pitch;
 });
}
API HRESULT sys4_target_write_source_rgba(Context* c,std::uint64_t key,int x,int y,int width,int height,const std::uint8_t* rgba,int length){
 if(!c||!rgba||width<0||height<0||std::uint64_t(width)*height*4!=length)return E_INVALIDARG;
 return guarded([&](){auto& source=ordinarySource(c,key);const auto& child=*source.children[0];
  if(!source.writeLocked||x<0||y<0||std::uint64_t(x)+width>child.width||std::uint64_t(y)+height>child.height)throw Failure{D3DERR_INVALIDCALL};
  for(int row=0;row<height;row++)for(int column=0;column<width;column++){
   const auto* p=rgba+(std::uint64_t(row)*width+column)*4;
   auto* line=reinterpret_cast<DWORD*>(static_cast<std::uint8_t*>(source.writeRect.pBits)+(y+row)*source.writeRect.Pitch);
   line[x+column]=(DWORD(p[3])<<24)|(DWORD(p[0])<<16)|(DWORD(p[1])<<8)|p[2];
  }
 });
}
//454A80 clears the entire locked pitch*physicalHeight, including row padding.
//Caller already owns nativeB610 and the exact private ordinary source epoch.
API HRESULT sys4_target_zero_source_rows(Context* c,std::uint64_t key,int height){
 if(!c||height<=0)return E_INVALIDARG;
 return guarded([&](){auto& source=ordinarySource(c,key);const auto& child=*source.children[0];
  if(!source.writeLocked||height!=int(child.height)||source.writeRect.Pitch<=0||
     std::uint64_t(source.writeRect.Pitch)<std::uint64_t(child.width)*4)throw Failure{D3DERR_INVALIDCALL};
  std::memset(source.writeRect.pBits,0,std::size_t(source.writeRect.Pitch)*height);
 });
}
API HRESULT sys4_target_fill_source(Context* c,std::uint64_t key,int x,int y,int width,int height,std::uint32_t rgb,int alpha){
 if(!c||width<0||height<0)return E_INVALIDARG;
 return guarded([&](){auto& source=ordinarySource(c,key);const auto& child=*source.children[0];
  if(!source.writeLocked||x<0||y<0||std::uint64_t(x)+width>child.width||std::uint64_t(y)+height>child.height)throw Failure{D3DERR_INVALIDCALL};
  for(int row=0;row<height;row++){
   auto* line=reinterpret_cast<DWORD*>(static_cast<std::uint8_t*>(source.writeRect.pBits)+(y+row)*source.writeRect.Pitch);
   for(int column=0;column<width;column++)line[x+column]=(rgb&0xffffffu)|(alpha<0?(line[x+column]&0xff000000u):(std::uint32_t(alpha)<<24));
  }
 });
}
//Normalized top-down RGB24 samples.68230 retains source/destination coordinates,
//ignores normalized input alpha and writes opaque ARGB within the supplied intersection.
API HRESULT sys4_target_copy_movie_rgb24(Context* c,std::uint64_t key,const std::uint8_t* rgba,int length,int width,int height,int left,int top,int right,int bottom){
 if(!c||!rgba||width<=0||height<=0||std::uint64_t(width)*height*4!=std::uint64_t(length))return E_INVALIDARG;
 return guarded([&](){auto& source=ordinarySource(c,key);const auto& child=*source.children[0];
  if(!source.writeLocked||left<0||top<0||right<left||bottom<top||right>width||bottom>height||std::uint64_t(right)>child.width||std::uint64_t(bottom)>child.height)throw Failure{D3DERR_INVALIDCALL};
  for(int y=top;y<bottom;y++){
   auto* destination=reinterpret_cast<DWORD*>(static_cast<std::uint8_t*>(source.writeRect.pBits)+y*source.writeRect.Pitch);
   const auto* input=rgba+std::size_t(y)*width*4;
   for(int x=left;x<right;x++)destination[x]=0xff000000u|(DWORD(input[x*4])<<16)|(DWORD(input[x*4+1])<<8)|input[x*4+2];
  }
 });
}
API HRESULT sys4_target_unlock_source(Context* c,std::uint64_t key){
 if(!c)return E_POINTER;
 return guarded([&](){auto& source=ordinarySource(c,key);if(!source.writeLocked)throw Failure{D3DERR_INVALIDCALL};
  check(source.children[0]->texture.p->UnlockRect(0));source.writeLocked=false;source.writeRect={};
 });
}
struct GlyphPacket{int format,stride,width,height,originX,originY,x,baselineY,left,top,right,bottom;};
static_assert(sizeof(GlyphPacket)==48,"Prepared native glyph metric/bounds packet");
API HRESULT sys4_target_source_glyph(Context* c,std::uint64_t key,const GlyphPacket* p,const std::uint8_t* bitmap,int length,std::uint32_t color,int* written){
 if(!c||!p||!bitmap||!written)return E_POINTER;*written=0;
 return guarded([&](){auto& source=ordinarySource(c,key);const auto& child=*source.children[0];
  if(!source.writeLocked||p->width<0||p->height<0||p->stride<0||std::uint64_t(p->stride)*p->height>length||
     (p->format!=1&&p->format!=5&&p->format!=6)||p->left<0||p->top<0||p->right>int(child.width)||p->bottom>int(child.height)||
     std::uint64_t(p->stride)<(p->format==1?(std::uint64_t(p->width)+7)/8:std::uint64_t(p->width)))throw Failure{E_INVALIDARG};
  if(p->format!=1)for(int row=0;row<p->height;row++)for(int col=0;col<p->width;col++)
   if(bitmap[row*p->stride+col]>(p->format==6?64:16))throw Failure{E_INVALIDARG};
  for(int row=0;row<p->height;row++)for(int col=0;col<p->width;col++){
   const unsigned coverage=p->format==1?((bitmap[row*p->stride+col/8]>>(7-col%8))&1)*255:unsigned(bitmap[row*p->stride+col])*255/(p->format==6?65:17);
   if(!coverage)continue;
   const auto x=std::int32_t(std::uint32_t(p->x)+std::uint32_t(p->originX)+std::uint32_t(col));
   const auto y=std::int32_t(std::uint32_t(p->baselineY)-std::uint32_t(p->originY)+std::uint32_t(row));
   if(x<p->left||x>=p->right||y<p->top||y>=p->bottom)continue;
   auto* line=reinterpret_cast<DWORD*>(static_cast<std::uint8_t*>(source.writeRect.pBits)+y*source.writeRect.Pitch);auto& destination=line[x];
   const unsigned oldAlpha=destination>>24;DWORD output=std::max(oldAlpha,coverage)<<24;
   for(unsigned shift=0;shift<24;shift+=8){
    unsigned channel=(color>>shift)&255;const unsigned targetShift=16-shift;
    if(coverage!=255&&oldAlpha)channel=(((destination>>targetShift)&255)*(255-coverage)+channel*coverage)/255;
    output|=channel<<targetShift;
   }
   destination=output;*written=1;
  }
 });
}
// Numeric byte verification; no image presentation or resource allocation.
API HRESULT sys4_target_read(Context* c,std::uint64_t key,std::uint8_t* rgba,int length);
API HRESULT sys4_target_read_source(Context* c,std::uint64_t key,std::uint8_t* rgba,int length){
 if(!c||!rgba)return E_POINTER;
 auto found=c->sources.find(key);
 if(found!=c->sources.end()&&found->second->renderTarget)return sys4_target_read(c,key,rgba,length);
 return guarded([&](){
  if(found==c->sources.end()||found->second->children.empty())throw Failure{E_INVALIDARG};
  auto& source=*found->second;
  const int width=source.logicalWidth?source.logicalWidth:int(source.children[0]->width);
  const int height=source.logicalHeight?source.logicalHeight:int(source.children[0]->height);
  const int edge=source.division,columns=edge?1+(width-1)/edge:1,rows=edge?1+(height-1)/edge:1;
  if(source.writeLocked||std::uint64_t(width)*height*4!=length||std::uint64_t(columns)*rows!=source.children.size())throw Failure{E_INVALIDARG};
  // Validate the entire retained grid before locking any texture.
  for(int row=0;row<rows;row++)for(int column=0;column<columns;column++){
   const auto& child=*source.children[row*columns+column];
   if(child.width!=UINT(edge?std::min(edge,width-column*edge):width)||child.height!=UINT(edge?std::min(edge,height-row*edge):height))throw Failure{E_INVALIDARG};
  }
  for(int row=0;row<rows;row++)for(int column=0;column<columns;column++){
   const auto& child=*source.children[row*columns+column];
   const int left=edge?column*edge:0,top=edge?row*edge:0;
   D3DLOCKED_RECT locked{};check(child.texture.p->LockRect(0,&locked,nullptr,D3DLOCK_READONLY));
   for(UINT y=0;y<child.height;y++)for(UINT x=0;x<child.width;x++){
    const DWORD pixel=reinterpret_cast<DWORD*>(static_cast<std::uint8_t*>(locked.pBits)+y*locked.Pitch)[x];
    auto* p=rgba+(std::uint64_t(top+y)*width+left+x)*4;p[0]=pixel>>16;p[1]=pixel>>8;p[2]=pixel;p[3]=pixel>>24;
   }
   check(child.texture.p->UnlockRect(0));
  }
 });
}
API HRESULT sys4_target_copy_source(Context* c,std::uint64_t destination,std::uint64_t input){
 if(!c||destination==input)return E_INVALIDARG;
 return guarded([&](){auto& source=ordinarySource(c,input);auto& output=ordinarySource(c,destination);
  const auto& a=*source.children[0];const auto& b=*output.children[0];
  if(source.writeLocked||output.writeLocked||a.width!=b.width||a.height!=b.height)throw Failure{D3DERR_INVALIDCALL};
  D3DLOCKED_RECT read{},write{};check(a.texture.p->LockRect(0,&read,nullptr,D3DLOCK_READONLY));
  const HRESULT locked=b.texture.p->LockRect(0,&write,nullptr,0);
  if(FAILED(locked)){a.texture.p->UnlockRect(0);throw Failure{locked};}
  for(UINT row=0;row<a.height;row++)std::memcpy(static_cast<std::uint8_t*>(write.pBits)+row*write.Pitch,static_cast<std::uint8_t*>(read.pBits)+row*read.Pitch,std::size_t(a.width)*4);
  const HRESULT outputEnded=b.texture.p->UnlockRect(0);const HRESULT inputEnded=a.texture.p->UnlockRect(0);check(outputEnded);check(inputEnded);
 });
}
namespace {
struct SourceCopyRectangle {int left,top,right,bottom;};
void requireSourceCopyRectangle(const SourceCopyRectangle& r,const Child& texture){
 if(r.left<0||r.top<0||r.right<=r.left||r.bottom<=r.top||std::uint64_t(r.right)>texture.width||std::uint64_t(r.bottom)>texture.height)throw Failure{D3DERR_INVALIDCALL};
}
}
//Bounded47E670 ordinary A8R8G8B8/managed/equal extent path.4975D8 copies raw bytes;
//490E9A requests a source snapshot for aliases. All scratch storage is prepared.
API HRESULT sys4_target_copy_source_rect(Context* c,std::uint64_t destination,std::uint64_t input,const SourceCopyRectangle* from,const SourceCopyRectangle* to){
 if(!c||!from||!to)return E_POINTER;
 return guarded([&](){auto& source=ordinarySource(c,input);auto& output=ordinarySource(c,destination);
  auto& a=*source.children[0];auto& b=*output.children[0];requireSourceCopyRectangle(*from,a);requireSourceCopyRectangle(*to,b);
  if(source.writeLocked||output.writeLocked||from->right-from->left!=to->right-to->left||from->bottom-from->top!=to->bottom-to->top)throw Failure{D3DERR_INVALIDCALL};
  const auto width=std::size_t(from->right-from->left)*4;const auto height=from->bottom-from->top;
  D3DLOCKED_RECT read{},write{};check(a.texture.p->LockRect(0,&read,nullptr,D3DLOCK_READONLY));
  const std::uint8_t* origin=static_cast<const std::uint8_t*>(read.pBits)+from->top*read.Pitch+from->left*4;
  int pitch=read.Pitch;
  if(destination==input){
   if(source.copyScratch.size()<width*height){a.texture.p->UnlockRect(0);throw Failure{D3DERR_INVALIDCALL};}
   for(int row=0;row<height;row++)std::memcpy(source.copyScratch.data()+row*width,origin+row*pitch,width);
   check(a.texture.p->UnlockRect(0));origin=source.copyScratch.data();pitch=int(width);
  }
  const HRESULT locked=b.texture.p->LockRect(0,&write,nullptr,0);
  if(FAILED(locked)){if(destination!=input)a.texture.p->UnlockRect(0);throw Failure{locked};}
  auto* target=static_cast<std::uint8_t*>(write.pBits)+to->top*write.Pitch+to->left*4;
  for(int row=0;row<height;row++)std::memcpy(target+row*write.Pitch,origin+row*pitch,width);
  const HRESULT ended=b.texture.p->UnlockRect(0);const HRESULT readEnded=destination==input?S_OK:a.texture.p->UnlockRect(0);check(ended);check(readEnded);
 });
}
//Diagnostic only: system DirectX9_24 D3DX oracle, never original executable code.
//Its internal staging allocation is outside active gameplay measurements.
API HRESULT sys4_target_copy_source_rect_reference(Context* c,std::uint64_t destination,std::uint64_t input,const SourceCopyRectangle* from,const SourceCopyRectangle* to){
 if(!c||!from||!to)return E_POINTER;
 return guarded([&](){auto& source=ordinarySource(c,input);auto& output=ordinarySource(c,destination);
  auto& a=*source.children[0];auto& b=*output.children[0];requireSourceCopyRectangle(*from,a);requireSourceCopyRectangle(*to,b);
  if(source.writeLocked||output.writeLocked)throw Failure{D3DERR_INVALIDCALL};
  if(!c->effectRuntime){c->effectRuntime=LoadLibraryExW(L"d3dx9_24.dll",nullptr,LOAD_LIBRARY_SEARCH_SYSTEM32);if(!c->effectRuntime)throw Failure{HRESULT_FROM_WIN32(GetLastError())};}
  using Copy=HRESULT(WINAPI*)(IDirect3DSurface9*,const PALETTEENTRY*,const RECT*,IDirect3DSurface9*,const PALETTEENTRY*,const RECT*,DWORD,D3DCOLOR);
  auto copy=reinterpret_cast<Copy>(GetProcAddress(c->effectRuntime,"D3DXLoadSurfaceFromSurface"));if(!copy)throw Failure{E_NOINTERFACE};
  Com<IDirect3DSurface9> src,dst;check(a.texture.p->GetSurfaceLevel(0,src.put()));check(b.texture.p->GetSurfaceLevel(0,dst.put()));
  const RECT sr{from->left,from->top,from->right,from->bottom},dr{to->left,to->top,to->right,to->bottom};
  check(copy(dst.p,nullptr,&dr,src.p,nullptr,&sr,0xffffffff,0));
 });
}
API HRESULT sys4_target_prepare(Context* c,std::uint64_t key,int width,int height){
 if(!c||width<=0||height<=0)return E_INVALIDARG;
 return guarded([&](){auto target=std::make_unique<Target>();
  const auto physical=target_raster::source_dimensions(width,height,c->caps);
  if(physical.width!=width||physical.height!=height)throw Failure{D3DERR_NOTAVAILABLE};
  check(c->device.p->CreateTexture(width,height,1,D3DUSAGE_RENDERTARGET,D3DFMT_A8R8G8B8,D3DPOOL_DEFAULT,target->texture.put(),nullptr));
  D3DSURFACE_DESC desc{};check(target->texture.p->GetLevelDesc(0,&desc));target->width=desc.Width;target->height=desc.Height;
  if(desc.Width!=width||desc.Height!=height)throw Failure{D3DERR_NOTAVAILABLE};
  check(target->texture.p->GetSurfaceLevel(0,target->surface.put()));
  check(c->device.p->CreateOffscreenPlainSurface(width,height,D3DFMT_A8R8G8B8,D3DPOOL_SYSTEMMEM,target->readback.put(),nullptr));
  c->targets[key]=std::move(target);
 });
}
API int sys4_target_created_render_target_abi(){return 1;}
API HRESULT sys4_target_prepare_native_depth(Context* c,int width,int height){
 if(!c||width<=0||height<=0)return E_INVALIDARG;
 return guarded([&](){if(c->nativeDepth.p)throw Failure{D3DERR_INVALIDCALL};
  check(c->device.p->CreateDepthStencilSurface(width,height,D3DFMT_D16,D3DMULTISAMPLE_NONE,0,FALSE,c->nativeDepth.put(),nullptr));
  check(c->device.p->SetDepthStencilSurface(c->nativeDepth.p));c->depthWidth=width;c->depthHeight=height;
 });
}
API HRESULT sys4_target_prepare_created_render_target(Context* c,std::uint64_t key,int width,int height,int kind,int opaqueCapability){
 if(!c||width<=0||height<=0||(kind!=1&&kind!=2)||(opaqueCapability!=0&&opaqueCapability!=1))return E_INVALIDARG;
 return guarded([&](){if(c->sources.count(key)||c->targets.count(key))throw Failure{D3DERR_INVALIDCALL};
  const auto physical=target_raster::source_dimensions(width,height,c->caps);
  if(physical.width!=width||physical.height!=height)throw Failure{D3DERR_NOTAVAILABLE};
  const auto format=kind==2&&opaqueCapability?D3DFMT_X8R8G8B8:D3DFMT_A8R8G8B8;
  auto target=std::make_unique<Target>();target->format=format;
  check(c->device.p->CreateTexture(width,height,1,D3DUSAGE_RENDERTARGET,format,D3DPOOL_DEFAULT,target->texture.put(),nullptr));
  D3DSURFACE_DESC desc{};check(target->texture.p->GetLevelDesc(0,&desc));
  if(desc.Width!=width||desc.Height!=height||desc.Format!=format||desc.Usage!=D3DUSAGE_RENDERTARGET||desc.Pool!=D3DPOOL_DEFAULT)throw Failure{D3DERR_NOTAVAILABLE};
  target->width=desc.Width;target->height=desc.Height;
  check(target->texture.p->GetSurfaceLevel(0,target->surface.put()));
  check(c->device.p->CreateOffscreenPlainSurface(width,height,format,D3DPOOL_SYSTEMMEM,target->readback.put(),nullptr));
  auto source=std::make_unique<Source>();auto child=std::make_unique<Child>();
  child->texture.p=target->texture.p;child->texture.p->AddRef();child->width=desc.Width;child->height=desc.Height;
  source->renderTarget=true;source->children.push_back(std::move(child));
  c->sources.emplace(key,std::move(source));c->targets.emplace(key,std::move(target)); //No clear, lock, pixel upload or duplicate texture.
 });
}
//0047D980 re-creation of a prepared created render target in place:release the old texture first (vtable[0](1)),then
//CreateTexture a driver-fresh texture of the same size/format (no clear/lock/upload). A selected, backbuffer or
//write-locked alias is refused;the source alias is rebound to the new texture.
API HRESULT sys4_target_recreate_created_render_target(Context* c,std::uint64_t key){
 if(!c)return E_POINTER;
 return guarded([&](){auto t=c->targets.find(key);auto s=c->sources.find(key);
  if(t==c->targets.end()||s==c->sources.end()||t->second->backbuffer||!s->second->renderTarget||s->second->writeLocked||s->second->children.size()!=1)throw Failure{D3DERR_INVALIDCALL};
  if(c->selectedSurface==t->second->surface.p)throw Failure{D3DERR_INVALIDCALL};
  const UINT width=t->second->width,height=t->second->height;const D3DFORMAT format=t->second->format;
  s->second->children.clear();t->second.reset();
  auto target=std::make_unique<Target>();target->format=format;
  check(c->device.p->CreateTexture(width,height,1,D3DUSAGE_RENDERTARGET,format,D3DPOOL_DEFAULT,target->texture.put(),nullptr));
  D3DSURFACE_DESC desc{};check(target->texture.p->GetLevelDesc(0,&desc));
  if(desc.Width!=width||desc.Height!=height||desc.Format!=format||desc.Usage!=D3DUSAGE_RENDERTARGET||desc.Pool!=D3DPOOL_DEFAULT)throw Failure{D3DERR_NOTAVAILABLE};
  target->width=desc.Width;target->height=desc.Height;
  check(target->texture.p->GetSurfaceLevel(0,target->surface.put()));
  check(c->device.p->CreateOffscreenPlainSurface(width,height,format,D3DPOOL_SYSTEMMEM,target->readback.put(),nullptr));
  auto child=std::make_unique<Child>();child->texture.p=target->texture.p;child->texture.p->AddRef();child->width=desc.Width;child->height=desc.Height;
  s->second->children.push_back(std::move(child));t->second=std::move(target);
 });
}
API HRESULT sys4_target_select_native(Context* c,std::uint64_t key){
 if(!c)return E_POINTER;
 return guarded([&](){auto& target=c->target(key);
  if(target.backbuffer){Com<IDirect3DSurface9> current;check(c->device.p->GetBackBuffer(0,0,D3DBACKBUFFER_TYPE_MONO,current.put()));if(current.p!=target.surface.p)throw Failure{D3DERR_INVALIDCALL};}
  check(c->device.p->SetRenderTarget(0,target.surface.p));c->selectedSurface=target.surface.p;});
}
API HRESULT sys4_target_selected_viewport(Context* c,std::uint64_t key,int* x,int* y,int* width,int* height){
 if(!c||!x||!y||!width||!height)return E_POINTER;
 return guarded([&](){auto& target=c->target(key);if(c->selectedSurface!=target.surface.p)throw Failure{D3DERR_INVALIDCALL};
  D3DVIEWPORT9 viewport{};check(c->device.p->GetViewport(&viewport));
  *x=viewport.X;*y=viewport.Y;*width=viewport.Width;*height=viewport.Height;
 });
}
API HRESULT sys4_target_clear_native(Context* c,std::uint64_t key){
 if(!c)return E_POINTER;
 return guarded([&](){auto& target=c->target(key);
  if(!c->nativeDepth.p||c->selectedSurface!=target.surface.p||target.width>c->depthWidth||target.height>c->depthHeight)throw Failure{D3DERR_INVALIDCALL};
  check(c->device.p->Clear(0,nullptr,D3DCLEAR_TARGET|D3DCLEAR_ZBUFFER,0,1,0));
 });
}
API HRESULT sys4_target_clear(Context* c,std::uint64_t key){if(!c)return E_POINTER;return guarded([&](){c->select(c->target(key));check(c->device.p->Clear(0,nullptr,D3DCLEAR_TARGET,0,1,0));});}
API HRESULT sys4_target_draw(Context* c,std::uint64_t key,const Draw* draws,int count){
 if(!c||count<0||(count&&!draws))return E_INVALIDARG;
 return guarded([&](){
  // Validate all input handles and selectors before rendering can partially mutate output.
  for(int i=0;i<count;i++){
   const auto& draw=draws[i];auto source=c->sources.find(draw.source);
   if(source==c->sources.end()||draw.tile<0||draw.tile>=source->second->children.size()||
    draw.width<0||draw.height<0||draw.blend<0||draw.blend>2)throw Failure{E_INVALIDARG};
   for(float value:{draw.left,draw.top,draw.m11,draw.m12,draw.m21,draw.m22})if(!std::isfinite(value))throw Failure{E_INVALIDARG};
  }
  c->select(c->target(key));HRESULT beginResult=S_OK;
  if(!c->scene.begin([&](){beginResult=c->device.p->BeginScene();return beginResult;}))throw Failure{beginResult};
  HRESULT workResult=S_OK;
  try{for(int i=0;i<count;i++){
   const auto& draw=draws[i];const auto& child=*c->sources.at(draw.source)->children[draw.tile];
   const target_raster::Quad q{draw.left,draw.top,draw.m11,draw.m12,draw.m21,draw.m22,draw.x,draw.y,draw.width,draw.height,draw.argb};
   auto quad=target_raster::vertices(q,child.width,child.height);
   check(c->device.p->SetRenderState(D3DRS_SRCBLEND,draw.blend==2?D3DBLEND_ONE:D3DBLEND_SRCALPHA));
   check(c->device.p->SetRenderState(D3DRS_DESTBLEND,draw.blend==2?D3DBLEND_ZERO:draw.blend?D3DBLEND_ONE:D3DBLEND_INVSRCALPHA));
   check(c->device.p->SetTexture(0,child.texture.p));
   check(c->device.p->DrawPrimitiveUP(D3DPT_TRIANGLESTRIP,2,quad.data(),sizeof(target_raster::Vertex)));
  }}catch(Failure error){workResult=error.result;}
  c->scene.end([&](){return c->device.p->EndScene();});check(workResult);
 });
}
API HRESULT sys4_target_draw_target(Context* c,std::uint64_t destination,std::uint64_t source,const Draw* draws,int count){
 if(!c||count<0||(count&&!draws)||destination==source)return E_INVALIDARG;
 return guarded([&](){
  auto& input=c->target(source);auto& output=c->target(destination);
  if(!input.texture.p)throw Failure{E_INVALIDARG}; //Actual backbuffer is not a sampled source texture.
  for(int i=0;i<count;i++){
   const auto& draw=draws[i];
   if(draw.source!=source||draw.tile!=0||draw.width<0||draw.height<0||draw.blend<0||draw.blend>2)throw Failure{E_INVALIDARG};
   for(float value:{draw.left,draw.top,draw.m11,draw.m12,draw.m21,draw.m22})if(!std::isfinite(value))throw Failure{E_INVALIDARG};
  }
  c->select(output);HRESULT beginResult=S_OK;
  if(!c->scene.begin([&](){beginResult=c->device.p->BeginScene();return beginResult;}))throw Failure{beginResult};
  HRESULT workResult=S_OK;
  try{for(int i=0;i<count;i++){
   const auto& draw=draws[i];
   const target_raster::Quad q{draw.left,draw.top,draw.m11,draw.m12,draw.m21,draw.m22,draw.x,draw.y,draw.width,draw.height,draw.argb};
   auto quad=target_raster::vertices(q,input.width,input.height);
   check(c->device.p->SetRenderState(D3DRS_SRCBLEND,draw.blend==2?D3DBLEND_ONE:D3DBLEND_SRCALPHA));
   check(c->device.p->SetRenderState(D3DRS_DESTBLEND,draw.blend==2?D3DBLEND_ZERO:draw.blend?D3DBLEND_ONE:D3DBLEND_INVSRCALPHA));
   check(c->device.p->SetTexture(0,input.texture.p));
   check(c->device.p->DrawPrimitiveUP(D3DPT_TRIANGLESTRIP,2,quad.data(),sizeof(target_raster::Vertex)));
  }}catch(Failure error){workResult=error.result;}
  c->scene.end([&](){return c->device.p->EndScene();});check(workResult);
 });
}
API HRESULT sys4_target_read(Context* c,std::uint64_t key,std::uint8_t* rgba,int length){
 if(!c||!rgba)return E_INVALIDARG;
 return guarded([&](){auto& target=c->target(key);if(std::uint64_t(target.width)*target.height*4!=length)throw Failure{E_INVALIDARG};
  LARGE_INTEGER t0,t1,t2;QueryPerformanceCounter(&t0);
  check(c->device.p->GetRenderTargetData(target.surface.p,target.readback.p));D3DLOCKED_RECT locked{};QueryPerformanceCounter(&t1);
  check(target.readback.p->LockRect(&locked,nullptr,D3DLOCK_READONLY));
  for(UINT y=0;y<target.height;y++)for(UINT x=0;x<target.width;x++){
   const auto value=reinterpret_cast<DWORD*>(static_cast<std::uint8_t*>(locked.pBits)+y*locked.Pitch)[x];auto* p=rgba+(std::uint64_t(y)*target.width+x)*4;
   p[0]=value>>16;p[1]=value>>8;p[2]=value;p[3]=target.format==D3DFMT_X8R8G8B8?255:value>>24;
  }
  check(target.readback.p->UnlockRect());
  QueryPerformanceCounter(&t2);c->readGpu.QuadPart=t1.QuadPart-t0.QuadPart;c->readCopy.QuadPart=t2.QuadPart-t1.QuadPart;
 });
}

// Optional full XYZ/color/UV packet path. CPU transforms and native source/view
// ownership are supplied by the prepared host; old ABI2 packets remain intact.
struct SpriteVertex{float x,y,z;DWORD color;float u,v;};
static_assert(sizeof(SpriteVertex)==24,"Native sprite vertex stride");
API HRESULT sys4_target_prepare_sprite_vertices(Context* c){
 if(!c)return E_POINTER;return guarded([&](){
  if(c->spriteState.p)return;
  check(c->device.p->CreateStateBlock(D3DSBT_ALL,c->spriteState.put()));
  for(unsigned q=0;q<4096;q++){auto* out=c->spriteIndices.data()+6*q;WORD first=static_cast<WORD>(4*q);
   out[0]=first;out[1]=first+1;out[2]=first+2;out[3]=first+2;out[4]=first+1;out[5]=first+3;}
 });
}
API HRESULT sys4_target_source_child_dimensions(Context* c,std::uint64_t source,int tile,int* width,int* height){
 if(!c||!width||!height)return E_INVALIDARG;return guarded([&](){
  auto found=c->sources.find(source);if(found==c->sources.end()||tile<0||tile>=found->second->children.size())throw Failure{E_INVALIDARG};
  const auto& child=*found->second->children[tile];*width=child.width;*height=child.height;
 });
}
API HRESULT sys4_target_draw_sprite_vertices(Context* c,std::uint64_t destination,std::uint64_t source,int tile,
 const std::uint32_t* words,int wordLength,int wordOffset,int quadCount,const float* projection,int blend){
 if(!c||!words||!projection||wordLength<0||wordOffset<0||wordOffset%24||wordOffset>wordLength||quadCount<0||quadCount>(wordLength-wordOffset)/24||blend<0||blend>2)return E_INVALIDARG;
 return guarded([&](){
  if(!c->spriteState.p)throw Failure{E_UNEXPECTED};
  auto found=c->sources.find(source);if(found==c->sources.end()||tile<0||tile>=found->second->children.size())throw Failure{E_INVALIDARG};
  const auto* vertices=reinterpret_cast<const SpriteVertex*>(words+wordOffset);
  for(int q=0;q<quadCount*4;q++)for(float value:{vertices[q].x,vertices[q].y,vertices[q].z,vertices[q].u,vertices[q].v})if(!std::isfinite(value))throw Failure{E_INVALIDARG};
  for(unsigned n=0;n<16;n++)if(!std::isfinite(projection[n]))throw Failure{E_INVALIDARG};
  auto& target=c->target(destination);if(!quadCount)return;
  if(!(c->spritePending&&c->spriteDestination==destination)){
   if(c->spritePending){c->spritePending=false;check(c->spriteState.p->Apply());}
   c->select(target);check(c->spriteState.p->Capture());
  }
  c->spritePending=true;c->spriteDestination=destination;HRESULT beginResult=S_OK;
  if(!c->scene.begin([&](){beginResult=c->device.p->BeginScene();return beginResult;})){c->spritePending=false;c->spriteState.p->Apply();throw Failure{beginResult};}
  HRESULT workResult=S_OK;
  try{
   D3DMATRIX identity{};identity._11=identity._22=identity._33=identity._44=1;
   check(c->device.p->SetVertexShader(nullptr));check(c->device.p->SetPixelShader(nullptr));
   check(c->device.p->SetFVF(D3DFVF_XYZ|D3DFVF_DIFFUSE|D3DFVF_TEX1));
   check(c->device.p->SetTransform(D3DTS_WORLD,&identity));check(c->device.p->SetTransform(D3DTS_VIEW,&identity));
   check(c->device.p->SetTransform(D3DTS_PROJECTION,reinterpret_cast<const D3DMATRIX*>(projection)));
   check(c->device.p->SetRenderState(D3DRS_LIGHTING,FALSE));check(c->device.p->SetRenderState(D3DRS_CULLMODE,D3DCULL_NONE));
   check(c->device.p->SetRenderState(D3DRS_ALPHATESTENABLE,FALSE));check(c->device.p->SetRenderState(D3DRS_ALPHABLENDENABLE,TRUE));
   check(c->device.p->SetRenderState(D3DRS_SRCBLEND,blend==2?D3DBLEND_ONE:D3DBLEND_SRCALPHA));check(c->device.p->SetRenderState(D3DRS_DESTBLEND,blend==2?D3DBLEND_ZERO:blend?D3DBLEND_ONE:D3DBLEND_INVSRCALPHA));
   check(c->device.p->SetRenderState(D3DRS_BLENDOP,D3DBLENDOP_ADD));check(c->device.p->SetRenderState(D3DRS_SEPARATEALPHABLENDENABLE,FALSE));
   for(auto pair:{std::pair<D3DTEXTURESTAGESTATETYPE,DWORD>{D3DTSS_COLOROP,D3DTOP_MODULATE},{D3DTSS_COLORARG1,D3DTA_TEXTURE},{D3DTSS_COLORARG2,D3DTA_DIFFUSE},{D3DTSS_ALPHAOP,D3DTOP_MODULATE},{D3DTSS_ALPHAARG1,D3DTA_TEXTURE},{D3DTSS_ALPHAARG2,D3DTA_DIFFUSE}})check(c->device.p->SetTextureStageState(0,pair.first,pair.second));
   check(c->device.p->SetTextureStageState(1,D3DTSS_COLOROP,D3DTOP_DISABLE));
   for(auto pair:{std::pair<D3DSAMPLERSTATETYPE,DWORD>{D3DSAMP_ADDRESSU,D3DTADDRESS_CLAMP},{D3DSAMP_ADDRESSV,D3DTADDRESS_CLAMP},{D3DSAMP_MINFILTER,D3DTEXF_LINEAR},{D3DSAMP_MAGFILTER,D3DTEXF_LINEAR},{D3DSAMP_MIPFILTER,D3DTEXF_NONE}})check(c->device.p->SetSamplerState(0,pair.first,pair.second));
   check(c->device.p->SetTexture(0,found->second->children[tile]->texture.p));
   for(int first=0;first<quadCount;){const auto count=std::min(4096,quadCount-first);
    check(c->device.p->DrawIndexedPrimitiveUP(D3DPT_TRIANGLELIST,0,count*4,count*2,c->spriteIndices.data(),D3DFMT_INDEX16,vertices+first*4,sizeof(SpriteVertex)));first+=count;}
  }catch(Failure error){workResult=error.result;}
  HRESULT restore=S_OK;if(FAILED(workResult)){c->spritePending=false;restore=c->spriteState.p->Apply();}
  c->scene.end([&](){return c->device.p->EndScene();});check(workResult);check(restore);
 });
}
