// Numeric x86/x64 worker command proof; audio always restored to silence.
static void runAudioControlsProbe(const std::vector<BYTE>& bytes) {
    MovieControlQueue queue;MovieWorkerProbe shared;shared.controls=&queue;
    const DWORD host=GetCurrentThreadId();std::thread worker([&]{
        const auto hr=CoInitializeEx(nullptr,COINIT_MULTITHREADED);if(FAILED(hr)){shared.phase=6;return;}
        try{sampleProbe(bytes,false,0,false,&shared);}catch(const std::exception& e){std::cerr<<e.what()<<"\n";shared.phase=6;}CoUninitialize();});
    try {
        const auto prepared=GetTickCount64()+5000;while(shared.phase!=1){if(shared.phase==6||GetTickCount64()>prepared)throw std::runtime_error("Audio control readiness timeout");Sleep(1);}
        std::cout<<"{\"scope\":\"worker-audio:numeric-only:stopped-experiment:muted:not-native-opcode\",\"pointerBytes\":"<<sizeof(void*)<<",\"hostThread\":"<<host<<",\"replies\":[";bool first=true;
        auto command=[&](LONG kind,LONG operand=0,LONGLONG generation=1) {
            const auto began=preciseMilliseconds();const auto id=queue.Submit(kind,operand,generation);const auto submitMs=preciseMilliseconds()-began;
            MovieControlReply r{};const auto until=GetTickCount64()+5000;while(!queue.Copy(id,r)){if(shared.phase==6||GetTickCount64()>until)throw std::runtime_error("Audio control reply timeout");Sleep(1);}
            if(r.threadId==host)throw std::runtime_error("Audio COM executed on host");
            if(!first)std::cout<<",";first=false;
            std::cout<<"{\"id\":"<<id<<",\"kind\":"<<kind<<",\"operand\":"<<operand<<",\"generation\":"<<generation
                <<",\"hresult\":"<<r.operationResult<<",\"audioQueryHresult\":"<<r.audioQueryResult<<",\"audioRestoreHresult\":"<<r.audioRestoreResult
                <<",\"attempted\":"<<(r.audioAttempted?"true":"false")<<",\"before\":"<<r.attenuationBefore<<",\"after\":"<<r.attenuationAfter<<",\"restored\":"<<r.attenuationRestored
                <<",\"threadId\":"<<r.threadId<<",\"submitMs\":"<<submitMs<<",\"workerMs\":"<<r.workerMs<<",\"order\":[";
            bool firstOp=true;for(auto op:r.order){if(!firstOp)std::cout<<",";firstOp=false;std::cout<<op;}std::cout<<"]}";return r;
        };
        command(9);command(8,0); // Nonzero-attenuation experiment rejected while Paused.
        command(4);
        for(LONG attenuation:{-10000L,-1000L,0L,-13288L,1L,(-2147483647L-1)})command(8,attenuation);
        command(8,0,2);command(9);command(3);command(8,0);command(8,-10000);command(9);
        command(6);worker.join();
        if(shared.phase!=5||shared.runCalls!=1)throw std::runtime_error("Audio control retirement/run differs");
        std::cout<<"],\"phase\":"<<shared.phase.load()<<",\"runCalls\":"<<shared.runCalls.load()<<",\"decoderModules\":";decoderModules();std::cout<<"}\n";
    }catch(...){shared.command=2;if(worker.joinable())worker.join();throw;}
}
