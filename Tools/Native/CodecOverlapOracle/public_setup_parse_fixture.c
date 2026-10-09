/* Owned C ABI; actual pinned public1.0 registry parsers. */
#include <vorbis/codec.h>
#include "codec_internal.h"
#include "registry.h"
#include <string.h>
void* owned_public_setup_parse452(int residue,int books,oggpack_buffer* input){vorbis_info vi;codec_setup_info setup;memset(&vi,0,sizeof(vi));memset(&setup,0,sizeof(setup));vi.codec_setup=&setup;setup.books=books;return residue?_residue_P[0]->unpack(&vi,input):_floor_P[1]->unpack(&vi,input);}
void owned_public_setup_free452(int residue,void* info){if(residue)_residue_P[0]->free_info((vorbis_info_residue*)info);else _floor_P[1]->free_info((vorbis_info_floor*)info);}
