// Research seam: graph and all COM calls belong to one owned worker.
// Host reads atomic snapshots; no sample buffers, Unity or audio audition.
#include "movie_control_queue.h"
struct MovieWorkerProbe {
    struct PositionObservation {double begin,end,current,stop;int beginPhase,endPhase;};
    std::atomic<int> phase{0},command{0}; // preparing,ready,starting,playing,complete,retired,error
    std::atomic<double> current{0},stop{0},runMs{0},runStartedMs{0},runReturnedMs{0},firstRenderedMs{0};
    std::atomic<long> runCalls{0};
    std::atomic<long> clockQueries{0};
    std::atomic<REFERENCE_TIME> firstRenderedStart100ns{0};
    bool observeOnset=false;
    bool runtime=false;
    MovieControlQueue* controls=nullptr;
    NumericTrace* audioTrace=nullptr;
    std::atomic<long> observerError{0};
    std::vector<PositionObservation> observations;
};
static void controlledWorkerLifetime(IMediaControl* control,IMediaPosition* position,IBasicAudio* audio,MovieWorkerProbe& worker) {
    LONG retainedFlags=0;const auto began=preciseMilliseconds();
    while(worker.runtime||preciseMilliseconds()-began<15000) {
        if(worker.command.exchange(0)==2){require(control->Stop(),"ControlledEmergencyRetire");worker.phase=5;return;}
        MovieControlRequest request{};
        if(worker.controls->Pop(request)) {
            MovieControlReply reply{};reply.request=request;reply.threadId=GetCurrentThreadId();const auto started=preciseMilliseconds();
            if(request.generation!=worker.controls->generation){reply.operationResult=E_INVALIDARG;reply.workerMs=preciseMilliseconds()-started;worker.controls->Publish(reply);continue;}
            auto current=[&]{reply.order.push_back(1);reply.currentResult=position->get_CurrentPosition(&reply.current);};
            auto stop=[&]{reply.order.push_back(2);reply.stopResult=position->get_StopTime(&reply.stop);};
            auto run=[&]{const auto muteAt=preciseMilliseconds();LONG volume=0;if(audio){require(audio->get_Volume(&volume),"ControlledRunMute");if(!worker.runtime&&volume!=-10000)throw std::runtime_error("Controlled graph unmuted");}
                else if(!worker.runtime)throw std::runtime_error("Research audio owner absent");
                reply.muteMs=preciseMilliseconds()-muteAt;
                reply.renderedBefore=worker.controls->capture?worker.controls->capture->rendered.Count():0;
                reply.audioBefore=worker.audioTrace?worker.audioTrace->Count():0;
                reply.order.push_back(5);worker.phase=2;++worker.runCalls;reply.runBeginMs=preciseMilliseconds();const auto hr=control->Run();
                reply.runEndMs=preciseMilliseconds();reply.runMs=reply.runEndMs-reply.runBeginMs;reply.runTimingMeasured=true;worker.phase=SUCCEEDED(hr)?3:1;return hr;};
            auto beginPass=[&]{const auto pass=++worker.controls->playbackPass;
                if(worker.controls->capture){worker.controls->capture->delivered.BeginPass(pass);worker.controls->capture->rendered.BeginPass(pass);}};
            switch(request.kind) {
            case 0: current();stop();break;
            case 1: reply.order.push_back(3);reply.operationResult=position->put_CurrentPosition((double)request.operand/1000.0);break;
            case 2: reply.order.push_back(4);reply.operationResult=position->put_Rate((double)request.operand/100.0);break;
            case 3: reply.operationResult=run();retainedFlags=request.operand;break;
            case 12: // Native double seek; no Stop/Pause, clamp or millisecond conversion.
                reply.order.push_back(3);reply.operationResult=position->put_CurrentPosition(request.positionSeconds);break;
            case 13: // Native Run permits an already-started retained graph.
                reply.operationResult=run();retainedFlags=request.operand;break;
            case 14: // Fresh native StopTime getter, not cached graph metadata.
                stop();break;
            case 4: current();reply.stopCurrent=reply.current;reply.order.push_back(6);reply.operationResult=control->Stop();worker.phase=1;break;
            case 5: // Original loop branch is reachable only at current>=stop.
                current();stop();
                if(FAILED(reply.currentResult)||FAILED(reply.stopResult)||reply.current<reply.stop){reply.operationResult=E_PENDING;break;}
                current();reply.stopCurrent=reply.current;reply.order.push_back(6);reply.operationResult=control->Stop();
                if(FAILED(reply.operationResult))break;
                if(worker.controls->capture)beginPass();
                reply.order.push_back(3);reply.operationResult=position->put_CurrentPosition(0);
                if(FAILED(reply.operationResult))break;
                reply.operationResult=run();retainedFlags=1;break;
            case 6: reply.order.push_back(6);reply.operationResult=control->Stop();worker.phase=5;break;
            case 7: // Explicit research preparation, not native seek opcode.
                reply.order.push_back(6);reply.operationResult=control->Stop();if(FAILED(reply.operationResult))break;
                beginPass();worker.phase=0;
                reply.order.push_back(3);reply.operationResult=position->put_CurrentPosition((double)request.operand/1000.0);if(FAILED(reply.operationResult))break;
                reply.operationResult=control->Pause();if(FAILED(reply.operationResult))break;
                {const auto deadline=GetTickCount64()+5000;bool ready=false;
                    while(GetTickCount64()<deadline){OAFilterState state;const auto hr=control->GetState(0,&state);
                        if(FAILED(hr)){reply.operationResult=hr;break;}
                        if(hr==S_OK&&state==State_Paused&&worker.controls->capture&&worker.controls->capture->delivered.Count()>0){ready=true;break;}Sleep(1);}
                    if(!ready&&SUCCEEDED(reply.operationResult))reply.operationResult=E_ABORT;
                    if(ready)worker.phase=1;}
                break;
            case 8: // Stopped attenuation experiment; never a production mute policy.
                if(!audio){reply.operationResult=reply.audioQueryResult=reply.audioRestoreResult=E_NOTIMPL;break;}
                {OAFilterState state;reply.order.push_back(8);reply.operationResult=control->GetState(0,&state);
                    if(FAILED(reply.operationResult))break;
                    if(request.operand!=-10000&&state!=State_Stopped){reply.operationResult=E_ACCESSDENIED;break;}
                    reply.order.push_back(9);reply.audioQueryResult=audio->get_Volume(&reply.attenuationBefore);
                    require(reply.audioQueryResult,"AudioControlBefore");
                    if(reply.attenuationBefore!=-10000)throw std::runtime_error("Audio control graph not muted");
                    reply.order.push_back(10);reply.audioAttempted=true;reply.operationResult=audio->put_Volume(request.operand);
                    reply.order.push_back(9);reply.audioQueryResult=audio->get_Volume(&reply.attenuationAfter);
                    // Restore even if readback fails; verify before any later Pause/Run.
                    reply.order.push_back(11);reply.audioRestoreResult=audio->put_Volume(-10000);
                    require(reply.audioRestoreResult,"AudioControlRestoreMute");
                    reply.order.push_back(9);const auto restored=audio->get_Volume(&reply.attenuationRestored);
                    require(restored,"AudioControlRestoredQuery");if(reply.attenuationRestored!=-10000)throw std::runtime_error("Audio control mute restoration differs");
                }break;
            case 9:
                if(!audio){reply.operationResult=reply.audioQueryResult=reply.audioRestoreResult=E_NOTIMPL;break;}
                reply.order.push_back(9);reply.audioQueryResult=audio->get_Volume(&reply.attenuationAfter);
                reply.attenuationBefore=reply.attenuationRestored=reply.attenuationAfter;
                reply.audioRestoreResult=S_FALSE;reply.operationResult=reply.audioQueryResult;break;
            case 11: // Runtime persistent IBasicAudio gain, no research restoration.
                if(!worker.runtime){reply.operationResult=E_ACCESSDENIED;break;}
                if(!audio){reply.operationResult=reply.audioQueryResult=reply.audioRestoreResult=E_NOTIMPL;break;}
                reply.audioAttempted=true;
                reply.audioQueryResult=audio->get_Volume(&reply.attenuationBefore);
                reply.operationResult=audio->put_Volume(request.operand);
                reply.audioQueryResult=audio->get_Volume(&reply.attenuationAfter);
                reply.attenuationRestored=reply.attenuationAfter;reply.audioRestoreResult=S_FALSE;
                break;
            case 10: // Isolated research observation after completed Run, never a new VM wait.
                {const auto stateAt=preciseMilliseconds();reply.operationResult=control->GetState(0,&reply.graphState);reply.stateMs=preciseMilliseconds()-stateAt;}break;
            default: reply.operationResult=E_INVALIDARG;break;
            }
            // Fresh completed replies, not Starting atomic snapshots.
            if(request.kind<12||request.kind>14){
                auto queryAt=preciseMilliseconds();current();reply.postCurrentMs=preciseMilliseconds()-queryAt;
                queryAt=preciseMilliseconds();stop();reply.postStopMs=preciseMilliseconds()-queryAt;
                queryAt=preciseMilliseconds();reply.order.push_back(7);reply.rateResult=position->get_Rate(&reply.rate);reply.postRateMs=preciseMilliseconds()-queryAt;reply.postQueriesMeasured=true;
                worker.current=reply.current;worker.stop=reply.stop;++worker.clockQueries;
            }else if(request.kind==14){worker.stop=reply.stop;}
            //12/13 replies acknowledge the exact native command only. Do not
            //insert diagnostic GetCurrent/GetStop/GetRate into69350's sequence.
            reply.retainedFlags=retainedFlags;reply.playbackPass=worker.controls->playbackPass;reply.workerMs=preciseMilliseconds()-started;
            worker.controls->Publish(reply);
            if(request.kind==6)return;
        }
        if(worker.phase==3){double current=0,stop=0;require(position->get_CurrentPosition(&current),"ControlledCurrent");require(position->get_StopTime(&stop),"ControlledStop");
            worker.current=current;worker.stop=stop;++worker.clockQueries;if(current>=stop)worker.phase=4;
            if(worker.controls->changed)worker.controls->changed();}
        if(worker.runtime&&worker.phase!=3)worker.controls->WaitForRequest(worker.command);
        else Sleep(1); // Playing position observation/research polling; not an authored wait.
    }
    throw std::runtime_error("Controlled worker lifetime timeout");
}
class PositionObserverProbe {
    std::atomic<bool> done{false};
    std::thread observer;
public:
    PositionObserverProbe(IMediaPosition* position,MovieWorkerProbe& shared) {
        if(!shared.observeOnset)return;
        position->AddRef();
        observer=std::thread([&,position]{
            const auto initialized=CoInitializeEx(nullptr,COINIT_MULTITHREADED);
            if(FAILED(initialized)){shared.observerError=initialized;position->Release();return;}
            while(!done) {
                const int phase=shared.phase;
                if(phase>=2&&phase<=4) {
                    MovieWorkerProbe::PositionObservation record{};record.beginPhase=phase;record.begin=preciseMilliseconds();
                    const auto current=position->get_CurrentPosition(&record.current);
                    const auto stop=position->get_StopTime(&record.stop);
                    record.end=preciseMilliseconds();record.endPhase=shared.phase;
                    if(FAILED(current)||FAILED(stop)){shared.observerError=FAILED(current)?current:stop;break;}
                    if(shared.observations.size()>=4096){shared.observerError=E_ABORT;break;}
                    shared.observations.push_back(record);
                }
                Sleep(1);
            }
            position->Release();CoUninitialize();
        });
    }
    ~PositionObserverProbe(){done=true;if(observer.joinable())observer.join();}
};
static void workerGraphLifetime(IMediaControl* control,IMediaPosition* position,IBasicAudio* audio,
    NumericTap* videoTap,MetadataRenderer* renderer,MovieWorkerProbe& worker) {
    LONG volume=0;if(audio){require(audio->get_Volume(&volume),"WorkerMute");if(volume!=-10000)throw std::runtime_error("Worker not muted");}
    else if(!worker.runtime)throw std::runtime_error("Research audio owner absent");
    require(position->put_CurrentPosition(0),"WorkerSeek");require(control->Pause(),"WorkerPause");
    const double preparedAt=preciseMilliseconds();bool ready=false;
    while(preciseMilliseconds()-preparedAt<5000) {
        OAFilterState state;const auto status=control->GetState(0,&state);require(status,"WorkerPrepareState");
        if(status==S_OK&&state==State_Paused&&videoTap->samples.Count()){ready=true;break;}Sleep(1);
    }
    if(!ready)throw std::runtime_error("Worker preroll timeout");
    double current=0,stop=0;require(position->get_CurrentPosition(&current),"WorkerPreparedCurrent");
    require(position->get_StopTime(&stop),"WorkerPreparedStop");worker.current=current;worker.stop=stop;
    PositionObserverProbe observer(position,worker);worker.phase=1;
    if(worker.controls){controlledWorkerLifetime(control,position,audio,worker);return;}
    const double deadline=preciseMilliseconds()+10000;
    while(preciseMilliseconds()<deadline) {
        const int command=worker.command.exchange(0);
        if(command==2){require(control->Stop(),"WorkerRetire");worker.phase=5;return;}
        if(command==1) {
            if(worker.phase!=1)throw std::runtime_error("Worker start phase differs");
            require(audio->get_Volume(&volume),"WorkerRunMute");if(volume!=-10000)throw std::runtime_error("Worker mute changed");
            const double began=preciseMilliseconds();worker.runStartedMs=began;worker.phase=2;++worker.runCalls;
            require(control->Run(),"WorkerRun");worker.runReturnedMs=preciseMilliseconds();worker.runMs=worker.runReturnedMs.load()-began;worker.phase=3;
        }
        if(worker.phase==3) {
            require(position->get_CurrentPosition(&current),"WorkerCurrent");require(position->get_StopTime(&stop),"WorkerStop");
            worker.current=current;worker.stop=stop;++worker.clockQueries;if(current>=stop)worker.phase=4;
            if(!worker.firstRenderedMs){worker.firstRenderedMs=renderer->rendered.FirstObservedMs();worker.firstRenderedStart100ns=renderer->rendered.FirstStartTime();}
        }
        Sleep(1);
    }
    throw std::runtime_error("Worker lifetime timeout");
}
