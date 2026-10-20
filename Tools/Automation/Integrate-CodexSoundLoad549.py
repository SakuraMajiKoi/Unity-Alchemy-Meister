"""C020 opt-in per-load diagnostic identity; no readiness or audio behavior fix."""
from pathlib import Path
import hashlib,json,uuid
r=Path.cwd();out=r/'Tools/Artifacts/CombatC3Animated'/('CodexSoundLoad549Integration-'+uuid.uuid4().hex);out.mkdir()
changed={}
def edit(name,old,new):
    p=r/name;b=p.read_bytes();s=b.decode('utf-8');nl='\r\n' if '\r\n' in s else '\n';old=old.replace('\n',nl);new=new.replace('\n',nl)
    assert s.count(old)==1,(name,old[:80])
    if name not in changed:
        dest=out/'before'/name;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(b);changed[name]=hashlib.sha256(b).hexdigest()
    p.write_bytes(s.replace(old,new).encode('utf-8'))
pcm='Ported Game/Assets/Scripts/Sys4NativePcmSoundOwners.cs'
edit(pcm,'    public int Query(int channel) => protocol.Query(channel);','''    // Optional owned-host diagnostic: null result means before Load, otherwise its actual returned result.
    // No source reads, clock samples or allocations occur here when the observer is absent.
    internal Action<int,Sys4NativePcmResource,int?>? ObserveLoad;
    public int Query(int channel) => protocol.Query(channel);''')
edit(pcm,'        return protocol.Load(channel, cursor, factory);','''        ObserveLoad?.Invoke(channel, resource, null);
        var result = protocol.Load(channel, cursor, factory);
        ObserveLoad?.Invoke(channel, resource, result);
        return result;''')
streams='Ported Game/Assets/Scripts/Sys4NativeOggPreparedStreams.cs'
edit(streams,'    // The codec for the next live decoder.','''    // Held task metadata only; does not wait, claim, observe a fault result or advance a decoder.
    internal (int Started,int Complete,int Unclaimed,int Failed) Readiness()
    {
        lock(gate)
        {
            int complete=0,unclaimed=0,failed=0;
            foreach(var t in preparing){if(t.Status==TaskStatus.RanToCompletion){complete++;if(!t.Result.Claimed)unclaimed++;}else if(t.IsFaulted||t.IsCanceled)failed++;}
            return (preparing.Count,complete,unclaimed,failed);
        }
    }

    // The codec for the next live decoder.''')
sound='Ported Game/Assets/Editor/CanonicalSessionSound.cs'
edit(sound,'    private readonly IntPtr window;','''    [Serializable] internal sealed class LoadSample
    {
        public int pass,phase,channel,sourceId,bytes,result;public string logicalId="";public bool completed;
        public double milliseconds;public long codecExchanges;public int[] readinessBefore=Array.Empty<int>(),readinessAfter=Array.Empty<int>();
        public int outcomesBefore;public string[] outcomesAfter=Array.Empty<string>();
        internal long began,exchangeBefore;
    }
    internal readonly List<LoadSample> LoadSamples=new();
    private Sys4NativeDirectSoundPcmSound pcmSound=null!;
    internal void EnableLoadTrace(Func<(int Pass,int Phase)> context)
    {
        LoadSample? open=null;
        int[] Ready(){var s=Streams.Readiness();return new[]{s.Started,s.Complete,s.Unclaimed,s.Failed};}
        pcmSound.ObserveLoad=(channel,resource,result)=>{
            if(!result.HasValue){
                if(LoadSamples.Count>=2048)throw new InvalidOperationException("Owned sound-load trace limit");
                if(open!=null)throw new InvalidOperationException("Nested sound-load trace requires an explicit owner");
                var c=context();open=new LoadSample{pass=c.Pass,phase=c.Phase,channel=channel,sourceId=resource.SourceId,logicalId=resource.LogicalId,bytes=resource.Length,
                    readinessBefore=Ready(),outcomesBefore=Streams.Outcomes.Count,exchangeBefore=Sys4NativeOggCodecWorker.ExchangeCount,began=System.Diagnostics.Stopwatch.GetTimestamp()};
                LoadSamples.Add(open);
            }else{
                if(open==null||open.channel!=channel||open.sourceId!=resource.SourceId)throw new InvalidOperationException("Sound-load diagnostic owner mismatch");
                open.milliseconds=(System.Diagnostics.Stopwatch.GetTimestamp()-open.began)*1000.0/System.Diagnostics.Stopwatch.Frequency;
                open.codecExchanges=Sys4NativeOggCodecWorker.ExchangeCount-open.exchangeBefore;open.result=result.Value;open.completed=true;open.readinessAfter=Ready();
                open.outcomesAfter=Streams.Outcomes.GetRange(open.outcomesBefore,Streams.Outcomes.Count-open.outcomesBefore).ToArray();open=null;
            }
        };
    }
    private readonly IntPtr window;''')
edit(sound,'        var pcmSound=new Sys4NativeDirectSoundPcmSound(Protocol,bank,factory,Diagnostics.Add);','        pcmSound=new Sys4NativeDirectSoundPcmSound(Protocol,bank,factory,Diagnostics.Add);')
editor='Ported Game/Assets/Editor/CanonicalSessionUnityProbe.cs'
edit(editor,'        public string failure="";','''        public string failure="";
        public bool soundLoadTrace;public List<CanonicalSessionSound.LoadSample> soundLoads=new();''')
edit(editor,'        live=new Stopwatch();var sleepZero=0;long sleepTicks=0;WorkspaceHostClockJournal startupJournal=null!;var phase=0;','''        live=new Stopwatch();var sleepZero=0;long sleepTicks=0;WorkspaceHostClockJournal startupJournal=null!;var phase=0;
        report.soundLoadTrace=Array.IndexOf(args,"-canonicalSessionSoundLoadTrace")>=0;
        if(report.soundLoadTrace){Require(sound!=null,"sound-load diagnostic requires an authored Sound host");sound!.EnableLoadTrace(()=>(report.passes+1,phase));}''')
edit(editor,'                        report.pcmRetainedHits=sound.Catalog.RetainedHits;','                        report.soundLoads=sound.LoadSamples.ToList();report.pcmRetainedHits=sound.Catalog.RetainedHits;')
wrapper='Tools/Automation/Test-UnityCanonicalSession533.ps1'
edit(wrapper,'[switch]$BattleCapture,[switch]$AttributionTap)','[switch]$BattleCapture,[switch]$AttributionTap,[switch]$SoundLoadTrace)')
edit(wrapper,'if($AttributionTap){$info.ArgumentList.Add(\'-canonicalSessionAttributionTap\')}','''if($AttributionTap){$info.ArgumentList.Add('-canonicalSessionAttributionTap')}
if($SoundLoadTrace){$info.ArgumentList.Add('-canonicalSessionSoundLoadTrace')}''')
edit(wrapper,'presentationProbe=[bool]$BattleCapture;unityVersion=$version;','presentationProbe=[bool]$BattleCapture;soundLoadTrace=[bool]$SoundLoadTrace;unityVersion=$version;')
edit(wrapper,"'Ported Game/Assets/Scripts/Sys4MovieControlTiming.cs',","'Ported Game/Assets/Scripts/Sys4MovieControlTiming.cs','Ported Game/Assets/Scripts/Sys4NativePcmSoundOwners.cs','Ported Game/Assets/Scripts/Sys4NativeOggPreparedStreams.cs','Ported Game/Assets/Editor/CanonicalSessionSound.cs',")
with (out/'result.json').open('x',encoding='utf-8') as f:json.dump(dict(status='APPLIED_DIAGNOSTICS_NOT_TESTED',scope='Opt-in actual Sound load source/channel/return/readiness/transcript outcomes; absent observer preserves old calls. No preparation/adoption/call order/audio/VM/clock correction.',sources=[dict(path=p,beforeSha256=h,afterSha256=hashlib.sha256((r/p).read_bytes()).hexdigest()) for p,h in changed.items()],limitations='Elapsed diagnostic overhead not independent live parity; readiness counts do not identify pending source by themselves, exchanges include concurrent helpers; incomplete sample indicates Load threw before completion. Capture and analyze at most one new justified route after compile/focused checks.'),f,indent=2)
print(out.relative_to(r))
