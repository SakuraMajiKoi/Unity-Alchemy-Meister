"""Compose pinned numeric fragments with newly owned allocation callbacks.

No original execution or payload publication. Frozen sources remain unchanged.
"""
from pathlib import Path
import argparse, hashlib, json, subprocess, sys

r = Path.cwd().resolve()
a = r / 'Tools/Artifacts/CombatC3Animated'
p = argparse.ArgumentParser()
p.add_argument('--output-directory', required=True)
out = (r / p.parse_args().output_directory).resolve()
assert out.is_relative_to(r / 'Tools/Artifacts') and not out.exists()

def verify(ref):
    assert hashlib.sha256((r / ref['path']).read_bytes()).hexdigest().upper() == ref['sha256'].upper()

for name in ('NativeSetupHeader460Acceptance.json', 'NativeDecoderClear462Acceptance.json',
             'NativeMdctCoefficients398Acceptance.json', 'NativeWindowCoefficients396Acceptance.json'):
    m = json.loads((a / name).read_text(encoding='utf-8-sig'))
    assert m['status'].startswith('PASS_')
    for key in ('sources', 'static', 'reports', 'regressions', 'dependencies'):
        for ref in m.get(key, []): verify(ref)

subprocess.run([sys.executable, str(r / 'Tools/Automation/Generate-NativeDecoderClear462Headers.py'),
                '--output-directory', str(out)], check=True)
subprocess.run([sys.executable, str(r / 'Tools/Automation/Generate-NativeMdct398Headers.py'),
                '--output-directory', str(out)], check=True)
# Window generator creates its own differently named trig helper.
subprocess.run([sys.executable, str(r / 'Tools/Automation/Generate-NativeWindow396Headers.py'),
                '--output-directory', str(out)], check=True)
subprocess.run([sys.executable, str(r / 'Tools/Automation/Generate-NativeTrig393Header.py'),
                '--output', str(out / 'trig_audit393.h')], check=True)

def prefix(name):
    return (r / 'Tools/Native/CodecOverlapOracle' / name).read_text(encoding='utf-8').split('int wmain(', 1)[0]

(out / 'header460_helpers.h').write_text(prefix('codec_setup_header_oracle460.cpp'), encoding='utf-8')
s = prefix('codec_decoder_clear_oracle462.cpp')
s = s[s.index('static_assert(sizeof(mdct_lookup)'):s.index('static void word462')]
(out / 'clear462_helpers.h').write_text(s, encoding='utf-8')
# Share utility declarations globally; never include standard headers inside namespaces.
s = prefix('codec_trig_oracle.cpp')
s = s[s.index('static constexpr unsigned CosEntry'):s.index('template<class Action>')]
# Retain the ST0 wrapper separately; omit fixture-only trig_context.
s += 'static double original_trig' + prefix('codec_trig_oracle.cpp').split('static double original_trig', 1)[1]
(out / 'trig463_helpers.h').write_text(s, encoding='utf-8')

def replace_body(s, signature, body):
    start = s.index(signature)
    left = s.index('{', start)
    depth = 1
    right = left + 1
    while depth:
        if s[right] == '{': depth += 1
        if s[right] == '}': depth -= 1
        right += 1
    return s[:left] + '{' + body + '}' + s[right:]

s = prefix('codec_mdct_coefficients.cpp')
s = s[s.index('struct MdctConstructionCode;'):]
s = replace_body(s, 'static void* __cdecl owned_malloc', '''
    if(activeN!=256&&activeN!=2048)callback_failure("supported n");
    size_t expected=allocationCalls==0?(size_t)activeN:(size_t)activeN*5;
    if(allocationCalls>=2||bytes!=expected)callback_failure("allocation order/size");
    auto p=allocate463(false,bytes,1); allocationCalls++;
    if(allocationCalls==1)activeBitrev=(int*)p;else activeCoefficients=(float*)p;
    return p;
''')
(out / 'mdct463_helpers.h').write_text(s, encoding='utf-8')
s = prefix('codec_window_coefficients.cpp')
s = s[s.index('using WindowBuilder'):]
s = replace_body(s, 'static void* __cdecl owned_calloc', '''
    if(count!=(size_t)activeLeft||width!=sizeof(float)||allocationCalls!=0)
        callback_failure("bounded dynamic calloc contract");
    allocationCalls++; activeWindow=(float*)allocate463(true,count,width);return activeWindow;
''')
s = replace_body(s, 'static void __cdecl owned_free', '''
    if(pointer!=activeWindow||allocationCalls!=1||freeCalls!=0)callback_failure("dynamic window retirement");
    freeCalls++;free460(pointer);
''')
(out / 'window463_helpers.h').write_text(s, encoding='utf-8')
print('PASS pinned parsed setup, dynamic transform/window callbacks and native retirement metadata; no execution')
