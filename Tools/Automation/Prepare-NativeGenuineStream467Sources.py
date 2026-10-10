"""Create new scoped oracle sources without altering frozen proofs."""
from pathlib import Path
r=Path.cwd();d=r/'Tools/Native/CodecOverlapOracle';a=r/'Tools/Automation'
s=(d/'codec_stream_setup_oracle466.cpp').read_text(encoding='utf-8')
s=s.replace('#include "outer465_helpers.h"', '#include "stream_setup466_helpers.h"\n#include "genuine_stream467_bridge.h"')
s=s[s.index('// Construct'):s.index('// Observed')]+s[s.index('int wmain('):]
s=s.replace('size_t cases=0,bytes=0,books=0;', 'size_t cases=0,bytes=0,books=0,audioPackets=0,frames=0,preflights=0;std::vector<std::string>pcmHashes;')
needle='auto tail=retirement464(n);'
insert='''void*stream=owned_genuine_stream_create467(argv[1],n,&p);
        for(size_t i=3;i<packets.size();i++){auto&record=packets[i];OwnedBookBuffer input(record.bytes.size()+128);memset(input.data,0,record.bytes.size()+128);memcpy(input.data,record.bytes.data(),record.bytes.size());input.protect(PAGE_READONLY);auto hash=sha256(input.data,record.bytes.size());auto op=record.metadata;op.packet=input.data;auto before=op;owned_genuine_stream_packet467(stream,&op);require(memcmp(&op,&before,32)==0&&sha256(input.data,record.bytes.size())==hash,"actual stream input immutable");input.guards(0,record.bytes.size()+128);}
        GenuineStreamStats467 stats{};owned_genuine_stream_finish467(stream,&stats);audioPackets+=stats.packets;frames+=stats.frames;preflights+=stats.preflights;bytes+=stats.comparedBytes;pcmHashes.push_back(stats.pcmSha256);require(packets.back().metadata.e_o_s&&p.granulepos==packets.back().metadata.granulepos&&n->granulepos==packets.back().metadata.granulepos,"actual native/public EOS granule identity; emitted count model remains separate");
        '''
s=s.replace(needle,insert+needle)
start=s.index('outer.guards();shared.guards();');end=s.index('return 0;',start)
s=s[:start]+'''outer.guards();shared.guards();clear.guards();header.guards();reset();require(cases==8&&audioPackets==540&&preflights==1056,"complete genuine stream fixture workload");
    printf("{\\"status\\":\\"PASS_SCOPED_NATIVE_GENUINE_STREAM_ORACLE\\",\\"cases\\":%zu,\\"decodedBooks\\":%zu,\\"audioPackets\\":%zu,\\"frames\\":%zu,\\"preflights\\":%zu,\\"comparedBytes\\":%zu,\\"outputSha256\\":\\"%s\\",\\"pcmHashes\\":[",cases,books,audioPackets,frames,preflights,bytes,sha256(transcript.data(),transcript.size()).c_str());
    for(size_t i=0;i<pcmHashes.size();i++)printf("%s\\"%s\\"",i?",":"",pcmHashes[i].c_str());
    printf("],\\"scope\\":\\"Genuine owned384 encoded headers construct actual native shared DSP/book/look/transform/window owners; actual native block init, persistent native packet arena, synthesis/mapping/inverse/overlap/PCM and complete cleanup versus independent public codec at nearest24/53. Full current block/channel PCM, pointer topology and allocation events/lifetimes compared; inaccessible retired and untyped historical scratch bytes excluded. Public Ogg demux is fixture preparation only. No native page/live resource/audio owner, integer output, portable managed integration, persistence, Unity, production or C3 acceptance.\\"}\\n");
    '''+s[end:]
(d/'codec_genuine_stream_oracle467.cpp').write_text(s,encoding='utf-8')
s=(a/'Build-NativeStreamSetup466.ps1').read_text(encoding='utf-8-sig')
s=s.replace('Generate-NativeStreamSetup466Headers.py','Generate-NativeGenuineStream467Headers.py').replace('codec_stream_setup_oracle466.cpp','codec_genuine_stream_oracle467.cpp').replace('Build-NativeStreamSetup466.ps1','Build-NativeGenuineStream467.ps1').replace('codec_stream_graph466.exe','codec_genuine_stream467.exe')
s=s.replace("$include='/I\"'+$folder", "$include='/I\"'+$fixture+'\" /I\"'+(Join-Path $folder 'inverse')+'\" /I\"'+$folder")
s=s.replace(",'codebook','floor1','res0','mapping0'",'')
needle="$binary=Join-Path $folder 'codec_genuine_stream467.exe'"
s=s.replace(needle,'''foreach($name in @('public_book_fixture.c','public_floor_inverse_fixture.c','public_floor_arena_fixture.c','public_residue_inverse_fixture.c','public_mapping_inverse_fixture.c','public_synthesis_fixture.c')){$cSources+=@('"'+(Join-Path $fixture $name)+'"')}
$cSources+=@('"'+(Join-Path $folder 'inverse/public_block_clear467.c')+'"')
'''+needle)
s=s.replace("+$include+' \"'+$driver+'\"'", "+$include+' \"'+$driver+'\" \"'+(Join-Path $fixture 'codec_genuine_stream_inverse_bridge467.cpp')+'\"'")
needle='$sourcePins=$files|ForEach-Object'
s=s.replace(needle,"$files+=@('Tools/Native/CodecOverlapOracle/codec_stream_setup_oracle466.cpp','Tools/Native/CodecOverlapOracle/codec_genuine_stream_inverse_bridge467.cpp','Tools/Native/CodecOverlapOracle/genuine_stream467_bridge.h','Tools/Automation/Audit-NativeBlockLifecycle467.py','Tools/Automation/Generate-NativeStreamSetup466Headers.py')\nforeach($name in @('public_book_fixture.c','public_floor_inverse_fixture.c','public_floor_arena_fixture.c','public_residue_inverse_fixture.c','public_mapping_inverse_fixture.c','public_synthesis_fixture.c')){$files+=@('Tools/Native/CodecOverlapOracle/'+$name)}\n"+needle)
needle='$response=@'
s=s.replace(needle,"$generated=Get-ChildItem -LiteralPath $folder -File -Recurse|Where-Object {$_.Extension -in @('.h','.c')}|ForEach-Object {@{path=$_.FullName.Substring($root.Length+1).Replace([char]92,[char]47);sha256=(Get-FileHash -LiteralPath $_.FullName).Hash}}\n"+needle)
needle='$identity=[ordered]'
s=s.replace(needle,"$blockAudit=Get-Content -LiteralPath (Join-Path $combat 'NativeBlockLifecycle467Audit/audit.json') -Raw|ConvertFrom-Json\nif($blockAudit.status -ne 'PASS_STATIC_NATIVE_BLOCK_LIFECYCLE_AUDIT'-or$blockAudit.instructionCount -ne 70){throw 'Complete native block audit required'};Pin-Refs $blockAudit.evidence 'Block lifecycle467'\n$auditPins+=@(@{path='Tools/Artifacts/CombatC3Animated/NativeBlockLifecycle467Audit/audit.json';sha256=(Get-FileHash -LiteralPath (Join-Path $combat 'NativeBlockLifecycle467Audit/audit.json')).Hash})+@($blockAudit.evidence)\n$null=Verify-Manifest 'NativeStreamSetup466Acceptance.json' 'PASS_SCOPED_NATIVE_STREAM_SETUP_ORACLE'\n$acceptancePins+=@(@{path='Tools/Artifacts/CombatC3Animated/NativeStreamSetup466Acceptance.json';sha256=(Get-FileHash -LiteralPath (Join-Path $combat 'NativeStreamSetup466Acceptance.json')).Hash})\n"+needle)
s=s.replace('Audio packets/live context/audio/persistence/Unity/production/C3 excluded.','Complete genuine packet decode oracle only; live resource/audio/persistence/Unity/production/C3 excluded.')
(a/'Build-NativeGenuineStream467.ps1').write_text(s,encoding='utf-8')
s=(a/'Test-NativeStreamSetup466.ps1').read_text(encoding='utf-8-sig').replace('Test-NativeStreamSetup466.ps1','Test-NativeGenuineStream467.ps1').replace('PASS_SCOPED_NATIVE_STREAM_SETUP_ORACLE','PASS_SCOPED_NATIVE_GENUINE_STREAM_ORACLE').replace('$result.decodedBooks -le 0','$result.decodedBooks -le 0-or$result.audioPackets -ne 540-or$result.preflights -ne 1056-or$result.frames -le 0')
s=s.replace('Incomplete genuine stream setup oracle','Incomplete genuine whole stream oracle').replace('scoped original whole float PCM twice','genuine owned-fixture native whole float PCM twice')
(a/'Test-NativeGenuineStream467.ps1').write_text(s,encoding='utf-8')
print('Created new467 main/build/runner; frozen466 source unchanged')
