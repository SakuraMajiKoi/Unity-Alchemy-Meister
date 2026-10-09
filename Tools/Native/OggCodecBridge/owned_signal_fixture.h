// Owned synthetic stereo sawtooth. Public codec only; never original media.
#include <emmintrin.h>
static LONG signalScopes384=0;
struct SignalState384 {
    ogg_sync_state sync;ogg_stream_state stream;vorbis_info info;vorbis_comment comments;vorbis_dsp_state dsp;vorbis_block block;
    unsigned live=0;
    SignalState384(){InterlockedIncrement(&signalScopes384);}
    ~SignalState384(){if(live&Stream)ogg_stream_clear(&stream);if(live&Block)vorbis_block_clear(&block);if(live&Dsp)vorbis_dsp_clear(&dsp);if(live&Comments)vorbis_comment_clear(&comments);if(live&Info)vorbis_info_clear(&info);if(live&Sync)ogg_sync_clear(&sync);InterlockedDecrement(&signalScopes384);}
};
static std::vector<unsigned char> encode_signal384(){
    const int frames=16384,channels=2;
    SignalState384 state;auto& info=state.info;auto& comments=state.comments;auto& dsp=state.dsp;auto& block=state.block;auto& stream=state.stream;
    vorbis_info_init(&info);state.live|=Info;require(!vorbis_encode_init_vbr(&info,channels,FixtureRate,.5f),"signal encoder init");
    vorbis_comment_init(&comments);state.live|=Comments;state.live|=Dsp;require(!vorbis_analysis_init(&dsp,&info),"signal analysis init");state.live|=Block;require(!vorbis_block_init(&dsp,&block),"signal block init");state.live|=Stream;require(!ogg_stream_init(&stream,FixtureSerial),"signal stream init");
    ogg_packet a,b,c,packet;ogg_page page;std::vector<unsigned char> bytes;
    require(!vorbis_analysis_headerout(&dsp,&comments,&a,&b,&c),"signal headers");ogg_stream_packetin(&stream,&a);ogg_stream_packetin(&stream,&b);ogg_stream_packetin(&stream,&c);
    while(ogg_stream_flush(&stream,&page))append(bytes,page);
    float** input=vorbis_analysis_buffer(&dsp,frames);
    for(int i=0;i<frames;i++){
        // Exact binary fractions, different phase/period/amplitude per channel.
        input[0][i]=(float)((i%256)-128)/256.0f;
        input[1][i]=(float)(((i*3+17)%512)-256)/1024.0f;
    }
    vorbis_analysis_wrote(&dsp,frames);vorbis_analysis_wrote(&dsp,0);
    while(vorbis_analysis_blockout(&dsp,&block)==1){vorbis_analysis(&block,nullptr);vorbis_bitrate_addblock(&block);while(vorbis_bitrate_flushpacket(&dsp,&packet)){ogg_stream_packetin(&stream,&packet);while(ogg_stream_pageout(&stream,&page))append(bytes,page);}}
    while(ogg_stream_flush(&stream,&page))append(bytes,page);
    return bytes;
}
static short hardware_quant384(float sample){
    const double scale=32767.0;double product;
    __asm {
        fld sample
        fmul scale
        fstp product
    }
    int value=_mm_cvttsd_si32(_mm_set_sd(product));
    return (short)(value<-32768?-32768:value>32767?32767:value);
}
// Direct public codec reference: no managed callbacks, cursor or bridge owner.
static std::vector<unsigned char> reference_signal384(const std::vector<unsigned char>& bytes,int decodeBits){
    SignalState384 state;auto& sync=state.sync;auto& stream=state.stream;auto& info=state.info;auto& comments=state.comments;auto& dsp=state.dsp;auto& block=state.block;ogg_page page;ogg_packet packet;
    ogg_sync_init(&sync);state.live|=Sync;char* storage=ogg_sync_buffer(&sync,(long)bytes.size());require(storage!=nullptr,"signal input allocation");memcpy(storage,bytes.data(),bytes.size());ogg_sync_wrote(&sync,(long)bytes.size());
    require(ogg_sync_pageout(&sync,&page)==1,"signal first page");state.live|=Stream;require(!ogg_stream_init(&stream,ogg_page_serialno(&page)),"signal stream init");vorbis_info_init(&info);state.live|=Info;vorbis_comment_init(&comments);state.live|=Comments;
    ogg_stream_pagein(&stream,&page);require(ogg_stream_packetout(&stream,&packet)==1&&!vorbis_synthesis_headerin(&info,&comments,&packet),"signal header1");int headers=1;
    while(headers<3){require(ogg_sync_pageout(&sync,&page)==1,"signal header page");ogg_stream_pagein(&stream,&page);while(headers<3&&ogg_stream_packetout(&stream,&packet)==1){require(!vorbis_synthesis_headerin(&info,&comments,&packet),"signal header parse");headers++;}}
    require(info.channels==2&&info.rate==FixtureRate,"signal format");state.live|=Dsp;require(!vorbis_synthesis_init(&dsp,&info),"signal synth init");state.live|=Block;require(!vorbis_block_init(&dsp,&block),"signal block init");
    std::vector<unsigned char> result;PrecisionGuard decodeGuard(decodeBits);
    while(ogg_sync_pageout(&sync,&page)==1){ogg_stream_pagein(&stream,&page);while(ogg_stream_packetout(&stream,&packet)==1){
        require(!vorbis_synthesis(&block,&packet),"signal synthesis");require(!vorbis_synthesis_blockin(&dsp,&block),"signal block in");
        float** samples;int count;while((count=vorbis_synthesis_pcmout(&dsp,&samples))>0){
            for(int i=0;i<count;i++)for(int c=0;c<2;c++){unsigned short value=(unsigned short)hardware_quant384(samples[c][i]);result.push_back((unsigned char)value);result.push_back((unsigned char)(value>>8));}
            vorbis_synthesis_read(&dsp,count);
        }
    }}
    return result;
}
