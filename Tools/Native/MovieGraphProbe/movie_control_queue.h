// Bounded research request/reply queue. All COM stays on the graph worker.
// Source generation and IDs are managed research guards, not native fields.
struct MovieControlRequest {LONGLONG id,generation;LONG kind,operand;double positionSeconds=0;};
struct MovieControlReply {
    MovieControlRequest request{};LONG operationResult=S_OK,currentResult=S_OK,stopResult=S_OK,rateResult=S_OK;
    double current=0,stop=0,rate=0,stopCurrent=0,workerMs=0;
    // Numeric research telemetry only; deliberately absent from KMB2 ABI.
    bool runTimingMeasured=false,postQueriesMeasured=false;
    double muteMs=0,runBeginMs=0,runEndMs=0,runMs=0;
    double postCurrentMs=0,postStopMs=0,postRateMs=0;
    double stateMs=0;OAFilterState graphState=State_Stopped;
    size_t renderedBefore=0,audioBefore=0;
    LONG retainedFlags=0;DWORD threadId=0;
    LONGLONG playbackPass=1;
    LONG audioQueryResult=E_PENDING,audioRestoreResult=E_PENDING;
    LONG attenuationBefore=0,attenuationAfter=0,attenuationRestored=0;
    bool audioAttempted=false;
    std::vector<LONG> order; // current1,stop2,seek3,rate4,Run5,Stop6,get-rate7,state8,get-volume9,put-volume10,restore-mute11.
};
struct MovieControlQueue {
    std::mutex gate;std::vector<MovieControlRequest> requests;std::vector<MovieControlReply> replies;
    std::condition_variable ready;
    std::function<void()> changed;
    const LONGLONG generation=1;LONGLONG nextId=0;
    MovieCaptureRequest* capture=nullptr;
    std::atomic<LONGLONG> playbackPass{1};
    LONGLONG Submit(LONG kind,LONG operand=0,LONGLONG sourceGeneration=1,double positionSeconds=0) {
        std::lock_guard<std::mutex> held(gate);if(requests.size()>=64)throw std::runtime_error("Control request bound exceeded");
        const auto id=++nextId;requests.push_back({id,sourceGeneration,kind,operand,positionSeconds});ready.notify_one();return id;
    }
    void Wake(){ready.notify_one();}
    void WaitForRequest(const std::atomic<int>& emergency){
        std::unique_lock<std::mutex> held(gate);
        ready.wait(held,[&]{return !requests.empty()||emergency.load()!=0;});
    }
    bool Pop(MovieControlRequest& value) {
        std::lock_guard<std::mutex> held(gate);if(requests.empty())return false;
        value=requests.front();requests.erase(requests.begin());return true;
    }
    void Publish(const MovieControlReply& reply) {
        std::lock_guard<std::mutex> held(gate);if(replies.size()>=128)throw std::runtime_error("Control reply bound exceeded");replies.push_back(reply);if(changed)changed();
    }
    bool Take(LONGLONG id,MovieControlReply& reply) {
        std::lock_guard<std::mutex> held(gate);
        if(replies.empty()||replies.front().request.id!=id)return false;
        reply=replies.front();replies.erase(replies.begin());return true;
    }
    bool Copy(LONGLONG id,MovieControlReply& reply) {
        std::lock_guard<std::mutex> held(gate);for(const auto& value:replies)if(value.request.id==id){reply=value;return true;}return false;
    }
};
