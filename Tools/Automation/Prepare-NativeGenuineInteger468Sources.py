"""Create new integer composition sources from accepted467, never edit it."""
from pathlib import Path
r=Path.cwd();d=r/'Tools/Native/CodecOverlapOracle';a=r/'Tools/Automation'
s=(d/'genuine_stream467_bridge.h').read_text(encoding='utf-8').replace('467','468')
s=s.replace('size_t packets, frames, comparedBytes, preflights;', 'size_t packets, frames, comparedBytes, preflights, integerPublications, integerBytes;')
s=s.replace('char pcmSha256[65];','char pcmSha256[65],integerSha256[65];').replace('vorbis_dsp_state*,vorbis_dsp_state*);','vorbis_dsp_state*,vorbis_dsp_state*,int);')
(d/'genuine_stream468_bridge.h').write_text(s,encoding='utf-8')
s=(d/'codec_genuine_stream_inverse_bridge467.cpp').read_text(encoding='utf-8').replace('genuine_stream467_bridge.h','genuine_stream468_bridge.h').replace('GenuineStreamStats467','GenuineStreamStats468').replace('GenuineStream467','GenuineStream468').replace('owned_genuine_stream_create467','owned_genuine_stream_create468').replace('owned_genuine_stream_packet467','owned_genuine_stream_packet468').replace('owned_genuine_stream_finish467','owned_genuine_stream_finish468')
s=s.replace('#include "genuine_stream468_bridge.h"','#include "genuine_stream468_bridge.h"\n#include "integer/integer_owner468_helpers.h"')
s=s.replace('vorbis_dsp_state*n,*p;ArenaContext', 'IntegerOwner427::OwnerCode integerOwner;IntegerOwner427::Region integerState{IntegerOwner427::Fixture::OwnerBytes},integerReturned{8};std::vector<short>actualInteger,expectedInteger;\n    vorbis_dsp_state*n,*p;ArenaContext')
s=s.replace('vorbis_dsp_state*pv):','vorbis_dsp_state*pv,int rawFlag):').replace('lifecycle(path,arena),n(nv)', 'lifecycle(path,arena),integerOwner(path),n(nv)')
s=s.replace('grow_owned_stack();ActiveFloorArena467', 'require((rawFlag==0||rawFlag==1)&&integerOwner.conversion.initialize(rawFlag+1)==(unsigned)rawFlag,"labelled integer conversion dispatch");grow_owned_stack();ActiveFloorArena467')
method='''    void publishInteger(int count){
        using namespace IntegerOwner427;
        int channels=n->vi->channels;require(count>0&&count<=2048&&count<=4096/channels,"genuine decoded PCM publication bounds");
        memcpy(integerState.data+0x25C0,n->vi,32);memcpy(integerState.data+0x25F0,n,112);put32(integerState.data,0x25FC,(uint32_t)(uintptr_t)integerReturned.data);
        put32(integerState.data,0x2408,4096/channels);put32(integerState.data,0x26D0,0);put32(integerState.data,0x26D4,1);put32(integerState.data,0x26D8,0);put32(integerState.data,0x26DC,0x46846846);
        auto modelBytes=std::vector<unsigned char>(integerState.data,integerState.data+Fixture::OwnerBytes);put32(modelBytes.data(),0x26D8,count);put32(modelBytes.data(),0x26DC,count*channels*2);bool clipped=false;std::vector<short>block;unsigned short control=word();require(control==0x007f||control==0x027f,"explicit current integer precision context");
        for(int f=0;f<count;f++)for(int c=0;c<channels;c++){float sample=p->pcm[c][p->pcm_returned+f];require(std::isfinite(sample)&&sample>=-32768&&sample<=32768,"bounded public sample conversion");int value=reference_convert(sample,control,false),other=reference_convert(sample,control,true);require(value==other,"independent integer truncation routes");clipped|=value>32767||value<-32768;short output=(short)std::clamp(value,-32768,32767);block.push_back(output);memcpy(modelBytes.data()+0x408+(f*channels+c)*2,&output,2);}
        auto before=*n;diagnosticEvents=0;diagnosticBuffer=nullptr;expectedSequence=(int)get32(integerState.data,0x2630);require(call_owner(integerOwner.rootEntry,integerState.data,control)==1,"native integer owner publication");require(memcmp(integerState.data,modelBytes.data(),Fixture::OwnerBytes)==0&&memcmp(&before,n,112)==0,"complete prepared publication owner/state equality and genuine DSP unchanged");
        for(int c=0;c<channels;c++)require(get32(integerReturned.data,c*4)==(uint32_t)(uintptr_t)(n->pcm[c]+n->pcm_returned),"genuine PCM returned address publication");require(diagnosticEvents==(clipped?2:0)&&(!clipped||diagnosticSequence==expectedSequence),"native clipping callback order");integerState.guards();integerReturned.guards();for(int i=0;i<count*channels;i++){short output;memcpy(&output,integerState.data+0x408+i*2,2);actualInteger.push_back(output);}expectedInteger.insert(expectedInteger.end(),block.begin(),block.end());stats.integerPublications++;stats.integerBytes+=count*channels*2;stats.comparedBytes+=Fixture::OwnerBytes+channels*4+count*channels*2;
    }
'''
s=s.replace('    void accept(ogg_packet*op){',method.replace('require(', '::require(')+'    void accept(ogg_packet*op){')
s=s.replace('require(access.read(n,0)==0', 'if(count)publishInteger(count);stats.comparedBytes+=compare_dsp467(n,p,published);\n        require(access.read(n,0)==0')
s=s.replace('stats.frames=model.emitted;', 'require(actualInteger.size()==expectedInteger.size()&&actualInteger.size()==actual.size()&&memcmp(actualInteger.data(),expectedInteger.data(),actualInteger.size()*2)==0,"complete genuine decoded integer PCM equality");auto integerHash=sha256((unsigned char*)actualInteger.data(),actualInteger.size()*2);memcpy(stats.integerSha256,integerHash.c_str(),65);stats.frames=model.emitted;')
s=s.replace('vorbis_dsp_state*p){return new GenuineStream468(path,n,p);','vorbis_dsp_state*p,int rawFlag){return new GenuineStream468(path,n,p,rawFlag);')
(d/'codec_genuine_integer_inverse_bridge468.cpp').write_text(s,encoding='utf-8')
s=(d/'codec_genuine_stream_oracle467.cpp').read_text(encoding='utf-8').replace('genuine_stream467_bridge.h','genuine_stream468_bridge.h').replace('owned_genuine_stream_create467','owned_genuine_stream_create468').replace('owned_genuine_stream_packet467','owned_genuine_stream_packet468').replace('owned_genuine_stream_finish467','owned_genuine_stream_finish468').replace('GenuineStreamStats467','GenuineStreamStats468')
s=s.replace('preflights=0;std::vector<std::string>pcmHashes','preflights=0,integerBytes=0,integerPublications=0;std::vector<std::string>integerHashes,pcmHashes')
s=s.replace('for(int precision:{24,53})','for(int rawFlag:{0,1})for(int precision:{24,53})')
s=s.replace('create468(argv[1],n,&p)','create468(argv[1],n,&p,rawFlag)').replace('pcmHashes.push_back(stats.pcmSha256);','pcmHashes.push_back(stats.pcmSha256);integerHashes.push_back(stats.integerSha256);integerBytes+=stats.integerBytes;integerPublications+=stats.integerPublications;')
s=s.replace('cases==8&&audioPackets==540&&preflights==1056','cases==16&&audioPackets==1080&&preflights==2112&&integerPublications==1064')
s=s.replace('PASS_SCOPED_NATIVE_GENUINE_STREAM_ORACLE','PASS_SCOPED_NATIVE_GENUINE_INTEGER_ORACLE')
needle='    printf("],\\"scope\\":'
insertion='''    printf("],\\"integerPublications\\":%zu,\\"integerBytes\\":%zu,\\"integerHashes\\":[",integerPublications,integerBytes);
    for(size_t i=0;i<integerHashes.size();i++)printf("%s\\"%s\\"",i?",":"",integerHashes[i].c_str());
'''
assert needle in s;s=s.replace(needle,insertion+needle)
s=s.replace('No native page/live resource/audio owner, integer output, portable managed integration', 'Genuine decoded PCM feeds prepared native integer publication owner at explicit flag0/1; complete S16 and owner bytes compared to public samples and independent conversion model. No native page/live resource/audio owner or portable managed integration')
(d/'codec_genuine_integer_oracle468.cpp').write_text(s,encoding='utf-8')
s=(a/'Build-NativeGenuineStream467.ps1').read_text(encoding='utf-8').replace('Build-NativeGenuineStream467.ps1','Build-NativeGenuineInteger468.ps1').replace('Generate-NativeGenuineStream467Headers.py','Generate-NativeGenuineInteger468Headers.py').replace('codec_genuine_stream_oracle467.cpp','codec_genuine_integer_oracle468.cpp').replace('codec_genuine_stream_inverse_bridge467.cpp','codec_genuine_integer_inverse_bridge468.cpp').replace('genuine_stream467_bridge.h','genuine_stream468_bridge.h').replace('codec_genuine_stream467.exe','codec_genuine_integer468.exe')
s=s.replace('$identity=[ordered]',"foreach($name in @('NativeGenuineStream467Acceptance.json','NativeIntegerStream428Acceptance.json')){$m=Get-Content -LiteralPath (Join-Path $combat $name) -Raw|ConvertFrom-Json;foreach($section in @('sources','static','reports','regressions','dependencies')){Pin-Refs $m.$section $name};$acceptancePins+=@(@{path='Tools/Artifacts/CombatC3Animated/'+$name;sha256=(Get-FileHash -LiteralPath (Join-Path $combat $name)).Hash})}\n$identity=[ordered]")
(a/'Build-NativeGenuineInteger468.ps1').write_text(s,encoding='utf-8')
s=(a/'Test-NativeGenuineStream467.ps1').read_text(encoding='utf-8').replace('Test-NativeGenuineStream467.ps1','Test-NativeGenuineInteger468.ps1').replace('PASS_SCOPED_NATIVE_GENUINE_STREAM_ORACLE','PASS_SCOPED_NATIVE_GENUINE_INTEGER_ORACLE')
s=s.replace('NativeStream423Acceptance.json','NativeIntegerStream428Acceptance.json').replace('$result.cases -ne 8','$result.cases -ne 16').replace('$result.audioPackets -ne 540','$result.audioPackets -ne 1080').replace('$result.preflights -ne 1056','$result.preflights -ne 2112')
s=s.replace('($result.pcmHashes -join', '($result.integerHashes -join')
(a/'Test-NativeGenuineInteger468.ps1').write_text(s,encoding='utf-8');print('Created genuine integer468 sources; accepted467 unchanged')
