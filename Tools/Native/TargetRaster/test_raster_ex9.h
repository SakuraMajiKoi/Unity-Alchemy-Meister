// Included inside the anonymous namespace of sys4_target_raster.cpp, only with KAMIDORI_TEST_RASTER_EX9.
// Every device and every new Present result is reported on the process's standard output, which the test runner retains and checks.
#define KAMIDORI_TEST_RASTER_VARIANT "test-raster-ex9-dynamic-2"
void testReport(const char* what,unsigned long long a,unsigned long long b,unsigned long long c){
 char line[256];const int n=wsprintfA(line,"\r\nKAMIDORI_TEST_RASTER variant=%s shippedLibrary=False %s=%08lX counts=%lu/%lu\r\n",KAMIDORI_TEST_RASTER_VARIANT,what,static_cast<DWORD>(a),static_cast<DWORD>(b),static_cast<DWORD>(c));
 DWORD written;WriteFile(GetStdHandle(STD_OUTPUT_HANDLE),line,static_cast<DWORD>(n),&written,nullptr);
}
IDirect3D9* testCreateDirect3D(){IDirect3D9Ex* api=nullptr;return SUCCEEDED(Direct3DCreate9Ex(D3D_SDK_VERSION,&api))?api:nullptr;}
HRESULT testCreateDevice(IDirect3D9* api,D3DDEVTYPE type,HWND window,DWORD flags,D3DPRESENT_PARAMETERS* parameters,IDirect3DDevice9** output){
 IDirect3DDevice9Ex* device=nullptr;const HRESULT result=static_cast<IDirect3D9Ex*>(api)->CreateDeviceEx(D3DADAPTER_DEFAULT,type,window,flags,parameters,nullptr,&device);
 *output=device;testReport("device",static_cast<unsigned long>(result),parameters->BackBufferWidth,parameters->BackBufferHeight);return result;
}
// 0046B020 and the shipped library create a kind 0 source in the managed pool, whose new textures are empty on this system (measured,
// Tools/Artifacts/Save959/created-source). The Ex replacement, a dynamic texture, returned pictures of released textures: old digits under new ones.
HRESULT testCreatedContent(IDirect3DTexture9* texture,int height){
 D3DLOCKED_RECT rows{};const HRESULT result=texture->LockRect(0,&rows,nullptr,D3DLOCK_DISCARD);if(FAILED(result))return result;
 std::memset(rows.pBits,0,std::size_t(rows.Pitch)*height);return texture->UnlockRect(0);
}
std::map<HRESULT,unsigned long> testPresents;
HRESULT testPresent(IDirect3DDevice9* device){
 const HRESULT result=device->Present(nullptr,nullptr,nullptr,nullptr);const auto count=++testPresents[result];unsigned long all=0;for(auto& p:testPresents)all+=p.second;
 if(count==1||count%100==0)testReport("present",static_cast<unsigned long>(result),count,all);return result; // The caller sees the true result.
}
