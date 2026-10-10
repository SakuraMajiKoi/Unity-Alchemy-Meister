#pragma once
// Owned cross-translation-unit ABI; no prepared decoder state crosses it.
struct GenuineStreamStats468 {
    size_t packets, frames, comparedBytes, preflights, integerPublications, integerBytes;
    char pcmSha256[65],integerSha256[65];
};
extern "C" void* owned_genuine_stream_create468(const wchar_t*,vorbis_dsp_state*,vorbis_dsp_state*,int);
extern "C" void owned_genuine_stream_packet468(void*,ogg_packet*);
extern "C" void owned_genuine_stream_finish468(void*,GenuineStreamStats468*);
