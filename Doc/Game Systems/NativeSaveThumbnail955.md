# Save slot picture `SAVEnn.STH` (session 955)

Scope: file format, the authored producer in `SAVE.BIN`, the shrink arithmetic and the port's producer. Not C3, Unity or shipping acceptance. All genuine pictures were handled as opaque bytes: only hashes, sizes and equality counts were recorded, and none was viewed.

## Format (proved)

All 331 genuine files (179 in `NativeImport710/InputsA`, 152 in `Original Save Games`, 128 distinct) have 248886 bytes and one identical 54-byte header:

| Offset | Value |
|---|---|
| 0 | `BM`; file size field 248872 (real size minus 14); reserved 0; pixel offset 54 |
| 14 | BITMAPINFOHEADER 40; 384 x 216; 1 plane; 24 bits; compression 0; image size, resolution and colour counts 0 |
| 54 | 82944 pixels, B G R, bottom row first, 1152 bytes per row, no padding, no trailer |

Decoding and re-encoding reproduces every file byte for byte. OpenMaid and Darkshade describe the same layout; they were leads only.

## Producer in SAVE (proved from numeric disassembly)

`SAVE.BIN` SHA-256 `95c355ac9038558629ea6d3947c956c88166a488f7742c6f83d6f009e3cf0a06`. The picture is made after the slot is confirmed, not when the menu opens.

| Offset | Command | Effect |
|---|---|---|
| 1FFC (called at 2D6C) | 1F7, 1FA | removes the menu's own records (70000, 3000 of them) and sources 192..205 |
| 2DFC / 2E08 | calls | mode 6 only: redraws the Workshop command and level panels |
| 2E28..2E7C | 20D, 20E, 20C | clears surface 2 (1024 x 576) and renders the remaining scene into it |
| 2EF0 | create | surface 195, 384 x 216 |
| **2F14** | **32** | shrinks all of surface 2 into surface 195 |
| 2F68 | 1FA | releases surface 2 |
| 2F74..3364 | conditional | if record 52010 shows a catalogue picture listed in table `G[FEC76]` with a nonzero second column, an authored replacement is drawn on surface 195 |
| 33F0 | 19E | writes the slot's DAT |
| 34C0 | 1AE | only if 19E returned 0: writes surface 195 to `SAVEnn.STH` |

So the picture shows the game without the menu.

1AE handler `00428E80` (export SHA-256 `bf612dc29559ce892510e7a32a2d6858956eb62d11376a42feef0165af1154bc`): status 1 if the file cannot be opened, otherwise 0 or 2 from the pixel writer.

## Shrink arithmetic (proved for this one size, by output)

Area-weighted average in single precision. Every operation is rounded to float32:

    start = (float)(n*src)/dst      end = (float)((n+1)*src)/dst
    w     = wx*wy                   sum += p*w      total += w     (rows outside, columns inside, forward)
    value = trunc(sum/total + 0.5f)

Method: the port's first frame of a restored save against the genuine picture of the same save, counts only. In slots 2, 11, 16 and 106 all channel values away from an exact half agree. Exact halves separate the possible evaluation orders: of 7776 tried, this order (in two equivalent spellings) reproduces 17510 of 17510; the next best gives 17474. Plain round-half-up and half-to-even fail. With it, all four genuine files are reproduced whole.

The order was found on those four saves, so eight others check it. None of them is equal as a whole file, but almost no pixel is off by one, which is what a wrong rounding rule would cause:

| Slots | Equal pixels of 82944 | Off by exactly one |
|---|---|---|
| 1, 63, 74, 145 | 82589, 82594, 82454, 82519 | 0, 1, 0, 1 |
| 32 | 82896 | 2 |
| 3 | 79464 | 29 |
| 200, 201 | 80057, 80057 | 12, 12 |

The larger differences have another cause, which is unknown. The comparison uses the first frame after loading, not the moment of saving, so moving parts are a possible explanation (inferred, not checked). The test mode requires at least one whole file per group; the groups 74+145 and 200+201 therefore fail it, and that criterion was kept.

This proves the observable result for 1024 x 576 to 384 x 216, not the native code or other sizes.

## Missing listings

No admitted export or historical listing contains:

- `004801C0`: the STH pixel writer used in the normal DrawMode;
- `004351F0`: the writer for DrawMode 0;
- `00483410`: the scaler called by opcode 32 (`0041BBC0`).

Unknown without them: error paths, what a partly failed write leaves behind, DrawMode 0, enlarging or mixed scaling.

## Port

- `Sys4NativeSaveThumbnail955`: pure `Encode`, `Decode`, `Shrink`, `BlackFile`.
- `Sys4NativeSaveThumbnailCapture955`: `Attach(session, userPresentation)` before the save; one copy of surface 2 at 2F14; `TakeAtSave()` at the held 19E; `Snapshot.EncodeFile()` on any thread. No file access, caller or gate change.
- Guard: an active or ever-used opaque guard, a story guard or suppressed records give a black picture for every caller, without reading the surface. An agent session also needs an installed story refusal (946), otherwise black. The guard is decided again at 19E.
- Refused by name: the replacement picture at 2F74..3364. The port also does not write surface 195 itself.
- There is no CPU-side image to reuse: the last presented frame contains the menu, and surface 2 exists only as a render target. The copy is therefore one synchronous read, of the same size as the presenter's read for each frame.

Cost, headless: scene copy 3.4 to 7.7 ms in three runs without other probes at the start; 18.4 ms once while another probe was running. Nearly all of it is the locked conversion loop. Shrink 2.4 to 5.4 ms and encode below 0.5 ms (medians) can run on the writer's thread.

Patch, tests and state: `Tools/Artifacts/Save955/`.
