// Research-only retained graph readiness. No sample-buffer access.
static void lifecycleProbe(IMediaControl* control,IMediaPosition* position,IMediaEvent* events,
    IBasicAudio* audio,MetadataRenderer* renderer,NumericTap* videoTap,NumericTap* audioTap,double constructionMs,int pauseHoldMs) {
    // Host preparation experiment only: warm the actual device while muted,
    // then rewind. Never treat this as authored playback or a VM instruction.
    LONG warmVolume=0;require(audio->get_Volume(&warmVolume),"WarmupMute");
    if(warmVolume!=-10000)throw std::runtime_error("Warmup not muted");
    const double warmStarted=preciseMilliseconds();require(control->Run(),"WarmupRun");
    const double coldRunMs=preciseMilliseconds()-warmStarted;
    bool warmed=false;
    while(preciseMilliseconds()-warmStarted<5000) {
        double current=0,stop=0;require(position->get_CurrentPosition(&current),"WarmupCurrent");
        require(position->get_StopTime(&stop),"WarmupStopTime");
        if(current>=stop){warmed=true;break;}Sleep(1);
    }
    if(!warmed)throw std::runtime_error("Warmup completion timeout");
    const double warmupTotalMs=preciseMilliseconds()-warmStarted;
    require(control->Stop(),"WarmupStop");require(position->put_CurrentPosition(0),"WarmupRewind");
    std::cout<<"{\"scope\":\"retained-graph-readiness:numeric-only:muted:not-original-process\",\"pointerBytes\":"<<sizeof(void*)
        <<",\"constructionMs\":"<<constructionMs<<",\"pauseHoldMs\":"<<pauseHoldMs<<",\"coldWarmupRunMs\":"<<coldRunMs<<",\"warmupTotalMs\":"<<warmupTotalMs<<",\"warmupVolume\":"<<warmVolume<<",\"epochs\":[";
    for(int epoch=0;epoch<4;++epoch) {
        require(control->Stop(),"LifecycleStop");
        videoTap->Clear();audioTap->Clear();renderer->rendered.Clear();renderer->samples=0;
        LONG code=0;LONG_PTR p1=0,p2=0;
        while(events->GetEvent(&code,&p1,&p2,0)==S_OK)events->FreeEventParams(code,p1,p2);
        double stop=0;require(position->get_StopTime(&stop),"LifecycleStopTime");
        // Recovered 00469350 fast-forward uses stop minus 0.001 seconds.
        const double requested=epoch==1?0.25:epoch==3?stop-0.001:0.0;
        require(position->put_CurrentPosition(requested),"LifecycleSeek");
        LONG volume=0;require(audio->get_Volume(&volume),"LifecycleMute");
        if(volume!=-10000)throw std::runtime_error("Lifecycle mute changed");
        double preparationMs=0,heldCurrent=0,current=0;
        const bool prepared=epoch<2;
        if(prepared) {
            const double started=preciseMilliseconds();require(control->Pause(),"LifecyclePreparePause");
            bool ready=false;
            while(preciseMilliseconds()-started<5000) {
                OAFilterState state;const auto result=control->GetState(0,&state);require(result,"LifecyclePrepareState");
                if(result==S_OK&&state==State_Paused&&videoTap->samples.Count()>0){ready=true;break;}
                Sleep(1);
            }
            if(!ready)throw std::runtime_error("Lifecycle preroll timeout");
            preparationMs=preciseMilliseconds()-started;
            require(position->get_CurrentPosition(&heldCurrent),"LifecycleHeldCurrent");
            if(pauseHoldMs)Sleep(pauseHoldMs); // Probe stability measurement only.
            require(position->get_CurrentPosition(&current),"LifecycleHeldCurrentAfter");
            if(current!=heldCurrent)throw std::runtime_error("Paused current advanced");
        }
        require(position->get_CurrentPosition(&current),"LifecycleBeforeRun");
        const auto beforeRun=videoTap->samples.Count();
        const LONG renderedBeforeRun=InterlockedCompareExchange(&renderer->samples,0,0);
        const double runStarted=preciseMilliseconds();require(control->Run(),"LifecycleRun");
        const double runCallMs=preciseMilliseconds()-runStarted;
        bool completedByPosition=false;double elapsedMs=0;LONG completeEvents=0;
        while(preciseMilliseconds()-runStarted<5000) {
            double now=0;require(position->get_CurrentPosition(&now),"LifecycleCurrent");
            require(position->get_StopTime(&stop),"LifecycleLiveStop");
            while(events->GetEvent(&code,&p1,&p2,0)==S_OK) {
                events->FreeEventParams(code,p1,p2);
                if(code==EC_ERRORABORT)throw std::runtime_error("Lifecycle graph error");
                if(code==EC_COMPLETE)++completeEvents;
            }
            // Native 00411A40 predicate; EC_COMPLETE is diagnostic only.
            if(now>=stop){completedByPosition=true;elapsedMs=preciseMilliseconds()-runStarted;break;}
            Sleep(1);
        }
        if(!completedByPosition)throw std::runtime_error("Lifecycle current/stop timeout");
        double beforeStop=0,afterStop=0;
        require(position->get_CurrentPosition(&beforeStop),"LifecycleBeforeStop");
        require(control->Stop(),"LifecycleRetireStop");
        require(position->get_CurrentPosition(&afterStop),"LifecycleAfterStop");
        OAFilterState finalState;require(control->GetState(0,&finalState),"LifecycleFinalState");
        if(finalState!=State_Stopped)throw std::runtime_error("Lifecycle stop incomplete");
        if(epoch)std::cout<<",";
        std::cout<<"{\"epoch\":"<<epoch<<",\"prepared\":"<<(prepared?"true":"false")<<",\"requestedSeconds\":"<<requested
            <<",\"verifiedVolume\":"<<volume<<",\"preparationMs\":"<<preparationMs<<",\"samplesBeforeRun\":"<<beforeRun
            <<",\"renderedBeforeRun\":"<<renderedBeforeRun
            <<",\"currentBeforeRun\":"<<current<<",\"runCallMs\":"<<runCallMs<<",\"positionCompleteMs\":"<<elapsedMs
            <<",\"videoSinkRunMs\":"<<renderer->lastRunMs<<",\"videoTapRunMs\":"<<videoTap->lastRunMs<<",\"audioTapRunMs\":"<<audioTap->lastRunMs
            <<",\"completeEventsObserved\":"<<completeEvents<<",\"beforeStopSeconds\":"<<beforeStop
            <<",\"afterStopSeconds\":"<<afterStop<<",\"stopSeconds\":"<<stop<<",\"finalState\":"<<finalState
            <<",\"rendered\":";renderer->rendered.Write();
        std::cout<<",\"videoSegments\":";videoTap->WriteSegments();std::cout<<",\"audioSegments\":";audioTap->WriteSegments();std::cout<<"}";
    }
    std::cout<<"]}\n";
}
