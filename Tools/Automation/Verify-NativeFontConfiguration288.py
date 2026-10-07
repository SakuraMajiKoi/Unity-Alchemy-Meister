"""Verify scoped native settings evidence. Read PE bytes only; never load native code/settings."""
from pathlib import Path
import hashlib, json, re, struct

root = Path.cwd()
base = root / 'Tools/Artifacts/CombatC3Animated'
exe = root / 'Original Translated Game/age.exe'
binary = exe.read_bytes()
assert hashlib.sha256(binary).hexdigest().upper() == '977923A70F4170A5BB5847CEF2A1F05EF1E79B45699C1204AF29243BE6EE84F4'
pe = struct.unpack_from('<I', binary, 60)[0]
sections = pe + 24 + struct.unpack_from('<H', binary, pe + 20)[0]

def metadata(va):
    for n in range(struct.unpack_from('<H', binary, pe + 6)[0]):
        vs, rva, size, raw = struct.unpack_from('<4I', binary, sections + n * 40 + 8)
        if rva <= va - 0x400000 < rva + min(vs, size):
            offset = raw + va - 0x400000 - rva
            value = binary[offset:offset + 128]
            assert b'\0' in value
            return value.split(b'\0', 1)[0]
    raise ValueError('Unmapped known metadata')

keys = {0x5764f0: b'set:EnableAntiFont', 0x5764dc: b'message:UseAntiFont',
        0x5764c4: b'message:AntiFontLevel', 0x575bd0: b'set:UseProportionalFont',
        0x575be8: b'message:Font', 0x575434: b'set:BlankExtentMode'}
for address, expected in keys.items():
    assert metadata(address) == expected
assert metadata(0x57d0d4).hex().upper() == '826C827220835383568362834E'
ctor_path = base / 'NativeFont288SettingsDefaults/function-00471270.txt'
ctor = ctor_path.read_text(encoding='utf-8').split('DECOMPILATION', 1)[1]
defaults = {}
for name, value, address in [('set_EnableAntiFont', 0, '005764f0'),
                             ('message_UseAntiFont', 1, '005764dc'),
                             ('message_AntiFontLevel', 0, '005764c4'),
                             ('set_UseProportionalFont', 0, '00575bd0'),
                             ('set_BlankExtentMode', 0, '00575434')]:
    assert re.search(r'local_11c\[1\] = ' + str(value) + r';\s+FUN_0042dd80\(s_' + name + '_' + address, ctor)
    defaults[name] = value
assert 'FUN_0040aa90(&DAT_0057d0d4,0xd);' in ctor
main_path = base / 'NativeFont288ConfigurationEvidence/function-00415A20.txt'
main = main_path.read_text(encoding='utf-8')
assert '00415c07  MOV dword ptr [EDI + 0x49ebc],EAX' in main
assert 0x49ebc - 0x14938 == 0x35584 and 0x45cf4 - 0x14938 == 0x313bc
assert main.index('00415bf4') < main.index('00415c07') < main.index('00415c79')
toggle_path = base / 'NativeFont288SettingsLoad/function-00465500.txt'
toggle = toggle_path.read_text(encoding='utf-8')
assert 'SETNZ DL' in toggle and toggle.index('00465527') < toggle.index('00465530')
reset_path = base / 'NativeFont288ConfigurationEvidence/function-00413DC0.txt'
reset = reset_path.read_text(encoding='utf-8')
assert reset.index('00413dd7') < reset.index('00413df1') < reset.index('00413e21') < reset.index('00413e3e')
scale_path = base / 'NativeFont288ResetScale/function-00458F20.txt'
scale = scale_path.read_text(encoding='utf-8')
assert 'FUN_00452320();' in scale and 'FUN_0044efe0();' in scale
adv_path = base / 'NativeFont288SettingsLoad/function-004596F0.txt'
adv = adv_path.read_text(encoding='utf-8')
assert 'FUN_00458f20(local_210,local_214);' in adv and 'local_1d8 = 1;' in adv
assert 'if (9 < local_1d8)' in adv and '*(undefined4 *)(param_1 + 0x35598) = 0;' in adv
paths = [exe, ctor_path, main_path, toggle_path, reset_path, scale_path, adv_path]
report = dict(status='PASS', scope='Read-only native metadata/default/alias/caller-order verification; no startup execution, runtime or gameplay acceptance',
              constructorDefaults=defaults, defaultFontCp932Hex=metadata(0x57d0d4).hex().upper(),
              mainFontBase='0x14938', antiLevelMainOffset='0x49EBC', antiLevelFontOffset='0x35584',
              warnings=['Constructor defaults precede game settings and persisted overrides.',
                        'Live toggle persists boolean but compares/stores raw integer.',
                        'Changed toggle also rebuilds ADV slots and reapplies source scale; cache reset alone is incomplete.',
                        'Level-only changes have no demonstrated cache reset.'],
              sources=[dict(path=str(p.relative_to(root)), sha256=hashlib.sha256(p.read_bytes()).hexdigest().upper()) for p in paths])
(base / 'NativeFontConfiguration288Evidence.json').write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
print('PASS: known font settings/defaults, main/font alias and reset/ADV call order; read-only evidence.')
