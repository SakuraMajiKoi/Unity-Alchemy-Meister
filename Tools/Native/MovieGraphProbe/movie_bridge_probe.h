// Owned-pipe research ABI v1, not a native game API or shipping backend.
// Decoder callbacks retain copies; pipe writes never run on a decoder callback.
static void bridgeRead(void* output,DWORD size) {
    auto* bytes=(BYTE*)output;
    while(size){DWORD count=0;if(!ReadFile(GetStdHandle(STD_INPUT_HANDLE),bytes,size,&count,nullptr)||!count)throw std::runtime_error("Bridge input ended");bytes+=count;size-=count;}
}
static void bridgeWrite(const void* input,DWORD size) {
    const auto* bytes=(const BYTE*)input;
    while(size){DWORD count=0;if(!WriteFile(GetStdHandle(STD_OUTPUT_HANDLE),bytes,size,&count,nullptr)||!count)throw std::runtime_error("Bridge output ended");bytes+=count;size-=count;}
}
template<class T>static void bridgeValue(const T& value){bridgeWrite(&value,sizeof(value));}
static void bridgeFrame(DWORD kind,LONGLONG generation,LONGLONG sequence,const CapturedMovieFrame& frame) {
    bridgeValue(kind);bridgeValue(generation);bridgeValue(sequence);bridgeValue(frame.start);
    const DWORD length=(DWORD)frame.rgba.size();bridgeValue(length);bridgeWrite(frame.rgba.data(),length);
}
static void runBridgeProbe(const std::vector<BYTE>& bytes,LONG width,LONG height,LONGLONG generation) {
    if(sizeof(void*)!=4||generation<=0)throw std::runtime_error("Bridge requires x86 positive generation");
    MovieWorkerProbe shared;MovieCaptureRequest capture(width,height,L"");
    std::thread worker([&]{
        const auto hr=CoInitializeEx(nullptr,COINIT_MULTITHREADED);
        if(FAILED(hr)){shared.phase=6;return;}
        try{sampleProbe(bytes,false,0,false,&shared,&capture);}catch(const std::exception& error){std::cerr<<error.what()<<"\n";shared.phase=6;}
        CoUninitialize();
    });
    try {
        // All fixed ABI fields are Windows little endian and explicit widths.
        const DWORD magic=0x31424D4B;bridgeValue(magic); // "KMB1", research protocol.
        const auto began=preciseMilliseconds();bool readySent=false;size_t next=0;
        while(preciseMilliseconds()-began<15000) {
            DWORD available=0;
            if(!PeekNamedPipe(GetStdHandle(STD_INPUT_HANDLE),nullptr,0,nullptr,&available,nullptr)){shared.command=2;break;}
            if(available){BYTE command=0;bridgeRead(&command,1);if(command==1){if(shared.phase!=1)throw std::runtime_error("Bridge start before readiness");shared.command=1;}else if(command==2){shared.command=2;break;}else throw std::runtime_error("Unknown bridge command");}
            if(shared.phase==6)throw std::runtime_error("Bridge graph failed");
            CapturedMovieFrame frame;
            if(!readySent&&shared.phase==1&&capture.delivered.Copy(0,frame)){bridgeFrame(1,generation,0,frame);readySent=true;}
            while(capture.rendered.Copy(next,frame)){bridgeFrame(2,generation,(LONGLONG)next,frame);++next;}
            const DWORD kind=3;bridgeValue(kind);bridgeValue(generation);
            const LONG phase=shared.phase;const double current=shared.current,stop=shared.stop;
            bridgeValue(phase);bridgeValue(current);bridgeValue(stop);
            const LONG queries=shared.clockQueries;bridgeValue(queries);
            Sleep(1); // Research transport polling; no game/VM wait.
        }
        shared.command=2;worker.join();
        if(shared.phase!=5)throw std::runtime_error("Bridge graph not retired");
        const DWORD kind=4;bridgeValue(kind);bridgeValue(generation);bridgeValue(shared.runCalls.load());
    }catch(...){shared.command=2;if(worker.joinable())worker.join();throw;}
}
