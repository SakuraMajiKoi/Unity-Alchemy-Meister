/* Unchanged selected BSD Vorbis1.0 packet entry, with owned arena hooks. */
#include "vorbis/codec.h"
#include "codec_internal.h"
#include "registry.h"
extern void *owned_public_arena_allocate(vorbis_block *,long);
extern void owned_public_arena_retire(vorbis_block *);
#define vorbis_synthesis owned_public_synthesis
#define _vorbis_block_alloc owned_public_arena_allocate
#define _vorbis_block_ripcord owned_public_arena_retire
#include "synthesis421_selected.h"
