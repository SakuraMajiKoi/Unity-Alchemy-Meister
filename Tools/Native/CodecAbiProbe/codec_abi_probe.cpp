// Owned layout observation only. Public pinned BSD headers; no codec calls.
#include <windows.h>
#include <stddef.h>
#include <stdio.h>
#include <ogg/ogg.h>
#include <vorbis/codec.h>
#define SIZE(T) printf(",\"" #T ".size\":%zu",sizeof(T))
#define FIELD(T,F) printf(",\"" #T "." #F "\":%zu",offsetof(T,F))
int main() {
    SetErrorMode(0x8003);
    printf("{\"status\":\"PASS_SCOPED_PUBLIC_CODEC_ABI\",\"pointerSize\":%zu,\"longSize\":%zu",sizeof(void*),sizeof(long));
    SIZE(ogg_sync_state); FIELD(ogg_sync_state,data); FIELD(ogg_sync_state,storage); FIELD(ogg_sync_state,bodybytes);
    SIZE(ogg_stream_state); FIELD(ogg_stream_state,header); FIELD(ogg_stream_state,serialno); FIELD(ogg_stream_state,packetno);
    SIZE(ogg_page); FIELD(ogg_page,header); FIELD(ogg_page,body);
    SIZE(ogg_packet); FIELD(ogg_packet,e_o_s); FIELD(ogg_packet,granulepos); FIELD(ogg_packet,packetno);
    SIZE(oggpack_buffer);
    SIZE(vorbis_info); FIELD(vorbis_info,channels); FIELD(vorbis_info,rate); FIELD(vorbis_info,codec_setup);
    SIZE(vorbis_comment);
    SIZE(vorbis_dsp_state); FIELD(vorbis_dsp_state,pcm); FIELD(vorbis_dsp_state,pcmret); FIELD(vorbis_dsp_state,pcm_current); FIELD(vorbis_dsp_state,pcm_returned); FIELD(vorbis_dsp_state,granulepos); FIELD(vorbis_dsp_state,sequence); FIELD(vorbis_dsp_state,backend_state);
    SIZE(vorbis_block); FIELD(vorbis_block,opb); FIELD(vorbis_block,eofflag); FIELD(vorbis_block,granulepos); FIELD(vorbis_block,sequence); FIELD(vorbis_block,vd); FIELD(vorbis_block,internal);
    printf("}\n");
    return 0;
}
