// Owned native-shaped Fade and independent x87 clock oracle. No original process.
#define wmain arithmetic_probe_unused
#include "../QueueProgressProbe/queue_progress_probe.cpp"
#undef wmain
#include "../TargetBlendProbe/target_quad.h"
#include <filesystem>
#include <iterator>
template<class T> struct Com{T* p=nullptr;~Com(){if(p)p->Release();}T** put(){return &p;}T* operator->(){return p;} };
void checkAt(HRESULT value,int line){if(FAILED(value))throw std::runtime_error("Owned fade line "+std::to_string(line)+" HRESULT "+std::to_string(static_cast<long>(value)));}
#define check(value) checkAt((value),__LINE__)
template<class Fn> Fn method(IUnknown* object,unsigned slot){return reinterpret_cast<Fn>((*reinterpret_cast<void***>(object))[slot]);}
using CreateEffect=HRESULT(WINAPI*)(IDirect3DDevice9*,const void*,UINT,const void*,void*,DWORD,void*,IUnknown**,IUnknown**);
using SetHandle=HRESULT(WINAPI*)(IUnknown*,const char*);
using SetFloat=HRESULT(WINAPI*)(IUnknown*,const char*,float);
using SetTexture=HRESULT(WINAPI*)(IUnknown*,const char*,IDirect3DBaseTexture9*);
using BeginEffect=HRESULT(WINAPI*)(IUnknown*,UINT*,DWORD);
using BeginPass=HRESULT(WINAPI*)(IUnknown*,UINT);
using EffectCall=HRESULT(WINAPI*)(IUnknown*);
struct ShaderVertex{float x,y,z,rhw;DWORD color;float u0,v0,u1,v1;};
static_assert(sizeof(ShaderVertex)==36,"Native FVF244 stride");

constexpr unsigned width=256,height=1;

struct Surface {
 IDirect3DTexture9* texture=nullptr;IDirect3DSurface9* surface=nullptr;IDirect3DSurface9* readback=nullptr;
 ~Surface(){if(readback)readback->Release();if(surface)surface->Release();if(texture)texture->Release();}
};
void hr(HRESULT v){if(FAILED(v))throw std::runtime_error("Fallback HRESULT "+std::to_string(v));}
void prepare(IDirect3DDevice9* d,Surface& s){
 hr(d->CreateTexture(256,1,1,D3DUSAGE_RENDERTARGET,D3DFMT_A8R8G8B8,D3DPOOL_DEFAULT,&s.texture,nullptr));
 hr(s.texture->GetSurfaceLevel(0,&s.surface));hr(d->CreateOffscreenPlainSurface(256,1,D3DFMT_A8R8G8B8,D3DPOOL_SYSTEMMEM,&s.readback,nullptr));
}
void select(IDirect3DDevice9* d,Surface& s){hr(d->SetTexture(0,nullptr));hr(d->SetRenderTarget(0,s.surface));D3DVIEWPORT9 v{0,0,256,1,0,1};hr(d->SetViewport(&v));hr(d->Clear(0,nullptr,D3DCLEAR_TARGET,0,1,0));}
void draw(IDirect3DDevice9* d,IDirect3DVertexBuffer9* vb,IDirect3DTexture9* t,DWORD color){
 auto q=target_raster::vertices({0,0,1,0,0,1,0,0,256,1,color},256,1);
 void* p=nullptr;hr(vb->Lock(0,sizeof(q),&p,0));memcpy(p,q.data(),sizeof(q));hr(vb->Unlock());
 hr(d->SetFVF(0x144));hr(d->SetStreamSource(0,vb,0,sizeof(target_raster::Vertex)));hr(d->SetTexture(0,t));hr(d->DrawPrimitive(D3DPT_TRIANGLESTRIP,0,2));
}
void shaderQuad(IDirect3DDevice9* device,IDirect3DVertexBuffer9* buffer,bool native){
 const ShaderVertex vertices[]={{-.5f,-.5f,0,1,0xffffffff,0,0,0,0},{width-.5f,-.5f,0,1,0xffffffff,1,0,1,0},
  {-.5f,height-.5f,0,1,0xffffffff,0,1,0,1},{width-.5f,height-.5f,0,1,0xffffffff,1,1,1,1}};
 check(device->SetFVF(0x244));check(device->SetRenderState(D3DRS_ZENABLE,FALSE));check(device->SetRenderState(D3DRS_ZWRITEENABLE,FALSE));
 if(native){void* bytes=nullptr;check(buffer->Lock(0,sizeof(vertices),&bytes,0));memcpy(bytes,vertices,sizeof(vertices));check(buffer->Unlock());
  check(device->SetStreamSource(0,buffer,0,sizeof(ShaderVertex)));check(device->DrawPrimitive(D3DPT_TRIANGLESTRIP,0,2));}
 else check(device->DrawPrimitiveUP(D3DPT_TRIANGLESTRIP,2,vertices,sizeof(ShaderVertex)));
 check(device->SetRenderState(D3DRS_ZENABLE,TRUE));check(device->SetRenderState(D3DRS_ZWRITEENABLE,TRUE));
}
// Installed D3DX interface slots differ from original embedded revision after base parameters.
// Native offsets F0/104/108/10C/110/114 map by method contract, never by slot copying.
void fade(IDirect3DDevice9* device,IUnknown* effect,IDirect3DVertexBuffer9* buffer,Surface& a,Surface& b,float alpha,bool native){
 check(method<SetHandle>(effect,58)(effect,"Fade"));check(method<SetFloat>(effect,30)(effect,"Alpha",alpha));
 check(method<SetTexture>(effect,52)(effect,"Tex0",a.texture));check(method<SetTexture>(effect,52)(effect,"Tex1",b.texture));
 UINT passes=0;check(method<BeginEffect>(effect,63)(effect,&passes,0));
 for(UINT pass=0;pass<passes;pass++){
  check(method<BeginPass>(effect,64)(effect,pass));check(method<EffectCall>(effect,65)(effect));
  shaderQuad(device,buffer,native);check(method<EffectCall>(effect,66)(effect));
 }
 check(method<EffectCall>(effect,67)(effect));
 if(passes!=1)throw std::runtime_error("Native Fade pass count changed: "+std::to_string(passes));
 DWORD z=0,write=0;check(device->GetRenderState(D3DRS_ZENABLE,&z));check(device->GetRenderState(D3DRS_ZWRITEENABLE,&write));
 if(z!=1||write!=1)throw std::runtime_error("Native quad depth tail changed");
 Com<IDirect3DPixelShader9> shader;check(device->GetPixelShader(shader.put()));
 if(shader.p)throw std::runtime_error("Effect End retained pixel shader");
 DWORD mip=0;check(device->GetSamplerState(0,D3DSAMP_MIPFILTER,&mip));
 if(mip!=D3DTEXF_NONE)throw std::runtime_error("Effect End failed sampler restoration");
}

int wmain(int argc,wchar_t** argv){
 SetErrorMode(0x8003);
 HMODULE runtime=nullptr;
 HWND window=nullptr;IDirect3D9* api=nullptr;IDirect3DDevice9* device=nullptr;IDirect3DVertexBuffer9* vb=nullptr;
 try{
  if(argc!=4)throw std::runtime_error("Expected clocks, output directory, effect directory");
  auto inputs=load<Input>(argv[1]);window=CreateWindowExW(0,L"STATIC",L"Owned fallback",WS_OVERLAPPED,0,0,32,32,nullptr,nullptr,GetModuleHandleW(nullptr),nullptr);
  api=Direct3DCreate9(D3D_SDK_VERSION);if(!api||!window)throw std::runtime_error("Owned D3D/window absent");
  D3DPRESENT_PARAMETERS pp{};pp.Windowed=TRUE;pp.SwapEffect=D3DSWAPEFFECT_DISCARD;pp.hDeviceWindow=window;pp.BackBufferWidth=32;pp.BackBufferHeight=32;pp.PresentationInterval=D3DPRESENT_INTERVAL_IMMEDIATE;
  hr(api->CreateDevice(0,D3DDEVTYPE_HAL,window,0x24,&pp,&device));if(control()&0xf00)throw std::runtime_error("Device precision not24 nearest");
  for(auto p:{std::pair<D3DRENDERSTATETYPE,DWORD>{D3DRS_ZENABLE,FALSE},{D3DRS_LIGHTING,FALSE},{D3DRS_CULLMODE,D3DCULL_NONE},{D3DRS_ALPHATESTENABLE,FALSE},{D3DRS_ALPHABLENDENABLE,TRUE},{D3DRS_SRCBLEND,D3DBLEND_SRCALPHA},{D3DRS_DESTBLEND,D3DBLEND_INVSRCALPHA},{D3DRS_SEPARATEALPHABLENDENABLE,FALSE},{D3DRS_SRGBWRITEENABLE,FALSE}})hr(device->SetRenderState(p.first,p.second));
  for(auto p:{std::pair<D3DTEXTURESTAGESTATETYPE,DWORD>{D3DTSS_COLOROP,D3DTOP_MODULATE},{D3DTSS_COLORARG1,D3DTA_TEXTURE},{D3DTSS_COLORARG2,D3DTA_DIFFUSE},{D3DTSS_ALPHAOP,D3DTOP_MODULATE},{D3DTSS_ALPHAARG1,D3DTA_TEXTURE},{D3DTSS_ALPHAARG2,D3DTA_DIFFUSE}})hr(device->SetTextureStageState(0,p.first,p.second));
  hr(device->SetTextureStageState(1,D3DTSS_COLOROP,D3DTOP_DISABLE));
  for(auto p:{std::pair<D3DSAMPLERSTATETYPE,DWORD>{D3DSAMP_ADDRESSU,D3DTADDRESS_CLAMP},{D3DSAMP_ADDRESSV,D3DTADDRESS_CLAMP},{D3DSAMP_MINFILTER,D3DTEXF_LINEAR},{D3DSAMP_MAGFILTER,D3DTEXF_LINEAR},{D3DSAMP_MIPFILTER,D3DTEXF_NONE},{D3DSAMP_SRGBTEXTURE,FALSE}})hr(device->SetSamplerState(0,p.first,p.second));
  hr(device->CreateVertexBuffer(144,D3DUSAGE_WRITEONLY,0x144,D3DPOOL_MANAGED,&vb,nullptr));
  {
   runtime=LoadLibraryExW(L"d3dx9_24.dll",nullptr,LOAD_LIBRARY_SEARCH_SYSTEM32);if(!runtime)throw std::runtime_error("System D3DX24 unavailable");
   auto create=reinterpret_cast<CreateEffect>(GetProcAddress(runtime,"D3DXCreateEffect"));if(!create)throw std::runtime_error("Effect compiler absent");
   Com<IUnknown> effects[2];
   for(unsigned level=0;level<2;level++){
    std::ifstream stream(std::filesystem::path(argv[3])/(L"rcdata-"+std::to_wstring(200+level)+L"-1041.bin"),std::ios::binary);
    std::vector<char> bytes((std::istreambuf_iterator<char>(stream)),{});Com<IUnknown> errors;
    hr(create(device,bytes.data(),static_cast<UINT>(bytes.size()),nullptr,nullptr,0,nullptr,effects[level].put(),errors.put()));
   }
   if(control()&0xf00)throw std::runtime_error("Compiler changed native24 precision");
   Surface a,b,out;prepare(device,a);prepare(device,b);prepare(device,out);
   for(unsigned side=0;side<2;side++){
    IDirect3DTexture9* source=nullptr;hr(device->CreateTexture(256,1,1,0,D3DFMT_A8R8G8B8,D3DPOOL_MANAGED,&source,nullptr));D3DLOCKED_RECT rect{};hr(source->LockRect(0,&rect,nullptr,0));
    for(unsigned x=0;x<256;x++)reinterpret_cast<DWORD*>(rect.pBits)[x]=side?((255-x)<<24)|(59<<16)|((255-x)<<8)|181:(x<<24)|(x<<16)|(203<<8)|71;
    hr(source->UnlockRect(0));select(device,side?b:a);hr(device->BeginScene());draw(device,vb,source,0xffffffff);hr(device->EndScene());source->Release();
   }
   std::ofstream states(std::filesystem::path(argv[2])/"states.bin",std::ios::binary);
   for(unsigned level=0;level<3;level++){
   std::ofstream output(std::filesystem::path(argv[2])/(L"level-"+std::to_wstring(level)+L".rgba"),std::ios::binary);
   for(const auto& in:inputs){auto visited=in;if(visited.start==0)visited.start=static_cast<std::int32_t>(visited.clock);auto value=sample(visited);if(level==0){std::uint32_t words[]={static_cast<std::uint32_t>(visited.start),value.pending,value.bits,value.argb,value.pending?static_cast<std::uint32_t>(visited.duration):0u};states.write(reinterpret_cast<const char*>(words),sizeof(words));}float progress;memcpy(&progress,&value.bits,4);select(device,out);hr(device->BeginScene());if(level==0){draw(device,vb,a.texture,0xffffffff);draw(device,vb,b.texture,value.argb);}else fade(device,effects[level-1].p,vb,a,b,progress,true);hr(device->EndScene());
    hr(device->GetRenderTargetData(out.surface,out.readback));D3DLOCKED_RECT rect{};hr(out.readback->LockRect(&rect,nullptr,D3DLOCK_READONLY));
    for(unsigned x=0;x<256;x++){DWORD v=reinterpret_cast<DWORD*>(rect.pBits)[x];unsigned char rgba[]={static_cast<unsigned char>(v>>16),static_cast<unsigned char>(v>>8),static_cast<unsigned char>(v),static_cast<unsigned char>(v>>24)};output.write(reinterpret_cast<char*>(rgba),4);}
    hr(out.readback->UnlockRect());
   }
   if(level==2){states.close();if(!states)throw std::runtime_error("Owned states write failed");}
   output.close();if(!output)throw std::runtime_error("Owned pixels write failed");
   }
  }
  vb->Release();device->Release();api->Release();DestroyWindow(window);if(runtime)FreeLibrary(runtime);std::cout<<"PASS native-shaped fallback rows="<<inputs.size()<<"\n";return 0;
 }catch(const std::exception& e){std::cerr<<e.what()<<"\n";if(vb)vb->Release();if(device)device->Release();if(api)api->Release();if(window)DestroyWindow(window);if(runtime)FreeLibrary(runtime);return 1;}
}
