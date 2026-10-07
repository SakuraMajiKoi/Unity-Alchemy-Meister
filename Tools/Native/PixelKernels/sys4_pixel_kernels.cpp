// Clean-room byte compositor. No engine/data/clock ownership.
#include <cstdint>
#include <algorithm>
#include <emmintrin.h>

extern "C" __declspec(dllexport) int __cdecl sys4_pixel_abi() { return 5; }

static __m128i divide255(__m128i value)
{
    // Exact floor division for byte-blend numerators 0..255*255.
    return _mm_srli_epi16(_mm_add_epi16(_mm_add_epi16(value,_mm_set1_epi16(1)),_mm_srli_epi16(value,8)),8);
}

struct BlendParameters
{
    __m128i tint, layerAlpha;
    bool additive, untinted, fullAlpha;
    BlendParameters(uint32_t argb,int blend):
        tint(_mm_set_epi16(255,argb&255,(argb>>8)&255,(argb>>16)&255,
                          255,argb&255,(argb>>8)&255,(argb>>16)&255)),
        layerAlpha(_mm_set1_epi16(argb>>24)),additive(blend==1),
        untinted((argb&0xffffffu)==0xffffffu),fullAlpha((argb>>24)==255) {}
};

extern "C" __declspec(dllexport) void __cdecl sys4_fill_rectangle(
    uint32_t* destination,int width,int height,int left,int top,int right,int bottom,uint32_t color)
{
    const auto a=color>>24;if(!a)return;
    const auto opaque=_mm_set1_epi32(0xff000000u),zero=_mm_setzero_si128();
    const auto source=_mm_set1_epi32(color);
    const auto inverse=_mm_set1_epi16(255-a);
    const auto contribution=_mm_mullo_epi16(_mm_unpacklo_epi8(source,zero),_mm_set1_epi16(a));
    for(int y=top;y<bottom;y++)
    {
        auto row=destination+(height-y-1)*width;
        int x=left;
        for(;x+4<=right;x+=4)
        {
            if(a==255)_mm_storeu_si128(reinterpret_cast<__m128i*>(row+x),source);
            else
            {
                const auto prior=_mm_loadu_si128(reinterpret_cast<const __m128i*>(row+x));
                const auto low=divide255(_mm_add_epi16(contribution,_mm_mullo_epi16(_mm_unpacklo_epi8(prior,zero),inverse)));
                const auto high=divide255(_mm_add_epi16(contribution,_mm_mullo_epi16(_mm_unpackhi_epi8(prior,zero),inverse)));
                _mm_storeu_si128(reinterpret_cast<__m128i*>(row+x),_mm_or_si128(_mm_packus_epi16(low,high),opaque));
            }
        }
        for(;x<right;x++)
        {
            if(a==255){row[x]=color;continue;}
            const auto prior=row[x];
            row[x]=(((color&255)*a+(prior&255)*(255-a))/255)|
                (((((color>>8)&255)*a+((prior>>8)&255)*(255-a))/255)<<8)|
                (((((color>>16)&255)*a+((prior>>16)&255)*(255-a))/255)<<16)|0xff000000u;
        }
    }
}

static __m128i blendFour(__m128i source,__m128i destination,const BlendParameters& parameters)
{
    const auto zero=_mm_setzero_si128();
    const auto full=_mm_set1_epi16(255);
    const auto sourceAlpha=_mm_and_si128(source,_mm_set1_epi32(0xff000000u));
    if(_mm_movemask_epi8(_mm_cmpeq_epi32(sourceAlpha,zero))==0xffff)return destination;
    if(parameters.untinted&&parameters.fullAlpha&&
       _mm_movemask_epi8(_mm_cmpeq_epi32(sourceAlpha,_mm_set1_epi32(0xff000000u)))==0xffff)
        return parameters.additive?_mm_or_si128(_mm_adds_epu8(source,destination),_mm_set1_epi32(0xff000000u)):source;
    const auto lowSource=_mm_unpacklo_epi8(source,zero),highSource=_mm_unpackhi_epi8(source,zero);
    const auto lowDestination=_mm_unpacklo_epi8(destination,zero),highDestination=_mm_unpackhi_epi8(destination,zero);
    const auto lowSourceAlpha=_mm_shufflelo_epi16(_mm_shufflehi_epi16(lowSource,255),255);
    const auto highSourceAlpha=_mm_shufflelo_epi16(_mm_shufflehi_epi16(highSource,255),255);
    const auto lowAlpha=parameters.fullAlpha?lowSourceAlpha:divide255(_mm_mullo_epi16(lowSourceAlpha,parameters.layerAlpha));
    const auto highAlpha=parameters.fullAlpha?highSourceAlpha:divide255(_mm_mullo_epi16(highSourceAlpha,parameters.layerAlpha));
    const auto lowTint=parameters.untinted?lowSource:divide255(_mm_mullo_epi16(lowSource,parameters.tint));
    const auto highTint=parameters.untinted?highSource:divide255(_mm_mullo_epi16(highSource,parameters.tint));
    const auto lowContribution=_mm_mullo_epi16(lowTint,lowAlpha),highContribution=_mm_mullo_epi16(highTint,highAlpha);
    __m128i result;
    if(parameters.additive)
        result=_mm_adds_epu8(destination,_mm_packus_epi16(divide255(lowContribution),divide255(highContribution)));
    else
        result=_mm_packus_epi16(divide255(_mm_add_epi16(lowContribution,_mm_mullo_epi16(lowDestination,_mm_sub_epi16(full,lowAlpha)))),
                                divide255(_mm_add_epi16(highContribution,_mm_mullo_epi16(highDestination,_mm_sub_epi16(full,highAlpha)))));
    result=_mm_or_si128(result,_mm_set1_epi32(0xff000000u));
    const auto inactive=_mm_packs_epi16(_mm_cmpeq_epi16(lowAlpha,zero),_mm_cmpeq_epi16(highAlpha,zero));
    return _mm_or_si128(_mm_and_si128(inactive,destination),_mm_andnot_si128(inactive,result));
}

extern "C" __declspec(dllexport) int __cdecl sys4_verify_divide255()
{
    uint16_t inputs[8],outputs[8];
    for(unsigned base=0;base<=65025;base+=8)
    {
        for(unsigned n=0;n<8;n++)inputs[n]=uint16_t(std::min(base+n,65025u));
        _mm_storeu_si128(reinterpret_cast<__m128i*>(outputs),divide255(_mm_loadu_si128(reinterpret_cast<const __m128i*>(inputs))));
        for(unsigned n=0;n<8;n++)if(outputs[n]!=inputs[n]/255)return -1;
    }
    return 65026;
}

extern "C" __declspec(dllexport) int __cdecl sys4_pixel_properties(const uint32_t* pixels,int count)
{
    bool opaque=true,uniform=true;
    const uint32_t first=count?pixels[0]:0;
    const auto color=_mm_set1_epi32(first),alpha=_mm_set1_epi32(0xff000000u);
    int n=0;
    for(;n+4<=count;n+=4)
    {
        const auto data=_mm_loadu_si128(reinterpret_cast<const __m128i*>(pixels+n));
        if(opaque)opaque=_mm_movemask_epi8(_mm_cmpeq_epi32(_mm_and_si128(data,alpha),alpha))==0xffff;
        if(uniform)uniform=_mm_movemask_epi8(_mm_cmpeq_epi32(data,color))==0xffff;
        if(!opaque&&!uniform)return 0;
    }
    for(;n<count;n++)
    {
        opaque=opaque&&(pixels[n]>>24)==255;uniform=uniform&&pixels[n]==first;
    }
    return (opaque?1:0)|(uniform?2:0);
}

// Mapping is computed by the managed transform kernel, retaining its float
// evaluation and floor/boundary rules. This function uses integer indices only.
extern "C" __declspec(dllexport) void __cdecl sys4_blit_mapped(
    const uint32_t* source,int sw,int sh,uint32_t* destination,int dw,int dh,
    const int* columns,int columnCount,const int* rows,int rowCount,
    int left,int top,uint32_t argb,int blend,int sourceTopDown)
{
    const uint32_t la=argb>>24,tr=(argb>>16)&255,tg=(argb>>8)&255,tb=argb&255;
    if(!la) return;
    const bool untinted=argb==0xffffffffu;
    const BlendParameters parameters(argb,blend);
    for(int y=0;y<rowCount;y++)
    {
        const auto sy=rows[y];
        if(sy<0||sy>=sh) continue;
        const auto src=source+(sourceTopDown?sy:sh-sy-1)*sw;
        auto dst=destination+(dh-top-y-1)*dw+left;
        int x=0;
        for(;x+4<=columnCount;x+=4)
        {
            uint32_t samples[4];
            for(int n=0;n<4;n++){const auto sx=columns[x+n];samples[n]=sx>=0&&sx<sw?src[sx]:0;}
            const auto sourcePixels=_mm_loadu_si128(reinterpret_cast<const __m128i*>(samples));
            const auto destinationPixels=_mm_loadu_si128(reinterpret_cast<const __m128i*>(dst+x));
            _mm_storeu_si128(reinterpret_cast<__m128i*>(dst+x),blendFour(sourcePixels,destinationPixels,parameters));
        }
        for(;x<columnCount;x++)
        {
            const auto sx=columns[x];
            if(sx<0||sx>=sw) continue;
            const auto s=src[sx];const uint32_t a=(s>>24)*la/255;
            if(!a) continue;
            if(untinted&&a==255&&blend!=1){dst[x]=s;continue;}
            const uint32_t r=(s&255)*tr/255,g=((s>>8)&255)*tg/255,b=((s>>16)&255)*tb/255;
            const auto d=dst[x];
            if(blend==1)
                dst[x]=std::min(255u,(d&255)+r*a/255)|
                    (std::min(255u,((d>>8)&255)+g*a/255)<<8)|
                    (std::min(255u,((d>>16)&255)+b*a/255)<<16)|0xff000000u;
            else
                dst[x]=((r*a+(d&255)*(255-a))/255)|
                    (((g*a+((d>>8)&255)*(255-a))/255)<<8)|
                    (((b*a+((d>>16)&255)*(255-a))/255)<<16)|0xff000000u;
        }
    }
}

extern "C" __declspec(dllexport) void __cdecl sys4_blit_identity(
    const uint32_t* source, int sw, int sh, uint32_t* destination, int dw, int dh,
    int sx, int sy, int ox, int oy, int left, int top, int right, int bottom,
    uint32_t argb, int blend, int opaque, int uniform,int sourceTopDown)
{
    const uint32_t la=argb>>24, tr=(argb>>16)&255, tg=(argb>>8)&255, tb=argb&255;
    if(!la || left>=right || top>=bottom) return;
    const auto cl=std::max<int64_t>(left,int64_t(ox)-sx);
    const auto cr=std::min<int64_t>(right,int64_t(ox)+sw-sx);
    const auto ct=std::max<int64_t>(top,int64_t(oy)-sy);
    const auto cb=std::min<int64_t>(bottom,int64_t(oy)+sh-sy);
    if(cl>=cr || ct>=cb) return;
    left=int(cl);right=int(cr);top=int(ct);bottom=int(cb);
    const bool untinted=la==255 && tr==255 && tg==255 && tb==255;
    const BlendParameters parameters(argb,blend);
    uint8_t maps[3][256];
    uint32_t uniformAlpha=0, uniformColor=0;
    if(uniform)
    {
        const auto pixel=source[0];
        uniformAlpha=(pixel>>24)*la/255;
        if(!uniformAlpha) return;
        const uint32_t colors[]={ (pixel&255)*tr/255, ((pixel>>8)&255)*tg/255, ((pixel>>16)&255)*tb/255 };
        uniformColor=colors[0]|(colors[1]<<8)|(colors[2]<<16)|0xff000000u;
        for(int c=0;c<3;c++) for(uint32_t v=0;v<256;v++)
            maps[c][v]=uint8_t(blend==1?std::min(255u,v+colors[c]*uniformAlpha/255):
                (colors[c]*uniformAlpha+v*(255-uniformAlpha))/255);
    }
    for(int y=top;y<bottom;y++)
    {
        const int sourceY=int(int64_t(sy)+y-oy);
        auto src=source+(sourceTopDown?sourceY:sh-sourceY-1)*sw+int(int64_t(sx)+left-ox);
        auto dst=destination+(dh-y-1)*dw+left;
        int count=right-left;
        if(uniform)
        {
            if(uniformAlpha==255 && blend!=1) std::fill_n(dst,count,uniformColor);
            else
            {
                const auto r=(uniformColor&255),g=(uniformColor>>8)&255,b=(uniformColor>>16)&255;
                const auto contribution=_mm_set_epi16(0,b*uniformAlpha,g*uniformAlpha,r*uniformAlpha,
                    0,b*uniformAlpha,g*uniformAlpha,r*uniformAlpha);
                const auto inverse=_mm_set1_epi16(255-uniformAlpha),zero=_mm_setzero_si128();
                const auto alpha=_mm_set1_epi32(0xff000000u);
                const auto additive=_mm_set1_epi32((r*uniformAlpha/255)|((g*uniformAlpha/255)<<8)|
                    ((b*uniformAlpha/255)<<16)|0xff000000u);
                int x=0;
                for(;x+4<=count;x+=4)
                {
                    auto d=_mm_loadu_si128(reinterpret_cast<const __m128i*>(dst+x));
                    if(blend==1)d=_mm_adds_epu8(d,additive);
                    else
                    {
                        const auto low=divide255(_mm_add_epi16(contribution,_mm_mullo_epi16(_mm_unpacklo_epi8(d,zero),inverse)));
                        const auto high=divide255(_mm_add_epi16(contribution,_mm_mullo_epi16(_mm_unpackhi_epi8(d,zero),inverse)));
                        d=_mm_or_si128(_mm_packus_epi16(low,high),alpha);
                    }
                    _mm_storeu_si128(reinterpret_cast<__m128i*>(dst+x),d);
                }
                for(;x<count;x++)
                {
                    const auto d=dst[x];
                    dst[x]=maps[0][d&255]|(uint32_t(maps[1][(d>>8)&255])<<8)|
                        (uint32_t(maps[2][(d>>16)&255])<<16)|0xff000000u;
                }
            }
            continue;
        }
        if(opaque && untinted)
        {
            int x=0;
            for(;x+4<=count;x+=4)
            {
                auto s=_mm_loadu_si128(reinterpret_cast<const __m128i*>(src+x));
                if(blend==1) s=_mm_adds_epu8(s,_mm_loadu_si128(reinterpret_cast<const __m128i*>(dst+x)));
                _mm_storeu_si128(reinterpret_cast<__m128i*>(dst+x),s);
            }
            for(;x<count;x++)
            {
                const auto s=src[x],d=dst[x];
                dst[x]=blend==1? std::min(255u,(s&255)+(d&255))|
                    (std::min(255u,((s>>8)&255)+((d>>8)&255))<<8)|
                    (std::min(255u,((s>>16)&255)+((d>>16)&255))<<16)|0xff000000u:s;
            }
            continue;
        }
        int x=0;
        for(;x+4<=count;x+=4)
        {
            const auto s=_mm_loadu_si128(reinterpret_cast<const __m128i*>(src+x));
            const auto d=_mm_loadu_si128(reinterpret_cast<const __m128i*>(dst+x));
            _mm_storeu_si128(reinterpret_cast<__m128i*>(dst+x),blendFour(s,d,parameters));
        }
        for(;x<count;x++)
        {
            const auto s=src[x];const uint32_t a=(s>>24)*la/255;
            if(!a) continue;
            if(untinted&&a==255&&blend!=1){dst[x]=s;continue;}
            const uint32_t r=(s&255)*tr/255, g=((s>>8)&255)*tg/255, b=((s>>16)&255)*tb/255;
            const auto d=dst[x];
            if(blend==1)
                dst[x]=std::min(255u,(d&255)+r*a/255)|
                    (std::min(255u,((d>>8)&255)+g*a/255)<<8)|
                    (std::min(255u,((d>>16)&255)+b*a/255)<<16)|0xff000000u;
            else
                dst[x]=((r*a+(d&255)*(255-a))/255)|
                    (((g*a+((d>>8)&255)*(255-a))/255)<<8)|
                    (((b*a+((d>>16)&255)*(255-a))/255)<<16)|0xff000000u;
        }
    }
}
