"""Generate a bounded genuine load/replacement adapter atop frozen486 proof."""
from pathlib import Path
import argparse,re,json,hashlib
r=Path.cwd();p=argparse.ArgumentParser();p.add_argument('--output',required=True);o=Path(p.parse_args().output).resolve()
assert o.is_relative_to((r/'Tools/Artifacts').resolve()) and not o.exists();o.mkdir(parents=True)
source=r/'Tools/Probes/ManagedSoundRing486/Host.cs';s=source.read_text(encoding='utf-8')
s=re.sub(r'Host486\b','Host487',s)
start=s.index('    sealed class Channel :');end=s.index('    static int Main(',start)
s=s[:start]+'''    sealed class Channel : ISys4NativeSoundLoadChannel
    {
        internal Sys4NativeSoundBufferPlayback State=null!;internal Sys4NativeSoundStreamRefill Stream=null!;
        internal Sys4NativeOggInitialization Owner=null!;internal Buffer Buffer=null!;internal Sys4NativeSoundBankGate Gate=null!;
        internal readonly List<int> Calls;internal int Destroyed;
        internal Channel(List<int> calls,Sys4NativeSoundBankGate gate){Calls=calls;Gate=gate;}
        public int Playing2460=>State.Playing2460;
        public void AdoptDecoder(ISys4NativeSoundLoadDecoder? decoder){Owner=(Sys4NativeOggInitialization)decoder!;}
        public int PrepareBuffer(object raw)
        {
            var format=(Sys4NativeOggPcmFormat)raw;int size=unchecked((int)((format.AverageBytesPerSecond&0x3fffffffu)<<1));
            var decoder=new Decoder{Owner=Owner,Calls=Calls};Buffer=new Buffer{Decoder=decoder,Calls=Calls,Ring=new byte[size]};Array.Fill(Buffer.Ring,(byte)0xCC);
            State=new Sys4NativeSoundBufferPlayback(Buffer,size,Gate);Stream=new Sys4NativeSoundStreamRefill(Buffer,decoder,State,format.Bits);Buffer.Stream=Stream;return 1;
        }
        public int Start(int mode)=>State.Start(mode);public int Stop()=>State.Stop();public int Resume()=>State.Resume();
        public void SeekTime(int milliseconds)=>throw new NotSupportedException("Unassessed seek producer");
        public int Refill(int notification)=>Stream.Refill(notification);
        public void Destroy(){if(Destroyed++!=0)throw new Exception("Duplicate channel destruction");lock(Gate.Sync){State.Stop();Owner.Destroy();}}
    }
    sealed class Factory : ISys4NativeSoundLoadFactory
    {
        internal readonly OwnedOggWorker474 Codec;internal readonly int Length;internal readonly List<int> Calls;
        internal Channel Current=null!;internal int PrimaryCalls,Channels,Decoders;
        internal Factory(OwnedOggWorker474 codec,int length,List<int> calls){Codec=codec;Length=length;Calls=calls;}
        public ISys4NativeSoundLoadChannel CreateChannel(int channel,Sys4NativeSoundBankGate gate){if(channel!=0||!Monitor.IsEntered(gate.Sync))throw new Exception("Load gate ownership");Channels++;return Current=new Channel(Calls,gate);}
        public ISys4NativeSoundLoadDecoder CreateDecoder(uint signature){if(signature!=0x5367674fu)throw new NotSupportedException("Only proven genuine Ogg fixture");Decoders++;return new Sys4NativeOggInitialization(Codec,()=>Length);}
        public int SetPrimaryFormat(object format){if(format is not Sys4NativeOggPcmFormat)throw new Exception("Unknown primary format");PrimaryCalls++;return 0;}
        public void ReportPrimaryFormatFailure(int result)=>throw new Exception("Primary format failure");
        public void ReportUnknownHeader(uint signature)=>throw new NotSupportedException("Unknown header");
        public void ReportDecoderFailure()=>throw new Exception("Decoder failure");
    }
'''+s[end:]
start=s.index('                var owner=new Sys4NativeOggInitialization');end=s.index('                using(var audioThread=',start)
s=s[:start]+'''                var calls=new List<int>();int gains=0;Sys4NativeSoundBankProtocol? bankReference=null;
                var bank=new Sys4NativeSoundBankProtocol((_,_)=>throw new Exception("Unexpected bank bounds"),(_,_)=>throw new Exception("Unexpected readiness"),(channel,volume)=>{var g=bankReference!.ReadGate(channel);Check(!Monitor.IsEntered(g.Sync)&&volume==10000,"gain after load gate with retained base volume");gains++;return 0;}){Control408Present=true};bankReference=bank;
                var gate=bank.ReadGate(0);var factory=new Factory(codec,encoded.Length,calls);
                Check(bank.Load(0,resource,factory)==1,"genuine decoder through native load protocol");
                var loaded=factory.Current;var owner=loaded.Owner;var state=loaded.State;var stream=loaded.Stream;var buffer=loaded.Buffer;var decoder=buffer.Decoder;
                Check(buffer.Ring.Length==first.GetProperty("bufferBytes").GetInt32()&&factory.PrimaryCalls==1&&bank.PrimaryFormatSet414==1&&gains==1,"genuine format/readiness ownership");
'''+s[end:]
old='                owner.Destroy();Check(handle.Closes==1&&!resource.HandlePresent&&codec.LiveFlags==0,"genuine managed resource/codec retirement after callback thread");'
assert old in s
s=s.replace(old,'''                // Replace the live channel through Load,not direct destruction/adoption.
                var replacementHandle=new Handle(encoded);var replacementResource=new Sys4NativeResourceCursor(replacementHandle,0,()=>throw new Exception("Unknown replacement close"));
                Check(bank.Load(0,replacementResource,factory)==1,"genuine load replacement");
                Check(loaded.Destroyed==1&&handle.Closes==1&&!resource.HandlePresent,"old owner closes once before replacement");
                Check(factory.Channels==2&&factory.Decoders==2&&factory.PrimaryCalls==1&&gains==2,"replacement retains first-primary format policy");
                var replacement=factory.Current;Check(!ReferenceEquals(loaded,replacement)&&replacement.Owner.Initialized26FC==1&&replacement.State.Fresh245C==1,"fresh replacement channel owns initialized decoder");
                Check(bank.Unload(0)==1&&bank.Query(0)==0&&replacement.Destroyed==1&&replacementHandle.Closes==1&&!replacementResource.HandlePresent&&codec.LiveFlags==0,"replacement unload closes once after callback thread");''')
s=s.replace('PASS_SCOPED_LIVE_MANAGED_GENUINE_RING_BANK','PASS_SCOPED_GENUINE_MANAGED_SOUND_LOAD').replace('managed-ring486.json','managed-load487.json')
s=s.replace('checks=15841','checks=15841')
s=s.replace('Unchanged shared C# resource/Ogg/quantizer/ring/playback/bank services with genuine public x86 codec worker,explicit main24/53 and owned managed notification-thread53 requests. Each native484 publication/full ring/state/callback matches across32cases. Native conversion flag0/1 are oracle routes;managed exact quantization has no hardware-route selection. Owned memory buffers/synthetic notifications;not native physical cadence,portable Unity binding,canonical Sound,persistence,production,C3.', 'Genuine managed Ogg channel creation/load/format/gain/replacement/unload using unchanged375 protocol and486 services;32 actual484 ring traces exact before replacement. Explicit memory buffer/primary format/gain callbacks and reusable owned public codec transport;not native load execution,physical cadence,portable Unity binding,canonical Sound,persistence,production,C3.')
host=o/'Host.cs';host.write_text(s,encoding='utf-8')
prior=json.loads((r/'Tools/Artifacts/CombatC3Animated/ManagedSoundRing486QualifiedCompared/prepared/source-pins.json').read_text())
files=[r/q['path'] for q in prior if q['path'].endswith('.cs') and q['path']!=source.relative_to(r).as_posix()]+[host]
xml='<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><EnableDefaultCompileItems>false</EnableDefaultCompileItems><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><UseAppHost>false</UseAppHost></PropertyGroup><ItemGroup>'+''.join('<Compile Include="'+str(f).replace('&','&amp;')+'" />' for f in files)+'</ItemGroup></Project>'
(o/'Host.csproj').write_text(xml,encoding='utf-8')
pins=[dict(path=f.relative_to(r).as_posix(),sha256=hashlib.sha256(f.read_bytes()).hexdigest().upper()) for f in files+[source,Path(__file__).resolve()]]
(o/'source-pins.json').write_text(json.dumps(pins,indent=2)+'\n',encoding='utf-8');print('PASS generated genuine channel load/replacement adapter;factory off')
