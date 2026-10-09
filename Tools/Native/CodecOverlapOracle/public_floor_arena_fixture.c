/*
 * Compile the selected public floor arena definitions in this translation
 * unit; keep the standalone block.c object for the rest of the public codec.
 * The selected definitions and BSD attribution are generated from the pinned
 * public block.c source; see NativeCodec381Sources/vorbis/COPYING.
 */
#include <stddef.h>
#include "codec_internal.h"
#include "os.h"
#include <string.h>

extern void *owned_arena_malloc(size_t);
extern void owned_arena_free(void *);
extern void *owned_arena_realloc(void *, size_t);

#undef _ogg_malloc
#undef _ogg_free
#undef _ogg_realloc
#define _ogg_malloc owned_arena_malloc
#define _ogg_free owned_arena_free
#define _ogg_realloc owned_arena_realloc

#define _vorbis_block_alloc owned_public_arena_allocate
#define _vorbis_block_ripcord owned_public_arena_retire
#include "floor_inverse415_arena_selected.h"
#undef _vorbis_block_alloc
#undef _vorbis_block_ripcord
#undef _ogg_malloc
#undef _ogg_free
#undef _ogg_realloc
