// Generic KMB5 runtime transport (split diagnostic timing; KMB4 controls mode retained). Blocking stdin belongs to its own thread;
// frames, correlated replies and position changes wake the output owner.
// No polling sleep, graph-clock change or game resource constants.
class MovieBridgeNotification {
    std::mutex gate;
    std::condition_variable ready;
    unsigned long long version=0;
public:
    void Notify(){std::lock_guard<std::mutex> held(gate);++version;ready.notify_all();}
    unsigned long long Version(){std::lock_guard<std::mutex> held(gate);return version;}
    void Wait(unsigned long long previous){std::unique_lock<std::mutex> held(gate);ready.wait(held,[&]{return version!=previous;});}
};
static void runRuntimeControlBridge(const std::vector<BYTE>& bytes,LONG width,LONG height,LONGLONG generation,bool systemClock) {
    if(sizeof(void*)!=4||generation<=0)throw std::runtime_error("Runtime bridge requires x86 positive generation");
    MovieWorkerProbe shared;MovieControlQueue queue;MovieCaptureRequest capture(width,height,L"");
    MovieBridgeNotification notification;std::atomic<bool> inputDone{false},inputStop{false};std::exception_ptr inputError;
    shared.controls=&queue;shared.runtime=true;queue.capture=&capture;
    capture.delivered.streaming=capture.rendered.streaming=true;
    queue.changed=[&]{notification.Notify();};capture.delivered.changed=queue.changed;capture.rendered.changed=queue.changed;
    std::thread worker([&]{
        const auto initialized=CoInitializeEx(nullptr,COINIT_MULTITHREADED);
        if(FAILED(initialized)){shared.phase=6;notification.Notify();return;}
        try{sampleProbe(bytes,false,0,false,&shared,&capture,false,systemClock);}
        catch(const std::exception& error){std::cerr<<error.what()<<"\n";shared.phase=6;}
        CoUninitialize();notification.Notify();
    });
    std::thread input([&]{
        try{
            while(!inputStop){
                BYTE command=0;bridgeRead(&command,1);
                if(command==2)break;
                if(command!=3)throw std::runtime_error("Unknown runtime bridge command");
                LONG kind=0,operand=0;LONGLONG sourceGeneration=0,id=0;
                bridgeRead(&kind,4);bridgeRead(&operand,4);bridgeRead(&sourceGeneration,8);bridgeRead(&id,8);
                double positionSeconds=0;if(kind==12)bridgeRead(&positionSeconds,sizeof(positionSeconds));
                if(queue.Submit(kind,operand,sourceGeneration==generation?1:2,positionSeconds)!=id)
                    throw std::runtime_error("Runtime request order differs");
            }
        }catch(...){inputError=std::current_exception();}
        inputDone=true;shared.command=2;queue.Wake();notification.Notify();
    });
    auto join=[&]{
        shared.command=2;queue.Wake();
        inputStop=true;
        // Cancel may race the first blocking read. Keep canceling only our
        // owned input thread until it observes shutdown; never leave a join
        // waiting on a pipe whose writer is still alive after graph failure.
        const auto deadline=GetTickCount64()+10000;
        while(!inputDone){
            CancelSynchronousIo((HANDLE)input.native_handle());
            if(GetTickCount64()>=deadline)ExitProcess(1); // Operational owned-process cleanup guard.
            Sleep(1);
        }
        if(worker.joinable())worker.join();if(input.joinable())input.join();
    };
    try{
        const DWORD magic=0x35424D4B;bridgeValue(magic);
        LONGLONG pass=1,nextReply=1,sequence=0;bool readySent=false;
        LONG sentPhase=-1,sentQueries=-1;double sentCurrent=0,sentStop=0;LONGLONG sentPass=0;
        while(!inputDone){
            const auto version=notification.Version();
            if(shared.phase==6)throw std::runtime_error("Runtime graph failed");
            const auto activePass=queue.playbackPass.load();
            if(activePass!=pass){pass=activePass;sequence=0;readySent=false;}
            CapturedMovieFrame frame;
            if(!readySent&&capture.delivered.Copy(0,frame)&&frame.playbackPass==pass){
                controlBridgeFrame(1,generation,pass,0,frame,true);readySent=true;
            }
            while(capture.rendered.Take(frame)){
                if(frame.playbackPass!=pass)break;
                controlBridgeFrame(2,generation,pass,sequence++,frame,true);
            }
            MovieControlReply reply{};
            while(queue.Take(nextReply,reply)){
                const bool audio=reply.request.kind==8||reply.request.kind==9||reply.request.kind==11;
                const DWORD kind=audio?6:5;bridgeValue(kind);bridgeValue(generation);bridgeValue(reply.request.id);bridgeValue(reply.playbackPass);
                bridgeValue(reply.request.kind);bridgeValue(reply.operationResult);bridgeValue(reply.currentResult);bridgeValue(reply.stopResult);bridgeValue(reply.rateResult);
                bridgeValue(reply.current);bridgeValue(reply.stop);bridgeValue(reply.rate);bridgeValue(reply.workerMs);
                const DWORD timingFlags=(reply.runTimingMeasured?1u:0u)|(reply.postQueriesMeasured?2u:0u);bridgeValue(timingFlags);
                bridgeValue(reply.runMs);bridgeValue(reply.muteMs);bridgeValue(reply.postCurrentMs);bridgeValue(reply.postStopMs);bridgeValue(reply.postRateMs);
                if(audio){bridgeValue(reply.audioQueryResult);bridgeValue(reply.audioRestoreResult);
                    bridgeValue(reply.attenuationBefore);bridgeValue(reply.attenuationAfter);bridgeValue(reply.attenuationRestored);
                    const LONG attempted=reply.audioAttempted?1:0;bridgeValue(attempted);}
                ++nextReply;
            }
            const LONG phase=shared.phase,queries=shared.clockQueries;const double current=shared.current,stop=shared.stop;
            if(phase!=sentPhase||queries!=sentQueries||current!=sentCurrent||stop!=sentStop||pass!=sentPass){
                const DWORD kind=3;bridgeValue(kind);bridgeValue(generation);bridgeValue(pass);bridgeValue(phase);bridgeValue(current);bridgeValue(stop);bridgeValue(queries);
                sentPhase=phase;sentCurrent=current;sentStop=stop;sentQueries=queries;sentPass=pass;
            }
            notification.Wait(version);
        }
        join();
        if(inputError)std::rethrow_exception(inputError);
        if(shared.phase!=5)throw std::runtime_error("Runtime graph not retired");
        const DWORD kind=4;bridgeValue(kind);bridgeValue(generation);bridgeValue(shared.runCalls.load());
    }catch(...){join();throw;}
}
