/*
 * Owned access to the pinned public Vorbis 1.0 floor1 inverse helpers.
 * Compile this translation unit instead of public_floor_fixture.c and the
 * standalone floor1.c object so floor1.c is included exactly once here.
 * The included BSD source and its license notice remain unchanged.
 */
#include "floor_inverse_fixture.h"

/* Redirect floor1.c's block arena references for this fixture only. */
#define _vorbis_block_alloc owned_floor_block_allocate
#include "public_floor_fixture.c"
#undef _vorbis_block_alloc

const vorbis_func_floor *owned_floor_public_bundle(void) {
  return &floor1_exportbundle;
}

void *owned_floor_inverse1(vorbis_block *block, vorbis_look_floor *look) {
  return floor1_exportbundle.inverse1(block, look);
}

int owned_floor_inverse2(vorbis_block *block, vorbis_look_floor *look,
                         void *memo, float *output) {
  return floor1_exportbundle.inverse2(block, look, memo, output);
}

int owned_floor_get_look_view(const vorbis_look_floor *opaque,
                              owned_floor_look_view *view) {
  const vorbis_look_floor1 *look;
  if (!opaque || !view) return 0;
  look = (const vorbis_look_floor1 *)opaque;

  view->posts = look->posts;
  view->n = look->n;
  view->quant_q = look->quant_q;
  view->vi = look->vi;
  view->sorted_index = look->sorted_index;
  view->forward_index = look->forward_index;
  view->reverse_index = look->reverse_index;
  view->hineighbor = look->hineighbor;
  view->loneighbor = look->loneighbor;
  view->size = sizeof(*look);
  view->sorted_offset = offsetof(vorbis_look_floor1, sorted_index);
  view->forward_offset = offsetof(vorbis_look_floor1, forward_index);
  view->reverse_offset = offsetof(vorbis_look_floor1, reverse_index);
  view->high_offset = offsetof(vorbis_look_floor1, hineighbor);
  view->low_offset = offsetof(vorbis_look_floor1, loneighbor);
  view->posts_offset = offsetof(vorbis_look_floor1, posts);
  view->n_offset = offsetof(vorbis_look_floor1, n);
  view->quant_q_offset = offsetof(vorbis_look_floor1, quant_q);
  view->vi_offset = offsetof(vorbis_look_floor1, vi);
  return 1;
}
