#ifndef OWNED_RESIDUE_INVERSE_FIXTURE_H
#define OWNED_RESIDUE_INVERSE_FIXTURE_H

#include <stddef.h>
#include "vorbis/codec.h"
#include "codec_internal.h"
#ifdef __cplusplus
#define class owned_residue_c_class_member
#endif
#include "backends.h"
#ifdef __cplusplus
#undef class
#endif

typedef struct owned_residue_look_view {
  const vorbis_info_residue0 *info;
  int parts;
  int stages;
  codebook *fullbooks;
  codebook *phrasebook;
  codebook ***partbooks;
  int partvals;
  int **decodemap;
  size_t size;
  size_t info_offset;
  size_t parts_offset;
  size_t stages_offset;
  size_t fullbooks_offset;
  size_t phrasebook_offset;
  size_t partbooks_offset;
  size_t partvals_offset;
  size_t decodemap_offset;
} owned_residue_look_view;

#ifdef __cplusplus
extern "C" {
#endif

void *owned_residue_block_allocate(vorbis_block *block, long bytes);
const vorbis_func_residue *owned_residue_public_bundle(int type);
int owned_residue_inverse(int type, vorbis_block *block,
                          vorbis_look_residue *look, float **channels,
                          int *nonzero, int channel_count);
/* The pointers are borrowed from the public look and expire with free_look. */
int owned_residue_get_look_view(const vorbis_look_residue *look,
                                owned_residue_look_view *view);

#ifdef __cplusplus
}
#endif

#endif
