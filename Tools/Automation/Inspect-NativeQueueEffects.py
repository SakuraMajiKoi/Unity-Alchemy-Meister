"""Read only native RCDATA200/201/203; retain bytes and numeric metadata, no text dump."""
import hashlib
import json
import pathlib
import struct
import sys

root = pathlib.Path.cwd().resolve()
output = (root / sys.argv[1]).resolve()
if not output.is_relative_to(root) or output.exists():
    raise ValueError("Fresh owned output required")
image_path = root / "Original Translated Game/age.exe"
image = image_path.read_bytes()
sha = lambda b: hashlib.sha256(b).hexdigest().upper()
if sha(image) != "977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4":
    raise ValueError("Native image identity differs")
u16 = lambda off: struct.unpack_from("<H", image, off)[0]
u32 = lambda off: struct.unpack_from("<I", image, off)[0]
pe = u32(0x3C)
if image[pe:pe+4] != b"PE\0\0" or u16(pe+24) != 0x10B:
    raise ValueError("Expected reviewed PE32")
section_start = pe + 24 + u16(pe+20)
sections = []
for i in range(u16(pe+6)):
    p = section_start + i*40
    sections.append((u32(p+12), u32(p+16), u32(p+20)))

def offset(rva, size=1):
    for start, length, raw in sections:
        if start <= rva and rva+size <= start+length:
            result = raw+rva-start
            if result+size <= len(image):
                return result
    raise ValueError("Resource RVA outside raw image")

rva, length = u32(pe+24+112), u32(pe+24+116)
base = offset(rva, length)

def directory(relative):
    if relative < 0 or relative+16 > length:
        raise ValueError("Directory bounds")
    count = u16(base+relative+12)+u16(base+relative+14)
    if relative+16+count*8 > length:
        raise ValueError("Directory entry bounds")
    return [(u32(base+relative+16+i*8), u32(base+relative+20+i*8)) for i in range(count)]

types = dict(directory(0))
if 10 not in types or not types[10] & 0x80000000:
    raise ValueError("Native RCDATA directory missing")
names = dict(directory(types[10] & 0x7FFFFFFF))
rows, payloads = [], []
for resource in (200, 201, 203):
    entry = names[resource]
    if not entry & 0x80000000:
        raise ValueError("Resource language directory missing")
    for language, leaf in directory(entry & 0x7FFFFFFF):
        if language & 0x80000000 or leaf & 0x80000000 or leaf+16 > length:
            raise ValueError("Unexpected resource shape")
        payload_rva, size = u32(base+leaf), u32(base+leaf+4)
        start = offset(payload_rva, size)
        payload = image[start:start+size]
        name = f"rcdata-{resource}-{language}.bin"
        rows.append(dict(resource=resource, language=language, size=size, sha256=sha(payload),
                         firstDword=f"0x{struct.unpack_from('<I', payload)[0]:08X}", filename=name))
        payloads.append((name, payload))
output.mkdir(parents=True)
for name, payload in payloads:
    (output/name).write_bytes(payload)
half_offset = offset(0x00574620-u32(pe+24+28), 8)
half_bits = struct.unpack_from("<Q", image, half_offset)[0]
if half_bits != 0x3FE0000000000000:
    raise ValueError("Native shader half-pixel constant differs")
report = dict(status="CAPTURED", imageSha256=sha(image), type=10, resources=rows,
              shaderQuadHalfPixel=dict(address="0x00574620", bits=f"0x{half_bits:016X}", value=0.5),
              scope="Read-only original native queued-effect RCDATA bytes; no execution, text/image viewing or shader/pixel acceptance")
(output/"native-queue-effect-resources.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
if sha(image_path.read_bytes()) != sha(image):
    raise ValueError("Native image changed")
print(json.dumps(report, indent=2))
