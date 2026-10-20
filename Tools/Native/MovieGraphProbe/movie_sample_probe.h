// Numeric modes never read buffers. Explicit known-fixture --frames mode
// attaches bounded RGB24 capture; audio observation remains metadata only.
// PCM travels unchanged to the same DirectSound renderer, verified muted.
class NumericTap final : public CTransInPlaceFilter {
    GUID expectedMajor;
    CCritSec traceLock;
    struct Segment {REFERENCE_TIME start,end;double rate;};
    std::vector<Segment> segments;
    std::vector<BYTE> approvedPcm;
public:
    bool captureApprovedPcm=false;
    NumericTrace samples;
    MovieFrameCapture* capture=nullptr;
    MovieFrameCapture* renderedSegments=nullptr;
    double lastRunMs=0;
    NumericTap(HRESULT* hr,const GUID& major):CTransInPlaceFilter((TCHAR*)TEXT("NumericTap"),nullptr,CLSID_NULL,hr),expectedMajor(major){}
    HRESULT CheckInputType(const CMediaType* type) override {return *type->Type()==expectedMajor?S_OK:E_FAIL;}
    HRESULT Transform(IMediaSample* sample) override {
        if(captureApprovedPcm){BYTE* data=nullptr;const auto length=sample->GetActualDataLength();
            if(length<0||FAILED(sample->GetPointer(&data)))return E_ABORT;
            CAutoLock held(&traceLock);if(approvedPcm.size()+length>2*1024*1024)return E_ABORT;
            approvedPcm.insert(approvedPcm.end(),data,data+length);}
        if(capture){const auto hr=capture->Record(sample);if(FAILED(hr))return hr;}
        return samples.Record(sample)?S_OK:E_ABORT;
    }
    STDMETHODIMP Run(REFERENCE_TIME start) override {
        const double began=preciseMilliseconds();const auto result=CTransInPlaceFilter::Run(start);
        lastRunMs=preciseMilliseconds()-began;return result;
    }
    HRESULT NewSegment(REFERENCE_TIME start,REFERENCE_TIME end,double rate) override {
        {CAutoLock held(&traceLock);if(segments.size()>=64)return E_ABORT;segments.push_back({start,end,rate});}
        if(capture)capture->BeginSegment();
        if(renderedSegments)renderedSegments->BeginSegment();
        return CTransInPlaceFilter::NewSegment(start,end,rate);
    }
    void Clear(){samples.Clear();CAutoLock held(&traceLock);segments.clear();}
    void WriteApprovedPcm(const std::wstring& path){CAutoLock held(&traceLock);
        std::ofstream output(path,std::ios::binary);output.write((const char*)approvedPcm.data(),approvedPcm.size());
        if(!output)throw std::runtime_error("Approved PCM evidence failed");}
    void WriteSegments(){
        CAutoLock held(&traceLock);bool first=true;std::cout<<"[";
        for(const auto& s:segments){if(!first)std::cout<<",";first=false;
            std::cout<<"{\"start100ns\":"<<s.start<<",\"end100ns\":"<<s.end<<",\"rate\":"<<s.rate<<"}";}
        std::cout<<"]";
    }
};
static void inputPin(IBaseFilter* filter,IPin** result) {
    Owned<IEnumPins> pins;require(filter->EnumPins(pins.out()),"ObserverEnumPins");
    for(;;){Owned<IPin> pin;if(pins->Next(1,pin.out(),nullptr)!=S_OK)break;
        PIN_DIRECTION direction;require(pin->QueryDirection(&direction),"ObserverPinDirection");
        if(direction==PINDIR_INPUT){*result=pin.value;(*result)->AddRef();return;}}
    throw std::runtime_error("Connected input unavailable");
}
static NumericTap* insertTap(IGraphBuilder* graph,IBaseFilter* renderer,const GUID& major,const wchar_t* name,Owned<IBaseFilter>& owner,MovieFrameCapture* capture=nullptr) {
    Owned<IPin> input,upstream;inputPin(renderer,input.out());require(input->ConnectedTo(upstream.out()),"ObserverUpstream");
    AM_MEDIA_TYPE type{};require(input->ConnectionMediaType(&type),"ObserverType");
    HRESULT status=S_OK;auto* tap=new NumericTap(&status,major);require(status,"ObserverCtor");
    tap->capture=capture;
    if(capture){CMediaType connected(type);require(capture->SetFormat(&connected),"CaptureTapFormat");}
    require(tap->QueryInterface(IID_IBaseFilter,(void**)owner.out()),"ObserverInterface");
    require(graph->AddFilter(owner.value,name),"AddObserver");
    require(graph->Disconnect(upstream.value),"DisconnectUpstream");require(graph->Disconnect(input.value),"DisconnectSink");
    const auto first=graph->ConnectDirect(upstream.value,tap->GetPin(0),&type);
    const auto second=SUCCEEDED(first)?graph->ConnectDirect(tap->GetPin(1),input.value,&type):first;
    FreeMediaType(type);require(first,"ObserverInputConnect");require(second,"ObserverOutputConnect");return tap;
}
// Only a fully rendered, connected video graph can omit the audio owner.
// Missing the expected renderer alone never proves that audio is absent.
static bool verifiedVideoOnlyGraph(IGraphBuilder* graph,HRESULT renderResult) {
    if(renderResult!=S_OK)return false;
    bool video=false;Owned<IEnumFilters> filters;require(graph->EnumFilters(filters.out()),"VideoOnlyFilters");
    for(;;){Owned<IBaseFilter> filter;const auto next=filters->Next(1,filter.out(),nullptr);if(next==S_FALSE)break;require(next,"VideoOnlyNextFilter");
        Owned<IEnumPins> pins;require(filter->EnumPins(pins.out()),"VideoOnlyPins");
        for(;;){Owned<IPin> pin;const auto nextPin=pins->Next(1,pin.out(),nullptr);if(nextPin==S_FALSE)break;require(nextPin,"VideoOnlyNextPin");
            PIN_DIRECTION direction;require(pin->QueryDirection(&direction),"VideoOnlyDirection");
            AM_MEDIA_TYPE media{};const auto connected=pin->ConnectionMediaType(&media);
            if(connected==VFW_E_NOT_CONNECTED){if(direction==PINDIR_OUTPUT)return false;continue;}
            require(connected,"VideoOnlyConnectedType");
            const bool audio=media.majortype==MEDIATYPE_Audio||media.majortype==MEDIATYPE_Interleaved;
            video=video||media.majortype==MEDIATYPE_Video;FreeMediaType(media);if(audio)return false;
        }
    }
    return video;
}
struct ClockObservation {ULONGLONG elapsed;double current,stop;LONG state;};
#include "movie_lifecycle_probe.h"
#include "movie_activation_probe.h"
#include "movie_worker_probe.h"
#include "movie_audio_probe.h"
static void sampleProbe(const std::vector<BYTE>& bytes,bool lifecycle=false,int pauseHoldMs=100,bool activation=false,MovieWorkerProbe* worker=nullptr,MovieCaptureRequest* capture=nullptr,bool audioPolicy=false,bool explicitSystemClock=false) {
    const double constructionStarted=preciseMilliseconds();
    MemoryStream stream(bytes);Owned<IGraphBuilder> graph;
    require(CoCreateInstance(CLSID_FilterGraph,nullptr,CLSCTX_INPROC_SERVER,IID_IGraphBuilder,(void**)graph.out()),"SampleGraph");
    HRESULT status=S_OK;auto* renderer=new MetadataRenderer(&status,true);require(status,"SampleRenderer");
    if(capture)renderer->capture=&capture->rendered;
    Owned<IBaseFilter> sink,source;require(renderer->QueryInterface(IID_IBaseFilter,(void**)sink.out()),"SampleRendererInterface");
    require(graph->AddFilter(sink.value,L"NumericVideoSink"),"SampleAddRenderer");
    auto* custom=new ByteSource(&stream,&status);require(status,"SampleSource");
    require(custom->QueryInterface(IID_IBaseFilter,(void**)source.out()),"SampleSourceInterface");
    require(graph->AddFilter(source.value,L"NumericByteSource"),"SampleAddSource");
    const auto renderResult=graph->Render(custom->GetPin(0));require(renderResult,"SampleRenderSource");
    Owned<IBaseFilter> audioRenderer;Owned<IEnumFilters> filters;require(graph->EnumFilters(filters.out()),"AudioEnum");
    for(;;){Owned<IBaseFilter> candidate;if(filters->Next(1,candidate.out(),nullptr)!=S_OK)break;
        CLSID clsid{};require(candidate->GetClassID(&clsid),"AudioClass");
        if(clsid==CLSID_DSoundRender){audioRenderer.value=candidate.value;audioRenderer->AddRef();break;}}
    const bool videoOnly=!audioRenderer.value&&worker&&worker->runtime&&verifiedVideoOnlyGraph(graph.value,renderResult);
    if(!audioRenderer.value&&!videoOnly){
        // Worker stdout is a framed binary transport, never a JSON sink.
        if(!worker){std::cout<<"{\"failedStoppedTopology\":[";topology(graph.value);std::cout<<"]}\n";}
        throw std::runtime_error("Expected DirectSound renderer absent");}
    Owned<IBasicAudio> audio;if(audioRenderer.value)require(audioRenderer->QueryInterface(IID_IBasicAudio,(void**)audio.out()),"AudioControl");
    // Documented DirectShow minimum volume disables audible playback, before Run.
    LONG volume=0;
    if(audio.value){require(audio->put_Volume(-10000),"Mute");require(audio->get_Volume(&volume),"ReadMute");if(volume!=-10000)throw std::runtime_error("Mute verification failed");}
    Owned<IBaseFilter> videoObserver,audioObserver;
    auto* videoTap=insertTap(graph.value,sink.value,MEDIATYPE_Video,L"NumericVideoTap",videoObserver,capture?&capture->delivered:nullptr);
    if(capture)videoTap->renderedSegments=&capture->rendered;
    NumericTap* audioTap=nullptr;WAVEFORMATEX format{};
    if(audioRenderer.value){
        audioTap=insertTap(graph.value,audioRenderer.value,MEDIATYPE_Audio,L"NumericAudioTap",audioObserver);
        Owned<IPin> pcmInput;inputPin(audioRenderer.value,pcmInput.out());
        AM_MEDIA_TYPE pcm{};require(pcmInput->ConnectionMediaType(&pcm),"PCMType");
        if(pcm.formattype!=FORMAT_WaveFormatEx||pcm.cbFormat<sizeof(WAVEFORMATEX)){FreeMediaType(pcm);throw std::runtime_error("PCM format differs");}
        format=*(const WAVEFORMATEX*)pcm.pbFormat;FreeMediaType(pcm);
        if(format.wFormatTag!=WAVE_FORMAT_PCM)throw std::runtime_error("Expected PCM");
    }
    Owned<IMediaControl> control;Owned<IMediaPosition> position;Owned<IMediaEvent> events;
    require(graph->QueryInterface(IID_IMediaControl,(void**)control.out()),"SampleControl");
    require(graph->QueryInterface(IID_IMediaPosition,(void**)position.out()),"SamplePosition");
    require(graph->QueryInterface(IID_IMediaEvent,(void**)events.out()),"SampleEvents");
    Owned<IReferenceClock> researchClock;
    if(explicitSystemClock){Owned<IMediaFilter> media;
        require(graph->QueryInterface(IID_IMediaFilter,(void**)media.out()),"ResearchClockMediaFilter");
        require(CoCreateInstance(CLSID_SystemClock,nullptr,CLSCTX_INPROC_SERVER,IID_IReferenceClock,(void**)researchClock.out()),"ResearchSystemClock");
        require(media->SetSyncSource(researchClock.value),"ResearchSetSystemClock");}
    if(audioPolicy){movieAudioProbe(control.value,position.value,audio.value,videoTap,audioTap,renderer,preciseMilliseconds()-constructionStarted);return;}
    if(capture&&!worker) {
        std::cout<<"{\"scope\":\"known-MVB010-only:retained-pixels:muted:no-window:research\",\"stoppedTopology\":[";
        topology(graph.value);std::cout<<"],\"decoderModules\":";decoderModules();
        std::cout<<",\"transport\":\""<<(capture->delivered.yuy2?"YUY2":"RGB24")<<"\"";
        require(position->put_CurrentPosition(0),"CaptureSeek");require(control->Pause(),"CapturePause");
        const double preparedAt=preciseMilliseconds();bool ready=false;
        while(preciseMilliseconds()-preparedAt<5000) {
            OAFilterState state;const auto hr=control->GetState(0,&state);require(hr,"CapturePausedState");
            if(hr==S_OK&&state==State_Paused&&capture->delivered.Count()){ready=true;break;}Sleep(1);
        }
        if(!ready)throw std::runtime_error("Capture preroll timeout");
        const auto deliveredBeforeRun=capture->delivered.Count(),renderedBeforeRun=capture->rendered.Count();
        // This copy is complete before activation. Later files are written only
        // after Stop, when callbacks can no longer mutate retained storage.
        std::cout<<",\"pointerBytes\":"<<sizeof(void*)
            <<",\"width\":"<<capture->delivered.width<<",\"height\":"<<capture->delivered.height
            <<",\"sourceWidth\":"<<renderer->width<<",\"sourceHeight\":"<<renderer->height
            <<",\"verifiedVolume\":"<<volume<<",\"deliveredBeforeRun\":"<<deliveredBeforeRun<<",\"renderedBeforeRun\":"<<renderedBeforeRun<<",\"preroll\":";
        capture->delivered.Write(capture->directory,"preroll",0);
        const double runAt=preciseMilliseconds();require(control->Run(),"CaptureRun");const double runMs=preciseMilliseconds()-runAt;
        double current=0,stop=0;bool complete=false;
        while(preciseMilliseconds()-runAt<5000) {
            require(position->get_CurrentPosition(&current),"CaptureCurrent");require(position->get_StopTime(&stop),"CaptureStopTime");
            if(current>=stop){complete=true;break;}Sleep(1);
        }
        require(control->Stop(),"CaptureFinalStop");
        if(!complete||!capture->rendered.Count())throw std::runtime_error("Capture render/EOF failed");
        std::cout<<",\"runMs\":"<<runMs<<",\"currentSeconds\":"<<current<<",\"stopSeconds\":"<<stop<<",\"delivered\":";
        capture->delivered.Write(capture->directory,"delivered",runAt);std::cout<<",\"rendered\":";
        capture->rendered.Write(capture->directory,"rendered",runAt);std::cout<<"}\n";
        require(graph->RemoveFilter(source.value),"CaptureDetachSource");return;
    }
    if(worker) {
        worker->audioTrace=audioTap?&audioTap->samples:nullptr;
        workerGraphLifetime(control.value,position.value,audio.value,videoTap,renderer,*worker);
        require(graph->RemoveFilter(source.value),"WorkerDetachSource");return;
    }
    if(activation) {
        activationProbe(graph.value,control.value,position.value,audio.value,videoTap);
        require(graph->RemoveFilter(source.value),"ActivationDetachSource");return;
    }
    if(lifecycle) {
        lifecycleProbe(control.value,position.value,events.value,audio.value,renderer,videoTap,audioTap,preciseMilliseconds()-constructionStarted,pauseHoldMs);
        require(graph->RemoveFilter(source.value),"LifecycleDetachSource");return;
    }
    std::cout<<"{\"scope\":\"silent-numeric-samples:no-buffer-read:no-image-export:no-window:not-original-process\",\"pointerBytes\":"<<sizeof(void*)
        <<",\"verifiedVolume\":"<<volume<<",\"pcm\":{\"rate\":"<<format.nSamplesPerSec<<",\"channels\":"<<format.nChannels
        <<",\"blockAlign\":"<<format.nBlockAlign<<",\"bits\":"<<format.wBitsPerSample<<"},\"stoppedTopology\":[";
    topology(graph.value);std::cout<<"],\"runs\":[";bool firstRun=true;
    for(const double requested:{0.0,0.25,0.0}) {
        require(control->Stop(),"SampleStopBeforeSeek");videoTap->Clear();audioTap->Clear();renderer->rendered.Clear();renderer->samples=0;
        LONG eventCode=0;LONG_PTR p1=0,p2=0;
        while(events->GetEvent(&eventCode,&p1,&p2,0)==S_OK)events->FreeEventParams(eventCode,p1,p2);
        require(position->put_CurrentPosition(requested),"SampleSeek");
        require(audio->get_Volume(&volume),"RunMute");if(volume!=-10000)throw std::runtime_error("Mute changed");
        const auto started=GetTickCount64();require(control->Run(),"SampleRun");
        std::vector<ClockObservation> clocks;bool completed=false;ULONGLONG completedAt=0;
        while(GetTickCount64()-started<5000) {
            ClockObservation observation{};observation.elapsed=GetTickCount64()-started;
            OAFilterState state;require(control->GetState(0,&state),"SampleState");observation.state=state;
            require(position->get_CurrentPosition(&observation.current),"SampleCurrent");require(position->get_StopTime(&observation.stop),"SampleStopTime");
            clocks.push_back(observation);
            while(events->GetEvent(&eventCode,&p1,&p2,0)==S_OK){
                events->FreeEventParams(eventCode,p1,p2);
                if(eventCode==EC_ERRORABORT)throw std::runtime_error("Graph sample error");
                if(eventCode==EC_COMPLETE){completed=true;completedAt=GetTickCount64()-started;}
            }
            if(completed&&observation.elapsed>=completedAt+100)break;
            Sleep(5); // Owned probe polling only; never a game or VM wait.
        }
        require(control->Stop(),"SampleFinalStop");
        if(!completed)throw std::runtime_error("Sample completion timeout");
        if(!firstRun)std::cout<<",";firstRun=false;
        std::cout<<"{\"requestedSeconds\":"<<requested<<",\"completedMs\":"<<completedAt<<",\"videoSegments\":";
        videoTap->WriteSegments();std::cout<<",\"audioSegments\":";audioTap->WriteSegments();
        std::cout<<",\"videoDelivered\":";videoTap->samples.Write();std::cout<<",\"videoRendered\":";renderer->rendered.Write();
        std::cout<<",\"audioDelivered\":";audioTap->samples.Write();std::cout<<",\"clocks\":[";bool firstClock=true;
        for(const auto& c:clocks){if(!firstClock)std::cout<<",";firstClock=false;
            std::cout<<"{\"elapsedMs\":"<<c.elapsed<<",\"currentSeconds\":"<<c.current<<",\"stopSeconds\":"<<c.stop<<",\"state\":"<<c.state<<"}";}
        std::cout<<"]}";
    }
    std::cout<<"]}\n";
    require(graph->RemoveFilter(source.value),"SampleDetachSource");
}

static void runWorkerProbe(const std::vector<BYTE>& bytes,bool cancel,bool observeOnset=false) {
    MovieWorkerProbe shared;shared.observeOnset=observeOnset;
    std::thread worker([&]{
        const auto status=CoInitializeEx(nullptr,COINIT_MULTITHREADED);
        if(FAILED(status)){shared.phase=6;return;}
        try{sampleProbe(bytes,false,0,false,&shared);}catch(const std::exception& error){std::cerr<<error.what()<<"\n";shared.phase=6;}
        CoUninitialize();
    });
    const double began=preciseMilliseconds();
    while(shared.phase==0&&preciseMilliseconds()-began<10000)Sleep(1);
    if(shared.phase!=1){shared.command=2;worker.join();throw std::runtime_error("Worker not ready");}
    const double submitAt=preciseMilliseconds();shared.command=cancel?2:1;
    const double submitMs=preciseMilliseconds()-submitAt;
    double maximumReadMs=0;long polls=0;
    if(!cancel) {
        while(shared.phase<4&&preciseMilliseconds()-submitAt<10000) {
            const double queryAt=preciseMilliseconds();const auto current=shared.current.load();const auto stop=shared.stop.load();
            (void)current;(void)stop;maximumReadMs=(std::max)(maximumReadMs,preciseMilliseconds()-queryAt);++polls;Sleep(1);
        }
    }
    const int completedPhase=shared.phase;
    shared.command=2;worker.join();
    if(shared.phase!=5 || (!cancel&&completedPhase!=4))throw std::runtime_error("Worker completion/retirement differs");
    std::cout<<"{\"scope\":\"owned-worker-snapshot:numeric-only:muted:not-Unity-integration\",\"pointerBytes\":"<<sizeof(void*)
        <<",\"cancelBeforeStart\":"<<(cancel?"true":"false")<<",\"submitMs\":"<<submitMs<<",\"maximumSnapshotReadMs\":"<<maximumReadMs
        <<",\"hostPolls\":"<<polls<<",\"workerRunMs\":"<<shared.runMs.load()<<",\"runCalls\":"<<shared.runCalls.load()
        <<",\"currentSeconds\":"<<shared.current.load()<<",\"stopSeconds\":"<<shared.stop.load()<<",\"finalPhase\":"<<shared.phase.load()
        <<",\"observerError\":"<<shared.observerError.load()<<",\"firstRenderedFromRunMs\":"<<(shared.firstRenderedMs?shared.firstRenderedMs.load()-shared.runStartedMs.load():-1)
        <<",\"firstRenderedStart100ns\":"<<shared.firstRenderedStart100ns.load()
        <<",\"positionObservations\":[";bool first=true;
    for(const auto& record:shared.observations){if(!first)std::cout<<",";first=false;
        std::cout<<"{\"beginFromRunMs\":"<<record.begin-shared.runStartedMs.load()<<",\"endFromRunMs\":"<<record.end-shared.runStartedMs.load()
            <<",\"beginPhase\":"<<record.beginPhase<<",\"endPhase\":"<<record.endPhase<<",\"current\":"<<record.current<<",\"stop\":"<<record.stop<<"}";}
    std::cout<<"]}\n";
}
