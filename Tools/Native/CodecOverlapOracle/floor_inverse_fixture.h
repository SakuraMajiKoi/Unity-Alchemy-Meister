#ifndef OWNED_FLOOR_INVERSE_FIXTURE_H
#define OWNED_FLOOR_INVERSE_FIXTURE_H

#include <stddef.h>
#include "vorbis/codec.h"
#include "codec_internal.h"
#ifdef __cplusplus
#define class owned_floor_c_class_member
#endif
#include "backends.h"
#ifdef __cplusplus
#undef class
#endif

typedef struct owned_floor_look_view {
  int posts;
  int n;
  int quant_q;
  const vorbis_info_floor1 *vi;
  const int *sorted_index;
  const int *forward_index;
  const int *reverse_index;
  const int *hineighbor;
  const int *loneighbor;
  size_t size;
  size_t sorted_offset;
  size_t forward_offset;
  size_t reverse_offset;
  size_t high_offset;
  size_t low_offset;
  size_t posts_offset;
  size_t n_offset;
  size_t quant_q_offset;
  size_t vi_offset;
} owned_floor_look_view;

#ifdef __cplusplus
extern "C" {
#endif

void *owned_floor_block_allocate(vorbis_block *block, long bytes);
int owned_floor_point(int x0, int x1, int y0, int y1, int x);
void owned_floor_line(int x0, int x1, int y0, int y1, float *samples);
const float *owned_floor_lookup(void);
const vorbis_func_floor *owned_floor_public_bundle(void);
void *owned_floor_inverse1(vorbis_block *block, vorbis_look_floor *look);
int owned_floor_inverse2(vorbis_block *block, vorbis_look_floor *look,
                         void *memo, float *output);
/* Array and vi pointers are borrowed from look and expire with its public free_look hook. */
int owned_floor_get_look_view(const vorbis_look_floor *look,
                              owned_floor_look_view *view);

#ifdef __cplusplus
}
#endif

#endif
