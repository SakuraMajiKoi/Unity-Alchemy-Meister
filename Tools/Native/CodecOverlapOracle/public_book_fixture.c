/* Owned accessors for pinned public BSD Huffman helpers.
 * This replaces standalone codebook.c in the oracle build. */
#include "codebook.c"
long owned_book_packed(codebook* book,oggpack_buffer* state){return decode_packed_entry_number(book,state);}
