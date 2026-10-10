/* Owned public1.0 mapping registry boundary. */
#include <vorbis/codec.h>
#include "codec_internal.h"
#include "registry.h"
#include <string.h>
void* owned_public_mapping_parse458(int channels,int floors,int residues,oggpack_buffer* input){vorbis_info vi;codec_setup_info setup;memset(&vi,0,sizeof(vi));memset(&setup,0,sizeof(setup));vi.channels=channels;vi.codec_setup=&setup;setup.floors=floors;setup.residues=residues;return _mapping_P[0]->unpack(&vi,input);}
void owned_public_mapping_free458(void* p){_mapping_P[0]->free_info((vorbis_info_mapping*)p);}
