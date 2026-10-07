// Approved-fixture-only attribution experiment. Null sink cannot play audio.
// Qedit.h is absent from SDK26100; CLSID verified against installed Null Renderer registration.
static const CLSID ApprovedNullRenderer={0xc1f400a4,0x3f08,0x11d3,{0x9f,0x0b,0x00,0x60,0x08,0x03,0x9e,0x37}};
static void runSinkProbe(const std::vector<BYTE>& bytes,LONG width,LONG height,const wchar_t* directory) {
    if(sizeof(void*)!=4)throw std::runtime_error("Sink experiment requires x86");
    std::cout<<"{\"scope\":\"approved-MVB010:muted-or-discarded:not-production-audio\",\"profiles\":[";
    for(int profile=0;profile<5;profile++) {
        MemoryStream stream(bytes);Owned<IGraphBuilder> graph;
        require(CoCreateInstance(CLSID_FilterGraph,nullptr,CLSCTX_INPROC_SERVER,IID_IGraphBuilder,(void**)graph.out()),"SinkGraph");
        HRESULT hr=S_OK;MovieCaptureRequest capture(width,height,directory);
        auto* renderer=new MetadataRenderer(&hr,true);require(hr,"SinkVideoCtor");renderer->capture=&capture.rendered;
        Owned<IBaseFilter> video,source;require(renderer->QueryInterface(IID_IBaseFilter,(void**)video.out()),"SinkVideoInterface");
        require(graph->AddFilter(video.value,L"NumericVideoSink"),"SinkAddVideo");
        auto* custom=new ByteSource(&stream,&hr);require(hr,"SinkByteSource");
        require(custom->QueryInterface(IID_IBaseFilter,(void**)source.out()),"SinkSourceInterface");
        require(graph->AddFilter(source.value,L"NumericByteSource"),"SinkAddSource");require(graph->Render(custom->GetPin(0)),"SinkRender");
        Owned<IBaseFilter> directSound;Owned<IEnumFilters> filters;require(graph->EnumFilters(filters.out()),"SinkEnum");
        for(;;){Owned<IBaseFilter> candidate;if(filters->Next(1,candidate.out(),nullptr)!=S_OK)break;
            CLSID clsid{};require(candidate->GetClassID(&clsid),"SinkClass");if(clsid==CLSID_DSoundRender){directSound.value=candidate.value;directSound->AddRef();break;}}
        if(!directSound.value)throw std::runtime_error("Sink DirectSound absent");
        Owned<IBasicAudio> audio;require(directSound->QueryInterface(IID_IBasicAudio,(void**)audio.out()),"SinkAudio");
        require(audio->put_Volume(-10000),"SinkMute");LONG volume=0;require(audio->get_Volume(&volume),"SinkMuteRead");if(volume!=-10000)throw std::runtime_error("Sink mute differs");
        Owned<IBaseFilter> replacement;Owned<IReferenceClock> retainedAudioClock;
        if(profile==4)require(directSound->QueryInterface(IID_IReferenceClock,(void**)retainedAudioClock.out()),"SinkDetachedAudioClock");
        auto* active=directSound.value;
        if(profile==1||profile==2||profile==4){
            Owned<IPin> input,upstream;inputPin(directSound.value,input.out());require(input->ConnectedTo(upstream.out()),"SinkUpstream");
            AM_MEDIA_TYPE type{};require(input->ConnectionMediaType(&type),"SinkMediaType");
            require(CoCreateInstance(ApprovedNullRenderer,nullptr,CLSCTX_INPROC_SERVER,IID_IBaseFilter,(void**)replacement.out()),"SinkNull");
            require(graph->AddFilter(replacement.value,L"DiscardedApprovedPCM"),"SinkAddNull");
            require(graph->Disconnect(upstream.value),"SinkDisconnectUpstream");require(graph->Disconnect(input.value),"SinkDisconnectAudio");
            require(graph->RemoveFilter(directSound.value),"SinkRemoveDirectSound");Owned<IPin> nullInput;inputPin(replacement.value,nullInput.out());
            hr=graph->ConnectDirect(upstream.value,nullInput.value,&type);FreeMediaType(type);require(hr,"SinkConnectNull");active=replacement.value;
        }
        Owned<IBaseFilter> videoObserver,audioObserver;
        auto* videoTap=insertTap(graph.value,video.value,MEDIATYPE_Video,L"NumericVideoTap",videoObserver,&capture.delivered);
        auto* audioTap=insertTap(graph.value,active,MEDIATYPE_Audio,L"NumericAudioTap",audioObserver);audioTap->captureApprovedPcm=true;
        Owned<IPin> pcmInput;inputPin(active,pcmInput.out());AM_MEDIA_TYPE pcm{};require(pcmInput->ConnectionMediaType(&pcm),"SinkPCM");
        if(pcm.formattype!=FORMAT_WaveFormatEx||pcm.cbFormat<sizeof(WAVEFORMATEX)){FreeMediaType(pcm);throw std::runtime_error("Sink PCM format absent");}
        const auto format=*(const WAVEFORMATEX*)pcm.pbFormat;FreeMediaType(pcm);if(format.wFormatTag!=WAVE_FORMAT_PCM)throw std::runtime_error("Sink PCM not linear");
        Owned<IMediaControl> control;Owned<IMediaPosition> position;Owned<IMediaFilter> media;
        require(graph->QueryInterface(IID_IMediaControl,(void**)control.out()),"SinkControl");require(graph->QueryInterface(IID_IMediaPosition,(void**)position.out()),"SinkPosition");
        require(graph->QueryInterface(IID_IMediaFilter,(void**)media.out()),"SinkMediaFilter");Owned<IReferenceClock> explicitClock;
        if(profile==2||profile==3){require(CoCreateInstance(CLSID_SystemClock,nullptr,CLSCTX_INPROC_SERVER,IID_IReferenceClock,(void**)explicitClock.out()),"SinkSystemClock");require(media->SetSyncSource(explicitClock.value),"SinkSetClock");}
        if(profile==4)require(media->SetSyncSource(retainedAudioClock.value),"SinkSetDetachedAudioClock");
        require(position->put_CurrentPosition(0),"SinkSeek");require(control->Pause(),"SinkPause");
        const auto prepareAt=preciseMilliseconds();bool ready=false;
        while(preciseMilliseconds()-prepareAt<5000){OAFilterState state;hr=control->GetState(0,&state);require(hr,"SinkPauseState");if(hr==S_OK&&state==State_Paused&&capture.delivered.Count()){ready=true;break;}Sleep(1);}
        if(!ready)throw std::runtime_error("Sink preroll timeout");
        Owned<IReferenceClock> clock;require(media->GetSyncSource(clock.out()),"SinkGetClock");if(!clock.value)throw std::runtime_error("Unclocked sink experiment forbidden");
        Owned<IPersist> persist;CLSID clockClass{};require(clock->QueryInterface(IID_IPersist,(void**)persist.out()),"SinkClockPersist");require(persist->GetClassID(&clockClass),"SinkClockClass");
        wchar_t clockText[64]{};StringFromGUID2(clockClass,clockText,64);
        REFERENCE_TIME clockBefore=0;const auto clockBeforeResult=clock->GetTime(&clockBefore);
        CapturedMovieFrame first;if(!capture.delivered.Copy(0,first))throw std::runtime_error("Sink prepared picture absent");
        const auto prefix=std::wstring(directory)+L"/profile-"+std::to_wstring(profile);
        {std::ofstream output(prefix+L".rgba",std::ios::binary);output.write((const char*)first.rgba.data(),first.rgba.size());if(!output)throw std::runtime_error("Sink picture write failed");}
        const auto runAt=preciseMilliseconds();hr=control->Run();const auto runMs=preciseMilliseconds()-runAt;require(hr,"SinkRun");
        double current=0,stop=0;bool complete=false;
        while(preciseMilliseconds()-runAt<5000){require(position->get_CurrentPosition(&current),"SinkCurrent");require(position->get_StopTime(&stop),"SinkStopTime");if(current>=stop){complete=true;break;}Sleep(1);}
        const auto eofMs=preciseMilliseconds()-runAt;REFERENCE_TIME clockAfter=0;const auto clockAfterResult=clock->GetTime(&clockAfter);
        require(control->Stop(),"SinkStop");if(!complete||!capture.rendered.Count())throw std::runtime_error("Sink render/EOF failed");
        audioTap->WriteApprovedPcm(prefix+L".pcm");require(audio->get_Volume(&volume),"SinkFinalMute");if(volume!=-10000)throw std::runtime_error("Sink final mute differs");
        if(profile)std::cout<<",";
        std::cout<<"{\"profile\":"<<profile<<",\"clockClass\":\"";for(auto* c=clockText;*c;++c)std::cout<<(char)*c;
        std::cout<<"\",\"runMs\":"<<runMs<<",\"runHresult\":"<<hr<<",\"currentSeconds\":"<<current<<",\"stopSeconds\":"<<stop
            <<",\"eofMs\":"<<eofMs<<",\"clockBefore100ns\":"<<clockBefore<<",\"clockBeforeHresult\":"<<clockBeforeResult<<",\"clockAfter100ns\":"<<clockAfter<<",\"clockAfterHresult\":"<<clockAfterResult
            <<",\"firstRenderedFromRunMs\":"<<renderer->rendered.FirstObservedMs()-runAt<<",\"firstRenderedStart100ns\":"<<renderer->rendered.FirstStartTime()
            <<",\"verifiedDetachedOrActiveVolume\":"<<volume<<",\"pcm\":{\"rate\":"<<format.nSamplesPerSec<<",\"channels\":"<<format.nChannels<<",\"bits\":"<<format.wBitsPerSample<<",\"blockAlign\":"<<format.nBlockAlign<<"},\"audioDelivered\":";
        audioTap->samples.Write();std::cout<<",\"videoRendered\":";renderer->rendered.Write();
        std::cout<<",\"renderedPictures\":";const auto picturePrefix="profile-"+std::to_string(profile)+"-rendered";
        capture.rendered.Write(directory,picturePrefix.c_str(),runAt);
        std::cout<<",\"deliveredPictures\":";const auto deliveredPrefix="profile-"+std::to_string(profile)+"-delivered";
        capture.delivered.Write(directory,deliveredPrefix.c_str(),runAt);std::cout<<"}";
        require(graph->RemoveFilter(source.value),"SinkDetachSource");
    }
    std::cout<<"]}\n";
}
