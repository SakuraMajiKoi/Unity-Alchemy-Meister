"""Compare explicit context tuples; same-context/rewind/native and mixed managed pins."""
from pathlib import Path
r=Path.cwd();s=(r/'Tools/Automation/Test-NativeOggDecode472Qualified.ps1').read_text(encoding='utf-8-sig')
s=s.replace('Test-NativeOggDecode472Qualified','Test-NativeOggContexts473').replace('PASS_SCOPED_NATIVE_OGG_DECODE_ORACLE','PASS_SCOPED_NATIVE_OGG_CONTEXT_MATRIX_ORACLE')
s=s.replace('$result.cases -ne 16-or$result.streams -ne 32-or$result.audioPackets -ne 2160-or$result.frames -ne 336896-or$result.preflights -ne 4224-or$result.integerBytes -ne 1198080-or$result.decodedBooks -ne 1344', '$result.cases -ne 32-or$result.streams -ne 64-or$result.audioPackets -ne 4320-or$result.frames -ne 673792-or$result.preflights -ne 8448-or$result.integerBytes -ne 2396160-or$result.decodedBooks -ne 2688')
s=s.replace("'NativeGenuineInteger468Acceptance.json','NativeGenuineStream467Acceptance.json'", "'NativeGenuineInteger468Acceptance.json','NativeGenuineStream467Acceptance.json','ManagedOgg384Acceptance.json'")
start=s.index('    if($result.integerHashes.Count');end=s.index('    [IO.File]::WriteAllText((Join-Path $output "repeat-$repeat.json")',start)
check='''    if($result.integerHashes.Count -ne 64-or$result.pcmHashes.Count -ne 64){throw 'Incomplete context hash list'}
    $managed=Get-Content -LiteralPath 'Tools/Artifacts/CombatC3Animated/ManagedOgg384Final/repeat-0/candidate-signal384-tests.json' -Raw|ConvertFrom-Json
    #473 fixture/initial/decode/flag/pass; rewind epoch always rebuilds at decode.
    for($i=0;$i -lt 64;$i++){
        $fixtureIndex=[int][Math]::Floor($i/16);$local=$i%16;$initialIndex=[int][Math]::Floor($local/8);$decodeIndex=([int][Math]::Floor($local/4))%2;$flagIndex=([int][Math]::Floor($local/2))%2;$pass=$local%2
        if($initialIndex -eq $decodeIndex-or$pass -eq 1){
            $integerIndex=$fixtureIndex*4+$flagIndex*2+$decodeIndex;$floatIndex=$fixtureIndex*2+$decodeIndex
            if($result.integerHashes[$i] -ne $priorInteger.integerHashes[$integerIndex]-or$result.pcmHashes[$i] -ne $priorFloat.pcmHashes[$floatIndex]){throw 'Same-context or actual worker-rewind epoch changed native baseline'}
        }elseif($fixtureIndex -lt 2){
            $initialBits=if($initialIndex -eq 0){24}else{53};$decodeBits=if($decodeIndex -eq 0){24}else{53}
            $row=@($managed.rows|Where-Object initial -eq $initialBits);$expected=@($row[0].passes|Where-Object bits -eq $decodeBits)
            if($expected.Count -ne 1-or$result.integerHashes[$i] -ne $expected[0].sha256){throw 'Actual mixed-context native owner differs from managed public candidate'}
        }else{
            if($result.integerHashes[$i] -ne $priorInteger.integerHashes[$fixtureIndex*4]-or$result.pcmHashes[$i] -ne $priorFloat.pcmHashes[$fixtureIndex*2]){throw 'Mixed-context silence changed literal zero PCM'}
        }
    }
'''
s=s[:start]+check+s[end:]
p=r/'Tools/Automation/Test-NativeOggContexts473.ps1';assert not p.exists();p.write_text(s,encoding='utf-8')
print('PASS context tuple-qualified same-binary runner prepared')
