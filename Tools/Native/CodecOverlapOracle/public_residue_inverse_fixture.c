/*
 * Owned access to the pinned public Vorbis 1.0 residue inverse backends.
 * Compile this translation unit instead of the standalone res0.c object so
 * res0.c is included exactly once here. The included BSD source and its
 * license notice remain unchanged.
 */
#include "residue_inverse_fixture.h"

/* Redirect residue.c's block arena references for this fixture only. */
#define _vorbis_block_alloc owned_residue_block_allocate
#include "res0.c"
#undef _vorbis_block_alloc

const vorbis_func_residue *owned_residue_public_bundle(int type) {
  switch (type) {
    case 0: return &residue0_exportbundle;
    case 1: return &residue1_exportbundle;
    case 2: return &residue2_exportbundle;
    default: return NULL;
  }
}

int owned_residue_inverse(int type, vorbis_block *block,
                          vorbis_look_residue *look, float **channels,
                          int *nonzero, int channel_count) {
  const vorbis_func_residue *bundle = owned_residue_public_bundle(type);
  if (!bundle || !bundle->inverse) return -1;
  return bundle->inverse(block, look, channels, nonzero, channel_count);
}

int owned_residue_get_look_view(const vorbis_look_residue *opaque,
                                owned_residue_look_view *view) {
  const vorbis_look_residue0 *look;
  if (!opaque || !view) return 0;
  look = (const vorbis_look_residue0 *)opaque;

  view->info = look->info;
  view->parts = look->parts;
  view->stages = look->stages;
  view->fullbooks = look->fullbooks;
  view->phrasebook = look->phrasebook;
  view->partbooks = look->partbooks;
  view->partvals = look->partvals;
  view->decodemap = look->decodemap;
  view->size = sizeof(*look);
  view->info_offset = offsetof(vorbis_look_residue0, info);
  view->parts_offset = offsetof(vorbis_look_residue0, parts);
  view->stages_offset = offsetof(vorbis_look_residue0, stages);
  view->fullbooks_offset = offsetof(vorbis_look_residue0, fullbooks);
  view->phrasebook_offset = offsetof(vorbis_look_residue0, phrasebook);
  view->partbooks_offset = offsetof(vorbis_look_residue0, partbooks);
  view->partvals_offset = offsetof(vorbis_look_residue0, partvals);
  view->decodemap_offset = offsetof(vorbis_look_residue0, decodemap);
  return 1;
}
