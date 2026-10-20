// Owned native x86 host for the pinned public codec bridge DLL (BSD Vorbis1.0).
// Serves owned transport protocol version1 byte-identically to the frozen474
// .NET worker. No original executable fragments; numbers are owned transport
// IDs, not SYS4 opcodes or native timing constants.
#include <windows.h>
#include <string.h>
#include <string>
#include <vector>

namespace {
const int Magic = 0x474F4747, Version = 1, Maximum = 1024 * 1024;
const int Unsupported = -20000;          // Bridge capability/phase rejection.
const unsigned CallerControlWord = 0x027F; // Recorded474 .NET x86 caller CW639.

enum Status { Ok = 0, Lifetime = 1, Capability = 2 };
struct Reject { Status status; };
struct Fatal { int code; };

typedef void* (__cdecl* CreateFn)(int);
typedef int (__cdecl* ReleaseFn)(void*);
typedef int (__cdecl* CallFn)(void*, int, int);
typedef void* (__cdecl* InputFn)(void*);
typedef void* (__cdecl* ChannelFn)(void*, int);
typedef int (__cdecl* FixtureFn)(const char*);
typedef unsigned (__cdecl* WordFn)();
typedef int (__cdecl* OwnersFn)();
typedef unsigned (__cdecl* FlagsFn)(void*);
typedef int (__cdecl* PrecisionFn)(void*, int);
typedef int (__cdecl* ReferenceFn)(const char*, const char*, int, int);

HMODULE library;
void* owner;
bool retiredKnown;
int retiredOwners;
CallFn call; ReleaseFn release; InputFn input; ChannelFn channel; FixtureFn fixture, signalFixture;
WordFn word; OwnersFn owners; FlagsFn flags; PrecisionFn precision; ReferenceFn signalReference; OwnersFn signalStates;
unsigned char scratch[4096];
bool reserved;
std::wstring root;
HANDLE in, out;

template <class T> T Export(const char* name)
{
    FARPROC p = GetProcAddress(library, name);
    if (!p) throw Fatal{4};
    return reinterpret_cast<T>(p);
}

void ReadExact(void* target, DWORD size)
{
    unsigned char* p = static_cast<unsigned char*>(target);
    while (size)
    {
        DWORD n = 0;
        if (!ReadFile(in, p, size, &n, nullptr) || n == 0) throw Fatal{4};
        p += n; size -= n;
    }
}
int ReadInt() { int v; ReadExact(&v, 4); return v; }
void WriteExact(const void* source, DWORD size)
{
    const unsigned char* p = static_cast<const unsigned char*>(source);
    while (size)
    {
        DWORD n = 0;
        if (!WriteFile(out, p, size, &n, nullptr) || n == 0) throw Fatal{4};
        p += n; size -= n;
    }
}

struct Writer
{
    std::vector<unsigned char> bytes;
    void Int(int v) { const unsigned char* p = reinterpret_cast<const unsigned char*>(&v); bytes.insert(bytes.end(), p, p + 4); }
    void Floats(const float* v, int count) { const unsigned char* p = reinterpret_cast<const unsigned char*>(v); bytes.insert(bytes.end(), p, p + 4 * count); }
};

struct Payload
{
    const std::vector<unsigned char>& bytes; size_t position;
    int Int()
    {
        if (bytes.size() - position < 4) throw Fatal{4};
        int v; memcpy(&v, &bytes[position], 4); position += 4; return v;
    }
    std::string String() // .NET BinaryWriter 7-bit length prefix, UTF-8 bytes.
    {
        unsigned length = 0; int shift = 0;
        for (;;)
        {
            if (position >= bytes.size() || shift > 28) throw Fatal{4};
            unsigned char b = bytes[position++];
            length |= unsigned(b & 0x7f) << shift; shift += 7;
            if (!(b & 0x80)) break;
        }
        if (length > bytes.size() - position) throw Fatal{4};
        std::string v(reinterpret_cast<const char*>(bytes.data()) + position, length); position += length; return v;
    }
};

std::wstring FullPath(const std::wstring& value)
{
    DWORD n = GetFullPathNameW(value.c_str(), 0, nullptr, nullptr);
    if (!n) throw Reject{Capability};
    std::wstring v(n, L'\0');
    n = GetFullPathNameW(value.c_str(), n, &v[0], nullptr);
    if (!n || n >= v.size()) throw Reject{Capability};
    v.resize(n); return v;
}
std::wstring Wide(const std::string& utf8)
{
    if (utf8.empty()) return std::wstring();
    int n = MultiByteToWideChar(CP_UTF8, 0, utf8.data(), (int)utf8.size(), nullptr, 0);
    if (n <= 0) throw Reject{Capability};
    std::wstring v(n, L'\0'); MultiByteToWideChar(CP_UTF8, 0, utf8.data(), (int)utf8.size(), &v[0], n); return v;
}
// Fixture paths exist only in explicit fixture mode and stay inside its root.
std::string OwnedPath(const std::string& value)
{
    if (root.empty()) throw Reject{Capability};
    std::wstring path = FullPath(Wide(value));
    if (path.size() < root.size() || CompareStringOrdinal(path.c_str(), (int)root.size(), root.c_str(), (int)root.size(), TRUE) != CSTR_EQUAL)
        throw Reject{Capability};
    int n = WideCharToMultiByte(CP_ACP, 0, path.c_str(), -1, nullptr, 0, nullptr, nullptr); // LPStr marshalling.
    if (n <= 0) throw Reject{Capability};
    std::string v(n, '\0'); WideCharToMultiByte(CP_ACP, 0, path.c_str(), -1, &v[0], n, nullptr, nullptr); v.resize(n - 1); return v;
}

void RequireAlive() { if (!owner) throw Reject{Lifetime}; } // ObjectDisposedException.
int Invoke(int operation, int argument = 0)
{
    RequireAlive();
    int value = call(owner, operation, argument);
    if (value == Unsupported) throw Reject{Capability};
    return value;
}

int Serve(int operation, int argument, const std::vector<unsigned char>& bytes, Writer& result, bool& released)
{
    Payload payload{bytes, 0};
    switch (operation)
    {
    case 0: return 4;
    case 2: Invoke(2); reserved = true; return 0;
    case 3:
        if (argument < 0 || argument > 4096 || (int)bytes.size() != argument) throw Reject{Capability};
        if (!reserved) throw Reject{Lifetime};
        if (argument) memcpy(scratch, bytes.data(), argument);
        {
            RequireAlive();
            void* target = input(owner);
            if (!target) throw Reject{Lifetime};
            if (argument) memcpy(target, scratch, argument);
            Invoke(3, argument);
        }
        return 0;
    case 6: case 23: Invoke(operation, argument); return 0; // Only stream serial and consumed frames carry an argument.
    case 1: case 7: case 8: case 14: case 15: case 16: case 17: case 18: case 19: case 20: case 21: case 22: case 26:
        Invoke(operation); return 0;
    case 4: case 5: case 9: case 10: case 11: case 12: case 13: case 25: case 27:
        return Invoke(operation);
    case 24:
    {
        int count = Invoke(24);
        result.Int(count);
        if (count <= 0) { result.Int(0); return count; }
        int n = Invoke(12);
        if (n <= 0 || n > 4096) throw Reject{Capability};
        int frames = count < 4096 / n ? count : 4096 / n;
        result.Int(n);
        for (int i = 0; i < n; i++)
        {
            RequireAlive();
            const float* samples = static_cast<const float*>(channel(owner, i));
            if (!samples && frames > 0) throw Reject{Capability};
            result.Int(frames);
            if (frames > 0) result.Floats(samples, frames);
        }
        return count;
    }
    case 28:
        RequireAlive();
        if (precision(owner, argument) != 1) throw Reject{Capability};
        return 0;
    case 29: RequireAlive(); return (int)word();
    case 30: RequireAlive(); return (int)flags(owner);
    case 31: RequireAlive(); return owners();
    case 32: RequireAlive(); return channel(owner, argument) ? 1 : 0;
    case 33: { std::string p = OwnedPath(payload.String()); RequireAlive(); return fixture(p.c_str()); }
    case 34: { std::string p = OwnedPath(payload.String()); RequireAlive(); return signalFixture(p.c_str()); }
    case 35:
    {
        std::string source = OwnedPath(payload.String()), output = OwnedPath(payload.String());
        int initial = payload.Int(), decode = payload.Int();
        RequireAlive(); return signalReference(source.c_str(), output.c_str(), initial, decode);
    }
    case 36: if (root.empty()) throw Reject{Capability}; RequireAlive(); return signalStates();
    case 40:
        if (owner)
        {
            if (release(owner) != 1) throw Reject{Lifetime};
            owner = nullptr; retiredOwners = owners(); retiredKnown = true; FreeLibrary(library);
        }
        if (!retiredKnown) throw Reject{Lifetime};
        released = true; return retiredOwners;
    default: throw Reject{Capability};
    }
}

int Run(int argc, wchar_t** argv)
{
    if ((argc != 3 && argc != 4) || sizeof(void*) != 4) return 2;
    if (argc == 4) { root = FullPath(argv[3]); while (!root.empty() && root.back() == L'\\') root.pop_back(); root += L'\\'; }
    std::wstring bitsText = argv[2];
    if (bitsText != L"24" && bitsText != L"53") return 4;
    int bits = bitsText == L"24" ? 24 : 53;
    library = LoadLibraryW(FullPath(argv[1]).c_str());
    if (!library) return 4;
    call = Export<CallFn>("kc_call"); release = Export<ReleaseFn>("kc_release"); input = Export<InputFn>("kc_input"); channel = Export<ChannelFn>("kc_pcm_channel");
    fixture = Export<FixtureFn>("kc_fixture"); word = Export<WordFn>("kc_word"); owners = Export<OwnersFn>("kc_owners"); flags = Export<FlagsFn>("kc_flags");
    precision = Export<PrecisionFn>("kc_precision"); signalFixture = Export<FixtureFn>("kc_signal_fixture"); signalReference = Export<ReferenceFn>("kc_signal_reference");
    signalStates = Export<OwnersFn>("kc_signal_states");
    // The bridge guard keeps caller rounding/mask bits; require the recorded caller word.
    if ((word() & 0xffff) != CallerControlWord) return 5;
    owner = Export<CreateFn>("kc_create")(bits);
    if (!owner) return 4;
    in = GetStdHandle(STD_INPUT_HANDLE); out = GetStdHandle(STD_OUTPUT_HANDLE);
    int sequence = 0;
    for (;;)
    {
        // 535: the six request header words in one read (same bytes, same order as six ReadInt calls).
        int request[6]; ReadExact(request, sizeof request);
        if (request[0] != Magic || request[1] != Version || request[2] != ++sequence) return 3;
        int operation = request[3], argument = request[4], length = request[5];
        if (length < 0 || length > Maximum) return 3;
        std::vector<unsigned char> bytes(length);
        if (length) ReadExact(bytes.data(), length);
        Writer result; int status = Ok; bool released = false;
        try
        {
            int value = Serve(operation, argument, bytes, result, released);
            if (operation != 24) result.Int(value);
        }
        catch (Reject r) { status = r.status; result.bytes.clear(); released = false; }
        if (result.bytes.size() > (size_t)Maximum) return 3;
        // 535: header and body in one write (same bytes, same order as the former two writes).
        int header[5] = {Magic, Version, sequence, status, (int)result.bytes.size()};
        std::vector<unsigned char> response(sizeof header + result.bytes.size());
        memcpy(response.data(), header, sizeof header);
        if (!result.bytes.empty()) memcpy(response.data() + sizeof header, result.bytes.data(), result.bytes.size());
        WriteExact(response.data(), (DWORD)response.size());
        if (released) return 0;
    }
}
}

int wmain(int argc, wchar_t** argv)
{
    SetErrorMode(0x8003);
    try { return Run(argc, argv); }
    catch (...) { return 4; } // Quiet owned-process failure; never WER dialog or vendor text.
}
