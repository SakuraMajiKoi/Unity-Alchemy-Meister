"""Exercise the portable owned-channel service against genuine487 workload."""
from pathlib import Path
import argparse,json,hashlib,re
r=Path.cwd();p=argparse.ArgumentParser();p.add_argument('--output',required=True);o=Path(p.parse_args().output).resolve();assert o.is_relative_to((r/'Tools/Artifacts').resolve()) and not o.exists();o.mkdir(parents=True)
prior=r/'Tools/Artifacts/CombatC3Animated/ManagedSoundLoad487ScopedCompared/prepared';s=(prior/'Host.cs').read_text()
s=re.sub(r'Host487\b','Host488',s)
s=s.replace('sealed class Decoder : ISys4NativeSoundStreamDecoder','sealed class Decoder : ISys4NativeSoundOwnedDecoder')
s=s.replace('        public int DecodeNext(){', '        public object? Initialize(Sys4NativeResourceCursor resource)=>Owner.Initialize(resource);\n        public void Destroy(){Owner.Destroy();Calls.Add(26);}\n        public int DecodeNext(){',1)
s=s.replace('sealed class Buffer : ISys4NativeSoundBufferPlayback,ISys4NativeSoundStreamBuffer','sealed class Buffer : ISys4NativeSoundChannelDevice')
s=s.replace('        internal Sys4NativeSoundStreamRefill Stream=null!;','''        internal Func<int,int> RefillOwner=null!;
        public bool ControlPresent=>true;
        public bool BufferPresent{get;private set;}
        public bool NotificationPresent{get;private set;}
        public int Prepare(object format,int bytes){Ring=new byte[bytes];Array.Fill(Ring,(byte)0xCC);BufferPresent=true;NotificationPresent=true;return 1;}
        public void BindRefill(Func<int,int> refill){RefillOwner=refill;}
        public void ReleaseBuffer(){Calls.Add(20);BufferPresent=false;}
        public void ReleaseNotification(){Calls.Add(21);NotificationPresent=false;}''',1)
s=s.replace('public int Refill(int notification,Sys4NativeSoundBufferPlayback state)=>Stream.Refill(notification);','public int Refill(int notification,Sys4NativeSoundBufferPlayback state)=>RefillOwner(notification);')
start=s.index('    sealed class Channel :');end=s.index('    sealed class Factory :',start);s=s[:start]+s[end:]
s=s.replace('internal Channel Current=null!;internal int PrimaryCalls,Channels,Decoders;', 'internal Sys4NativeSoundOwnedChannel Current=null!;internal Sys4NativeOggInitialization Owner=null!;internal Buffer Buffer=null!;internal int PrimaryCalls,Channels,Decoders;')
s=s.replace('Channels++;return Current=new Channel(Calls,gate);','Channels++;Buffer=new Buffer{Calls=Calls};return Current=new Sys4NativeSoundOwnedChannel(Buffer,gate);')
s=s.replace('Decoders++;return new Sys4NativeOggInitialization(Codec,()=>Length);','Decoders++;Owner=new Sys4NativeOggInitialization(Codec,()=>Length);return Buffer.Decoder=new Decoder{Owner=Owner,Calls=Calls};')
s=s.replace('var owner=loaded.Owner;var state=loaded.State;var stream=loaded.Stream;var buffer=loaded.Buffer;','var owner=factory.Owner;var state=loaded.Playback;var stream=loaded.Stream;var buffer=factory.Buffer;')
s=s.replace('                var replacementHandle=new Handle(encoded);','                calls.Clear();var replacementHandle=new Handle(encoded);')
s=s.replace('loaded.Destroyed==1&&handle.Closes==1','calls.SequenceEqual(new[]{13,20,21,26})&&handle.Closes==1')
s=s.replace('replacement.Owner.Initialized26FC==1&&replacement.State.Fresh245C==1','factory.Owner.Initialized26FC==1&&replacement.Playback.Fresh245C==1')
s=s.replace('                Check(bank.Unload(0)==1&&bank.Query(0)==0&&replacement.Destroyed==1&&replacementHandle.Closes==1','                calls.Clear();Check(bank.Unload(0)==1&&bank.Query(0)==0&&calls.SequenceEqual(new[]{13,20,21,26})&&replacementHandle.Closes==1')
s=s.replace('PASS_SCOPED_GENUINE_MANAGED_SOUND_LOAD','PASS_SCOPED_PORTABLE_MANAGED_SOUND_CHANNEL').replace('managed-load487.json','managed-channel488.json')
s=s.replace('Genuine managed Ogg channel creation/load/format/gain/replacement/unload using unchanged375 protocol and486 services;32 actual484 ring traces exact before replacement. Explicit memory buffer/primary format/gain callbacks and reusable owned public codec transport;not native load execution,physical cadence,portable Unity binding,canonical Sound,persistence,production,C3.', 'Portable runtime owned-channel service with genuine Ogg/load/replacement/unload. All32 actual484 ring traces exact;native destructor Stop/buffer/notify/decoder order checked twice per case. Explicit healthy memory device callbacks/tools codec transport,not physical/device-error/reprepare/RIFF/AOGG/persistence/Unity/production/C3.')
host=o/'Host.cs';host.write_text(s,encoding='utf-8')
pins=json.loads((prior/'source-pins.json').read_text());files=[r/q['path'] for q in pins if q['path'].endswith('.cs') and not q['path'].endswith('/Host.cs')]+[r/'Ported Game/Assets/Scripts/Sys4NativeSoundOwnedChannel.cs',host]
xml='<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><EnableDefaultCompileItems>false</EnableDefaultCompileItems><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><UseAppHost>false</UseAppHost></PropertyGroup><ItemGroup>'+''.join('<Compile Include="'+str(f).replace('&','&amp;')+'" />' for f in files)+'</ItemGroup></Project>'
(o/'Host.csproj').write_text(xml,encoding='utf-8')
refs=[dict(path=f.relative_to(r).as_posix(),sha256=hashlib.sha256(f.read_bytes()).hexdigest().upper()) for f in files+[prior/'Host.cs',Path(__file__).resolve()]]
(o/'source-pins.json').write_text(json.dumps(refs,indent=2)+'\n');print('PASS portable owned-channel genuine fixture prepared')
