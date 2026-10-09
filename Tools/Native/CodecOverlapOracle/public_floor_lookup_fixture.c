/* Owned C boundary for actual pinned public1.0 registry calls. */
#include <vorbis/codec.h>
#include "codec_internal.h"
#include "registry.h"
void* owned_public_floor_look446(const void* info){return _floor_P[1]->look(0,(vorbis_info_floor*)info);}
void owned_public_floor_free446(void* look){_floor_P[1]->free_look((vorbis_look_floor*)look);}
