/* Owned accessor for pinned public BSD floor bit-width helper.
 * This translation unit replaces standalone floor1.c in the oracle build. */
#include "floor1.c"
int owned_packet_bitwidth(unsigned value){return ilog(value);}
