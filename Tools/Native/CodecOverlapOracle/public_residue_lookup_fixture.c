/* Owned C ABI to actual pinned public1.0 residue registry look/free. */
#include <vorbis/codec.h>
#include "codec_internal.h"
#include "registry.h"
#include "codebook.h"
#include <string.h>
void* owned_public_residue_look448(void* books,void* info){vorbis_dsp_state dsp;vorbis_info vi;codec_setup_info setup;memset(&dsp,0,sizeof(dsp));memset(&vi,0,sizeof(vi));memset(&setup,0,sizeof(setup));dsp.vi=&vi;vi.codec_setup=&setup;setup.fullbooks=(codebook*)books;return _residue_P[0]->look(&dsp,(vorbis_info_residue*)info);}
void owned_public_residue_free448(void* look){_residue_P[0]->free_look((vorbis_look_residue*)look);}
