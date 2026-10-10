#pragma once
// Borrow actual initialized owners; never transplant or initialize replacements.
extern "C" void* owned_decode_create472(const wchar_t*,vorbis_dsp_state*,vorbis_dsp_state*,vorbis_block*,vorbis_block*);
extern "C" int owned_decode_synthesis472(void*,ogg_packet*,ogg_packet*);
extern "C" int owned_decode_overlap472(void*);
extern "C" int owned_decode_output472(void*,float***);
extern "C" int owned_decode_read472(void*,int);
extern "C" void owned_decode_clear_block472(void*);
extern "C" const float* owned_decode_publication472(void*,size_t*);
extern "C" void owned_decode_finish472(void*,GenuineStreamStats467*);
