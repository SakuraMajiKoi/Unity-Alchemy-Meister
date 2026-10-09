// Owned silence fixture and public BSD1.0 codec. No original code/data/audio.
#include <windows.h>
#include <float.h>
#include <stdio.h>
#include <string.h>
#include <vector>
#include <stdexcept>
#include <ogg/ogg.h>
#include <vorbis/codec.h>
#include <vorbis/vorbisenc.h>
static const int FixtureFrames=4096,FixtureRate=44100,FixtureSerial=1001;
static unsigned short word(){
    unsigned short value;
    __asm { fnstcw value }
    return value;
}
static void require(bool ok,const char* message){if(!ok)throw std::runtime_error(message);}
static void append(std::vector<unsigned char>& bytes,ogg_page& page){bytes.insert(bytes.end(),page.header,page.header+page.header_len);bytes.insert(bytes.end(),page.body,page.body+page.body_len);}
static std::vector<unsigned char> encode(){
    vorbis_info info;vorbis_comment comments;vorbis_dsp_state dsp;vorbis_block block;ogg_stream_state stream;
    vorbis_info_init(&info);require(!vorbis_encode_init_vbr(&info,1,FixtureRate,.5f),"encoder init");
    vorbis_comment_init(&comments);require(!vorbis_analysis_init(&dsp,&info),"analysis init");require(!vorbis_block_init(&dsp,&block),"block init");require(!ogg_stream_init(&stream,FixtureSerial),"stream init");
    ogg_packet a,b,c,packet;ogg_page page;std::vector<unsigned char> bytes;
    require(!vorbis_analysis_headerout(&dsp,&comments,&a,&b,&c),"headers");ogg_stream_packetin(&stream,&a);ogg_stream_packetin(&stream,&b);ogg_stream_packetin(&stream,&c);
    while(ogg_stream_flush(&stream,&page))append(bytes,page);
    float** input=vorbis_analysis_buffer(&dsp,FixtureFrames);memset(input[0],0,FixtureFrames*sizeof(float));vorbis_analysis_wrote(&dsp,FixtureFrames);vorbis_analysis_wrote(&dsp,0);
    while(vorbis_analysis_blockout(&dsp,&block)==1){vorbis_analysis(&block,nullptr);vorbis_bitrate_addblock(&block);while(vorbis_bitrate_flushpacket(&dsp,&packet)){ogg_stream_packetin(&stream,&packet);while(ogg_stream_pageout(&stream,&page))append(bytes,page);}}
    while(ogg_stream_flush(&stream,&page))append(bytes,page);
    ogg_stream_clear(&stream);vorbis_block_clear(&block);vorbis_dsp_clear(&dsp);vorbis_comment_clear(&comments);vorbis_info_clear(&info);
    require(!bytes.empty(),"fixture bytes");return bytes;
}
struct Result{int frames=0,blocks=0,headers=0,expectedFrames=0,packets=0,firstGranuleAtEof=0;unsigned short before=0,after=0;};
static Result decode(const std::vector<unsigned char>& bytes,unsigned int precision){
    _controlfp(precision|_RC_NEAR,_MCW_PC|_MCW_RC);Result result;result.before=word();
    ogg_sync_state sync;ogg_stream_state stream;vorbis_info info;vorbis_comment comments;vorbis_dsp_state dsp;vorbis_block block;ogg_page page;ogg_packet packet;
    ogg_sync_init(&sync);char* storage=ogg_sync_buffer(&sync,(long)bytes.size());memcpy(storage,bytes.data(),bytes.size());ogg_sync_wrote(&sync,(long)bytes.size());
    require(ogg_sync_pageout(&sync,&page)==1,"first page");ogg_stream_init(&stream,ogg_page_serialno(&page));vorbis_info_init(&info);vorbis_comment_init(&comments);
    ogg_stream_pagein(&stream,&page);require(ogg_stream_packetout(&stream,&packet)==1,"first header");require(vorbis_synthesis_headerin(&info,&comments,&packet)==0,"first header parse");result.headers=1;
    while(result.headers<3){require(ogg_sync_pageout(&sync,&page)==1,"secondary page");ogg_stream_pagein(&stream,&page);while(result.headers<3&&ogg_stream_packetout(&stream,&packet)==1){require(!vorbis_synthesis_headerin(&info,&comments,&packet),"secondary header parse");result.headers++;}}
    require(info.channels==1&&info.rate==FixtureRate,"literal fixture format");require(!vorbis_synthesis_init(&dsp,&info),"synthesis init");require(!vorbis_block_init(&dsp,&block),"decode block init");
    int previousSize=0;ogg_int64_t priorSequence=-1,position=-1;
    while(ogg_sync_pageout(&sync,&page)==1){ogg_stream_pagein(&stream,&page);while(ogg_stream_packetout(&stream,&packet)==1){
        // Independent integer oracle: header/packet block-size metadata and
        // recovered old overlap/granule rules, not actual PCMOut lengths.
        int currentSize=vorbis_packet_blocksize(&info,&packet);
        require(currentSize>0,"owned packet blocksize");
        int contribution=previousSize ? previousSize/4+currentSize/4 : 0;
        if(priorSequence+1!=packet.packetno)position=-1;
        if(position==-1){if(packet.granulepos!=-1){position=packet.granulepos;result.firstGranuleAtEof=packet.e_o_s!=0;}}
        else{position+=previousSize/4+currentSize/4;if(packet.granulepos!=-1&&position!=packet.granulepos){
            if(position>packet.granulepos){int extra=(int)(position-packet.granulepos);if(packet.e_o_s)contribution-=extra;else if(packet.packetno==1)contribution-=extra<contribution?extra:contribution;}
            position=packet.granulepos;
        }}
        require(contribution>=0,"owned integer overlap allocation");result.expectedFrames+=contribution;result.packets++;previousSize=currentSize;priorSequence=packet.packetno;
        if(!vorbis_synthesis(&block,&packet))vorbis_synthesis_blockin(&dsp,&block);float** samples;int count;while((count=vorbis_synthesis_pcmout(&dsp,&samples))>0){for(int i=0;i<count;i++)require(samples[0][i]==0.0f,"owned silence sample");result.frames+=count;result.blocks++;vorbis_synthesis_read(&dsp,count);}}}
    result.after=word();ogg_stream_clear(&stream);vorbis_block_clear(&block);vorbis_dsp_clear(&dsp);vorbis_comment_clear(&comments);vorbis_info_clear(&info);ogg_sync_clear(&sync);
    if(result.frames!=result.expectedFrames||result.blocks<=0)fprintf(stderr,"Observed owned silence: frames=%d blocks=%d headers=%d CW=%04X/%04X\n",result.frames,result.blocks,result.headers,result.before,result.after);
    require(result.frames==result.expectedFrames&&result.blocks>0&&result.firstGranuleAtEof,"old granule/packet frame oracle");require((result.before&0x0f00)==(result.after&0x0f00),"codec changed precision or rounding");return result;
}
int main(){SetErrorMode(0x8003);try{
    unsigned int old=_controlfp(0,0);_controlfp(_PC_53|_RC_NEAR,_MCW_PC|_MCW_RC);auto bytes=encode();
    printf("{\"status\":\"PASS_SCOPED_PUBLIC_VORBIS_CANDIDATE\",\"fixtureFrames\":%d,\"encodedBytes\":%zu,\"profiles\":[",FixtureFrames,bytes.size());
    for(int n=0;n<2;n++){if(n)printf(",");auto r=decode(bytes,n==0?_PC_24:_PC_53);printf("{\"precisionBits\":%d,\"frames\":%d,\"blocks\":%d,\"headers\":%d,\"expectedOldFrames\":%d,\"packets\":%d,\"firstGranuleAtEof\":%d,\"beforeCW\":%u,\"afterCW\":%u}",n==0?24:53,r.frames,r.blocks,r.headers,r.expectedFrames,r.packets,r.firstGranuleAtEof,r.before,r.after);}
    _controlfp(old,_MCW_PC|_MCW_RC);printf("]}\n");return 0;
}catch(const std::exception& error){fprintf(stderr,"FAIL: %s\n",error.what());return 1;}}
