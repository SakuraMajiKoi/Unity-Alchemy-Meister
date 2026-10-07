import json, pathlib, random, struct, sys

mode, folder = sys.argv[1:]
root = pathlib.Path(folder)
count, packet = 512, 928

if mode == 'prepare':
    root.mkdir(parents=True, exist_ok=True)
    rng = random.Random(257)
    rows = []
    for case in range(count):
        form = (1, 5, 6)[case % 3]
        w, h = 1 + case % 9, 1 + case % 6
        stride = ((w + 31) // 32) * 4 if form == 1 else (w + 3) & ~3
        header = [form, stride, w, h, rng.randrange(-3, 4), rng.randrange(-2, 7), rng.randrange(-7, 21), rng.randrange(-3, 19), case % 4, case % 3, 16 - case % 5, 12 - case % 4, rng.randrange(2**32), 0, 0, 0]
        bitmap = bytearray(96)
        for y in range(h):
            for x in range(w):
                if form == 1:
                    if (case + x + y) % 3: bitmap[y * stride + x // 8] |= 1 << (7 - x % 8)
                else: bitmap[y * stride + x] = (case * 7 + x * 11 + y * 13) % (65 if form == 6 else 17)
        pixels = bytearray(rng.randbytes(768))
        for n in range(192): pixels[n*4+3] = (0, 1, 127, 251, 255)[(case+n) % 5]
        rows.append(struct.pack('<16I', *(x & 0xffffffff for x in header)) + bitmap + pixels)
    (root / 'input.bin').write_bytes(struct.pack('<I', count) + b''.join(rows))
elif mode == 'compare':
    inputs = (root / 'input.bin').read_bytes()
    outputs = [(root / f'repeat-{n}.bin').read_bytes() for n in (0, 1)]
    assert outputs[0] == outputs[1] and len(outputs[0]) == 4 + count * 768
    pixels, legacy_differences = 0, 0
    for case in range(count):
        row = inputs[4 + case*packet:4 + (case+1)*packet]
        h = list(struct.unpack('<16i', row[:64]))
        bitmap, expected = row[64:160], bytearray(row[160:])
        color = h[12] & 0xffffffff
        for gy in range(h[3]):
            for gx in range(h[2]):
                alpha = (((bitmap[gy*h[1]+gx//8] >> (7-gx%8)) & 1) * 255) if h[0] == 1 else bitmap[gy*h[1]+gx] * 255 // (65 if h[0] == 6 else 17)
                x, y = h[6]+h[4]+gx, h[7]-h[5]+gy
                if not alpha or not (h[8] <= x < h[10] and h[9] <= y < h[11]): continue
                at = (y*16+x)*4
                old = bytes(expected[at:at+4])
                expected[at:at+4] = bytes([((old[c]*(255-alpha)+(color >> (8*c) & 255)*alpha)//255) if old[3] and alpha != 255 else (color >> (8*c) & 255) for c in range(3)] + [max(old[3],alpha)])
                if h[0] == 6 and alpha: legacy_differences += 1
        assert outputs[0][4+case*768:4+(case+1)*768] == expected, case
        pixels += 192
    (root / 'comparison.json').write_text(json.dumps({'status':'PASS','cases':count,'pixels':pixels,'gray8AffectedPixels':legacy_differences,'scope':'Owned x86 numeric glyph behavior versus independent Python byte/coverage/geometry oracle; no actual font/GDI/source ownership/video acceptance'})+'\n')
    print(f'PASS: {count} packets/{pixels} pixels, deterministic x86 repeats.')
else:
    raise ValueError(mode)
