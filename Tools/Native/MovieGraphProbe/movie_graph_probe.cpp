// Research only. Microsoft Async Reader sample supplies standard byte transport.
// No game process/code or window. Buffer reads require explicit --frames mode.
// Default mode stays stopped; --samples runs with verified minimum audio volume.
#include <streams.h>
#include "asyncio.h"
#include "asyncrdr.h"
#include <fstream>
#include <iostream>
#include <iomanip>
#include <vector>
#include <stdexcept>
#include <algorithm>
#include <thread>
#include <atomic>
#include <mutex>
#include <condition_variable>
#include <functional>
#include <string>
#include <tlhelp32.h>

static double preciseMilliseconds() {
    LARGE_INTEGER counter{},frequency{};
    QueryPerformanceCounter(&counter);QueryPerformanceFrequency(&frequency);
    return static_cast<double>(counter.QuadPart)*1000.0/frequency.QuadPart;
}
static void decoderModules() {
    const HANDLE snapshot=CreateToolhelp32Snapshot(TH32CS_SNAPMODULE,GetCurrentProcessId());
    if(snapshot==INVALID_HANDLE_VALUE)throw std::runtime_error("Module snapshot failed");
    MODULEENTRY32W module{};module.dwSize=sizeof(module);bool first=true;
    std::cout<<"[";
    for(BOOL found=Module32FirstW(snapshot,&module);found;found=Module32NextW(snapshot,&module)) {
        if(_wcsicmp(module.szModule,L"quartz.dll")!=0&&wcsstr(module.szModule,L"mpeg")==nullptr)continue;
        if(!first)std::cout<<",";first=false;std::cout<<"{\"path\":\"";
        for(const auto* p=module.szExePath;*p;++p){if(*p==L'\\'||*p==L'"')std::cout<<'\\';std::cout<<(char)*p;}
        std::cout<<"\"}";
    }
    CloseHandle(snapshot);std::cout<<"]";
}

struct NumericSample {
    REFERENCE_TIME start=0,end=0;
    LONGLONG mediaStart=0,mediaEnd=0;
    HRESULT timeResult=E_FAIL,mediaResult=E_FAIL;
    LONG bytes=0;
    double observedMs=0;
    bool preroll=false,discontinuity=false,sync=false;
};
class NumericTrace {
    CCritSec lock;
    std::vector<NumericSample> records;
public:
    NumericTrace(){records.reserve(128);}
    bool Record(IMediaSample* sample) {
        NumericSample record;
        record.observedMs=preciseMilliseconds();
        record.timeResult=sample->GetTime(&record.start,&record.end);
        record.mediaResult=sample->GetMediaTime(&record.mediaStart,&record.mediaEnd);
        record.bytes=sample->GetActualDataLength();record.preroll=sample->IsPreroll()==S_OK;
        record.discontinuity=sample->IsDiscontinuity()==S_OK;record.sync=sample->IsSyncPoint()==S_OK;
        CAutoLock held(&lock);
        if(records.size()>=4096) return false;
        records.push_back(record);return true;
    }
    void Clear(){CAutoLock held(&lock);records.clear();}
    size_t Count(){CAutoLock held(&lock);return records.size();}
    double FirstObservedMs(){CAutoLock held(&lock);return records.empty()?0:records.front().observedMs;}
    REFERENCE_TIME FirstStartTime(){CAutoLock held(&lock);return records.empty()?0:records.front().start;}
    double ObservedAt(size_t index){CAutoLock held(&lock);return index<records.size()?records[index].observedMs:0;}
    void Write() {
        CAutoLock held(&lock);bool first=true;std::cout<<"[";
        for(const auto& r:records) {
            if(!first)std::cout<<",";first=false;
            std::cout<<"{\"start100ns\":"<<r.start<<",\"end100ns\":"<<r.end
                <<",\"timeHresult\":"<<r.timeResult<<",\"mediaHresult\":"<<r.mediaResult
                <<",\"mediaStart\":"<<r.mediaStart<<",\"mediaEnd\":"<<r.mediaEnd
                <<",\"bytes\":"<<r.bytes<<",\"preroll\":"<<(r.preroll?"true":"false")
                <<",\"discontinuity\":"<<(r.discontinuity?"true":"false")<<",\"sync\":"<<(r.sync?"true":"false")<<"}";
        }
        std::cout<<"]";
    }
};

static void require(HRESULT hr, const char* stage) {
    if (FAILED(hr)) { std::cerr << stage << " HRESULT=0x" << std::hex << (unsigned long)hr << "\n"; throw std::runtime_error(stage); }
}
template<class T> struct Owned {
    T* value=nullptr;
    ~Owned(){ if(value) value->Release(); }
    T** out(){return &value;}
    T* operator->(){return value;}
};
class MemoryStream final : public CAsyncStream {
    const std::vector<BYTE>& bytes;
    LONGLONG position=0;
    CCritSec lock;
public:
    unsigned reads=0, seeks=0;
    explicit MemoryStream(const std::vector<BYTE>& input):bytes(input){}
    HRESULT SetPointer(LONGLONG p) override {
        if(p<0 || p>(LONGLONG)bytes.size()) return E_FAIL;
        position=p; seeks++; return S_OK;
    }
    HRESULT Read(PBYTE output,DWORD count,BOOL,LPDWORD actual) override {
        if(!output||!actual) return E_POINTER;
        *actual=(DWORD)std::min<LONGLONG>(count,(LONGLONG)bytes.size()-position);
        memcpy(output,bytes.data()+(size_t)position,*actual);
        position+=*actual; reads++; return *actual==count?S_OK:S_FALSE;
    }
    LONGLONG Size(LONGLONG* available=nullptr) override {
        if(available) *available=(LONGLONG)bytes.size(); return (LONGLONG)bytes.size();
    }
    DWORD Alignment() override {return 1;}
    void Lock() override {lock.Lock();}
    void Unlock() override {lock.Unlock();}
};
class ByteSource final : public CAsyncReader {
public:
    ByteSource(MemoryStream* stream,HRESULT* hr):CAsyncReader((TCHAR*)TEXT("NumericByteSource"),nullptr,stream,hr) {
        // Native CAsyncReader constructor uses this SDK class ID, rather than
        // the public sample's CLSID_AsyncSample. No registration is performed.
        m_clsid=CLSID_AsyncReader;
        m_mt.SetType(&MEDIATYPE_Stream);
        m_mt.SetSubtype(&MEDIASUBTYPE_MPEG1System);
    }
};
// Matches original video's base class and accepted RGB transport; samples are
// forbidden in this stopped graph, so no decoded content can be published.
#include "movie_frame_capture.h"
class MetadataRenderer final : public CBaseVideoRenderer {
    bool observe=false;
public:
    LONG samples=0;
    LONG width=0,height=0;
    NumericTrace rendered;
    double lastRunMs=0;
    MovieFrameCapture* capture=nullptr;
    MetadataRenderer(HRESULT* hr,bool sampleMode=false):CBaseVideoRenderer(CLSID_NULL,(TCHAR*)TEXT("MetadataRenderer"),nullptr,hr),observe(sampleMode){}
    HRESULT CheckMediaType(const CMediaType* type) override {
        if(capture)return *type->Type()==MEDIATYPE_Video&&*type->FormatType()==FORMAT_VideoInfo&&
            *type->Subtype()==(capture->yuy2?MEDIASUBTYPE_YUY2:MEDIASUBTYPE_RGB24)?S_OK:E_FAIL;
        return *type->Type()==MEDIATYPE_Video && *type->FormatType()==FORMAT_VideoInfo &&
            (*type->Subtype()==MEDIASUBTYPE_RGB24 || *type->Subtype()==MEDIASUBTYPE_ARGB32)?S_OK:E_FAIL;
    }
    HRESULT SetMediaType(const CMediaType* type) override {
        if(type->FormatLength()<sizeof(VIDEOINFOHEADER)) return E_INVALIDARG;
        const auto* info=(const VIDEOINFOHEADER*)type->Format();
        width=info->bmiHeader.biWidth; height=info->bmiHeader.biHeight;
        if(capture){const auto hr=capture->SetFormat(type);if(FAILED(hr))return hr;}
        return CBaseVideoRenderer::SetMediaType(type);
    }
    HRESULT DoRenderSample(IMediaSample* sample) override {
        InterlockedIncrement(&samples);
        if(capture){const auto hr=capture->Record(sample);if(FAILED(hr))return hr;}
        return observe?(rendered.Record(sample)?S_OK:E_ABORT):E_UNEXPECTED;
    }
    STDMETHODIMP Run(REFERENCE_TIME start) override {
        const double began=preciseMilliseconds();const auto result=CBaseVideoRenderer::Run(start);
        lastRunMs=preciseMilliseconds()-began;return result;
    }
};
static void topology(IGraphBuilder* graph) {
    Owned<IEnumFilters> filters;
    require(graph->EnumFilters(filters.out()),"EnumFilters");
    bool first=true;
    for(;;) {
        Owned<IBaseFilter> filter;
        if(filters->Next(1,filter.out(),nullptr)!=S_OK) break;
        CLSID clsid{}; require(filter->GetClassID(&clsid),"FilterClass");
        wchar_t id[40]{}; StringFromGUID2(clsid,id,40);
        FILTER_STATE state; require(filter->GetState(0,&state),"FilterState");
        if(state!=State_Stopped) throw std::runtime_error("Filter not stopped");
        if(!first) std::cout<<","; first=false;
        std::cout<<"{\"clsid\":\"";
        for(const auto c:id) {if(!c) break;std::cout<<(char)c;}
        std::cout<<"\",\"state\":"<<state<<",\"pins\":[";
        Owned<IEnumPins> pins; require(filter->EnumPins(pins.out()),"EnumPins"); bool firstPin=true;
        for(;;) {
            Owned<IPin> pin; if(pins->Next(1,pin.out(),nullptr)!=S_OK) break;
            AM_MEDIA_TYPE type{};
            if(FAILED(pin->ConnectionMediaType(&type))) continue;
            if(!firstPin) std::cout<<",";firstPin=false;
            wchar_t major[40]{},subtype[40]{};
            StringFromGUID2(type.majortype,major,40);StringFromGUID2(type.subtype,subtype,40);
            std::cout<<"{\"major\":\"";for(const auto c:major){if(!c)break;std::cout<<(char)c;}
            std::cout<<"\",\"subtype\":\"";for(const auto c:subtype){if(!c)break;std::cout<<(char)c;}
            std::cout<<"\"";
            if(type.formattype==FORMAT_VideoInfo&&type.cbFormat>=sizeof(VIDEOINFOHEADER)) {
                const auto& bmi=((const VIDEOINFOHEADER*)type.pbFormat)->bmiHeader;
                std::cout<<",\"width\":"<<bmi.biWidth<<",\"height\":"<<bmi.biHeight<<",\"bitCount\":"<<bmi.biBitCount<<",\"compression\":"<<bmi.biCompression;
            }
            std::cout<<"}"; FreeMediaType(type);
        }
        std::cout<<"]}";
    }
}
static int muxRate(const std::vector<BYTE>& bytes) {
    return ((bytes[9]&127)<<15)|(bytes[10]<<7)|(bytes[11]>>1);
}
static std::vector<BYTE> withMuxRate(const std::vector<BYTE>& bytes,int rate) {
    auto changed=bytes;
    for(size_t p=0;p+6<=changed.size();) {
        if(changed[p]!=0||changed[p+1]!=0||changed[p+2]!=1) throw std::runtime_error("Variant packet boundary");
        if(changed[p+3]==0xB9) break;
        if(changed[p+3]==0xBA) {
            if(p+12>changed.size()) throw std::runtime_error("Variant pack bounds");
            changed[p+9]=(BYTE)(0x80|((rate>>15)&127));changed[p+10]=(BYTE)(rate>>7);changed[p+11]=(BYTE)((rate<<1)|1);
            p+=12;
        } else p+=6+(changed[p+4]<<8|changed[p+5]);
    }
    return changed;
}
static void probe(const std::vector<BYTE>& bytes,const wchar_t* path,bool byteSource,const char* label) {
    MemoryStream stream(bytes);
    Owned<IGraphBuilder> graph;
    require(CoCreateInstance(CLSID_FilterGraph,nullptr,CLSCTX_INPROC_SERVER,IID_IGraphBuilder,(void**)graph.out()),"Graph");
    HRESULT status=S_OK;
    auto* renderer=new MetadataRenderer(&status); require(status,"Renderer");
    Owned<IBaseFilter> sink; require(renderer->QueryInterface(IID_IBaseFilter,(void**)sink.out()),"RendererInterface");
    require(graph->AddFilter(sink.value,L"MetadataRenderer"),"AddRenderer");
    // Must outlive the graph/source. Explicitly detach the source before exit.
    Owned<IBaseFilter> source;
    if(byteSource) {
        auto* custom=new ByteSource(&stream,&status); require(status,"ByteSource");
        require(custom->QueryInterface(IID_IBaseFilter,(void**)source.out()),"SourceInterface");
        require(graph->AddFilter(source.value,L"NumericByteSource"),"AddSource");
        require(graph->Render(custom->GetPin(0)),"RenderSourcePin");
    } else require(graph->RenderFile(path,nullptr),"RenderFile");
    Owned<IMediaControl> control;
    require(graph->QueryInterface(IID_IMediaControl,(void**)control.out()),"Control");
    OAFilterState state;
    require(control->GetState(0,&state),"GraphState");
    if(state!=State_Stopped||renderer->samples!=0) throw std::runtime_error("Graph decoded or not stopped");
    Owned<IMediaPosition> position;
    require(graph->QueryInterface(IID_IMediaPosition,(void**)position.out()),"Position");
    double duration,current,stop;
    require(position->get_Duration(&duration),"Duration");require(position->get_CurrentPosition(&current),"Current");require(position->get_StopTime(&stop),"Stop");
    Owned<IMediaSeeking> seeking;
    require(graph->QueryInterface(IID_IMediaSeeking,(void**)seeking.out()),"Seeking");
    LONGLONG durationTicks=0,stopTicks=0;
    require(seeking->GetDuration(&durationTicks),"DurationTicks");require(seeking->GetStopPosition(&stopTicks),"StopTicks");
    std::cout<<"{\"source\":\""<<label<<"\",\"pointerBytes\":"<<sizeof(void*)
        <<",\"bytes\":"<<bytes.size()<<",\"muxRateUnits50Bytes\":"<<muxRate(bytes)
        <<",\"byteLengthDivMuxSeconds\":"<<(double)bytes.size()/(muxRate(bytes)*50.0)
        <<",\"durationSeconds\":"<<duration<<",\"currentSeconds\":"<<current<<",\"stopSeconds\":"<<stop
        <<",\"duration100ns\":"<<durationTicks<<",\"stop100ns\":"<<stopTicks
        <<",\"width\":"<<renderer->width<<",\"height\":"<<renderer->height<<",\"filters\":[";
    topology(graph.value); std::cout<<"],\"seeks\":[";
    bool first=true;
    for(const double requested:{0.0,0.25,0.0}) {
        const auto result=position->put_CurrentPosition(requested);
        require(position->get_CurrentPosition(&current),"SeekCurrent");
        require(control->GetState(0,&state),"SeekState");
        if(state!=State_Stopped||renderer->samples!=0) throw std::runtime_error("Seek decoded or not stopped");
        if(!first)std::cout<<",";first=false;
        std::cout<<"{\"requestedSeconds\":"<<requested<<",\"hresult\":"<<(long)result<<",\"currentSeconds\":"<<current<<"}";
    }
    std::cout<<"],\"state\":"<<state<<",\"samples\":"<<renderer->samples<<",\"byteReads\":"<<stream.reads<<",\"byteSeeks\":"<<stream.seeks<<"}";
    if(source.value) require(graph->RemoveFilter(source.value),"DetachSource");
}
#include "movie_sample_probe.h"
#include "movie_bridge_probe.h"
#include "movie_reload_probe.h"
#include "movie_controls_probe.h"
#include "movie_control_bridge.h"
#include "movie_runtime_control_bridge.h"
#include "movie_audio_controls_probe.h"
#include "movie_phase_probe.h"
#include "movie_sink_probe.h"
int wmain(int argc,wchar_t** argv) {
    const bool runtimeBridgeMode=argc==5&&(wcscmp(argv[1],L"--bridge-runtime")==0||wcscmp(argv[1],L"--bridge-runtime-system")==0);
    const bool genericFrameMode=argc==6&&wcscmp(argv[2],L"--media-frames")==0;
    const bool controlBridgeMode=argc==5&&wcscmp(argv[1],L"--bridge-controls")==0||runtimeBridgeMode;
    const bool bridgeMode=argc==5&&(wcscmp(argv[1],L"--bridge")==0||controlBridgeMode);
    const bool frameMode=genericFrameMode||(argc==6&&(wcscmp(argv[2],L"--frames")==0||wcscmp(argv[2],L"--yuv-frames")==0||wcscmp(argv[2],L"--phases")==0||wcscmp(argv[2],L"--sinks")==0||wcscmp(argv[2],L"--system-clock-phases")==0));
    if(!bridgeMode&&!frameMode&&argc!=2 && !(argc==3&&(wcscmp(argv[2],L"--audio-controls")==0||wcscmp(argv[2],L"--audio-policy")==0||wcscmp(argv[2],L"--controls")==0||wcscmp(argv[2],L"--native-effects-controls")==0||wcscmp(argv[2],L"--reload")==0||wcscmp(argv[2],L"--samples")==0||wcscmp(argv[2],L"--lifecycle")==0||wcscmp(argv[2],L"--lifecycle-immediate")==0||wcscmp(argv[2],L"--activation")==0||wcscmp(argv[2],L"--worker")==0||wcscmp(argv[2],L"--worker-cancel")==0||wcscmp(argv[2],L"--worker-onset")==0))) return 2;
    const auto initialized=CoInitializeEx(nullptr,COINIT_MULTITHREADED);
    if(FAILED(initialized)) return 3;
    int result=0;
    try {
        std::vector<BYTE> bytes;
        if(bridgeMode){DWORD length=0;bridgeRead(&length,sizeof(length));if((!runtimeBridgeMode&&length!=466948)||length<4||length>INT_MAX)throw std::runtime_error("Bridge fixture length differs");bytes.resize(length);bridgeRead(bytes.data(),length);}
        else {std::ifstream input(argv[1],std::ios::binary);if(!input)throw std::runtime_error("Input unavailable");bytes.assign(std::istreambuf_iterator<char>(input),{});}
        if((!runtimeBridgeMode&&!genericFrameMode&&bytes.size()!=466948)||bytes.size()<4 || bytes[0]!=0 || bytes[3]!=0xBA) throw std::runtime_error("Unexpected bounded MPEG fixture");
        std::cout<<std::setprecision(17);
        if(controlBridgeMode)runControlBridge(bytes,_wtol(argv[2]),_wtol(argv[3]),_wtoi64(argv[4]),runtimeBridgeMode,wcscmp(argv[1],L"--bridge-runtime-system")==0);
        else if(bridgeMode)runBridgeProbe(bytes,_wtol(argv[2]),_wtol(argv[3]),_wtoi64(argv[4]));
        else if(argc==3&&wcscmp(argv[2],L"--reload")==0)runReloadProbe(bytes);
        else if(argc==3&&(wcscmp(argv[2],L"--controls")==0||wcscmp(argv[2],L"--native-effects-controls")==0))runControlsProbe(bytes,wcscmp(argv[2],L"--native-effects-controls")==0);
        else if(argc==3&&wcscmp(argv[2],L"--audio-controls")==0)runAudioControlsProbe(bytes);
        else if(argc==3&&wcscmp(argv[2],L"--audio-policy")==0)sampleProbe(bytes,false,0,false,nullptr,nullptr,true);
        else if(frameMode&&wcscmp(argv[2],L"--phases")==0)runPhaseProbe(bytes,_wtol(argv[4]),_wtol(argv[5]),argv[3]);
        else if(frameMode&&wcscmp(argv[2],L"--system-clock-phases")==0)runPhaseProbe(bytes,_wtol(argv[4]),_wtol(argv[5]),argv[3],true);
        else if(frameMode&&wcscmp(argv[2],L"--sinks")==0)runSinkProbe(bytes,_wtol(argv[4]),_wtol(argv[5]),argv[3]);
        else if(frameMode){MovieCaptureRequest capture(_wtol(argv[4]),_wtol(argv[5]),argv[3],wcscmp(argv[2],L"--yuv-frames")==0);sampleProbe(bytes,false,0,false,nullptr,&capture);}
        else if(argc==3&&(wcscmp(argv[2],L"--worker")==0||wcscmp(argv[2],L"--worker-cancel")==0||wcscmp(argv[2],L"--worker-onset")==0)) runWorkerProbe(bytes,wcscmp(argv[2],L"--worker-cancel")==0,wcscmp(argv[2],L"--worker-onset")==0);
        else if(argc==3) sampleProbe(bytes,wcscmp(argv[2],L"--samples")!=0,wcscmp(argv[2],L"--lifecycle-immediate")==0?0:100,wcscmp(argv[2],L"--activation")==0);
        else {
        std::cout<<"{\"scope\":\"research-graph:no-Run:no-Pause:no-window:no-output:not-original-process\",\"graphs\":[";
        probe(bytes,argv[1],false,"RenderFile");std::cout<<",";
        probe(bytes,argv[1],true,"custom-MPEG1System-bytes");std::cout<<",";
        // Synthetic header-only perturbations in owned memory, never written.
        probe(withMuxRate(bytes,muxRate(bytes)*2),argv[1],true,"synthetic-double-mux-rate");std::cout<<",";
        probe(withMuxRate(bytes,muxRate(bytes)/2),argv[1],true,"synthetic-half-mux-rate");std::cout<<"]}\n";
        }
    } catch(const std::exception& exception) {std::cerr<<exception.what()<<"\n";result=1;}
    CoUninitialize();return result;
}
