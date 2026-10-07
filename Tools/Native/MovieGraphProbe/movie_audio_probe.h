// Independent expression oracle and stopped-volume/muted-delivery research.
// No proprietary code execution, sample buffer reads or audio audition.
#include <cmath>
#include <limits>
static LONG movieAudioExpression(LONG volume) {
    if(volume==0)return -10000;
    if(volume<0)throw std::runtime_error("Negative CRT recovery outside oracle scope");
    double computed=0;
#if defined(_M_IX86)
    // Own expression evaluated with x87, 53-bit precision, nearest rounding.
    const double slope=14.427,subtractConstant=132.88,attenuationFactor=100.0;
    unsigned short saved=0,selected=0x027f;
    __asm {
        fnstcw saved
        fldcw selected
        fldln2
        fild volume
        fyl2x
        fmul slope
        fsub subtractConstant
        fmul attenuationFactor
        fstp computed
        fldcw saved
    }
#else
    computed=(std::log(static_cast<double>(volume))*14.427-132.88)*100.0;
#endif
    return static_cast<LONG>(computed);
}
static void writeMovieAudioArithmetic() {
    std::cout<<"{\"scope\":\"independent-expression:stopped-volume:muted-delivery:no-buffer-reads:not-original-process\",\"pointerBytes\":"<<sizeof(void*)
        <<",\"arithmeticEngine\":\""<<(sizeof(void*)==4?"x87-53-bit":"std-log-double")<<"\",\"attenuation\":[";
    bool first=true;auto write=[&](LONG raw){if(!first)std::cout<<",";first=false;std::cout<<"{\"raw\":"<<raw<<",\"attenuation\":"<<movieAudioExpression(raw)<<"}";};
    for(LONG raw=0;raw<=10000;++raw)write(raw);
    for(LONG raw:{10001L,100000L,2147483647L})write(raw);
    std::cout<<"],\"products\":[";first=true;
    for(LONG category:{0L,1L,-1L,9999L,10000L,50000L,2147483647L,(-2147483647L-1)})
        for(LONG master:{0L,1L,-1L,9999L,10000L,50000L,2147483647L,(-2147483647L-1)}) {
            const DWORD bits=static_cast<DWORD>(category)*static_cast<DWORD>(master);LONG wrapped=0;memcpy(&wrapped,&bits,sizeof(wrapped));
            // Division performed via independent 64-bit widening after 32-bit wrap.
            const LONG scaled=static_cast<LONG>(static_cast<LONGLONG>(wrapped)/10000);
            if(!first)std::cout<<",";first=false;std::cout<<"{\"category\":"<<category<<",\"master\":"<<master<<",\"wrapped\":"<<wrapped<<",\"scaled\":"<<scaled<<"}";
        }
    std::cout<<"]";
}
static void movieAudioProbe(IMediaControl* control,IMediaPosition* position,IBasicAudio* audio,
    NumericTap* videoTap,NumericTap* audioTap,MetadataRenderer* renderer,double constructionMs) {
    auto silent=[&]{LONG value=0;require(audio->get_Volume(&value),"AudioProbeMuteQuery");if(value!=-10000)throw std::runtime_error("Audio probe not muted");};
    try {
        writeMovieAudioArithmetic();std::cout<<",\"constructionMs\":"<<constructionMs<<",\"stoppedVolumes\":[";bool first=true;
        for(LONG requested:{-10000L,-13288L,-10001L,-6644L,-1000L,-1L,0L,1L,2147483647L,(-2147483647L-1)}) {
            OAFilterState state;require(control->GetState(0,&state),"StoppedVolumeState");if(state!=State_Stopped)throw std::runtime_error("Volume test graph active");
            LONG before=0,after=0;require(audio->get_Volume(&before),"StoppedVolumeBefore");
            const auto began=preciseMilliseconds();const auto hr=audio->put_Volume(requested);const auto putMs=preciseMilliseconds()-began;
            require(audio->get_Volume(&after),"StoppedVolumeAfter");
            if(!first)std::cout<<",";first=false;
            std::cout<<"{\"requested\":"<<requested<<",\"hresult\":"<<hr<<",\"before\":"<<before<<",\"after\":"<<after<<",\"putMs\":"<<putMs<<"}";
            require(audio->put_Volume(-10000),"StoppedVolumeRestoreMute");silent();
        }
        std::cout<<"],\"epochs\":[";
        for(int epoch=0;epoch<3;++epoch) {
            require(control->Stop(),"AudioEpochStop");silent();
            videoTap->Clear();audioTap->Clear();renderer->rendered.Clear();renderer->samples=0;
            require(position->put_CurrentPosition(0),"AudioEpochSeek");
            const auto preparing=preciseMilliseconds();silent();require(control->Pause(),"AudioEpochPause");
            bool ready=false;const auto prepareDeadline=GetTickCount64()+5000;
            while(GetTickCount64()<prepareDeadline){OAFilterState state;const auto hr=control->GetState(0,&state);require(hr,"AudioEpochReady");
                if(hr==S_OK&&state==State_Paused&&videoTap->samples.Count()){ready=true;break;}Sleep(1);}
            if(!ready)throw std::runtime_error("Audio preroll timeout");
            const auto readyMs=preciseMilliseconds()-preparing;
            const auto prerollAudioCount=audioTap->samples.Count();silent();
            const auto runBegin=preciseMilliseconds();require(control->Run(),"AudioEpochRun");const auto runEnd=preciseMilliseconds();
            double current=0,stop=0;bool eof=false;const auto deadline=GetTickCount64()+5000;
            while(GetTickCount64()<deadline){require(position->get_CurrentPosition(&current),"AudioEpochCurrent");require(position->get_StopTime(&stop),"AudioEpochStopTime");
                if(current>=stop){eof=true;break;}Sleep(1);}
            const auto completed=preciseMilliseconds();require(control->Stop(),"AudioEpochFinalStop");silent();
            if(!eof||!audioTap->samples.Count()||!renderer->rendered.Count())throw std::runtime_error("Audio delivery/EOF missing");
            if(epoch)std::cout<<",";
            std::cout<<"{\"epoch\":"<<epoch<<",\"prepareMs\":"<<readyMs<<",\"runMs\":"<<runEnd-runBegin
                <<",\"prerollAudioSamples\":"<<prerollAudioCount<<",\"firstAudioTapFromRunMs\":"<<audioTap->samples.FirstObservedMs()-runBegin
                <<",\"firstVideoRenderFromRunMs\":"<<renderer->rendered.FirstObservedMs()-runBegin
                <<",\"firstAudioStart100ns\":"<<audioTap->samples.FirstStartTime()<<",\"eofFromRunMs\":"<<completed-runBegin
                <<",\"current\":"<<current<<",\"stop\":"<<stop<<",\"muted\":true,\"audioSamples\":";audioTap->samples.Write();std::cout<<"}";
        }
        std::cout<<"],\"decoderModules\":";decoderModules();std::cout<<"}\n";
    }catch(...){audio->put_Volume(-10000);control->Stop();throw;}
}
