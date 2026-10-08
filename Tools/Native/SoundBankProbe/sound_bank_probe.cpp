// Owned System32 bank/notification proof. Reuses the unchanged silent bootstrap.
// The bootstrap's empty worker is retired before this diagnostic bank worker.
// This transition is a fixture, not a claim about canonical startup ordering.
#define wmain sound_bootstrap367_unused_entry
#include "../SoundDeviceBootstrap/sound_device_probe.cpp"
#undef wmain
#include <initguid.h>
#include <atomic>

namespace {
struct Channel {
    Com<IDirectSoundBuffer> buffer;
    Com<IDirectSoundNotify> notify;
    CRITICAL_SECTION gate{};
    LONG counter=0;
    unsigned mask=0,callbacks=0;
    Channel(){InitializeCriticalSection(&gate);}
    ~Channel(){if(buffer.value)buffer.value->Stop();
        if(notify.value){notify.value->Release();notify.value=nullptr;}
        if(buffer.value){buffer.value->Release();buffer.value=nullptr;}
        DeleteCriticalSection(&gate);}
};
struct Bank {
    Bootstrap system;
    std::array<Channel,13> channels;
    std::atomic<bool> failed{false};
    HANDLE observed=nullptr;
    const DWORD bytes=176400; // Owned mono44100/16 fixture:2*avg88200.
    bool replacedWorker=false;
    ~Bank(){
        if(replacedWorker){
            SetEvent(system.events[52]);
            if(WaitForSingleObject(system.worker,1000)!=WAIT_OBJECT_0){
                std::cerr<<"Owned bank worker retirement timeout.\n";
                TerminateProcess(GetCurrentProcess(),3);}
            CloseHandle(system.worker);system.worker=nullptr;
        }
        if(observed)CloseHandle(observed);
        // Channel storage lives until worker retirement, before system teardown.
    }
    void silence(Channel& channel,int notification){
        const DWORD previous=((notification+3)&3)*bytes/4;
        const DWORD count=bytes/4;
        void* first=nullptr;void* second=nullptr;DWORD firstBytes=0,secondBytes=0;
        require(channel.buffer.value->Lock(previous,count,&first,&firstBytes,&second,&secondBytes,0),"bank-lock");
        if(!first||firstBytes!=count||secondBytes){
            channel.buffer.value->Unlock(first,firstBytes,second,secondBytes);
            throw Failure{E_FAIL,"bank-contiguous-lock"};}
        std::memset(first,0,count);
        require(channel.buffer.value->Unlock(first,firstBytes,second,secondBytes),"bank-unlock");
    }
    static DWORD WINAPI serve(void* context){
        auto self=static_cast<Bank*>(context);
        try{
            for(;;){DWORD event=WaitForMultipleObjects(53,self->system.events.data(),FALSE,INFINITE);
                if(event==52)return 0;
                if(event>=52)throw Failure{E_FAIL,"bank-event"};
                auto& channel=self->channels[event>>2];
                EnterCriticalSection(&channel.gate);InterlockedIncrement(&channel.counter);
                try{self->silence(channel,event&3);channel.mask|=1u<<(event&3);channel.callbacks++;}
                catch(...){InterlockedDecrement(&channel.counter);LeaveCriticalSection(&channel.gate);throw;}
                InterlockedDecrement(&channel.counter);LeaveCriticalSection(&channel.gate);
                SetEvent(self->observed);
            }
        }catch(...){self->failed=true;SetEvent(self->observed);return 1;}
    }
    void open(){
        system.open(1);system.retire();CloseHandle(system.worker);system.worker=nullptr;
        observed=CreateEventW(nullptr,FALSE,FALSE,nullptr);
        if(!observed)throw Failure{E_FAIL,"bank-observation-event"};
        WAVEFORMATEX format{};format.wFormatTag=1;format.nChannels=1;format.nSamplesPerSec=44100;
        format.nAvgBytesPerSec=88200;format.nBlockAlign=2;format.wBitsPerSample=16;
        // SDK GUID, not any original vtable/address.
        const GUID notificationId={0xb0210783,0x89cd,0x11d0,{0xaf,0x08,0x00,0xa0,0xc9,0x25,0xcd,0x16}};
        for(unsigned slot=0;slot<13;slot++){
            auto& channel=channels[slot];
            DSBUFFERDESC description{};description.dwSize=sizeof(description);
            description.dwFlags=0x18188;description.dwBufferBytes=bytes;description.lpwfxFormat=&format;
            require(system.device.value->CreateSoundBuffer(&description,&channel.buffer.value,nullptr),"bank-buffer");
            require(channel.buffer.value->QueryInterface(notificationId,reinterpret_cast<void**>(&channel.notify.value)),"bank-notify-interface");
            std::array<DSBPOSITIONNOTIFY,4> positions{};
            for(unsigned part=0;part<4;part++){positions[part].dwOffset=part*bytes/4;positions[part].hEventNotify=system.events[slot*4+part];}
            require(channel.notify.value->SetNotificationPositions(4,positions.data()),"bank-notifications");
            // All buffer bytes are owned zero PCM. Prefill1..3 has native shape;
            // segment0 is also zeroed to prevent diagnostic uninitialized audio.
            for(int part=0;part<4;part++)silence(channel,part);
        }
        system.worker=CreateThread(nullptr,0,serve,this,CREATE_SUSPENDED,nullptr);
        if(!system.worker)throw Failure{E_FAIL,"bank-worker"};
        replacedWorker=true;
        if(ResumeThread(system.worker)==DWORD(-1))throw Failure{E_FAIL,"bank-worker-resume"};
        if(!SetThreadPriority(system.worker,THREAD_PRIORITY_HIGHEST))throw Failure{E_FAIL,"bank-worker-priority"};
        for(auto& channel:channels)require(channel.buffer.value->Play(0,0,DSBPLAY_LOOPING),"bank-play");
    }
    unsigned verify(){
        DWORD began=GetTickCount();
        for(;;){
            if(failed)throw Failure{E_FAIL,"bank-worker-callback"};
            unsigned complete=0;
            for(auto& channel:channels){EnterCriticalSection(&channel.gate);
                complete+=channel.mask==15;
                LeaveCriticalSection(&channel.gate);}
            if(complete==13)break;
            if(GetTickCount()-began>=6000)throw Failure{E_FAIL,"bank-callback-deadline"};
            WaitForSingleObject(observed,100);
        }
        unsigned total=0;
        for(auto& channel:channels){EnterCriticalSection(&channel.gate);
            total+=channel.callbacks;
            if(channel.counter!=0){LeaveCriticalSection(&channel.gate);throw Failure{E_FAIL,"bank-counter"};}
            DWORD status=0;
            try{require(channel.buffer.value->Stop(),"bank-stop");
                require(channel.buffer.value->GetStatus(&status),"bank-status");}
            catch(...){LeaveCriticalSection(&channel.gate);throw;}
            LeaveCriticalSection(&channel.gate);
            if(status&DSBSTATUS_PLAYING)throw Failure{E_FAIL,"bank-still-playing"};
        }
        return total;
    }
};
}
int wmain(){
    SetErrorMode(0x8003);
    try{unsigned callbacks;{Bank owner;owner.open();callbacks=owner.verify();owner.system.retire();
            if(owner.failed)throw Failure{E_FAIL,"bank-final-worker-status"};}
        std::cout<<"{\"status\":\"PASS_SCOPED_SYSTEM_SOUND_BANK\",\"pointerBytes\":"<<sizeof(void*)
            <<",\"channels\":13,\"notifications\":52,\"ringBytes\":176400,\"callbacks\":"<<callbacks
            <<",\"workerRetired\":true,\"scope\":\"Owned silent System32 bank/notification/lock/stop/retirement fixture; no decoder, native bank-policy/adoption, Unity Sound, audio timing, persistence or C3 acceptance.\"}\n";return 0;
    }catch(const Failure& f){std::cerr<<"Bank stage="<<f.stage<<" HRESULT="<<std::hex<<static_cast<unsigned>(f.result)<<"\n";}
    catch(const std::exception& f){std::cerr<<f.what()<<"\n";}
    return 2;
}
