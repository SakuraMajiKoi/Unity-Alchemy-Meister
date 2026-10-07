// Numeric host driver for owned-worker control commands. No frame buffers.
static void runControlsProbe(const std::vector<BYTE>& bytes,bool nativeEffects=false) {
    MovieControlQueue queue;MovieWorkerProbe shared;shared.controls=&queue;
    const DWORD hostThread=GetCurrentThreadId();std::thread worker([&]{
        const auto hr=CoInitializeEx(nullptr,COINIT_MULTITHREADED);if(FAILED(hr)){shared.phase=6;return;}
        try{sampleProbe(bytes,false,0,false,&shared);}catch(const std::exception& error){std::cerr<<error.what()<<"\n";shared.phase=6;}
        CoUninitialize();
    });
    try {
        const auto prepared=GetTickCount64();while(shared.phase!=1){if(shared.phase==6||GetTickCount64()-prepared>5000)throw std::runtime_error("Controlled readiness failed");Sleep(1);}
        std::cout<<"{\"scope\":\"owned-worker-controls:numeric-only:muted:no-buffer-reads:not-VM-entry\",\"pointerBytes\":"<<sizeof(void*)
            <<",\"hostThread\":"<<hostThread<<",\"replies\":[";bool first=true;
        auto command=[&](LONG kind,LONG operand=0,LONGLONG generation=1,double positionSeconds=0) {
            const auto submitted=preciseMilliseconds();const auto id=queue.Submit(kind,operand,generation,positionSeconds);const auto submitMs=preciseMilliseconds()-submitted;
            MovieControlReply reply{};const auto deadline=GetTickCount64()+5000;
            while(!queue.Copy(id,reply)){if(shared.phase==6||GetTickCount64()>deadline)throw std::runtime_error("Controlled reply timeout");Sleep(1);}
            if(reply.threadId==hostThread)throw std::runtime_error("COM command ran on host thread");
            if(!first)std::cout<<",";first=false;
            std::cout<<"{\"id\":"<<id<<",\"generation\":"<<generation<<",\"kind\":"<<kind<<",\"operand\":"<<operand
                <<",\"positionSeconds\":"<<positionSeconds<<",\"hresult\":"<<reply.operationResult<<",\"currentHresult\":"<<reply.currentResult<<",\"stopHresult\":"<<reply.stopResult
                <<",\"rateHresult\":"<<reply.rateResult<<",\"current\":"<<reply.current<<",\"stop\":"<<reply.stop<<",\"rate\":"<<reply.rate
                <<",\"stopCurrent\":"<<reply.stopCurrent<<",\"retainedFlags\":"<<reply.retainedFlags<<",\"threadId\":"<<reply.threadId
                <<",\"submitMs\":"<<submitMs<<",\"workerMs\":"<<reply.workerMs<<",\"order\":[";
            bool firstOperation=true;for(auto operation:reply.order){if(!firstOperation)std::cout<<",";firstOperation=false;std::cout<<operation;}std::cout<<"]}";
            return reply;
        };
        if(nativeEffects){
            command(14);command(12,0,1,0.250123456789);command(0);
            command(13,4);command(13,6);command(4);
            const auto fresh=command(14);command(12,0,1,fresh.stop-0.001);command(0);
            command(12,0,1,-0.001);command(12,0,2,0.777123456789);command(6);
        }else{
        command(0);command(1,250);
        for(LONG percent:{200,0,-100,50,100})command(2,percent);
        command(5); // Reject before EOF without Stop/Seek/Run.
        command(1,0,2); // Stale generation performs no COM operations.
        command(3,3);command(4);command(1,0);command(3,3);
        const auto until=GetTickCount64()+5000;while(shared.phase!=4){if(shared.phase==6||GetTickCount64()>until)throw std::runtime_error("Controlled first EOF timeout");Sleep(1);}
        command(0);const auto loop=command(5);
        if(FAILED(loop.operationResult)||loop.retainedFlags!=1)throw std::runtime_error("Controlled loop failed");
        const auto secondUntil=GetTickCount64()+5000;while(shared.phase!=4){if(shared.phase==6||GetTickCount64()>secondUntil)throw std::runtime_error("Controlled loop EOF timeout");Sleep(1);}
        command(0);command(6);}
        worker.join();
        if(shared.phase!=5||shared.runCalls!=(nativeEffects?2:3))throw std::runtime_error("Controlled retirement/run count differs");
        std::cout<<"],\"runCalls\":"<<shared.runCalls.load()<<",\"phase\":"<<shared.phase.load()<<",\"queries\":"<<shared.clockQueries.load()<<",\"decoderModules\":";
        decoderModules();std::cout<<"}\n";
    }catch(...){shared.command=2;if(worker.joinable())worker.join();throw;}
}
