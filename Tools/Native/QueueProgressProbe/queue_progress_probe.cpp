// Owned x86 instruction-level arithmetic oracle. Never executes original game.
#include <windows.h>
#include <d3d9.h>
#include <cstdint>
#include <cstring>
#include <fstream>
#include <iostream>
#include <vector>
#include <stdexcept>
#include <string>
struct Input {std::uint32_t clock;std::int32_t start,delay,duration,force;};
struct Result {std::uint32_t pending,bits,argb,restored;};
static_assert(sizeof(Input)==20&&sizeof(Result)==16,"Numeric fixture layout");
unsigned short control(){unsigned short value;__asm {fnstcw value}return value;}
void setControl(unsigned short value){__asm {fldcw value}}
std::uint32_t alpha(float value){
 unsigned short saved=control(),truncate=saved|0xc00;double scale=255.0;std::int64_t integer;
 __asm {
  fld value
  fmul scale
  fldcw truncate
  fistp integer
  fldcw saved
 }
 return (static_cast<std::uint32_t>(integer)<<24)|0xffffffu;
}
Result sample(const Input& in){
 // ADD wraps; comparisons signed. x87 FIADD keeps sum unwrapped.
 const auto delayed=static_cast<std::int32_t>(static_cast<std::uint32_t>(in.start)+static_cast<std::uint32_t>(in.delay));
 const auto end=static_cast<std::int32_t>(static_cast<std::uint32_t>(delayed)+static_cast<std::uint32_t>(in.duration));
 const auto clock=static_cast<std::int32_t>(in.clock);float progress=0;
 const bool pending=clock<end&&in.force!=1;
 if(!pending)progress=1;
 else if(clock>delayed){
  const auto start=in.start,delay=in.delay,duration=in.duration;float unsignedBias=4294967296.0f;
  __asm {fild clock}
  if(clock<0){__asm {fadd unsignedBias}}
  __asm {
   fild start
   fiadd delay
   fsubp st(1),st(0)
   fidiv duration
   fstp progress
  }
 }
 Result result{pending?1u:0u,0,alpha(progress),0};std::memcpy(&result.bits,&progress,4);return result;
}
template<class T> std::vector<T> load(const std::wstring& path){
 std::ifstream input(path,std::ios::binary|std::ios::ate);if(!input)throw std::runtime_error("Numeric input missing");
 const auto size=input.tellg();if(size<0||size%sizeof(T))throw std::runtime_error("Numeric fixture size invalid");
 std::vector<T> rows(static_cast<std::size_t>(size)/sizeof(T));input.seekg(0);
 input.read(reinterpret_cast<char*>(rows.data()),size);if(!input)throw std::runtime_error("Numeric read failed");return rows;
}
int wmain(int argc,wchar_t** argv){
 try{
  if(argc!=3)throw std::runtime_error("Usage: queue_progress_probe <input-prefix> <output-prefix>");
  const auto inputs=load<Input>(std::wstring(argv[1])+L"-clocks.bin");
  const auto alphas=load<std::uint32_t>(std::wstring(argv[1])+L"-alphas.bin");
  const auto initial=control();std::cout<<"Initial owned x87 control="<<initial<<"\n";
  // Native00476E80 passes vertex mode20/40/80 OR multithread4, never preserve2.
  HWND window=CreateWindowExW(0,L"STATIC",L"Owned queue precision",WS_OVERLAPPED,0,0,32,32,nullptr,nullptr,GetModuleHandleW(nullptr),nullptr);
  if(!window)throw std::runtime_error("Owned hidden window failed");
  IDirect3D9* api=Direct3DCreate9(D3D_SDK_VERSION);IDirect3DDevice9* device=nullptr;
  D3DPRESENT_PARAMETERS pp{};pp.Windowed=TRUE;pp.SwapEffect=D3DSWAPEFFECT_DISCARD;pp.hDeviceWindow=window;
  pp.BackBufferWidth=32;pp.BackBufferHeight=32;pp.PresentationInterval=D3DPRESENT_INTERVAL_IMMEDIATE;
  HRESULT created=api?api->CreateDevice(0,D3DDEVTYPE_HAL,window,0x24,&pp,&device):E_FAIL;
  const auto deviceControl=control();if(device)device->Release();if(api)api->Release();DestroyWindow(window);setControl(initial);
  if(FAILED(created))throw std::runtime_error("Owned native-shaped CreateDevice failed "+std::to_string(created));
  if((deviceControl&0xf00)!=0||(deviceControl&0x3f)!=0x3f)throw std::runtime_error("Native-shaped device did not select single nearest/masked FPU");
  std::cout<<"Native-shaped device flags36 selected x87 control="<<deviceControl<<"\n";
  for(unsigned short precision:{0u,0x200u,0x300u}){
   // Profiles explicit nearest, masked exceptions; device-selected24 is proven separately.
   const auto selected=static_cast<unsigned short>((initial&~0xf00)|precision|0x3f);setControl(selected);
   std::ofstream out(std::wstring(argv[2])+L"-"+std::to_wstring(precision)+L".bin",std::ios::binary);
   for(const auto& input:inputs){auto result=sample(input);result.restored=control()==selected;
    if(!result.restored)throw std::runtime_error("Alpha conversion changed x87 control");
    out.write(reinterpret_cast<const char*>(&result),sizeof(result));}
   for(auto bits:alphas){float value;std::memcpy(&value,&bits,4);Result result{0,bits,alpha(value),control()==selected?1u:0u};
    if(!result.restored)throw std::runtime_error("Standalone alpha changed x87 control");
    out.write(reinterpret_cast<const char*>(&result),sizeof(result));}
   out.close();if(!out)throw std::runtime_error("Numeric result write failed");setControl(initial);
  }
  if(control()!=initial)throw std::runtime_error("Profile control not restored");
  std::cout<<"PASS owned arithmetic execution clocks="<<inputs.size()<<" alphas="<<alphas.size()<<"\n";return 0;
 }catch(const std::exception& error){std::cerr<<error.what()<<"\n";return 1;}
}
