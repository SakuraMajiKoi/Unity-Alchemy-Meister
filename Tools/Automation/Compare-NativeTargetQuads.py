"""Independent inverse-coordinate oracle for bounded synthetic D3D9 fixtures.

No native assets. Exact comparison, no pixel tolerance or scene-parity claim.
"""
import hashlib
import json
import math
from pathlib import Path
import sys

FIXTURES = [
    (8, 8, 1, 0, 0, 1, 0, 0, 4, 4, 255, 1, False),
    (8.5, 8.5, 1, 0, 0, 1, 0, 0, 4, 4, 255, 1, False),
    (8.25, 8.75, 1, 0, 0, 1, 0, 0, 4, 4, 255, 1, False),
    (8, 8, 2, 0, 0, 2, 0, 0, 4, 4, 255, 1, False),
    (20, 8, 0, 1, -1, 0, 0, 0, 4, 4, 255, 1, False),
    (20, 8, -1, 0, 0, 1, 0, 0, 4, 4, 255, 1, False),
    (8, 8, 1, 0, 0, 1, -1, -1, 6, 6, 255, 1, False),
    (-2, -1, 1, 0, 0, 1, 0, 0, 4, 4, 255, 1, False),
    (8, 8, 1, 0, 0, 1, 0, 0, 4, 4, 128, 2, False),
    (8, 8, 1, 0, 0, 1, 0, 0, 4, 4, 128, 2, True),
]


def oracle(fixture):
    left, top, a, b, c, d, sx, sy, width, height, alpha, draws, additive = fixture
    determinant = a * d - b * c
    rgba = bytearray(256 * 256 * 4)
    for y in range(256):
        for x in range(256):
            px, py = x + .5 - left, y + .5 - top
            u = (px * d - py * c) / determinant
            v = (py * a - px * b) / determinant
            if not (0 <= u < width and 0 <= v < height):
                continue
            # Linear sampling occurs between texel centers. Clamp the texture
            # boundary, not the requested source rectangle.
            tx = max(0, min(3, sx + u - .5))
            ty = max(0, min(3, sy + v - .5))
            source = [math.floor(channel + .5) for channel in
                      (tx * 40, ty * 40, (tx + ty) * 20)] + [alpha]
            destination = [0, 0, 0, 0]
            for _ in range(draws):
                destination = [min(255, (s * alpha + old *
                    (255 if additive else 255 - alpha) + 127) // 255)
                    for s, old in zip(source, destination)]
            offset = (y * 256 + x) * 4
            rgba[offset:offset + 4] = bytes(destination)
    return rgba


def main():
    root = Path(sys.argv[1])
    allocation_results = []
    scene_results=[]
    allocation_hashes = []
    requests = [(128,128),(76,128),(128,54),(76,54),
                (8,128),(128,28),(8,28),(64,512)]
    for architecture in ("x86", "x64"):
        for repeat in (0, 1):
            path = root / architecture / f"repeat-{repeat}" / "allocation.json"
            raw = path.read_bytes()
            allocation_hashes.append(hashlib.sha256(raw).hexdigest())
            allocation = json.loads(raw)
            scene=json.loads((path.parent / "device-scene.json").read_text(encoding="utf-8"))
            if scene!={"begins":1,"ends":1,"active":0,"nesting":0,"ended":1}:
                raise ValueError("Owned native-shaped device nesting failed")
            scene_results.append(dict(architecture=architecture,repeat=repeat,**scene))
            if len(allocation["requests"]) != len(requests):
                raise ValueError("Bounded allocation request count differs")
            caps = allocation["textureCaps"]
            aspect = 1 if caps & 0x20 else allocation["maxAspectRatio"]
            for index, (record, (width, height)) in enumerate(zip(allocation["requests"], requests)):
                if (record["requestedWidth"],record["requestedHeight"]) != (width,height):
                    raise ValueError("Bounded allocation provenance differs")
                width, height = min(width, allocation["maxWidth"]), min(height, allocation["maxHeight"])
                if aspect:
                    width = min(width, aspect*height)
                    height = min(height, aspect*width)
                if caps & 2 and not caps & 0x100:
                    width, height = 1 << (width-1).bit_length(), 1 << (height-1).bit_length()
                if (record["actualWidth"],record["actualHeight"],record["format"],record["usage"],record["pool"]) != (
                        width,height,21,1 if index==7 else 0,0 if index==7 else 1):
                    raise ValueError("Actual bounded allocation metadata differs")
            allocation_results.append(dict(architecture=architecture,repeat=repeat,
                requests=len(requests),texture_caps=caps,status="PASS"))
    if len(set(allocation_hashes)) != 1:
        raise ValueError("Bounded allocation metadata differs across architecture/repeat")
    results = []
    for index, fixture in enumerate(FIXTURES):
        expected = oracle(fixture)
        hashes = []
        for architecture in ("x86", "x64"):
            for repeat in (0, 1):
                path = root / architecture / f"repeat-{repeat}" / f"quad-{index}.rgba"
                actual = path.read_bytes()
                if len(actual) != len(expected):
                    raise ValueError(f"Wrong buffer size: {path}")
                differences = [i for i, pair in enumerate(zip(actual, expected))
                               if pair[0] != pair[1]]
                hashes.append(hashlib.sha256(actual).hexdigest().upper())
                results.append(dict(fixture=index, architecture=architecture,
                    repeat=repeat, different_channels=len(differences),
                    first_mismatch=None if not differences else dict(
                        x=(differences[0] // 4) % 256, y= differences[0] // 1024,
                        channel=differences[0] % 4, actual=actual[differences[0]],
                        expected=expected[differences[0]])))
        if len(set(hashes)) != 1:
            raise ValueError(f"Architecture/repeat pixels differ: fixture {index}")
    status = "PASS" if all(r["different_channels"] == 0 for r in results) else "FAIL"
    pipeline_results = []
    for index in range(13):
        hashes = []
        for architecture in ("x86", "x64"):
            for repeat in (0, 1):
                directory = root / architecture / f"repeat-{repeat}"
                flattened = (directory / f"quad-{index}.rgba").read_bytes()
                native_shape = (directory / f"native-shape-{index}.rgba").read_bytes()
                differences = sum(a != b for a, b in zip(flattened, native_shape))
                if len(flattened) != len(native_shape):
                    raise ValueError("Pipeline buffer lengths differ")
                pipeline_results.append(dict(fixture=index, architecture=architecture,
                    repeat=repeat, different_channels=differences))
                hashes.append(hashlib.sha256(native_shape).hexdigest())
        if len(set(hashes)) != 1:
            raise ValueError(f"Native-shaped pipeline not repeatable: fixture {index}")
    if any(r["different_channels"] != 0 for r in pipeline_results):
        status = "FAIL"
    divided_expected = bytearray(256*256*4)
    for y in range(8, 16):
        for x in range(8, 16):
            u, v = (x+.5-8)/2, (y+.5-8)/2
            tile_x, tile_y = int(u)//2, int(v)//2
            tx = tile_x*2 + max(0, min(1, u-tile_x*2-.5))
            ty = tile_y*2 + max(0, min(1, v-tile_y*2-.5))
            offset = (y*256+x)*4
            divided_expected[offset:offset+4] = bytes([math.floor(c+.5) for c in
                (tx*40, ty*40, (tx+ty)*20)] + [255])
    divided_results = []
    for architecture in ("x86", "x64"):
        for repeat in (0, 1):
            directory = root / architecture / f"repeat-{repeat}"
            actual = (directory / "divided.rgba").read_bytes()
            whole = (directory / "quad-3.rgba").read_bytes()
            if len(actual) != len(divided_expected):
                raise ValueError("Wrong divided buffer size")
            errors = sum(a != b for a, b in zip(actual, divided_expected))
            whole_errors = sum(a != b for a, b in zip(actual, whole))
            divided_results.append(dict(architecture=architecture, repeat=repeat,
                different_channels=errors, whole_atlas_different_channels=whole_errors))
            if errors or not whole_errors:
                status = "FAIL"
    incremental_results=[]
    incremental_hashes={name:[] for name in ("single","split","split-empty","split-cleared")}
    for architecture in ("x86","x64"):
        for repeat in (0,1):
            directory=root / architecture / f"repeat-{repeat}"
            scenes=json.loads((directory / "incremental-scenes.json").read_text(encoding="utf-8"))
            expected=[dict(variant=i,begins=n,ends=n,active=0,nesting=0) for i,n in enumerate((1,2,3,2))]
            if scenes!=expected:
                raise ValueError("Incremental physical scene boundaries differ")
            buffers={name:(directory / f"incremental-{name}.rgba").read_bytes() for name in incremental_hashes}
            if any(len(buffer)!=256*256*4 for buffer in buffers.values()):
                raise ValueError("Incremental target buffer size differs")
            for name,buffer in buffers.items():
                incremental_hashes[name].append(hashlib.sha256(buffer).hexdigest())
            split_errors=sum(a!=b for a,b in zip(buffers["single"],buffers["split"]))
            empty_errors=sum(a!=b for a,b in zip(buffers["split"],buffers["split-empty"]))
            clear_errors=sum(a!=b for a,b in zip(buffers["split"],buffers["split-cleared"]))
            untouched=buffers["split"][:4]==bytes((35,25,71,255))
            if split_errors or empty_errors or not clear_errors or not untouched:
                status="FAIL"
            incremental_results.append(dict(architecture=architecture,repeat=repeat,
                split_different_channels=split_errors,empty_different_channels=empty_errors,
                wrong_clear_different_channels=clear_errors,untouched_background_retained=untouched))
    if any(len(set(hashes))!=1 for hashes in incremental_hashes.values()):
        status="FAIL"
    range_results=[]
    packet_manifest=root / "range-replay.json"
    if packet_manifest.exists():
        packet=json.loads(packet_manifest.read_text(encoding="utf-8"))
        frame_count=packet["frames"]
        for frame in range(frame_count):
            hashes=[]
            for architecture in ("x86","x64"):
                for repeat in (0,1):
                    directory=root / architecture / f"repeat-{repeat}"
                    replay=json.loads((directory / "range-replay.json").read_text(encoding="utf-8"))
                    if replay["frames"]!=frame_count:
                        raise ValueError("Actual range replay count differs")
                    flat=(directory / f"range-flat-{frame}.rgba").read_bytes()
                    native=(directory / f"range-native-{frame}.rgba").read_bytes()
                    if len(flat)!=replay["width"]*replay["height"]*4 or len(flat)!=len(native):
                        raise ValueError("Actual range replay buffer bounds differ")
                    differences=sum(a!=b for a,b in zip(flat,native))
                    hashes.append(hashlib.sha256(native).hexdigest())
                    range_results.append(dict(frame=frame,architecture=architecture,repeat=repeat,
                        pixels=len(native)//4,different_channels=differences))
                    if differences:
                        status="FAIL"
            if len(set(hashes))!=1:
                status="FAIL"
                range_results.append(dict(frame=frame,error="Native-shaped range differs across architecture/repeat"))
    report = dict(status=status, scope="Owned static affine/linear/clamp/A8 samples; actual range inputs when supplied; not native scene parity",
                  fixtures=len(FIXTURES), pixels=len(results) * 256 * 256, results=results,
                  pipeline_fixtures=13, pipeline_pixels=len(pipeline_results)*256*256,
                  pipeline_results=pipeline_results, divided_results=divided_results,
                  allocation_results=allocation_results,range_results=range_results,scene_results=scene_results,
                  incremental_results=incremental_results)
    (root / "quad-comparison.json").write_text(json.dumps(report, indent=2), encoding="utf-8")
    print(f"{status}: {len(FIXTURES)} synthetic target quads, {report['pixels']} exact pixel comparisons")
    return 0 if status == "PASS" else 1


if __name__ == "__main__":
    sys.exit(main())
