"""Derive physical Sound source with identifier-only rename; immutable484 inputs."""
from pathlib import Path
import re,json,hashlib
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated';m=json.loads((a/'NativeSoundLifetime484Acceptance.json').read_text())
for key in ['sources','static','reports','regressions','dependencies']:
 for q in m.get(key,[]):assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper(),q['path']
def names(s):return re.sub(r'\b([A-Za-z_]\w*?)484\b',r'\g<1>485',s)
s=names((r/'Tools/Native/CodecOverlapOracle/codec_sound_lifetime484.cpp').read_text()).replace('joined_ring484_driver.h','physical_sound485_driver.h')
# Native notification IID metadata names are supplied by the unchanged484 header.
s=s.replace('GuidRaw485','GuidRaw484').replace('GuidHash485','GuidHash484')
p=r/'Tools/Native/CodecOverlapOracle/codec_physical_sound485.cpp';assert not p.exists();p.write_text(s,encoding='utf-8')
s=names((r/'Tools/Native/CodecOverlapOracle/joined_ring484_driver.h').read_text());s=s[:s.index('struct Worker485;')]
# Exact generated silence is asserted on every positive actual PCM publication.
needle='p.bytes.assign(owner471+0x408,owner471+0x408+length);';assert s.count(needle)==1
s=s.replace(needle,needle+'require(std::all_of(p.bytes.begin(),p.bytes.end(),[](unsigned char x){return x==0;}),"physical fixture publishes only exact generated zero PCM");')
source=(r/'Tools/Native/VorbisCandidateProbe/vorbis_candidate_probe.cpp').read_text();encoder=source[source.index('static void append('):source.index('struct Result')]
encoder=encoder.replace('static void append(', 'static void append485(').replace('append(bytes,page)','append485(bytes,page)').replace('static std::vector<unsigned char> encode()', 'static std::vector<unsigned char> encode485()')
s+='\n#include <vorbis/vorbisenc.h>\nstatic const int FixtureFrames=88200,FixtureRate=44100,FixtureSerial=1001;\n'+encoder+'\n#include "physical_sound485_body.h"\n'
p=r/'Tools/Native/CodecOverlapOracle/physical_sound485_driver.h';assert not p.exists();p.write_text(s,encoding='utf-8')
s=(r/'Tools/Automation/Build-NativeSoundLifetime484.ps1').read_text(encoding='utf-8-sig').replace('Build-NativeSoundLifetime484','Build-NativePhysicalSound485').replace('codec_sound_lifetime484','codec_physical_sound485')
s=s.replace("'Tools/Native/CodecOverlapOracle/joined_ring484_driver.h'","'Tools/Native/CodecOverlapOracle/physical_sound485_driver.h','Tools/Native/CodecOverlapOracle/physical_sound485_body.h','Tools/Automation/Prepare-NativePhysicalSound485.py','Tools/Artifacts/CombatC3Animated/NativeSoundLifetime484Acceptance.json','Tools/Native/VorbisCandidateProbe/vorbis_candidate_probe.cpp'")
s=s.replace('*.obj bcrypt.lib','*.obj bcrypt.lib user32.lib')
p=r/'Tools/Automation/Build-NativePhysicalSound485.ps1';assert not p.exists();p.write_text(s,encoding='utf-8')
print('PASS derived physical native Sound source and owned88200-frame encoder; no execution')
