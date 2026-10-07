#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#include <d3d9.h>
#include <cstdint>
#include <cstdio>
#include <cstring>
#include <memory>
#include <vector>
#include <algorithm>
template<class T>struct Owned{T* p=nullptr;~Owned(){if(p)p->Release();}T** put(){return &p;}};
struct Failure{HRESULT value;};static void check(HRESULT value){if(FAILED(value))throw Failure{value};}
struct Vertex{float x,y,z;DWORD color;float u,v;};static_assert(sizeof(Vertex)==24,"Native stride");
struct Packet{uint32_t tile,blend,quads;D3DMATRIX projection;Vertex vertices[16];};static_assert(sizeof(Packet)==460,"Packed sprite fixture");
int wmain(int argc,wchar_t** argv){
 SetErrorMode(0x8003);if(argc!=3)return 2;FILE *input=nullptr,*output=nullptr;HWND window=nullptr;
 try{
  if(_wfopen_s(&input,argv[1],L"rb")||_wfopen_s(&output,argv[2],L"wb"))return 3;
  uint32_t header[8];if(fread(header,sizeof(header),1,input)!=1||(header[0]!=0x3333324d&&header[0]!=0x3433324d)||header[1]>1000)return 4;
  const auto width=header[2],height=header[3],sw=header[4],sh=header[5],edge=header[6];
  std::vector<uint8_t> pixels(header[7]);if(fread(pixels.data(),pixels.size(),1,input)!=1)return 5;
  window=CreateWindowExW(0,L"STATIC",L"Owned sprite vertex oracle",WS_OVERLAPPED,0,0,32,32,nullptr,nullptr,GetModuleHandleW(nullptr),nullptr);if(!window){fprintf(stderr,"Owned hidden window failure %lu\n",GetLastError());return 6;}
  Owned<IDirect3D9> api;api.p=Direct3DCreate9(D3D_SDK_VERSION);if(!api.p)return 7;
  D3DPRESENT_PARAMETERS pp{};pp.Windowed=TRUE;pp.SwapEffect=D3DSWAPEFFECT_DISCARD;pp.hDeviceWindow=window;pp.BackBufferWidth=32;pp.BackBufferHeight=32;pp.PresentationInterval=D3DPRESENT_INTERVAL_IMMEDIATE;
  Owned<IDirect3DDevice9> device;HRESULT result=D3DERR_NOTAVAILABLE;
  for(DWORD mode:{D3DCREATE_HARDWARE_VERTEXPROCESSING,D3DCREATE_MIXED_VERTEXPROCESSING,D3DCREATE_SOFTWARE_VERTEXPROCESSING}){result=api.p->CreateDevice(D3DADAPTER_DEFAULT,D3DDEVTYPE_HAL,window,mode|D3DCREATE_FPU_PRESERVE|D3DCREATE_MULTITHREADED,&pp,device.put());if(SUCCEEDED(result))break;}
  check(result);
  std::vector<std::unique_ptr<Owned<IDirect3DTexture9>>> textures;
  for(unsigned y=0;y<sh;y+=edge)for(unsigned x=0;x<sw;x+=edge){
   auto texture=std::make_unique<Owned<IDirect3DTexture9>>();auto tw=std::min(edge,sw-x),th=std::min(edge,sh-y);
   check(device.p->CreateTexture(tw,th,1,0,D3DFMT_A8R8G8B8,D3DPOOL_MANAGED,texture->put(),nullptr));D3DSURFACE_DESC desc{};check(texture->p->GetLevelDesc(0,&desc));if(desc.Width!=tw||desc.Height!=th){fprintf(stderr,"Owned child dimensions requested%ux%u actual%ux%u\n",tw,th,desc.Width,desc.Height);return 8;}
   D3DLOCKED_RECT locked{};check(texture->p->LockRect(0,&locked,nullptr,0));
   for(unsigned yy=0;yy<th;yy++)for(unsigned xx=0;xx<tw;xx++){auto* p=pixels.data()+((y+yy)*sw+x+xx)*4;reinterpret_cast<DWORD*>(static_cast<uint8_t*>(locked.pBits)+yy*locked.Pitch)[xx]=(DWORD(p[3])<<24)|(DWORD(p[0])<<16)|(DWORD(p[1])<<8)|p[2];}
   check(texture->p->UnlockRect(0));textures.push_back(std::move(texture));
  }
  Owned<IDirect3DTexture9> target;Owned<IDirect3DSurface9> surface,readback;
  check(device.p->CreateTexture(width,height,1,D3DUSAGE_RENDERTARGET,D3DFMT_A8R8G8B8,D3DPOOL_DEFAULT,target.put(),nullptr));check(target.p->GetSurfaceLevel(0,surface.put()));check(device.p->CreateOffscreenPlainSurface(width,height,D3DFMT_A8R8G8B8,D3DPOOL_SYSTEMMEM,readback.put(),nullptr));
  check(device.p->SetRenderTarget(0,surface.p));D3DVIEWPORT9 viewport{0,0,width,height,0,1};check(device.p->SetViewport(&viewport));
  for(auto pair:{std::pair<D3DRENDERSTATETYPE,DWORD>{D3DRS_ZENABLE,FALSE},{D3DRS_LIGHTING,FALSE},{D3DRS_CULLMODE,D3DCULL_NONE},{D3DRS_ALPHATESTENABLE,FALSE},{D3DRS_ALPHABLENDENABLE,TRUE},{D3DRS_SRCBLEND,D3DBLEND_SRCALPHA},{D3DRS_SEPARATEALPHABLENDENABLE,FALSE},{D3DRS_BLENDOP,D3DBLENDOP_ADD}})check(device.p->SetRenderState(pair.first,pair.second));
  for(auto pair:{std::pair<D3DTEXTURESTAGESTATETYPE,DWORD>{D3DTSS_COLOROP,D3DTOP_MODULATE},{D3DTSS_COLORARG1,D3DTA_TEXTURE},{D3DTSS_COLORARG2,D3DTA_DIFFUSE},{D3DTSS_ALPHAOP,D3DTOP_MODULATE},{D3DTSS_ALPHAARG1,D3DTA_TEXTURE},{D3DTSS_ALPHAARG2,D3DTA_DIFFUSE}})check(device.p->SetTextureStageState(0,pair.first,pair.second));check(device.p->SetTextureStageState(1,D3DTSS_COLOROP,D3DTOP_DISABLE));
  for(auto pair:{std::pair<D3DSAMPLERSTATETYPE,DWORD>{D3DSAMP_ADDRESSU,D3DTADDRESS_CLAMP},{D3DSAMP_ADDRESSV,D3DTADDRESS_CLAMP},{D3DSAMP_MINFILTER,D3DTEXF_LINEAR},{D3DSAMP_MAGFILTER,D3DTEXF_LINEAR},{D3DSAMP_MIPFILTER,D3DTEXF_NONE}})check(device.p->SetSamplerState(0,pair.first,pair.second));
  D3DMATRIX identity{};identity._11=identity._22=identity._33=identity._44=1;check(device.p->SetTransform(D3DTS_WORLD,&identity));check(device.p->SetTransform(D3DTS_VIEW,&identity));check(device.p->SetFVF(D3DFVF_XYZ|D3DFVF_DIFFUSE|D3DFVF_TEX1));
  Owned<IDirect3DVertexBuffer9> vb;Owned<IDirect3DIndexBuffer9> ib;check(device.p->CreateVertexBuffer(16*sizeof(Vertex),0,D3DFVF_XYZ|D3DFVF_DIFFUSE|D3DFVF_TEX1,D3DPOOL_MANAGED,vb.put(),nullptr));check(device.p->CreateIndexBuffer(24*sizeof(WORD),0,D3DFMT_INDEX16,D3DPOOL_MANAGED,ib.put(),nullptr));
  void* data=nullptr;check(ib.p->Lock(0,0,&data,0));for(unsigned q=0;q<4;q++){auto* indices=static_cast<WORD*>(data)+q*6;WORD v=q*4;indices[0]=v;indices[1]=v+1;indices[2]=v+2;indices[3]=v+2;indices[4]=v+1;indices[5]=v+3;}check(ib.p->Unlock());check(device.p->SetIndices(ib.p));check(device.p->SetStreamSource(0,vb.p,0,sizeof(Vertex)));
  fwrite(header+1,4,3,output);std::vector<uint8_t> rgba(width*height*4);
  for(unsigned n=0;n<header[1];n++){
   uint32_t groups=1;if(header[0]==0x3433324d&&fread(&groups,4,1,input)!=1)return 13;if(groups<1||groups>16)return 14;
   check(device.p->Clear(0,nullptr,D3DCLEAR_TARGET,0,1,0));
   for(uint32_t group=0;group<groups;group++){
   Packet p;if(fread(&p,sizeof(p),1,input)!=1||p.tile>=textures.size()||p.quads<1||p.quads>4||p.blend>1)return 9;
   check(device.p->SetTexture(0,textures[p.tile]->p));check(device.p->SetRenderState(D3DRS_DESTBLEND,p.blend?D3DBLEND_ONE:D3DBLEND_INVSRCALPHA));check(device.p->SetTransform(D3DTS_PROJECTION,&p.projection));
   check(vb.p->Lock(0,p.quads*4*sizeof(Vertex),&data,0));memcpy(data,p.vertices,p.quads*4*sizeof(Vertex));check(vb.p->Unlock());check(device.p->BeginScene());check(device.p->DrawIndexedPrimitive(D3DPT_TRIANGLELIST,0,0,p.quads*4,0,p.quads*2));check(device.p->EndScene());
   }
   check(device.p->GetRenderTargetData(surface.p,readback.p));D3DLOCKED_RECT locked{};check(readback.p->LockRect(&locked,nullptr,D3DLOCK_READONLY));
   for(unsigned y=0;y<height;y++)for(unsigned x=0;x<width;x++){auto color=reinterpret_cast<DWORD*>(static_cast<uint8_t*>(locked.pBits)+y*locked.Pitch)[x];auto* pixel=rgba.data()+(y*width+x)*4;pixel[0]=color>>16;pixel[1]=color>>8;pixel[2]=color;pixel[3]=color>>24;}
   check(readback.p->UnlockRect());if(fwrite(rgba.data(),rgba.size(),1,output)!=1)return 10;
  }
  fclose(input);fclose(output);DestroyWindow(window);return 0;
 }catch(Failure failure){fprintf(stderr,"Owned sprite vertex HRESULT0x%08X\n",unsigned(failure.value));if(input)fclose(input);if(output)fclose(output);if(window)DestroyWindow(window);return 11;}catch(...){if(window)DestroyWindow(window);return 12;}
}
