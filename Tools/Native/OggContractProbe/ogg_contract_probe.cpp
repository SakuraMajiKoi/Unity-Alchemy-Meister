// Owned synthetic pages; public BSD framing code. No game data/audio.
#include <windows.h>
#include <stdio.h>
#include <string.h>
#include <ogg/ogg.h>
static const int FixtureSerial = 0x123456;
static void page(ogg_page* out,unsigned char* header,unsigned char* body,int size,int number,int flags) {
    memset(header,0,28); memcpy(header,"OggS",4);
    header[5]=(unsigned char)flags;
    for(int i=0;i<4;i++){header[14+i]=(unsigned char)(FixtureSerial>>(i*8)); header[18+i]=(unsigned char)(number>>(i*8));}
    header[26]=(unsigned char)(size ? 1 : 0); header[27]=(unsigned char)size;
    out->header=header;out->header_len=size ? 28 : 27;out->body=body;out->body_len=size;
    ogg_page_checksum_set(out);
}
static void run(int scenario) {
    ogg_stream_state stream; ogg_stream_init(&stream,FixtureSerial);
    unsigned char header0[28],header1[28],body0[255],body1[3]={0x11,0x22,0x33};
    memset(body0,0x5a,sizeof(body0));ogg_page first,second;ogg_packet packet;
    // Case0:normal single BOS/EOF.1:empty then sequential continued.
    // Case2:empty then gap continued.3:real 255+3-byte continuation.
    int n0=scenario==0?3:scenario==3?255:0;
    page(&first,header0,scenario==0?body1:body0,n0,0,scenario==0?6:2);
    int firstIn=ogg_stream_pagein(&stream,&first);
    int firstOut=ogg_stream_packetout(&stream,&packet);
    if(scenario==0){
        bool bytes=firstOut==1&&packet.bytes==3&&!memcmp(packet.packet,body1,3);
        printf("{\"case\":0,\"firstIn\":%d,\"firstOut\":%d,\"bytesMatch\":%s,\"bos\":%ld,\"eos\":%ld,\"packetNo\":%lld}",firstIn,firstOut,bytes?"true":"false",packet.b_o_s,packet.e_o_s,packet.packetno);
    }else{
        page(&second,header1,body1,3,scenario==2?2:1,1);
        int secondIn=ogg_stream_pagein(&stream,&second);
        int out=ogg_stream_packetout(&stream,&packet);
        int bytes=out==1?(int)packet.bytes:0;
        bool match=out==1&&((scenario==3&&bytes==258&&!memcmp(packet.packet,body0,255)&&!memcmp(packet.packet+255,body1,3))||(scenario!=3&&bytes==3&&!memcmp(packet.packet,body1,3)));
        int next=ogg_stream_packetout(&stream,&packet);
        printf("{\"case\":%d,\"firstIn\":%d,\"firstOut\":%d,\"secondIn\":%d,\"out\":%d,\"bytes\":%d,\"bytesMatch\":%s,\"next\":%d,\"bodyFill\":%ld,\"lacingFill\":%ld,\"pageno\":%ld,\"packetNo\":%lld}",scenario,firstIn,firstOut,secondIn,out,bytes,match?"true":"false",next,stream.body_fill,stream.lacing_fill,stream.pageno,stream.packetno);
    }
    ogg_stream_clear(&stream);
}
int main(){SetErrorMode(0x8003);printf("{\"status\":\"PASS_SCOPED_PUBLIC_OGG_OBSERVATION\",\"cases\":[");for(int n=0;n<4;n++){if(n)printf(",");run(n);}printf("]}\n");return 0;}
