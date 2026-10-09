/*
 * Owned access to the pinned public Vorbis 1.0 mapping0 inverse backend.
 * Compile this translation unit instead of standalone mapping0.c so that the
 * public implementation is included exactly once. The BSD source is unchanged.
 */
#include "mapping_inverse_fixture.h"

#include "mapping0.c"

const vorbis_func_mapping *owned_mapping_public_bundle(void) {
  return &mapping0_exportbundle;
}

int owned_mapping_inverse(vorbis_block *block, vorbis_info_mapping *mapping) {
  if (!block || !block->vd || !block->vd->backend_state || !mapping)
    return -1;
  return mapping0_exportbundle.inverse(block, mapping);
}

int owned_mapping_get_backend_view(const vorbis_block *block,
                                   owned_mapping_backend_view *view) {
  const backend_lookup_state *backend;
  int i;

  if (!block || !block->vd || !view) return 0;
  backend = (const backend_lookup_state *)block->vd->backend_state;
  if (!backend) return 0;
  for (i = 0; i < 2; ++i) {
    if (!backend->transform[i] || !backend->transform[i][0]) return 0;
  }

  for (i = 0; i < 2; ++i) {
    view->window[i] = backend->window[i];
    view->transform[i] = (const mdct_lookup *)backend->transform[i][0];
  }
  view->floor_lookups = (const vorbis_look_floor *const *)backend->flr;
  view->residue_lookups = (const vorbis_look_residue *const *)backend->residue;
  view->backend_size = sizeof(*backend);
  view->window_offset = offsetof(backend_lookup_state, window);
  view->transform_offset = offsetof(backend_lookup_state, transform);
  view->floor_offset = offsetof(backend_lookup_state, flr);
  view->residue_offset = offsetof(backend_lookup_state, residue);
  return 1;
}
