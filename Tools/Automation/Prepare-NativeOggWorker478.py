"""Join frozen genuine native owner477 with audited native worker476."""
from pathlib import Path
import hashlib,json
r=Path.cwd();a=r/'Tools/Artifacts/CombatC3Animated'
for name in ['NativeOggCpu477Acceptance.json','NativeAudioContexts476Acceptance.json']:
 m=json.loads((a/name).read_text(encoding='utf-8-sig'))
 for key in ['sources','static','reports','regressions','dependencies']:
  for q in m.get(key,[]):assert hashlib.sha256((r/q['path']).read_bytes()).hexdigest().upper()==q['sha256'].upper(),q['path']
s=(r/'Tools/Native/CodecOverlapOracle/codec_ogg_cpu_oracle477.cpp').read_text(encoding='utf-8')
needle='int wmain(';assert s.count(needle)==1;s=s.replace(needle,'#include "native_worker478.h"\n'+needle)
s=s.replace('for(int initialBits:{24,53})for(int decodeBits:{24,53})for(int rawFlag:{0,1})','for(int initialBits:{24,53})for(int rawFlag:{0,1})')
needle='        for(int pass=0;pass<2;pass++){Profile436 initializationProfile(pass?decodeBits:initialBits);';assert s.count(needle)==1
s=s.replace(needle,'        NativeWorker478 worker478(argv[1]);\n        for(int pass=0;pass<2;pass++){auto epoch478=[&](){')
needle='            Profile436 decodingProfile(decodeBits);mirror472=';assert s.count(needle)==1
s=s.replace(needle,'            auto decode478=[&](){struct{unsigned short cw;}decodingProfile{cw436()};require((decodingProfile.cw&0x300)==0x200,"actual worker decode53 context");mirror472=')
needle='publicState.clear();streams++;\n        }';assert s.count(needle)==1
s=s.replace(needle,'streams++;\n            };if(pass==0)worker478.dispatch(0,decode478);else decode478();publicState.clear();\n        };if(pass==0)epoch478();else worker478.dispatch(1,epoch478);\n        }')
s=s.replace('cases==32&&streams==64&&books==2688&&packets==4320&&frames==673792&&preflights==8448&&integerBytes==2396160','cases==16&&streams==32&&books==1344&&packets==2160&&frames==336896&&preflights==4224&&integerBytes==1198080')
s=s.replace('PASS_SCOPED_NATIVE_OGG_CPU_CONTEXT_ORACLE','PASS_SCOPED_NATIVE_OGG_REAL_WORKER_ORACLE').replace('on owned384 fixtures initial24,53/decode24,53 and conversion flags0,1; second epoch reconstructs at decode precision as an explicit worker-rewind fixture, not observed live worker context.','on owned384 fixtures main initialization24,53 and conversion flags0,1; actual native event worker observes unforced53 decoding and second-epoch rewind reconstructs on that same actual worker53. Whole-stream task boundary replaces refill,not physical Sound cadence/bootstrap.')
p=r/'Tools/Native/CodecOverlapOracle/codec_ogg_worker_oracle478.cpp';assert not p.exists();p.write_text(s,encoding='utf-8')
s=(r/'Tools/Automation/Build-NativeOggCpu477.ps1').read_text(encoding='utf-8-sig').replace('Build-NativeOggCpu477','Build-NativeOggWorker478').replace('codec_ogg_cpu_oracle477.cpp','codec_ogg_worker_oracle478.cpp').replace('codec_ogg_cpu477.exe','codec_ogg_worker478.exe')
needle='$sourcePins=$files|';assert s.count(needle)==1;s=s.replace(needle,"Copy-Item -LiteralPath (Join-Path $combat 'NativeAudioContexts476HresultCompared/x86/audit476.h') -Destination (Join-Path $folder 'worker_audit478.h')\n$files+=@('Tools/Automation/Prepare-NativeOggWorker478.py','Tools/Native/CodecOverlapOracle/native_worker478.h','Tools/Native/CodecOverlapOracle/codec_ogg_cpu_oracle477.cpp','Tools/Artifacts/CombatC3Animated/NativeAudioContexts476Acceptance.json','Tools/Artifacts/CombatC3Animated/NativeOggCpu477Acceptance.json','Tools/Artifacts/CombatC3Animated/NativeAudioContexts476HresultCompared/x86/audit476.h')\n"+needle)
# Header must be present BEFORE compilation, not merely before identity writing.
line="Copy-Item -LiteralPath (Join-Path $combat 'NativeAudioContexts476HresultCompared/x86/audit476.h') -Destination (Join-Path $folder 'worker_audit478.h')\n";s=s.replace(line,'');marker='$driver=';assert s.count(marker)==1;s=s.replace(marker,line+marker)
needle='$include=';assert s.count(needle)==1;s=s.replace(needle,"$workerInclude='/I\"'+(Join-Path $root 'Tools/Native/CodecOverlapOracle')+'\" '\n"+needle);s=s.replace("$include='/I", "$include=$workerInclude+'/I",1)
p=r/'Tools/Automation/Build-NativeOggWorker478.ps1';assert not p.exists();p.write_text(s,encoding='utf-8')
s=(r/'Tools/Automation/Test-NativeOggCpu477.ps1').read_text(encoding='utf-8-sig').replace('Test-NativeOggCpu477','Test-NativeOggWorker478').replace('PASS_SCOPED_NATIVE_OGG_CPU_CONTEXT_ORACLE','PASS_SCOPED_NATIVE_OGG_REAL_WORKER_ORACLE')
s=s.replace('$result.cases -ne 32-or$result.streams -ne 64-or$result.audioPackets -ne 4320-or$result.frames -ne 673792-or$result.preflights -ne 8448-or$result.integerBytes -ne 2396160-or$result.decodedBooks -ne 2688','$result.cases -ne 16-or$result.streams -ne 32-or$result.audioPackets -ne 2160-or$result.frames -ne 336896-or$result.preflights -ne 4224-or$result.integerBytes -ne 1198080-or$result.decodedBooks -ne 1344')
start=s.index('    if($result.integerHashes.Count');end=s.index('    [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.json")',start)
s=s[:start]+'''    if($result.integerHashes.Count -ne 32-or$result.pcmHashes.Count -ne 32){throw 'Incomplete actual worker stream hashes'}
    $baseline=Get-Content 'Tools/Artifacts/CombatC3Animated/NativeOggCpu477Compared/repeat-0.json' -Raw|ConvertFrom-Json
    for($i=0;$i -lt 32;$i++){
        #478 fixture/initial/flag/epoch;477 fixture/initial/decode/flag/epoch. Real worker decode is53.
        $f=[int][Math]::Floor($i/8);$local=$i%8;$initial=[int][Math]::Floor($local/4);$flag=([int][Math]::Floor($local/2))%2;$epoch=$local%2;$j=$f*16+$initial*8+4+$flag*2+$epoch
        if($result.pcmHashes[$i] -ne $baseline.pcmHashes[$j]-or$result.integerHashes[$i] -ne $baseline.integerHashes[$j]){throw 'Actual native worker decode or rewind changed proven native float/S16 state'}
    }
'''+s[end:]
needle='$baselinePins=@(';assert s.count(needle)==1;s=s.replace(needle,"$baselinePins=@(@{path='Tools/Artifacts/CombatC3Animated/NativeOggCpu477Compared/repeat-0.json';sha256=(Get-FileHash 'Tools/Artifacts/CombatC3Animated/NativeOggCpu477Compared/repeat-0.json').Hash},",1)
p=r/'Tools/Automation/Test-NativeOggWorker478.ps1';assert not p.exists();p.write_text(s,encoding='utf-8')
print('PASS actual native worker/genuine decode/worker-rewind source prepared; no execution')
