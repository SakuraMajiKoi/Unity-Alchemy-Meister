#ifndef OWNED_MAPPING_INVERSE_FIXTURE_H
#define OWNED_MAPPING_INVERSE_FIXTURE_H

#include <stddef.h>
#include "vorbis/codec.h"
#include "codec_internal.h"
#ifdef __cplusplus
#define class owned_mapping_c_class_member
#endif
#include "backends.h"
#ifdef __cplusplus
#undef class
#endif
#include "mdct.h"

typedef struct owned_mapping_backend_view {
  const float *window[2];
  const mdct_lookup *transform[2];
  const vorbis_look_floor *const *floor_lookups;
  const vorbis_look_residue *const *residue_lookups;
  size_t backend_size;
  size_t window_offset;
  size_t transform_offset;
  size_t floor_offset;
  size_t residue_offset;
} owned_mapping_backend_view;

#ifdef __cplusplus
extern "C" {
#endif

const vorbis_func_mapping *owned_mapping_public_bundle(void);
int owned_mapping_inverse(vorbis_block *block, vorbis_info_mapping *mapping);
/* All returned addresses are borrowed from block->vd->backend_state. */
int owned_mapping_get_backend_view(const vorbis_block *block,
                                   owned_mapping_backend_view *view);

#ifdef __cplusplus
}
#endif

#endif
