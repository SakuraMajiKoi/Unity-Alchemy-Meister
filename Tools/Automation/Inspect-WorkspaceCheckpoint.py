"""Read workspace checkpoint framing and numeric metadata without displaying text."""

from __future__ import annotations

import hashlib
import struct
from pathlib import Path


ROOT = Path(__file__).resolve().parents[2]
SAVES = ROOT / "Ported Game/Saves"
GAME = ROOT / "Ported Game/Original Game"
MAGIC = b"KAMIPORTSAVE"


def seven_bit(data: bytes, pos: int) -> tuple[int, int]:
    result = 0
    for shift in range(0, 35, 7):
        value = data[pos]
        pos += 1
        result |= (value & 0x7F) << shift
        if value < 0x80:
            return result, pos
    raise ValueError("Invalid string length")


def read_string(data: bytes, pos: int) -> tuple[bytes, int]:
    length, pos = seven_bit(data, pos)
    return data[pos : pos + length], pos + length


def inspect(path: Path) -> None:
    data = path.read_bytes()
    assert data.startswith(MAGIC)
    length = struct.unpack_from("<i", data, len(MAGIC))[0]
    payload = data[len(MAGIC) + 4 : len(MAGIC) + 4 + length]
    checksum = data[len(MAGIC) + 4 + length :]
    assert len(checksum) == 32 and hashlib.sha256(payload).digest() == checksum
    version = struct.unpack_from("<i", payload)[0]
    startup_hash = payload[4:36]
    scene_hash = payload[36:68]
    script, pos = read_string(payload, 68)
    stop_opcode, stop_offset, pending, acknowledged = struct.unpack_from("<Iiii", payload, pos)
    _, pos = read_string(payload, pos + 16)
    input_count, run_count = struct.unpack_from("<ii", payload, pos)
    resolved_startup = GAME / "patch/GAMESTART.bin"
    resolved_scene = GAME / "patch/SC0000.bin"
    print(
        f"{path.name} file_sha256={hashlib.sha256(data).hexdigest()} size={len(data)} "
        f"version={version} framing=PASS script_id_sha256={hashlib.sha256(script).hexdigest()} "
        f"stop_opcode=0x{stop_opcode:X} stop_offset=0x{stop_offset:X} "
        f"pending={pending} acknowledged={acknowledged} inputs={input_count} runs={run_count} "
        f"startup_match={startup_hash == hashlib.sha256(resolved_startup.read_bytes()).digest()} "
        f"scene_match={scene_hash == hashlib.sha256(resolved_scene.read_bytes()).digest()}"
    )


if __name__ == "__main__":
    inspect(SAVES / "QUICKSAVE.KPS")
    inspect(SAVES / "QUICKSAVE.KPS.bak")
