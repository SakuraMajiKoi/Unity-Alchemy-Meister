// Owned system-API bootstrap proof; never loads/executes original game code.
#define WIN32_LEAN_AND_MEAN
#define NOMINMAX
#include <windows.h>
#include <mmsystem.h>
#include <mmreg.h>
#include <dsound.h>
#include <array>
#include <cstring>
#include <iostream>
#include <stdexcept>
#include <string>

namespace {
struct Failure { HRESULT result; const char* stage; };
void require(HRESULT result,const char* stage) { if(result!=DS_OK)throw Failure{result,stage}; }
template<class T> struct Com {
    T* value=nullptr;
    ~Com(){if(value)value->Release();}
};
struct Bootstrap {
    HMODULE library=nullptr;
    HWND window=nullptr;
    HINSTANCE instance=GetModuleHandleW(nullptr);
    Com<IDirectSound> device;
    Com<IDirectSoundBuffer> primary,secondary;
    std::array<HANDLE,53> events{}; //0048A7B0: 13*4 notifications plus retirement.
    HANDLE worker=nullptr;
    bool workerStarted=false,workerRetired=false;
    bool probeRetirementTimeout=false;
    ~Bootstrap() {
        if(worker){if(events[52])SetEvent(events[52]);if(!workerStarted)ResumeThread(worker);
            workerRetired=WaitForSingleObject(worker,1000)==WAIT_OBJECT_0;
            if(!workerRetired){
                // The worker references this owner. Never close its events or
                // release referenced storage while it can still execute.
                // This is an owned diagnostic process: OS process retirement
                // safely releases all handles without continuing destructors.
                std::cerr<<"Owned Sound worker retirement timeout; terminating helper.\n";
                TerminateProcess(GetCurrentProcess(),3);
            }
            CloseHandle(worker);}
        for(auto event:events)if(event)CloseHandle(event);
        if(secondary.value)secondary.value->Stop();
        if(primary.value)primary.value->Stop();
        // Release COM objects before unloading their system module.
        if(secondary.value){secondary.value->Release();secondary.value=nullptr;}
        if(primary.value){primary.value->Release();primary.value=nullptr;}
        if(device.value){device.value->Release();device.value=nullptr;}
        if(library)FreeLibrary(library);
        if(window)DestroyWindow(window);
        UnregisterClassW(L"KamidoriSound367Owned",instance);
    }
    static DWORD WINAPI serve(void* context) {
        auto self=static_cast<Bootstrap*>(context);
        if(self->probeRetirementTimeout)Sleep(INFINITE); // Explicit probe-only fault.
        // Empty constructor bank: native0048A570 has no buffer to refill.
        for(;;){auto result=WaitForMultipleObjects(53,self->events.data(),FALSE,INFINITE);
            if(result==52)return 0;
            if(result>=53)return 1;}
    }
    void open(int nativeLevel) {
        WNDCLASSW type{};type.lpfnWndProc=DefWindowProcW;type.hInstance=instance;
        type.lpszClassName=L"KamidoriSound367Owned";
        if(!RegisterClassW(&type))throw Failure{HRESULT_FROM_WIN32(GetLastError()),"register-window"};
        window=CreateWindowExW(WS_EX_TOOLWINDOW|WS_EX_NOACTIVATE,type.lpszClassName,L"",WS_POPUP,
            0,0,1,1,nullptr,nullptr,instance,nullptr);
        if(!window||IsWindowVisible(window))throw Failure{E_FAIL,"hidden-window"};
        library=LoadLibraryExW(L"dsound.dll",nullptr,LOAD_LIBRARY_SEARCH_SYSTEM32);
        if(!library)throw Failure{HRESULT_FROM_WIN32(GetLastError()),"system-module"};
        using Create=HRESULT(WINAPI*)(LPCGUID,LPDIRECTSOUND*,LPUNKNOWN);
        auto create=reinterpret_cast<Create>(GetProcAddress(library,"DirectSoundCreate"));
        if(!create)throw Failure{E_FAIL,"system-procedure"};
        require(create(nullptr,&device.value,nullptr),"device");
        const DWORD level=nativeLevel==0?DSSCL_EXCLUSIVE:nativeLevel==1?DSSCL_PRIORITY:DSSCL_NORMAL;
        require(device.value->SetCooperativeLevel(window,level),"cooperative-level");
        DSBUFFERDESC descriptor{};descriptor.dwSize=sizeof(descriptor);
        descriptor.dwFlags=DSBCAPS_PRIMARYBUFFER|DSBCAPS_CTRLVOLUME; //native81.
        require(device.value->CreateSoundBuffer(&descriptor,&primary.value,nullptr),"primary-buffer");
        require(primary.value->Play(0,0,DSBPLAY_LOOPING),"primary-play");
        WAVEFORMATEX format{};format.wFormatTag=WAVE_FORMAT_PCM;format.nChannels=1;
        format.nSamplesPerSec=44100;format.nAvgBytesPerSec=88200;format.nBlockAlign=2;format.wBitsPerSample=16;
        descriptor={};descriptor.dwSize=sizeof(descriptor);
        descriptor.dwFlags=DSBCAPS_LOCSOFTWARE|DSBCAPS_CTRLVOLUME|DSBCAPS_CTRLPOSITIONNOTIFY|
            DSBCAPS_GLOBALFOCUS|DSBCAPS_GETCURRENTPOSITION2; //native18188.
        descriptor.dwBufferBytes=88200;descriptor.lpwfxFormat=&format;
        require(device.value->CreateSoundBuffer(&descriptor,&secondary.value,nullptr),"secondary-buffer");
        void* first=nullptr;void* second=nullptr;DWORD firstBytes=0,secondBytes=0;
        require(secondary.value->Lock(0,88200,&first,&firstBytes,&second,&secondBytes,0),"secondary-lock");
        if(!first||firstBytes!=88200||secondBytes!=0){
            secondary.value->Unlock(first,firstBytes,second,secondBytes);
            throw Failure{E_FAIL,"native-lock-shape"};}
        std::memset(first,0,88200);
        require(secondary.value->Unlock(first,firstBytes,second,secondBytes),"secondary-unlock");
        require(secondary.value->Play(0,0,DSBPLAY_LOOPING),"secondary-play");
        for(auto& event:events){event=CreateEventW(nullptr,FALSE,FALSE,nullptr);
            if(!event)throw Failure{HRESULT_FROM_WIN32(GetLastError()),"auto-reset-event"};}
        DWORD id=0;worker=CreateThread(nullptr,0,serve,this,CREATE_SUSPENDED,&id);
        if(!worker)throw Failure{HRESULT_FROM_WIN32(GetLastError()),"notification-worker"};
        if(ResumeThread(worker)==DWORD(-1))throw Failure{HRESULT_FROM_WIN32(GetLastError()),"worker-resume"};
        workerStarted=true;
        if(!SetThreadPriority(worker,THREAD_PRIORITY_HIGHEST))throw Failure{HRESULT_FROM_WIN32(GetLastError()),"worker-priority"};
    }
    void retire() {
        if(!SetEvent(events[52]))throw Failure{HRESULT_FROM_WIN32(GetLastError()),"retire-signal"};
        if(WaitForSingleObject(worker,1000)!=WAIT_OBJECT_0)throw Failure{E_FAIL,"retire-wait"};
        DWORD code=1;if(!GetExitCodeThread(worker,&code)||code!=0)throw Failure{E_FAIL,"retire-result"};
        workerRetired=true;
    }
};
}

int wmain(int argc,wchar_t** argv) {
    SetErrorMode(0x8003);
    if(argc!=2&&argc!=3)return 1;
    try {
        const int level=std::stoi(argv[1]);
        const bool fault=argc==3&&std::wstring(argv[2])==L"--retirement-timeout";
        if(argc==3&&!fault)return 1;
        {Bootstrap owner;owner.probeRetirementTimeout=fault;owner.open(level);
            if(!fault)owner.retire();}
        std::cout<<"{\"status\":\"PASS_SCOPED_SYSTEM_SOUND_BOOTSTRAP\",\"pointerBytes\":"<<sizeof(void*)
            <<",\"nativeLevelInput\":"<<level<<",\"cooperativeLevel\":"<<(level==0?3:level==1?2:1)
            <<",\"primaryFlags\":129,\"secondaryFlags\":98696,\"secondaryBytes\":88200,"
              "\"channels\":1,\"sampleRate\":44100,\"sampleBits\":16,\"events\":53,\"workerRetired\":true,"
              "\"scope\":\"Owned hidden HWND/system DirectSound bootstrap and silent buffers. Empty channel bank; no original code/assets, streaming decoder, audio timing or C3 acceptance.\"}\n";
        return 0;
    } catch(const Failure& failure) {
        std::cerr<<"Sound bootstrap stage="<<failure.stage<<" HRESULT="<<std::hex<<static_cast<unsigned>(failure.result)<<"\n";
    } catch(const std::exception& failure) {std::cerr<<failure.what()<<"\n";}
    return 2;
}
