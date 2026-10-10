#pragma once
// Owned cross-translation-unit ABI; no prepared decoder state crosses it.
struct GenuineStreamStats467 {
    size_t packets, frames, comparedBytes, preflights;
    char pcmSha256[65];
};
extern "C" void* owned_genuine_stream_create467(const wchar_t*,vorbis_dsp_state*,vorbis_dsp_state*);
extern "C" void owned_genuine_stream_packet467(void*,ogg_packet*);
extern "C" void owned_genuine_stream_finish467(void*,GenuineStreamStats467*);
