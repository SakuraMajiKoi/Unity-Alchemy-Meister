// Actual native residue setup parsing followed by residue look construction.
// Parsed native info stays owned and read-only until the native look is retired.
#define NOMINMAX
#include "residue448_helpers.h"
#include "setup452_helpers.h"
#include "setup_parse_audit452.h"

extern "C" void* owned_public_setup_parse452(int, int, oggpack_buffer*);
extern "C" void owned_public_setup_free452(int, void*);
extern "C" void* owned_public_residue_look448(void*, void*);
extern "C" void owned_public_residue_free448(void*);

static_assert(sizeof(vorbis_info_residue0) == 0x714, "native32 parsed residue info extent");
static_assert(sizeof(vorbis_look_residue0) == 44, "native32 residue look extent");
static_assert(sizeof(codebook) == 44, "native32 fixture codebook extent");

static void compare_readers449(const oggpack_buffer& a, const oggpack_buffer& b) {
    require(a.endbyte == b.endbyte && a.endbit == b.endbit && a.storage == b.storage &&
            a.ptr - a.buffer == b.ptr - b.buffer,
            "parsed residue reader cursor matches public parser");
}

static void check_page_hash449(const Page& page, size_t length, const std::string& expected,
                               const char* message) {
    require(sha256(page.data + 32, length) == expected, message);
}

static void set_native_graph449(Page& dsp, Page& vi, Page& setup, Page& books,
                               unsigned bookCount, unsigned phraseDim) {
    memset(dsp.data + 32, 0, 112);
    memset(vi.data + 32, 0, 32);
    memset(setup.data + 32, 0, 3704);
    memset(books.data + 32, 0, bookCount * sizeof(codebook));
    void* p = vi.data + 32;
    memcpy(dsp.data + 36, &p, sizeof(p));
    p = setup.data + 32;
    memcpy(vi.data + 60, &p, sizeof(p));
    memcpy(setup.data + 32 + 0x18, &bookCount, sizeof(bookCount));
    auto fullbooks = reinterpret_cast<codebook*>(books.data + 32);
    for (unsigned i = 0; i < bookCount; ++i) {
        fullbooks[i].dim = static_cast<long>(i % 3 + 1);
        fullbooks[i].entries = 16;
        fullbooks[i].used_entries = 16;
    }
    fullbooks[2].dim = static_cast<long>(phraseDim);
    p = books.data + 32;
    memcpy(setup.data + 32 + 0xB20, &p, sizeof(p));
}

static size_t valid_dimension_count449() {
    size_t count = 0;
    for (unsigned parts : {1u, 2u, 3u, 4u, 8u, 16u, 32u, 64u})
        for (unsigned dim = 1; dim <= 8; ++dim)
            if (partvals448(parts, dim) <= 4096) ++count;
    return count;
}

int wmain(int argc, wchar_t** argv) {
    SetErrorMode(0x8003);
    SetUnhandledExceptionFilter(owned_fault);
    try {
        require(argc == 2, "immutable native image required");
        Code452 setupCode(argv[1]);
        ResidueCode448 lookCode(argv[1]);
        using Parse = void* (__cdecl*)(void*, oggpack_buffer*);
        using FreeInfo = void (__cdecl*)(void*);
        using Look = void* (__cdecl*)(void*, void*);
        using FreeLook = void (__cdecl*)(void*);
        auto nativeParse = reinterpret_cast<Parse>(setupCode.residue.data);
        auto nativeFreeInfo = reinterpret_cast<FreeInfo>(setupCode.resfree.data);
        auto nativeLook = reinterpret_cast<Look>(lookCode.look.data);
        auto nativeFreeLook = reinterpret_cast<FreeLook>(lookCode.retire.data);

        size_t cases = 0, profileCount = 0, completeParses = 0, comparedBytes = 0;
        size_t decodemapRows = 0, stageSlots = 0;
        std::vector<unsigned char> transcript;
        const unsigned bookCount = 16;
        require(valid_dimension_count449() == 40, "exact bounded parts/dimension set");

        for (int precision : {24, 53})
            for (unsigned mathFeature : {0u, 1u})
                for (unsigned conversionFeature : {0u, 1u})
                    for (unsigned runtimePolicy : {0u, 1u}) {
                        Profile448 profile(precision);
                        lookCode.math.initialize(mathFeature, runtimePolicy, conversionFeature);
                        ++profileCount;

                        for (unsigned parts : {1u, 2u, 3u, 4u, 8u, 16u, 32u, 64u}) {
                            for (unsigned dim = 1; dim <= 8; ++dim) {
                                const unsigned values = partvals448(parts, dim);
                                if (values > 4096) continue;

                                for (unsigned pattern = 0; pattern < 4; ++pattern) {
                                    reset();
                                    alloc452 = zero452 = 0;
                                    info452 = nullptr;
                                    size452 = 1812;
                                    plan448.clear();
                                    planIndex448 = 0;
                                    root448 = nullptr;

                                    Fixture452 fixture = residue452(parts, pattern, 16, 0);
                                    require(fixture.residue && fixture.valid && fixture.books == bookCount &&
                                            fixture.expected.size() == 1812 && !fixture.packed.bytes.empty() &&
                                            fixture.packed.bytes.size() <= 4096 &&
                                            fixture.packed.position <= fixture.packed.bytes.size() * 8,
                                            "independent valid residue header fixture extent");
                                    const unsigned valueBits = 24 + 24 + 24 + 6 + 8;
                                    (void)valueBits;

                                    Page dsp{112}, vi{32}, setup{3704}, books{bookCount * sizeof(codebook)};
                                    set_native_graph449(dsp, vi, setup, books, bookCount, dim);
                                    const std::string dspHash = sha256(dsp.data + 32, 112);
                                    const std::string viHash = sha256(vi.data + 32, 32);
                                    const std::string setupHash = sha256(setup.data + 32, 3704);
                                    const std::string booksHash = sha256(books.data + 32, bookCount * sizeof(codebook));

                                    OwnedBookBuffer input{4096};
                                    memset(input.data + 32, 0, 4096);
                                    memcpy(input.data + 32, fixture.packed.bytes.data(), fixture.packed.bytes.size());
                                    const std::string inputHash = sha256(input.data + 32, 4096);
                                    input.protect(PAGE_READONLY);
                                    for (Page* page : {&dsp, &vi, &setup, &books}) page->protect(PAGE_READONLY);

                                    oggpack_buffer nativeReader{}, publicReader{};
                                    oggpack_readinit(&nativeReader, input.data + 32,
                                                    static_cast<int>(fixture.packed.bytes.size()));
                                    publicReader = nativeReader;
                                    void* parsedNative = nativeParse(vi.data + 32, &nativeReader);
                                    void* parsedPublic = owned_public_setup_parse452(1, bookCount, &publicReader);
                                    require(parsedNative == info452 && parsedPublic != nullptr && alloc452 == 1 &&
                                            allocations.size() == 1 && allocations[0]->pointer() == parsedNative &&
                                            allocations[0]->size == 1812,
                                            "native/public parser ownership and exact info allocation");
                                    compare_readers449(nativeReader, publicReader);
                                    require(memcmp(parsedNative, parsedPublic, 1812) == 0 &&
                                            memcmp(parsedNative, fixture.expected.data(), 1812) == 0,
                                            "complete native parsed info matches public and independent packed fields");
                                    const std::string nativeInfoHash = sha256(static_cast<const unsigned char*>(parsedNative), 1812);
                                    const std::string publicInfoHash = sha256(static_cast<const unsigned char*>(parsedPublic), 1812);
                                    transcript.insert(transcript.end(), static_cast<unsigned char*>(parsedNative),
                                                      static_cast<unsigned char*>(parsedNative) + 1812);
                                    comparedBytes += 1812 * 2;
                                    completeParses++;

                                    auto* nativeInfo = static_cast<vorbis_info_residue0*>(parsedNative);
                                    auto* publicInfo = static_cast<vorbis_info_residue0*>(parsedPublic);
                                    require(nativeInfo->partitions == parts && nativeInfo->groupbook == 2 &&
                                            nativeInfo->grouping == 16 && nativeInfo->begin == 17 &&
                                            nativeInfo->end == 4095 && publicInfo->partitions == parts,
                                            "independent parsed residue scalar fields");
                                    unsigned expectedBookCount = 0, expectedMaxStage = 0;
                                    std::vector<unsigned> rowStages;
                                    rowStages.reserve(parts);
                                    for (unsigned part = 0; part < parts; ++part) {
                                        const unsigned mask = static_cast<unsigned>(nativeInfo->secondstages[part]);
                                        const unsigned stages = width448(mask);
                                        rowStages.push_back(stages);
                                        expectedMaxStage = std::max(expectedMaxStage, stages);
                                        for (unsigned bit = 0; bit < stages; ++bit)
                                            if (mask & (1u << bit)) ++expectedBookCount;
                                    }
                                    require(expectedBookCount <= 256 && fixture.packed.position > 0,
                                            "parsed cascade aggregate inside info booklist");
                                    for (unsigned i = 0; i < expectedBookCount; ++i)
                                        require(nativeInfo->booklist[i] == static_cast<int>((i * 7 + 3) % bookCount),
                                                "independent packed booklist sequence");

                                    require(alloc452 == 1 && zero452 == 0 && allocations.size() == 1,
                                            "parser allocation retained before lookup");
                                    allocations[0]->page->protect(PAGE_READONLY);

                                    auto* fullbooks = reinterpret_cast<codebook*>(books.data + 32);
                                    // The one borrowed book array was finalized before parse and sealed.
                                    const std::string booksForLookupHash = sha256(books.data + 32, bookCount * sizeof(codebook));

                                    plan448.push_back({true, 1, 44});
                                    plan448.push_back({true, parts, 4});
                                    for (unsigned stages : rowStages)
                                        if (stages) plan448.push_back({true, stages, 4});
                                    plan448.push_back({false, values * 4, 1});
                                    for (unsigned row = 0; row < values; ++row)
                                        plan448.push_back({false, dim * 4, 1});

                                    auto* nativeLookResult = static_cast<vorbis_look_residue0*>(
                                        nativeLook(dsp.data + 32, parsedNative));
                                    auto* publicLookResult = static_cast<vorbis_look_residue0*>(
                                        owned_public_residue_look448(fullbooks, parsedPublic));
                                    require(nativeLookResult == root448 && publicLookResult != nullptr &&
                                            planIndex448 == plan448.size(),
                                            "native and public residue lookup completed allocation plans");
                                    auto nativeNormalized = *nativeLookResult;
                                    auto publicNormalized = *publicLookResult;
                                    nativeNormalized.info = publicNormalized.info = nullptr;
                                    nativeNormalized.fullbooks = publicNormalized.fullbooks = nullptr;
                                    nativeNormalized.phrasebook = publicNormalized.phrasebook = nullptr;
                                    nativeNormalized.partbooks = publicNormalized.partbooks = nullptr;
                                    nativeNormalized.decodemap = publicNormalized.decodemap = nullptr;
                                    require(memcmp(&nativeNormalized, &publicNormalized, 44) == 0,
                                            "full normalized residue look matches public parser path");
                                    require(nativeLookResult->info == parsedNative && nativeLookResult->parts == parts &&
                                            nativeLookResult->stages == expectedMaxStage &&
                                            nativeLookResult->fullbooks == fullbooks &&
                                            nativeLookResult->phrasebook == fullbooks + 2 &&
                                            nativeLookResult->partvals == static_cast<int>(values),
                                            "independent residue look scalar and borrowed pointer model");
                                    require(publicLookResult->info == parsedPublic && publicLookResult->parts == parts &&
                                            publicLookResult->stages == expectedMaxStage &&
                                            publicLookResult->fullbooks == fullbooks &&
                                            publicLookResult->phrasebook == fullbooks + 2 &&
                                            publicLookResult->partvals == static_cast<int>(values),
                                            "public residue look scalar and borrowed pointer model");

                                    unsigned used = 0;
                                    for (unsigned part = 0; part < parts; ++part) {
                                        const unsigned stages = rowStages[part];
                                        require((nativeLookResult->partbooks[part] != nullptr) == (stages != 0) &&
                                                (publicLookResult->partbooks[part] != nullptr) == (stages != 0),
                                                "native/public partition row presence");
                                        if (stages) {
                                            require(memcmp(nativeLookResult->partbooks[part],
                                                           publicLookResult->partbooks[part], stages * 4) == 0,
                                                    "whole parsed residue stage row matches public");
                                            stageSlots += stages;
                                            comparedBytes += stages * 8;
                                        }
                                        for (unsigned bit = 0; bit < stages; ++bit) {
                                            codebook* expected = nullptr;
                                            if (nativeInfo->secondstages[part] & (1u << bit))
                                                expected = fullbooks + nativeInfo->booklist[used++];
                                            require(nativeLookResult->partbooks[part][bit] == expected,
                                                    "independent native stage-bit/booklist pointer");
                                        }
                                    }
                                    require(used == expectedBookCount, "native booklist cursor consumes each selected stage");

                                    auto* nativeMap = nativeLookResult->decodemap;
                                    auto* publicMap = publicLookResult->decodemap;
                                    for (unsigned row = 0; row < values; ++row) {
                                        require(memcmp(nativeMap[row], publicMap[row], dim * 4) == 0,
                                                "complete parsed residue decodemap row matches public");
                                        unsigned divisor = values;
                                        for (unsigned axis = 0; axis < dim; ++axis) {
                                            divisor /= parts;
                                            require(divisor != 0 && nativeMap[row][axis] ==
                                                    static_cast<int>((row / divisor) % parts),
                                                    "independent integer radix digit");
                                        }
                                        auto* bytes = reinterpret_cast<unsigned char*>(nativeMap[row]);
                                        transcript.insert(transcript.end(), bytes, bytes + dim * 4);
                                        decodemapRows++;
                                        comparedBytes += dim * 8;
                                    }
                                    transcript.insert(transcript.end(), reinterpret_cast<unsigned char*>(&nativeNormalized),
                                                      reinterpret_cast<unsigned char*>(&nativeNormalized) + 44);
                                    comparedBytes += 88;

                                    std::vector<void*> expectedLookFree;
                                    for (unsigned part = 0; part < parts; ++part)
                                        if (nativeLookResult->partbooks[part])
                                            expectedLookFree.push_back(nativeLookResult->partbooks[part]);
                                    expectedLookFree.push_back(nativeLookResult->partbooks);
                                    for (unsigned row = 0; row < values; ++row)
                                        expectedLookFree.push_back(nativeLookResult->decodemap[row]);
                                    expectedLookFree.push_back(nativeLookResult->decodemap);
                                    expectedLookFree.push_back(nativeLookResult);
                                    nativeFreeLook(nativeLookResult);
                                    nativeFreeLook(nullptr);
                                    require(freeOrder == expectedLookFree && !allocations[0]->freed,
                                            "lookup retirement preserves parsed allocation and exact nested order");
                                    for (size_t i = 1; i < allocations.size(); ++i)
                                        require(allocations[i]->freed, "lookup-owned allocation retired exactly once");
                                    owned_public_residue_free448(publicLookResult);
                                    require(sha256(static_cast<const unsigned char*>(parsedNative), 1812) == nativeInfoHash &&
                                            sha256(static_cast<const unsigned char*>(parsedPublic), 1812) == publicInfoHash,
                                            "both parsed info objects unchanged through lookup lifetime");

                                    allocations[0]->page->protect(PAGE_READWRITE);
                                    nativeFreeInfo(parsedNative);
                                    require(zero452 == 1 && allocations.size() == 1 + plan448.size() &&
                                            allocations[0]->freed &&
                                            std::all_of(static_cast<unsigned char*>(parsedNative),
                                                        static_cast<unsigned char*>(parsedNative) + 1812,
                                                        [](unsigned char b) { return b == 0; }),
                                            "parsed native info zeroed and retired exactly once after lookup");
                                    owned_public_setup_free452(1, parsedPublic);
                                    expectedLookFree.push_back(parsedNative);
                                    require(freeOrder == expectedLookFree, "combined lookup then parsed-info free order");
                                    for (const auto& allocation : allocations)
                                        require(allocation->freed, "all combined native allocations retired");

                                    check_page_hash449(dsp, 112, dspHash, "borrowed dsp graph unchanged");
                                    check_page_hash449(vi, 32, viHash, "borrowed vorbis info unchanged");
                                    check_page_hash449(setup, 3704, setupHash, "borrowed codec setup unchanged");
                                    require(sha256(books.data + 32, bookCount * sizeof(codebook)) == booksForLookupHash,
                                            "borrowed read-only fullbooks unchanged");
                                    require(sha256(input.data + 32, 4096) == inputHash &&
                                            cw448() == profile.cw && (_mm_getcsr() & ~0x3Fu) == 0x1F80,
                                            "packet source and explicit FPU profile restored/preserved");
                                    dsp.guards(32, 112); vi.guards(32, 32); setup.guards(32, 3704);
                                    books.guards(32, bookCount * sizeof(codebook)); input.guards(32, 4096);
                                    lookCode.half.guards(32, 8); lookCode.math.guards();
                                    cases++;
                                }
                            }
                        }
                    }

        require(profileCount == 16 && cases == 2560 && completeParses == cases &&
                decodemapRows == 1505344 && stageSlots == 106176 && comparedBytes == 60068352,
                "full parsed residue lookup profile/case/row/byte matrix");
        reset();
        printf("{\"status\":\"PASS_SCOPED_NATIVE_PARSED_RESIDUE_LOOK_ORACLE\","
               "\"cases\":%zu,\"profiles\":%zu,\"completeParses\":%zu,"
               "\"decodemapRows\":%zu,\"stageSlots\":%zu,\"comparedBytes\":%zu,"
               "\"outputSha256\":\"%s\","
               "\"scope\":\"Actual native residue header parser feeds actual native residue look/free using its retained read-only parsed info. Compared against public1.0 parser and lookup plus independently packed fields and integer radix/stage model. 16 explicit precision/math/conversion/runtime profiles; numeric 16-book fixture only. Full parsed codebooks/setup, invalid headers, truncated/EOF headers, live DSP/audio, Unity, production and C3 remain unsupported.\"}\n",
               cases, profileCount, completeParses, decodemapRows, stageSlots,
               comparedBytes, sha256(transcript.data(), transcript.size()).c_str());
        return 0;
    } catch (const std::exception& e) {
        fprintf(stderr, "FAIL: %s\n", e.what());
        return 1;
    }
}
