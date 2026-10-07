// Research only: opt-in capture of the hash-verified ordinary MVB010 fixture.
// Samples remain owned by DirectShow; only bounded, opaque RGBA copies survive.
struct CapturedMovieFrame {
    LONGLONG playbackPass=1;
    LONGLONG segmentEpoch=0;
    REFERENCE_TIME start=0,end=0;
    double observedMs=0;
    std::vector<BYTE> rgba;
};
class MovieFrameCapture {
    CCritSec lock;
    LONG sourceWidth=0,sourceHeight=0;
    std::vector<CapturedMovieFrame> frames;
    LONGLONG playbackPass=1;
    LONGLONG segmentEpoch=0;
public:
    const LONG width,height;
    const bool yuy2;
    bool streaming=false;
    std::function<void()> changed;
    MovieFrameCapture(LONG w,LONG h,bool rawYuy2=false):width(w),height(h),yuy2(rawYuy2) {
        // Research storage bounds, not game surface limits or timing constants.
        if(w<=0||h<=0||w>4096||h>4096)throw std::runtime_error("Capture dimensions outside research bounds");
    }
    HRESULT SetFormat(const CMediaType* type) {
        if(*type->Subtype()!=(yuy2?MEDIASUBTYPE_YUY2:MEDIASUBTYPE_RGB24)||*type->FormatType()!=FORMAT_VideoInfo||type->FormatLength()<sizeof(VIDEOINFOHEADER))return E_INVALIDARG;
        const auto& bmi=((const VIDEOINFOHEADER*)type->Format())->bmiHeader;
        if(bmi.biBitCount!=(yuy2?16:24)||(!yuy2&&bmi.biCompression!=BI_RGB)||bmi.biWidth<width||bmi.biHeight<height||(yuy2&&width%2))return E_INVALIDARG;
        sourceWidth=bmi.biWidth;sourceHeight=bmi.biHeight;return S_OK;
    }
    HRESULT Record(IMediaSample* sample) {
        try {
            CAutoLock held(&lock);
            if(streaming&&frames.size()>=64)frames.erase(frames.begin());
            if(frames.size()>=64||sourceWidth<=0||sourceHeight<=0)return E_ABORT;
            const size_t stride=(static_cast<size_t>(sourceWidth)*(yuy2?2:3)+3)&~size_t(3);
            if(static_cast<size_t>(sample->GetActualDataLength())<stride*sourceHeight)return E_INVALIDARG;
            BYTE* input=nullptr;HRESULT hr=sample->GetPointer(&input);if(FAILED(hr)||!input)return E_POINTER;
            CapturedMovieFrame frame;frame.playbackPass=playbackPass;frame.segmentEpoch=segmentEpoch;frame.observedMs=preciseMilliseconds();
            hr=sample->GetTime(&frame.start,&frame.end);if(FAILED(hr))return hr;
            frame.rgba.resize(static_cast<size_t>(width)*height*(yuy2?2:4));
            if(yuy2) {
                // Diagnostic packed YUV transport rows, unchanged: no RGB
                // conversion, canonical orientation or shipping parity claim.
                for(LONG y=0;y<height;++y)memcpy(frame.rgba.data()+static_cast<size_t>(y)*width*2,input+y*stride,width*2);
                frames.push_back(std::move(frame));if(changed)changed();return S_OK;
            }
            // Native 00468230: positive-height RGB24 DIB, top-left clipping,
            // BGR -> opaque RGBA; no scale or center crop.
            for(LONG y=0;y<height;++y)for(LONG x=0;x<width;++x) {
                const auto* src=input+(sourceHeight-1-y)*stride+x*3;
                auto* dst=frame.rgba.data()+(static_cast<size_t>(y)*width+x)*4;
                dst[0]=src[2];dst[1]=src[1];dst[2]=src[0];dst[3]=255;
            }
            frames.push_back(std::move(frame));if(changed)changed();return S_OK;
        }catch(...){return E_OUTOFMEMORY;}
    }
    size_t Count(){CAutoLock held(&lock);return frames.size();}
    bool Copy(size_t index,CapturedMovieFrame& frame){CAutoLock held(&lock);if(index>=frames.size())return false;frame=frames[index];return true;}
    bool Take(CapturedMovieFrame& frame){CAutoLock held(&lock);if(frames.empty())return false;frame=std::move(frames.front());frames.erase(frames.begin());return true;}
    void Clear(){CAutoLock held(&lock);frames.clear();}
    void BeginSegment(){CAutoLock held(&lock);++segmentEpoch;}
    void BeginPass(LONGLONG pass){CAutoLock held(&lock);playbackPass=pass;frames.clear();}
    void Write(const std::wstring& directory,const char* prefix,double origin) {
        CAutoLock held(&lock);std::cout<<"[";bool first=true;size_t index=0;
        for(const auto& frame:frames) {
            const std::string name=std::string(prefix)+"-"+std::to_string(index++)+(yuy2?".yuy2":".rgba");
            std::wstring file=directory+L"/"+std::wstring(name.begin(),name.end());
            std::ofstream output(file,std::ios::binary);output.write((const char*)frame.rgba.data(),frame.rgba.size());
            if(!output)throw std::runtime_error("Capture write failed");
            if(!first)std::cout<<",";first=false;
            std::cout<<"{\"file\":\""<<name<<"\",\"start100ns\":"<<frame.start<<",\"end100ns\":"<<frame.end
                <<",\"observedFromRunMs\":"<<frame.observedMs-origin<<",\"bytes\":"<<frame.rgba.size()<<"}";
        }
        std::cout<<"]";
    }
};
struct MovieCaptureRequest {
    MovieFrameCapture delivered,rendered;
    std::wstring directory;
    MovieCaptureRequest(LONG w,LONG h,const wchar_t* path,bool yuy2=false):delivered(w,h,yuy2),rendered(w,h,yuy2),directory(path){}
};
