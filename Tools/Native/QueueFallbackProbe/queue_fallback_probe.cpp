// Owned physical native-shaped fallback and x87 clock arithmetic. No original process.
#define wmain arithmetic_probe_unused
#include "../QueueProgressProbe/queue_progress_probe.cpp"
#undef wmain
#include "../TargetBlendProbe/target_quad.h"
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
int wmain(int argc,wchar_t** argv){
 HWND window=nullptr;IDirect3D9* api=nullptr;IDirect3DDevice9* device=nullptr;IDirect3DVertexBuffer9* vb=nullptr;
 try{
  if(argc!=3)throw std::runtime_error("Expected selected clocks packet and output file");
  auto inputs=load<Input>(argv[1]);window=CreateWindowExW(0,L"STATIC",L"Owned fallback",WS_OVERLAPPED,0,0,32,32,nullptr,nullptr,GetModuleHandleW(nullptr),nullptr);
  api=Direct3DCreate9(D3D_SDK_VERSION);if(!api||!window)throw std::runtime_error("Owned D3D/window absent");
  D3DPRESENT_PARAMETERS pp{};pp.Windowed=TRUE;pp.SwapEffect=D3DSWAPEFFECT_DISCARD;pp.hDeviceWindow=window;pp.BackBufferWidth=32;pp.BackBufferHeight=32;pp.PresentationInterval=D3DPRESENT_INTERVAL_IMMEDIATE;
  hr(api->CreateDevice(0,D3DDEVTYPE_HAL,window,0x24,&pp,&device));if(control()&0xf00)throw std::runtime_error("Device precision not24 nearest");
  for(auto p:{std::pair<D3DRENDERSTATETYPE,DWORD>{D3DRS_ZENABLE,FALSE},{D3DRS_LIGHTING,FALSE},{D3DRS_CULLMODE,D3DCULL_NONE},{D3DRS_ALPHATESTENABLE,FALSE},{D3DRS_ALPHABLENDENABLE,TRUE},{D3DRS_SRCBLEND,D3DBLEND_SRCALPHA},{D3DRS_DESTBLEND,D3DBLEND_INVSRCALPHA},{D3DRS_SEPARATEALPHABLENDENABLE,FALSE},{D3DRS_SRGBWRITEENABLE,FALSE}})hr(device->SetRenderState(p.first,p.second));
  for(auto p:{std::pair<D3DTEXTURESTAGESTATETYPE,DWORD>{D3DTSS_COLOROP,D3DTOP_MODULATE},{D3DTSS_COLORARG1,D3DTA_TEXTURE},{D3DTSS_COLORARG2,D3DTA_DIFFUSE},{D3DTSS_ALPHAOP,D3DTOP_MODULATE},{D3DTSS_ALPHAARG1,D3DTA_TEXTURE},{D3DTSS_ALPHAARG2,D3DTA_DIFFUSE}})hr(device->SetTextureStageState(0,p.first,p.second));
  hr(device->SetTextureStageState(1,D3DTSS_COLOROP,D3DTOP_DISABLE));
  for(auto p:{std::pair<D3DSAMPLERSTATETYPE,DWORD>{D3DSAMP_ADDRESSU,D3DTADDRESS_CLAMP},{D3DSAMP_ADDRESSV,D3DTADDRESS_CLAMP},{D3DSAMP_MINFILTER,D3DTEXF_LINEAR},{D3DSAMP_MAGFILTER,D3DTEXF_LINEAR},{D3DSAMP_MIPFILTER,D3DTEXF_NONE},{D3DSAMP_SRGBTEXTURE,FALSE}})hr(device->SetSamplerState(0,p.first,p.second));
  hr(device->CreateVertexBuffer(112,D3DUSAGE_WRITEONLY,0x144,D3DPOOL_MANAGED,&vb,nullptr));
  {
   Surface a,b,out;prepare(device,a);prepare(device,b);prepare(device,out);
   for(unsigned side=0;side<2;side++){
    IDirect3DTexture9* source=nullptr;hr(device->CreateTexture(256,1,1,0,D3DFMT_A8R8G8B8,D3DPOOL_MANAGED,&source,nullptr));D3DLOCKED_RECT rect{};hr(source->LockRect(0,&rect,nullptr,0));
    for(unsigned x=0;x<256;x++)reinterpret_cast<DWORD*>(rect.pBits)[x]=side?((255-x)<<24)|(59<<16)|((255-x)<<8)|181:(x<<24)|(x<<16)|(203<<8)|71;
    hr(source->UnlockRect(0));select(device,side?b:a);hr(device->BeginScene());draw(device,vb,source,0xffffffff);hr(device->EndScene());source->Release();
   }
   std::ofstream output(argv[2],std::ios::binary);
   for(const auto& in:inputs){auto value=sample(in);select(device,out);hr(device->BeginScene());draw(device,vb,a.texture,0xffffffff);draw(device,vb,b.texture,value.argb);hr(device->EndScene());
    hr(device->GetRenderTargetData(out.surface,out.readback));D3DLOCKED_RECT rect{};hr(out.readback->LockRect(&rect,nullptr,D3DLOCK_READONLY));
    for(unsigned x=0;x<256;x++){DWORD v=reinterpret_cast<DWORD*>(rect.pBits)[x];unsigned char rgba[]={static_cast<unsigned char>(v>>16),static_cast<unsigned char>(v>>8),static_cast<unsigned char>(v),static_cast<unsigned char>(v>>24)};output.write(reinterpret_cast<char*>(rgba),4);}
    hr(out.readback->UnlockRect());
   }
   output.close();if(!output)throw std::runtime_error("Owned pixels write failed");
  }
  vb->Release();device->Release();api->Release();DestroyWindow(window);std::cout<<"PASS native-shaped fallback rows="<<inputs.size()<<"\n";return 0;
 }catch(const std::exception& e){std::cerr<<e.what()<<"\n";if(vb)vb->Release();if(device)device->Release();if(api)api->Release();if(window)DestroyWindow(window);return 1;}
}
