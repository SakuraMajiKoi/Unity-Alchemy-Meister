/* Compile this TU instead of info.c. The frozen public implementation remains
   byte-identical; this owned wrapper exposes its static payload boundary. */
#include "info.c"
int owned_public_setup460(vorbis_info *vi, oggpack_buffer *reader) {
    return _vorbis_unpack_books(vi, reader);
}
