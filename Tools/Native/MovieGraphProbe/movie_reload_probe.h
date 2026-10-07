// Public DirectShow experiment, not execution of the original loader. Numeric
// samples only: never read IMediaSample buffers, capture images or play audio.
struct ReloadEntry {
    MemoryStream stream;
    Owned<IBaseFilter> sink,source;
    MetadataRenderer* renderer=nullptr;
    explicit ReloadEntry(const std::vector<BYTE>& bytes):stream(bytes){}
};
static HRESULT reloadEntry(IGraphBuilder* graph,ReloadEntry& entry,bool injectFailure,bool activeGraph=false) {
    HRESULT hr=S_OK;entry.renderer=new MetadataRenderer(&hr,true);require(hr,"ReloadRendererCtor");
    require(entry.renderer->QueryInterface(IID_IBaseFilter,(void**)entry.sink.out()),"ReloadRendererInterface");
    const auto addRenderer=graph->AddFilter(entry.sink.value,L"TextureRenderer");
    std::cout<<"{\"addRenderer\":"<<(long)addRenderer;
    if(FAILED(addRenderer)){std::cout<<",\"failureStage\":\"addRenderer\"}";return addRenderer;}
    // Do not let Render introduce a new, initially unmuted audio renderer into
    // an active graph. Observe AddFilter result, then stop this experiment here.
    // Eligibility is captured before AddFilter. An unconnected renderer added
    // to a paused graph can already make GetState fail, so do not infer it here.
    if(activeGraph){std::cout<<",\"safetyGuard\":true,\"failureStage\":\"beforeActiveSource\",\"hresult\":"<<(long)E_ABORT<<"}";return E_ABORT;}
    // Deliberate post-renderer failure tests partial graph ownership only.
    // It is not evidence that native resource acquisition returns E_FAIL.
    if(injectFailure){std::cout<<",\"syntheticFailure\":true,\"failureStage\":\"beforeSource\",\"hresult\":"<<(long)E_FAIL<<"}";return E_FAIL;}
    auto* custom=new ByteSource(&entry.stream,&hr);require(hr,"ReloadSourceCtor");
    require(custom->QueryInterface(IID_IBaseFilter,(void**)entry.source.out()),"ReloadSourceInterface");
    const auto addSource=graph->AddFilter(entry.source.value,nullptr);
    std::cout<<",\"addSource\":"<<(long)addSource;
    if(FAILED(addSource)){std::cout<<",\"failureStage\":\"addSource\"}";return addSource;}
    const auto render=graph->Render(custom->GetPin(0));
    std::cout<<",\"render\":"<<(long)render<<",\"failureStage\":\""<<(FAILED(render)?"render":"none")<<"\"}";
    return render;
}
static int muteReloadAudio(IGraphBuilder* graph) {
    Owned<IEnumFilters> filters;require(graph->EnumFilters(filters.out()),"ReloadAudioEnum");int count=0;
    for(;;){Owned<IBaseFilter> f;if(filters->Next(1,f.out(),nullptr)!=S_OK)break;
        CLSID id{};require(f->GetClassID(&id),"ReloadAudioClass");if(id!=CLSID_DSoundRender)continue;
        Owned<IBasicAudio> audio;require(f->QueryInterface(IID_IBasicAudio,(void**)audio.out()),"ReloadAudioControl");
        require(audio->put_Volume(-10000),"ReloadMute");LONG volume=0;require(audio->get_Volume(&volume),"ReloadMuteRead");
        if(volume!=-10000)throw std::runtime_error("Reload mute verification failed");count++;
    }
    if(!count)throw std::runtime_error("Reload audio renderer absent");return count;
}
static void reloadSnapshot(IGraphBuilder* graph,IMediaControl* control,IMediaPosition* position,ReloadEntry& first,ReloadEntry* second) {
    OAFilterState state=State_Stopped;const auto stateHr=control->GetState(0,&state);
    double current=0,stop=0;const auto currentHr=position->get_CurrentPosition(&current);const auto stopHr=position->get_StopTime(&stop);
    Owned<IMediaPosition> again;require(graph->QueryInterface(IID_IMediaPosition,(void**)again.out()),"ReloadPositionIdentity");
    Owned<IUnknown> oldIdentity,newIdentity;require(position->QueryInterface(IID_IUnknown,(void**)oldIdentity.out()),"ReloadOldIdentity");
    require(again->QueryInterface(IID_IUnknown,(void**)newIdentity.out()),"ReloadNewIdentity");
    int count=0;bool firstSink=false,firstSource=false,secondSink=false,secondSource=false;
    Owned<IEnumFilters> filters;require(graph->EnumFilters(filters.out()),"ReloadSnapshotEnum");
    std::cout<<"{\"stateHresult\":"<<(long)stateHr<<",\"state\":"<<state<<",\"currentHresult\":"<<(long)currentHr
        <<",\"current\":"<<current<<",\"stopHresult\":"<<(long)stopHr<<",\"stop\":"<<stop
        <<",\"positionIdentityRetained\":"<<(oldIdentity.value==newIdentity.value?"true":"false")<<",\"filters\":[";
    for(;;){Owned<IBaseFilter> f;if(filters->Next(1,f.out(),nullptr)!=S_OK)break;
        if(count++)std::cout<<",";CLSID id{};require(f->GetClassID(&id),"ReloadSnapshotClass");wchar_t text[40]{};StringFromGUID2(id,text,40);
        std::cout<<"{\"clsid\":\"";for(auto c:text){if(!c)break;std::cout<<(char)c;}std::cout<<"\"}";
        firstSink|=f.value==first.sink.value;firstSource|=f.value==first.source.value;
        if(second){secondSink|=f.value==second->sink.value;secondSource|=f.value==second->source.value;}
    }
    std::cout<<"],\"filterCount\":"<<count<<",\"firstSinkRetained\":"<<(firstSink?"true":"false")
        <<",\"firstSourceRetained\":"<<(firstSource?"true":"false")<<",\"secondSinkPresent\":"<<(secondSink?"true":"false")
        <<",\"secondSourcePresent\":"<<(secondSource?"true":"false")<<",\"firstRenderedSamples\":"<<first.renderer->rendered.Count()
        <<",\"secondRenderedSamples\":"<<(second?second->renderer->rendered.Count():0)<<"}";
}
static bool reloadDetached(IBaseFilter* filter) {
    if(!filter)return true;FILTER_INFO info{};require(filter->QueryFilterInfo(&info),"ReloadDetachedInfo");
    const bool detached=info.pGraph==nullptr;if(info.pGraph)info.pGraph->Release();return detached;
}
static void reloadScenario(const std::vector<BYTE>& bytes,const char* mode) {
    // Entries/byte streams outlive graph, including partial-load filters.
    ReloadEntry first(bytes),second(bytes);Owned<IGraphBuilder> graph;
    require(CoCreateInstance(CLSID_FilterGraph,nullptr,CLSCTX_INPROC_SERVER,IID_IGraphBuilder,(void**)graph.out()),"ReloadGraph");
    Owned<IMediaControl> control;Owned<IMediaPosition> position;
    require(graph->QueryInterface(IID_IMediaControl,(void**)control.out()),"ReloadControl");
    require(graph->QueryInterface(IID_IMediaPosition,(void**)position.out()),"ReloadPosition");
    std::cout<<"{\"mode\":\""<<mode<<"\",\"firstLoad\":";require(reloadEntry(graph.value,first,false),"ReloadInitialLoad");
    const int mutedBefore=muteReloadAudio(graph.value);HRESULT activation=S_OK;
    if(strcmp(mode,"paused")==0||strcmp(mode,"running")==0){
        activation=strcmp(mode,"paused")==0?control->Pause():control->Run();require(activation,"ReloadActivation");
        const auto began=GetTickCount64();OAFilterState state=State_Stopped;
        for(;;){const auto hr=control->GetState(0,&state);require(hr,"ReloadReadyState");
            if(hr==S_OK&&state==(strcmp(mode,"paused")==0?State_Paused:State_Running))break;
            if(GetTickCount64()-began>5000)throw std::runtime_error("Reload readiness timeout");Sleep(1);}
    }
    std::cout<<",\"verifiedMutedRenderersBefore\":"<<mutedBefore<<",\"activationHresult\":"<<(long)activation<<",\"before\":";
    reloadSnapshot(graph.value,control.value,position.value,first,nullptr);
    std::cout<<",\"secondLoad\":";const auto secondResult=reloadEntry(graph.value,second,strcmp(mode,"synthetic-partial-failure")==0,strcmp(mode,"paused")==0||strcmp(mode,"running")==0);
    const int mutedAfter=muteReloadAudio(graph.value);
    std::cout<<",\"secondResult\":"<<(long)secondResult<<",\"verifiedMutedRenderersAfter\":"<<mutedAfter<<",\"after\":";
    reloadSnapshot(graph.value,control.value,position.value,first,&second);
    if(strcmp(mode,"stopped")==0&&SUCCEEDED(secondResult)) {
        // Every audio renderer is already muted. Test whether both retained
        // branches receive samples; sample metadata only, never pixel buffers.
        const auto run=control->Run();require(run,"ReloadBothRun");
        const auto began=GetTickCount64();double current=0,stop=0;
        for(;;){require(position->get_CurrentPosition(&current),"ReloadBothCurrent");require(position->get_StopTime(&stop),"ReloadBothStop");
            if(current>=stop&&first.renderer->rendered.Count()>0&&second.renderer->rendered.Count()>0)break;
            if(GetTickCount64()-began>5000)throw std::runtime_error("Reload both-branch playback timeout");Sleep(1);}
        std::cout<<",\"afterReloadPlayback\":{\"runHresult\":"<<(long)run<<",\"current\":"<<current<<",\"stop\":"<<stop
            <<",\"firstRenderedSamples\":"<<first.renderer->rendered.Count()<<",\"secondRenderedSamples\":"<<second.renderer->rendered.Count()<<"}";
    }
    const auto stopped=control->Stop();require(stopped,"ReloadCleanupStop");
    std::cout<<",\"cleanupStopHresult\":"<<(long)stopped<<",\"afterStop\":";
    reloadSnapshot(graph.value,control.value,position.value,first,&second);
    position.value->Release();position.value=nullptr;control.value->Release();control.value=nullptr;
    graph.value->Release();graph.value=nullptr;
    const bool detached=reloadDetached(first.sink.value)&&reloadDetached(first.source.value)&&reloadDetached(second.sink.value)&&reloadDetached(second.source.value);
    std::cout<<",\"allOwnedFiltersDetachedAfterGraphRelease\":"<<(detached?"true":"false")<<"}";
    if(!detached)throw std::runtime_error("Reload graph still owns filters after release");
}
static void runReloadProbe(const std::vector<BYTE>& bytes) {
    std::cout<<"{\"scope\":\"public-DirectShow:numeric-only:muted:no-buffer-reads:not-original-loader\",\"pointerBytes\":"<<sizeof(void*)<<",\"scenarios\":[";
    bool first=true;for(const auto mode:{"stopped","paused","running","synthetic-partial-failure"}) {
        if(!first)std::cout<<",";first=false;reloadScenario(bytes,mode);
    }
    std::cout<<"],\"decoderModules\":";decoderModules();std::cout<<"}\n";
}
