// KMB2 research transport. Explicit playback pass separates timestamp rewinds.
static void controlBridgeFrame(DWORD kind,LONGLONG generation,LONGLONG pass,LONGLONG sequence,const CapturedMovieFrame& frame,bool wallTime=false) {
    bridgeValue(kind);bridgeValue(generation);bridgeValue(pass);bridgeValue(frame.segmentEpoch);bridgeValue(sequence);bridgeValue(frame.start);
    if(wallTime)bridgeValue(frame.observedMs);
    const DWORD length=(DWORD)frame.rgba.size();bridgeValue(length);bridgeWrite(frame.rgba.data(),length);
}
static void runRuntimeControlBridge(const std::vector<BYTE>& bytes,LONG width,LONG height,LONGLONG generation,bool systemClock);
static void runControlBridge(const std::vector<BYTE>& bytes,LONG width,LONG height,LONGLONG generation,bool runtime=false,bool systemClock=false) {
    if(runtime){runRuntimeControlBridge(bytes,width,height,generation,systemClock);return;}
    if(sizeof(void*)!=4||generation<=0)throw std::runtime_error("Control bridge requires x86 positive generation");
    MovieWorkerProbe shared;MovieControlQueue queue;MovieCaptureRequest capture(width,height,L"");queue.capture=&capture;shared.controls=&queue;shared.runtime=runtime;
    capture.delivered.streaming=runtime;capture.rendered.streaming=runtime;
    std::thread worker([&]{const auto hr=CoInitializeEx(nullptr,COINIT_MULTITHREADED);if(FAILED(hr)){shared.phase=6;return;}
        try{sampleProbe(bytes,false,0,false,&shared,&capture,false,systemClock);}catch(const std::exception& error){std::cerr<<error.what()<<"\n";shared.phase=6;}CoUninitialize();});
    try {
        const DWORD magic=0x34424D4B;bridgeValue(magic);const auto began=preciseMilliseconds();LONGLONG pass=1,nextReply=1;size_t next=0;bool readySent=false;
        LONG sentPhase=-1,sentQueries=-1;double sentCurrent=0,sentStop=0;LONGLONG sentPass=0;
        while(runtime||preciseMilliseconds()-began<20000) {
            DWORD available=0;if(!PeekNamedPipe(GetStdHandle(STD_INPUT_HANDLE),nullptr,0,nullptr,&available,nullptr)){shared.command=2;queue.Wake();break;}
            // Byte2 retirement; byte3 + LONG kind/operand + int64 generation/id.
            if(available){BYTE command=0;bridgeRead(&command,1);
                if(command==2){shared.command=2;queue.Wake();break;}
                if(command!=3)throw std::runtime_error("Unknown control bridge command");
                LONG kind=0,operand=0;LONGLONG sourceGeneration=0,id=0;bridgeRead(&kind,4);bridgeRead(&operand,4);bridgeRead(&sourceGeneration,8);bridgeRead(&id,8);
                double positionSeconds=0;if(kind==12)bridgeRead(&positionSeconds,sizeof(positionSeconds));
                const auto queued=queue.Submit(kind,operand,sourceGeneration==generation?1:2,positionSeconds);
                if(queued!=id)throw std::runtime_error("Control bridge request order differs");
            }
            if(shared.phase==6)throw std::runtime_error("Control bridge graph failed");
            const auto activePass=queue.playbackPass.load();if(activePass!=pass){pass=activePass;next=0;readySent=false;}
            CapturedMovieFrame frame;
            if(!readySent&&capture.delivered.Copy(0,frame)&&frame.playbackPass==pass){controlBridgeFrame(1,generation,pass,0,frame,runtime);readySent=true;}
            while(runtime?capture.rendered.Take(frame):capture.rendered.Copy(next,frame)){if(frame.playbackPass!=pass)break;controlBridgeFrame(2,generation,pass,(LONGLONG)next,frame,runtime);++next;}
            MovieControlReply reply{};
            while(runtime?queue.Take(nextReply,reply):queue.Copy(nextReply,reply)) {
                const bool audioReply=reply.request.kind==8||reply.request.kind==9||reply.request.kind==11;
                const DWORD kind=audioReply?6:5;bridgeValue(kind);bridgeValue(generation);bridgeValue(reply.request.id);bridgeValue(reply.playbackPass);
                bridgeValue(reply.request.kind);bridgeValue(reply.operationResult);bridgeValue(reply.currentResult);bridgeValue(reply.stopResult);bridgeValue(reply.rateResult);
                bridgeValue(reply.current);bridgeValue(reply.stop);bridgeValue(reply.rate);bridgeValue(reply.workerMs);
                if(audioReply){bridgeValue(reply.audioQueryResult);bridgeValue(reply.audioRestoreResult);
                    bridgeValue(reply.attenuationBefore);bridgeValue(reply.attenuationAfter);bridgeValue(reply.attenuationRestored);
                    const LONG attempted=reply.audioAttempted?1:0;bridgeValue(attempted);}
                ++nextReply;
            }
            const LONG phase=shared.phase;const double current=shared.current,stop=shared.stop;const LONG queries=shared.clockQueries;
            // A prepared/EOF graph has no changing observations. Avoid thousands
            // of identical pipe writes and managed reader wakeups per second.
            if(!runtime||phase!=sentPhase||current!=sentCurrent||stop!=sentStop||queries!=sentQueries||pass!=sentPass){
                const DWORD kind=3;bridgeValue(kind);bridgeValue(generation);bridgeValue(pass);
                bridgeValue(phase);bridgeValue(current);bridgeValue(stop);bridgeValue(queries);
                sentPhase=phase;sentCurrent=current;sentStop=stop;sentQueries=queries;sentPass=pass;
            }
            Sleep(1);
        }
        shared.command=2;queue.Wake();worker.join();if(shared.phase!=5)throw std::runtime_error("Control bridge graph not retired");
        const DWORD kind=4;bridgeValue(kind);bridgeValue(generation);bridgeValue(shared.runCalls.load());
    }catch(...){shared.command=2;queue.Wake();if(worker.joinable())worker.join();throw;}
}
