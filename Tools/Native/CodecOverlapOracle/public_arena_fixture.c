/* Public BSD sources stay unchanged. Redirect only selected allocator interface. */
#include <stddef.h>
#include "codec_internal.h"
#include "os.h"
extern void* owned_arena_malloc(size_t);
extern void owned_arena_free(void*);
extern void* owned_arena_realloc(void*,size_t);
#undef _ogg_malloc
#undef _ogg_free
#undef _ogg_realloc
#define _ogg_malloc owned_arena_malloc
#define _ogg_free owned_arena_free
#define _ogg_realloc owned_arena_realloc
#include "block.c"

void* owned_public_arena_allocate(vorbis_block* block,long bytes){return _vorbis_block_alloc(block,bytes);}
void owned_public_arena_retire(vorbis_block* block){_vorbis_block_ripcord(block);}
