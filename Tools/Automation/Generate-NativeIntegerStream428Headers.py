"""Generate frozen stream/PCM-owner helpers for the integer-stream probe."""
from pathlib import Path
import argparse
import json
import subprocess
import sys

ROOT = Path.cwd().resolve()
ART = ROOT / "Tools/Artifacts/CombatC3Animated"
FIXTURE = ROOT / "Tools/Native/CodecOverlapOracle"
parser = argparse.ArgumentParser()
parser.add_argument("--output-directory", required=True)
OUTPUT = (ROOT / parser.parse_args().output_directory).resolve()
assert OUTPUT.is_relative_to((ROOT / "Tools/Artifacts").resolve())


def verify_manifest(name, status):
    path = ART / name
    manifest = json.loads(path.read_text(encoding="utf-8-sig"))
    assert manifest["status"] == status, f"{name} acceptance status"
    for section in ("sources", "static", "reports", "regressions", "dependencies"):
        for ref in manifest.get(section, []):
            relative = ref["path"].replace("\\", "/")
            target = ROOT / relative
            assert target.is_file(), f"{name}: missing {relative}"
            import hashlib
            actual = hashlib.sha256(target.read_bytes()).hexdigest().upper()
            assert actual == ref["sha256"].upper(), f"{name}: changed {relative}"
    return manifest


stream = verify_manifest("NativeStream423Acceptance.json", "PASS_SCOPED_WHOLE_FLOAT_PCM_ORACLE")
owner = verify_manifest("NativePcmOwner427Acceptance.json", "PASS_SCOPED_NATIVE_PCM_OWNER_ORACLE")

generators = [
    ("Generate-NativeTrig393Header.py", "--output", "trig_audit393.h"),
    ("Generate-NativePacket404Headers.py", "--output-directory", None),
    ("Generate-NativeBook407Headers.py", "--output-directory", None),
    ("Generate-NativeVectors409Headers.py", "--output-directory", None),
    ("Generate-NativeArena413Headers.py", "--output-directory", None),
    ("Generate-NativeFloor401Headers.py", "--output-directory", None),
    ("Generate-NativeFloorInverse415Headers.py", "--output-directory", None),
    ("Generate-NativeStrided411Headers.py", "--output-directory", None),
    ("Generate-NativeResidue417Headers.py", "--output-directory", None),
    ("Generate-NativeMdct391Header.py", "--output", "mdct_audit391.h"),
    ("Generate-NativeMapping419Headers.py", "--output-directory", None),
    ("Generate-NativeSynthesis421Headers.py", "--output-directory", None),
    ("Generate-NativeStream423Headers.py", "--output-directory", None),
    ("Generate-NativePcmOwner427Headers.py", "--output-directory", None),
]
relative_output = OUTPUT.relative_to(ROOT).as_posix()
for name, option, filename in generators:
    script = ROOT / "Tools/Automation" / name
    args = [sys.executable, str(script), option]
    args.append((OUTPUT / filename).relative_to(ROOT).as_posix() if filename else relative_output)
    result = subprocess.run(args, cwd=ROOT, capture_output=True, text=True, check=False)
    if result.returncode:
        raise RuntimeError(f"{name} failed: {result.stderr.strip()}")

helpers_path = OUTPUT / "integer_stream428_helpers.h"
assert not helpers_path.exists(), f"refusing to overwrite {helpers_path}"
stream_source = FIXTURE / "codec_stream_oracle.cpp"
trunc_source = FIXTURE / "codec_truncation_oracle.cpp"
owner_source = FIXTURE / "codec_pcm_owner_oracle.cpp"
for source in (stream_source, trunc_source, owner_source):
    assert source.is_file(), f"required frozen source missing: {source.relative_to(ROOT)}"

def before_main(path):
    text = path.read_text(encoding="utf-8-sig")
    marker = "int wmain("
    assert text.count(marker) == 1, f"expected one main marker in {path.name}"
    return text.split(marker, 1)[0]

stream_prefix = before_main(stream_source)
trunc_text = trunc_source.read_text(encoding="utf-8-sig")
owner_text = owner_source.read_text(encoding="utf-8-sig")
trunc_start = "static_assert(sizeof(void*)"
owner_start = "static void callback_require"
assert trunc_text.count(trunc_start) == 1 and trunc_text.index(trunc_start) < trunc_text.index("int wmain(")
assert owner_text.count(owner_start) == 1 and owner_text.index(owner_start) < owner_text.index("int wmain(")
trunc_prefix = trunc_text[trunc_text.index(trunc_start):trunc_text.index("int wmain(")]
owner_prefix = owner_text[owner_text.index(owner_start):owner_text.index("int wmain(")]

combined = (
    "#ifndef OWNED_INTEGER_STREAM428_HELPERS_H\n#define OWNED_INTEGER_STREAM428_HELPERS_H\n"
    + stream_prefix
    + "\n#ifndef NOMINMAX\n#define NOMINMAX\n#endif\n"
    + "#include <windows.h>\n#include <bcrypt.h>\n#include <emmintrin.h>\n"
    + "#include <cstdarg>\n#include <algorithm>\n#include <array>\n"
    + '#include "owner_audit427.h"\n#include "trunc_audit425.h"\n'
    + "namespace IntegerOwner427 {\n"
    + trunc_prefix + "\n" + owner_prefix
    + "\n} // namespace IntegerOwner427\n#endif\n"
)
helpers_path.write_text(combined, encoding="utf-8")
expected = (
    "trig_audit393.h", "packet404_helpers.h", "packet_audit404.h", "book407_packet_helpers.h",
    "book_audit407.h", "vector409_book_helpers.h", "vector_audit409.h", "arena_audit413.h",
    "floor401_helpers.h", "floor_audit401.h", "floor_inverse415_helpers.h", "floor_inverse_audit415.h",
    "floor_inverse415_arena_selected.h", "strided411_book_helpers.h", "strided_audit411.h",
    "residue417_helpers.h", "residue_audit417.h", "mdct_audit391.h", "mapping419_helpers.h",
    "mapping_audit419.h", "synthesis421_helpers.h", "synthesis_audit421.h", "synthesis421_selected.h",
    "stream423_helpers.h", "pcm_audit423.h", "trunc_audit425.h", "trunc425_helpers.h",
    "owner_audit427.h", "integer_stream428_helpers.h",
)
for name in expected:
    assert (OUTPUT / name).is_file(), f"missing generated include: {name}"
print("PASS: frozen integer-stream helper headers generated; no native execution.")
