// Isolated numeric phase telemetry on the existing control queue.
// No new pipe ABI, production backend, clock policy or audio policy.
static void runPhaseProbe(const std::vector<BYTE>& bytes,LONG width,LONG height,const wchar_t* directory,bool explicitSystemClock=false) {
    if(sizeof(void*)!=4)throw std::runtime_error("Phase baseline requires x86");
    MovieWorkerProbe shared;MovieControlQueue queue;MovieCaptureRequest capture(width,height,directory);
    queue.capture=&capture;shared.controls=&queue;
    const auto began=preciseMilliseconds();
    std::thread worker([&]{const auto hr=CoInitializeEx(nullptr,COINIT_MULTITHREADED);
        if(FAILED(hr)){shared.phase=6;return;}
        try{sampleProbe(bytes,false,0,false,&shared,&capture,false,explicitSystemClock);}catch(const std::exception& e){std::cerr<<e.what()<<"\n";shared.phase=6;}
        shared.audioTrace=nullptr;CoUninitialize();});
    auto wait=[&](LONGLONG id){MovieControlReply reply{};const auto deadline=preciseMilliseconds()+5000;
        while(!queue.Copy(id,reply)&&preciseMilliseconds()<deadline){if(shared.phase==6)throw std::runtime_error("Phase graph failed");Sleep(1);}
        if(reply.request.id!=id||reply.request.generation!=1)throw std::runtime_error("Phase correlated reply missing");return reply;};
    auto command=[&](LONG kind){return wait(queue.Submit(kind));};
    try {
        while(shared.phase==0&&preciseMilliseconds()-began<5000)Sleep(1);
        if(shared.phase!=1||shared.runCalls!=0)throw std::runtime_error("Phase preparation ran or failed");
        std::cout<<"{\"scope\":\"x86-owned-queue:approved-muted:diagnostic-reprepare:not-native-process\",\"explicitSystemClock\":"<<(explicitSystemClock?"true":"false")<<",\"prepareMs\":"<<preciseMilliseconds()-began<<",\"trials\":[";
        for(int epoch=0;epoch<3;++epoch) {
            const auto audioEpochStart=epoch?shared.audioTrace->Count():0;
            if(epoch){const auto prepared=command(7);require(prepared.operationResult,"PhaseReprepare");if(prepared.current!=0||prepared.stop!=.9970056)throw std::runtime_error("Phase reprepare metadata differs");}
            CapturedMovieFrame first;if(!capture.delivered.Copy(0,first)||first.playbackPass!=queue.playbackPass)throw std::runtime_error("Phase prepared pixels missing");
            const auto file=std::wstring(directory)+L"/first-"+std::to_wstring(epoch)+L".rgba";
            {std::ofstream output(file,std::ios::binary);output.write((const char*)first.rgba.data(),first.rgba.size());if(!output)throw std::runtime_error("Phase first-frame evidence failed");}
            const auto before=command(9);if(before.attenuationAfter!=-10000)throw std::runtime_error("Phase mute differs");
            const auto hostAt=preciseMilliseconds();const auto id=queue.Submit(3);const auto submitMs=preciseMilliseconds()-hostAt;
            const auto run=wait(id);const auto ackMs=preciseMilliseconds()-hostAt;
            require(run.operationResult,"PhaseRun");require(run.currentResult,"PhaseCurrent");require(run.stopResult,"PhaseStop");require(run.rateResult,"PhaseRate");
            if(run.playbackPass!=first.playbackPass||run.stop!=.9970056)throw std::runtime_error("Phase completed reply identity differs");
            const auto state=command(10);require(state.operationResult,"PhaseGraphState");if(state.graphState!=State_Running)throw std::runtime_error("Phase graph not running");
            const auto deadline=preciseMilliseconds()+5000;
            while(shared.phase==3&&preciseMilliseconds()<deadline)Sleep(1);
            // Atomic phase is only a polling hint. One fresh correlated query owns EOF proof.
            auto end=command(0);
            if(end.current<end.stop)throw std::runtime_error("Phase EOF timeout");
            // Worker owns COM; metadata reads are lock-protected and graph stays alive.
            CapturedMovieFrame rendered;if(!capture.rendered.Copy(run.renderedBefore,rendered)||rendered.playbackPass!=run.playbackPass)throw std::runtime_error("Phase first rendered sample missing");
            const auto audioAt=shared.audioTrace->ObservedAt(run.audioBefore);
            const auto firstAudioAt=shared.audioTrace->ObservedAt(audioEpochStart);
            const auto audioTotal=shared.audioTrace->Count();
            if(firstAudioAt==0)throw std::runtime_error("Phase audio delivery metadata missing");
            const auto stopped=command(4);require(stopped.operationResult,"PhaseFinalStop");
            const auto muted=command(9);if(muted.attenuationAfter!=-10000)throw std::runtime_error("Phase final mute differs");
            if(epoch)std::cout<<",";
            std::cout<<"{\"epoch\":"<<epoch<<",\"requestId\":"<<id<<",\"pass\":"<<run.playbackPass<<",\"hresult\":"<<run.operationResult
                <<",\"submitMs\":"<<submitMs<<",\"ackMs\":"<<ackMs<<",\"workerMs\":"<<run.workerMs<<",\"muteMs\":"<<run.muteMs<<",\"runMs\":"<<run.runMs
                <<",\"postCurrentMs\":"<<run.postCurrentMs<<",\"postStopMs\":"<<run.postStopMs<<",\"postRateMs\":"<<run.postRateMs
                <<",\"stateMs\":"<<state.stateMs<<",\"state\":"<<state.graphState<<",\"stopSeconds\":"<<run.stop
                <<",\"firstRenderedFromRunMs\":"<<rendered.observedMs-run.runBeginMs<<",\"firstRenderedStart100ns\":"<<rendered.start
                <<",\"firstAudioDeliveredFromRunMs\":"<<firstAudioAt-run.runBeginMs<<",\"audioTotal\":"<<audioTotal<<",\"audioEpochStart\":"<<audioEpochStart
                <<",\"firstSubsequentAudioFromRunMs\":";
            if(audioAt)std::cout<<audioAt-run.runBeginMs;else std::cout<<"null";
            std::cout<<",\"renderedBefore\":"<<run.renderedBefore<<",\"audioBefore\":"<<run.audioBefore<<"}";
        }
        shared.command=2;worker.join();if(shared.phase!=5||shared.runCalls!=3)throw std::runtime_error("Phase retirement/Run count differs");
        std::cout<<"],\"runCalls\":3,\"finalPhase\":5,\"verifiedVolume\":-10000}\n";
    }catch(...){shared.command=2;if(worker.joinable())worker.join();throw;}
}
