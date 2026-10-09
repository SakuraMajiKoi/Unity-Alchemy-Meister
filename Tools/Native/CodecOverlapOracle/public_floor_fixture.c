/* Owned accessors for pinned BSD public Vorbis1.0 static helpers.
 * Compile instead of floor1.c, never together with its separate object.
 * The included public file retains its original copyright/license notice. */
#include "floor1.c"
int owned_floor_point(int x0,int x1,int y0,int y1,int x){return render_point(x0,x1,y0,y1,x);}
void owned_floor_line(int x0,int x1,int y0,int y1,float* samples){render_line(x0,x1,y0,y1,samples);}
const float* owned_floor_lookup(void){return FLOOR1_fromdB_LOOKUP;}
