// Diagnostic perturbation: explicit per-filter Run calls, not native graph parity.
// No hooking, patching, sample-buffer access or system component changes.
static void activationProbe(IGraphBuilder* graph,IMediaControl* control,IMediaPosition* position,
    IBasicAudio* audio,NumericTap* videoTap) {
    LONG volume=0;require(audio->get_Volume(&volume),"ActivationMute");
    if(volume!=-10000)throw std::runtime_error("Activation not muted");
    require(position->put_CurrentPosition(0),"ActivationSeek");require(control->Pause(),"ActivationPause");
    const double began=preciseMilliseconds();bool ready=false;
    while(preciseMilliseconds()-began<5000) {
        OAFilterState state;const auto status=control->GetState(0,&state);require(status,"ActivationState");
        if(status==S_OK&&state==State_Paused&&videoTap->samples.Count()){ready=true;break;}Sleep(1);
    }
    if(!ready)throw std::runtime_error("Activation readiness timeout");
    Owned<IMediaFilter> graphFilter;Owned<IReferenceClock> clock;
    require(graph->QueryInterface(IID_IMediaFilter,(void**)graphFilter.out()),"ActivationGraphFilter");
    require(graphFilter->GetSyncSource(clock.out()),"ActivationClock");
    if(!clock.value)throw std::runtime_error("Activation clock absent");
    REFERENCE_TIME reference=0;require(clock->GetTime(&reference),"ActivationReference");
    Owned<IEnumFilters> filters;require(graph->EnumFilters(filters.out()),"ActivationEnum");
    std::cout<<"{\"scope\":\"diagnostic-direct-filter-Run:not-graph-parity:numeric-only:muted\",\"pointerBytes\":"<<sizeof(void*)
        <<",\"verifiedVolume\":"<<volume<<",\"filters\":[";bool first=true;
    for(;;) {
        Owned<IBaseFilter> filter;if(filters->Next(1,filter.out(),nullptr)!=S_OK)break;
        CLSID clsid{};require(filter->GetClassID(&clsid),"ActivationClass");
        wchar_t id[40]{};StringFromGUID2(clsid,id,40);
        const double started=preciseMilliseconds();const auto status=filter->Run(reference);
        const double duration=preciseMilliseconds()-started;require(status,"ActivationFilterRun");
        if(!first)std::cout<<",";first=false;
        std::cout<<"{\"clsid\":\"";for(const auto* p=id;*p;++p)std::cout<<static_cast<char>(*p);
        std::cout<<"\",\"runMs\":"<<duration<<",\"hresult\":"<<status<<"}";
    }
    require(control->Stop(),"ActivationStop");
    // Graph state remained Paused during the diagnostic; verify every filter stopped.
    filters.value->Reset();LONG stopped=0;
    for(;;){Owned<IBaseFilter> filter;if(filters->Next(1,filter.out(),nullptr)!=S_OK)break;
        FILTER_STATE state;require(filter->GetState(0,&state),"ActivationFinalState");
        if(state!=State_Stopped)throw std::runtime_error("Activation filter not stopped");++stopped;}
    std::cout<<"],\"stoppedFilters\":"<<stopped<<"}\n";
}
