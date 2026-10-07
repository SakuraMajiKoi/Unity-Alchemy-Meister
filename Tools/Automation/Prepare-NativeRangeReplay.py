"""Pack reviewed retained source and actual immutable draw inputs for owned D3D9 research."""
import hashlib
import json
from pathlib import Path
import struct
import sys


def main():
    trace, destination = map(Path, sys.argv[1:])
    manifest = json.loads((trace / "native-range-source-pixels.json").read_text(encoding="utf-8"))
    captured = json.loads((trace / "native-range-presentation-inputs.json").read_text(encoding="utf-8"))
    if manifest["status"] != "RETAINED" or len(manifest["sources"]) != 1 or captured["status"] != "CAPTURED":
        raise ValueError("Requires one reviewed retained source and reached range inputs")
    source = manifest["sources"][0]
    if (source["Id"], source["SourceId"], source["LoadMode"]) != (192, 13366, 1):
        raise ValueError("Unreviewed range source")
    expected_key=0 if source["ColorKey"]<0 else 0xff000000 | (source["ColorKey"] & 0xffffff)
    if source.get("nativeColorKey")!=expected_key:
        raise ValueError("Native249 color-key normalization is missing or incorrect")
    payload = (trace / source["filename"]).read_bytes()
    if hashlib.sha256(payload).hexdigest().upper() != source["pixelsSha256"]:
        raise ValueError("Retained pixel identity changed")
    frames = captured["captures"]
    first = frames[0]
    width, height = source["Width"], source["Height"]
    if len(payload) != width*height*4 or captured["count"] != len(frames):
        raise ValueError("Retained source/count bounds differ")
    packet = bytearray(struct.pack("<7I", 0x3152544B, width, height,
        first["divisionSize"], first["Width"], first["Height"], len(frames)))
    packet += payload
    previous_clear_count=0
    for frame in frames:
        clear=frame.get("explicitClear",{})
        if clear.get("script")!="BTL.BIN" or clear.get("offset")!="0x95F0" or clear.get("clearCount",0)<=previous_clear_count:
            raise ValueError("Replay requires observed explicit20E; native222 never clears target")
        previous_clear_count=clear["clearCount"]
        if (frame["target"], frame["TargetKind"], frame["ClearArgb"], frame["divisionSize"],
                frame["Width"], frame["Height"]) != (197, 1, 0, first["divisionSize"], first["Width"], first["Height"]):
            raise ValueError("Unreviewed target/change within replay")
        for observed in frame["sources"]:
            if any(observed[key] != source[key] for key in
                   ("Id", "SourceId", "Width", "Height", "LoadMode", "ColorKey", "Generation")):
                raise ValueError("Captured source differs from retained owner")
        records = frame["records"]
        ids = [r["ObjectId"] for r in records]
        if ids != sorted(set(ids)) or any(not 90000 <= i < 90004 for i in ids):
            raise ValueError("Native signed range order differs")
        packet += struct.pack("<2I", frame["clock"], len(records))
        for record in records:
            if record["TextureId"] != source["Id"] or record["BlendMode"] not in (0, 1):
                raise ValueError("Unreviewed source/blend")
            packet += struct.pack("<5iIi6f", record["ObjectId"], record["X"], record["Y"],
                record["Width"], record["Height"], record["Argb"], record["BlendMode"],
                *(record[k] for k in ("Left", "Top", "m11", "m12", "m21", "m22")))
    destination.write_bytes(packet)
    destination.with_suffix(".json").write_text(json.dumps(dict(status="PACKED", frames=len(frames),
        scope="Actual authored inputs and retained source; surrounding native view/manager ownership unproved",
        source_payload_sha256=source["payloadSha256"], source_pixels_sha256=source["pixelsSha256"],
        packet_sha256=hashlib.sha256(packet).hexdigest().upper()), indent=2), encoding="utf-8")
    print(f"PACKED: {len(frames)} actual range submissions")


if __name__ == "__main__":
    main()
