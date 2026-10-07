#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#include <d3d9.h>
#include <array>
#include <vector>
#include <fstream>
#include <filesystem>
#include <iostream>
#include <stdexcept>
#include <cstring>
#include <cstdint>
#include <iterator>
#include <string>
#include "../TargetBlendProbe/target_quad.h"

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
struct Target{Com<IDirect3DTexture9> texture;Com<IDirect3DSurface9> surface,readback;};
constexpr unsigned width=32,height=16;
void prepare(IDirect3DDevice9* device,Target& target){
 check(device->CreateTexture(width,height,1,D3DUSAGE_RENDERTARGET,D3DFMT_A8R8G8B8,D3DPOOL_DEFAULT,target.texture.put(),nullptr));
 check(target.texture->GetSurfaceLevel(0,target.surface.put()));
 check(device->CreateOffscreenPlainSurface(width,height,D3DFMT_A8R8G8B8,D3DPOOL_SYSTEMMEM,target.readback.put(),nullptr));
}
void select(IDirect3DDevice9* device,Target& target){
 check(device->SetTexture(0,nullptr));check(device->SetTexture(1,nullptr));
 check(device->SetRenderTarget(0,target.surface.p));D3DVIEWPORT9 viewport{0,0,width,height,0,1};check(device->SetViewport(&viewport));
 check(device->Clear(0,nullptr,D3DCLEAR_TARGET,0,1,0));
}
std::vector<unsigned char> read(IDirect3DDevice9* device,Target& target){
 check(device->GetRenderTargetData(target.surface.p,target.readback.p));D3DLOCKED_RECT rect{};
 check(target.readback->LockRect(&rect,nullptr,D3DLOCK_READONLY));std::vector<unsigned char> result(width*height*4);
 for(unsigned y=0;y<height;y++)for(unsigned x=0;x<width;x++){
  auto c=reinterpret_cast<DWORD*>(static_cast<unsigned char*>(rect.pBits)+y*rect.Pitch)[x];auto i=(y*width+x)*4;
  result[i]=c>>16;result[i+1]=c>>8;result[i+2]=c;result[i+3]=c>>24;
 }
 check(target.readback->UnlockRect());return result;
}
void upload(IDirect3DDevice9* device,Target& target,unsigned side){
 D3DLOCKED_RECT rect{};check(target.readback->LockRect(&rect,nullptr,0));
 for(unsigned y=0;y<height;y++)for(unsigned x=0;x<width;x++){
  unsigned alpha=(x%8==0)?0:(x%8==1)?255:(x*13+y*19+side*37)%256;
  if(y==0&&x<8)alpha=0; // Both inputs transparent with nonzero RGB.
  DWORD color=(alpha<<24)|(((x*7+side*61)%256)<<16)|(((y*17+side*83)%256)<<8)|((x*11+y*5+side*23)%256);
  reinterpret_cast<DWORD*>(static_cast<unsigned char*>(rect.pBits)+y*rect.Pitch)[x]=color;
 }
 check(target.readback->UnlockRect());check(device->UpdateSurface(target.readback.p,nullptr,target.surface.p,nullptr));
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
void fade(IDirect3DDevice9* device,IUnknown* effect,IDirect3DVertexBuffer9* buffer,Target& a,Target& b,float alpha,bool native){
 check(method<SetHandle>(effect,58)(effect,"Fade"));check(method<SetFloat>(effect,30)(effect,"Alpha",alpha));
 check(method<SetTexture>(effect,52)(effect,"Tex0",a.texture.p));check(method<SetTexture>(effect,52)(effect,"Tex1",b.texture.p));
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
void fallback(IDirect3DDevice9* device,IDirect3DVertexBuffer9* buffer,Target& a,Target& b,float alpha,bool native){
 const auto quantized=static_cast<std::int64_t>(static_cast<double>(alpha)*255.0);
 const DWORD colors[]={0xffffffff,static_cast<DWORD>(quantized<<24)|0xffffff};
 IDirect3DTexture9* textures[]={a.texture.p,b.texture.p};
 for(unsigned i=0;i<2;i++){
  auto vertices=target_raster::vertices({0,0,1,0,0,1,0,0,width,height,colors[i]},width,height);
  check(device->SetFVF(D3DFVF_XYZRHW|D3DFVF_DIFFUSE|D3DFVF_TEX1));check(device->SetTexture(0,textures[i]));
  if(native){void* bytes=nullptr;check(buffer->Lock(0,sizeof(vertices),&bytes,0));memcpy(bytes,vertices.data(),sizeof(vertices));check(buffer->Unlock());
   check(device->SetStreamSource(0,buffer,0,sizeof(target_raster::Vertex)));check(device->DrawPrimitive(D3DPT_TRIANGLESTRIP,0,2));}
  else check(device->DrawPrimitiveUP(D3DPT_TRIANGLESTRIP,2,vertices.data(),sizeof(target_raster::Vertex)));
 }
}
struct Platform{
 HWND window=nullptr;HMODULE runtime=nullptr;
 ~Platform(){if(window)DestroyWindow(window);if(runtime)FreeLibrary(runtime);}
};
int wmain(int argc,wchar_t** argv){
 Platform platform;auto& window=platform.window;auto& runtime=platform.runtime;
 try{
  if(argc!=4)throw std::runtime_error("Usage: queue_fade_probe <output> <retained-effect-directory> <system-runtime-name>");
  runtime=LoadLibraryExW(argv[3],nullptr,LOAD_LIBRARY_SEARCH_SYSTEM32);if(!runtime)throw std::runtime_error("Pinned system D3DX unavailable");
  auto create=reinterpret_cast<CreateEffect>(GetProcAddress(runtime,"D3DXCreateEffect"));if(!create)throw std::runtime_error("D3DXCreateEffect export absent");
  window=CreateWindowExW(0,L"STATIC",L"Owned numeric queue fade",WS_OVERLAPPED,0,0,32,32,nullptr,nullptr,GetModuleHandleW(nullptr),nullptr);
  if(!window)throw std::runtime_error("Owned hidden window unavailable");
  Com<IDirect3D9> api;api.p=Direct3DCreate9(D3D_SDK_VERSION);Com<IDirect3DDevice9> device;
  D3DPRESENT_PARAMETERS pp{};pp.Windowed=TRUE;pp.SwapEffect=D3DSWAPEFFECT_DISCARD;pp.hDeviceWindow=window;pp.BackBufferWidth=width;pp.BackBufferHeight=height;pp.PresentationInterval=D3DPRESENT_INTERVAL_IMMEDIATE;
  check(api->CreateDevice(D3DADAPTER_DEFAULT,D3DDEVTYPE_HAL,window,D3DCREATE_SOFTWARE_VERTEXPROCESSING|D3DCREATE_FPU_PRESERVE,&pp,device.put()));
  for(auto pair:{std::pair<D3DRENDERSTATETYPE,DWORD>{D3DRS_ZENABLE,FALSE},{D3DRS_LIGHTING,FALSE},{D3DRS_CULLMODE,D3DCULL_NONE},{D3DRS_ALPHATESTENABLE,FALSE},
   {D3DRS_ALPHABLENDENABLE,TRUE},{D3DRS_SRCBLEND,D3DBLEND_SRCALPHA},{D3DRS_DESTBLEND,D3DBLEND_INVSRCALPHA},{D3DRS_SEPARATEALPHABLENDENABLE,FALSE},{D3DRS_SRGBWRITEENABLE,FALSE}})check(device->SetRenderState(pair.first,pair.second));
  for(unsigned sampler=0;sampler<2;sampler++)for(auto pair:{std::pair<D3DSAMPLERSTATETYPE,DWORD>{D3DSAMP_ADDRESSU,D3DTADDRESS_CLAMP},{D3DSAMP_ADDRESSV,D3DTADDRESS_CLAMP},
   {D3DSAMP_MINFILTER,D3DTEXF_LINEAR},{D3DSAMP_MAGFILTER,D3DTEXF_LINEAR},{D3DSAMP_MIPFILTER,D3DTEXF_NONE},{D3DSAMP_SRGBTEXTURE,FALSE}})check(device->SetSamplerState(sampler,pair.first,pair.second));
  for(auto pair:{std::pair<D3DTEXTURESTAGESTATETYPE,DWORD>{D3DTSS_COLOROP,D3DTOP_MODULATE},{D3DTSS_COLORARG1,D3DTA_TEXTURE},{D3DTSS_COLORARG2,D3DTA_DIFFUSE},
   {D3DTSS_ALPHAOP,D3DTOP_MODULATE},{D3DTSS_ALPHAARG1,D3DTA_TEXTURE},{D3DTSS_ALPHAARG2,D3DTA_DIFFUSE}})check(device->SetTextureStageState(0,pair.first,pair.second));
  check(device->SetTextureStageState(1,D3DTSS_COLOROP,D3DTOP_DISABLE));
  Target a,b,native,flat;for(auto target:{&a,&b,&native,&flat})prepare(device.p,*target);upload(device.p,a,0);upload(device.p,b,1);
  Com<IDirect3DVertexBuffer9> buffer;check(device->CreateVertexBuffer(144,D3DUSAGE_WRITEONLY,0x244,D3DPOOL_MANAGED,buffer.put(),nullptr));
  Com<IUnknown> effects[2];
  for(unsigned level=0;level<2;level++){
   std::ifstream input(std::filesystem::path(argv[2])/(L"rcdata-"+std::to_wstring(200+level)+L"-1041.bin"),std::ios::binary);
   std::vector<char> bytes((std::istreambuf_iterator<char>(input)),{});Com<IUnknown> errors;
   HRESULT result=create(device.p,bytes.data(),static_cast<UINT>(bytes.size()),nullptr,nullptr,0,nullptr,effects[level].put(),errors.put());
   std::cout<<"effect resource"<<200+level<<" HRESULT0x"<<std::hex<<static_cast<unsigned long>(result)<<std::dec<<"\n";
   check(result);
  }
  const float progress[]={0,1.0f/255,0.125f,0.5f,0.875f,0.99999994f,1,1.25f};
  std::ofstream report(std::filesystem::path(argv[1])/"queue-fade.json");report<<"{\"results\":[";bool comma=false;
  std::vector<unsigned char> observations[5][8];
  for(unsigned mode=0;mode<5;mode++)for(unsigned index=0;index<std::size(progress);index++){
   std::vector<unsigned char> pixels[2];
   for(unsigned path=0;path<2;path++){
    auto& target=path?flat:native;select(device.p,target);check(device->BeginScene());
    check(device->SetRenderState(D3DRS_ALPHABLENDENABLE,mode<3?TRUE:FALSE));
    if(mode!=2)fade(device.p,effects[mode<2?mode:mode-3].p,buffer.p,a,b,progress[index],path==0);
    else fallback(device.p,buffer.p,a,b,progress[index],path==0);
    check(device->EndScene());pixels[path]=read(device.p,target);
    std::ofstream output(std::filesystem::path(argv[1])/(std::wstring(path?L"flat-":L"native-")+std::to_wstring(mode)+L"-"+std::to_wstring(index)+L".rgba"),std::ios::binary);
    output.write(reinterpret_cast<const char*>(pixels[path].data()),pixels[path].size());
   }
   observations[mode][index]=pixels[0];
   if(pixels[0]!=pixels[1])throw std::runtime_error("Native-shaped and prepared fade pixels differ");
   if(comma)report<<",";comma=true;report<<"{\"mode\":"<<mode<<",\"index\":"<<index<<",\"pixels\":"<<width*height<<",\"differentChannels\":0}";
  }
  unsigned differentLevels=0,nonzero=0,progressDifferences[5]={};
  for(unsigned channel=0;channel<width*height*4;channel++){
   differentLevels+=observations[0][3][channel]!=observations[1][3][channel];nonzero+=observations[0][3][channel]!=0;
   for(unsigned mode=0;mode<5;mode++)progressDifferences[mode]+=observations[mode][0][channel]!=observations[mode][6][channel];
  }
  if(!differentLevels||!nonzero)throw std::runtime_error("Empty or indistinguishable shader output");
  for(auto count:progressDifferences)if(!count)throw std::runtime_error("Progress fixture failed to change output");
  report<<"],\"status\":\"PASS\",\"differentLevelChannels\":"<<differentLevels<<",\"nonzeroMidpointChannels\":"<<nonzero
   <<",\"pixels\":"<<5*std::size(progress)*width*height<<",\"rawZeroAlphaPixels\":[";
  for(unsigned mode=3;mode<5;mode++){if(mode>3)report<<",";report<<"[";for(unsigned c=0;c<4;c++){if(c)report<<",";report<<unsigned(observations[mode][3][c]);}report<<"]";}
  report<<"]}";report.close();
  if(!report)throw std::runtime_error("Owned report write failed");
  // Local device/effect resources release before outer platform unload.
  std::cout<<"PASS owned queue fade comparison\n";return 0;
 }catch(const std::exception& error){std::cerr<<error.what()<<"\n";return 1;}
}
