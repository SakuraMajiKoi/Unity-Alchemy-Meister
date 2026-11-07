using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeAudioCaller730Tests
{
    private sealed class Backend:ISys4NativeBgmFadeBackend
    {
        internal int Base=7100,Physical=7100;
        internal bool Playing=true;
        internal readonly List<string> Calls=new();
        public int ReadStoredBaseVolume(){Calls.Add("read");return Base;}
        public void SetBaseAndPhysicalVolume(int v){Calls.Add("set:"+v);Base=Physical=v;}
        public void StoreBaseVolume(int v){Calls.Add("store:"+v);Base=v;}
        public void ApplyPhysicalVolume(int v){Calls.Add("gain:"+v);Physical=v;}
        public void Start(int id,int loop){Calls.Add($"start:{id}:{loop}");Playing=true;}
        public bool IsPlaying(){Calls.Add("query");return Playing;}
        public void Stop(){Calls.Add("stop");Playing=false;}
        internal Backend Equivalent()=>new(){Base=Base,Physical=Physical,Playing=Playing};
    }
    internal static void Run(string root,string output)
    {
        int checks=0,timerCases=0,managerCases=0;
        void Check(bool yes,string why){checks++;if(!yes)throw new InvalidDataException("Caller730: "+why);}
        void Refuse(Action action,string why){try{action();}catch(ArgumentException){checks++;return;}catch(InvalidOperationException){checks++;return;}throw new InvalidDataException("Expected refusal: "+why);}
        static bool SameTimer(Sys4NativeDeadlineTimer.Snapshot730 a,Sys4NativeDeadlineTimer.Snapshot730 b)=>
            a.Origin==b.Origin&&a.Duration==b.Duration&&a.NextTick==b.NextTick&&a.Elapsed==b.Elapsed&&a.Lateness==b.Lateness&&a.Disabled==b.Disabled;
        static bool SameFade(Sys4NativeBgmFade.Snapshot727 a,Sys4NativeBgmFade.Snapshot727 b)=>
            a.SourceFactor==b.SourceFactor&&a.TargetFactor==b.TargetFactor&&a.Progress==b.Progress&&a.Step==b.Step&&
            a.DesiredTrack==b.DesiredTrack&&a.LoopMode==b.LoopMode&&a.Control410==b.Control410&&a.LastAppliedPhysicalVolume==b.LastAppliedPhysicalVolume;
        foreach(uint origin in new[]{0u,1u,uint.MaxValue-5,0x80000000u})
        foreach(int duration in new[]{int.MinValue,-1000,-1,0,1,9,10,999,1000,1001,int.MaxValue})
        foreach(uint before in new[]{0u,1u,11u,99u,1001u,0x80000000u})
        foreach(bool disabled in new[]{false,true})
        {
            timerCases++;
            var live=new Sys4NativeDeadlineTimer();live.Start(origin,duration);live.PollPeriodic(unchecked(origin+before));live.Disabled=disabled;
            var snapshot=live.CaptureForCandidate730();var candidate=Sys4NativeDeadlineTimer.CreateIsolatedCandidate730(snapshot);
            Check(SameTimer(snapshot,candidate.CaptureForCandidate730()),"timer raw capture, including next quotient and disabled state");
            foreach(uint delta in new[]{0u,1u,10u,11u,1001u,0x80000001u,uint.MaxValue})
            {
                uint now=unchecked(origin+before+delta);
                Check(live.PollPeriodic(now)==candidate.PollPeriodic(now),"periodic continuation result");
                Check(SameTimer(live.CaptureForCandidate730(),candidate.CaptureForCandidate730()),"periodic continuation all fields");
            }
            Check(SameTimer(snapshot,Sys4NativeDeadlineTimer.CreateIsolatedCandidate730(snapshot).CaptureForCandidate730()),"timer snapshot immutable after continuation");
        }
        foreach(uint origin in new[]{0u,uint.MaxValue-5,0x80000000u})
        foreach(int duration in new[]{int.MinValue,-1000,-1,0,1,9,10,999,1000,1001,int.MaxValue})
        foreach(int target in new[]{0,5000,10000,int.MinValue,int.MaxValue})
        foreach(uint bits in new[]{0u,0x200u,0x4000u,0x4200u,0x08000000u,0x08000200u,0x08004000u,0x08004200u})
        {
            managerCases++;
            var flags=new Sys4TransitionState();flags.SetNativeControlFlags(bits|8u);
            var liveBackend=new Backend();var fade=new Sys4NativeBgmFade(liveBackend){DesiredTrack=14,LoopMode=1};
            var manager=new Sys4NativeBgmFadeManager(fade,flags);
            manager.StartAuthored(target,duration,()=>origin);
            manager.Advance(()=>unchecked(origin+11)); // capture after a possible periodic poll, not just Start.
            liveBackend.Calls.Clear();var snapshot=manager.CaptureForCandidate730();var backend=liveBackend.Equivalent();
            var isolated=Sys4NativeBgmFadeManager.CreateIsolatedCandidate730(snapshot,backend);
            Check(liveBackend.Calls.Count==0&&backend.Calls.Count==0,"capture/fork has no backend or clock effects");
            Check(SameFade(snapshot.Fade,isolated.Fade.CaptureForCandidate727())&&SameTimer(snapshot.Timer,isolated.Manager.CaptureForCandidate730().Timer),"same eight fade and six timer fields");
            Check(isolated.Flags.NativeControlFlags==(flags.NativeControlFlags&Sys4NativeBgmFadeManager.CandidateControlMask730),"only native audio-manager flags copied; transition8 not imported");
            Refuse(()=>Sys4NativeBgmFadeManager.CreateIsolatedCandidate730(snapshot,liveBackend),"source backend rejected");
            Check(liveBackend.Calls.Count==0,"identity refusal has no source effects");
            foreach(uint delta in new[]{11u,12u,21u,1001u,0x80000000u})
            {
                liveBackend.Calls.Clear();backend.Calls.Clear();int liveSamples=0,candidateSamples=0;
                bool a=manager.Advance(()=>{liveSamples++;return unchecked(origin+delta);});
                bool b=isolated.Manager.Advance(()=>{candidateSamples++;return unchecked(origin+delta);});
                Check(a==b&&liveSamples==candidateSamples&&liveBackend.Calls.SequenceEqual(backend.Calls),"same periodic callbacks and backend operation ordering");
                var left=manager.CaptureForCandidate730();var right=isolated.Manager.CaptureForCandidate730();
                Check(SameFade(left.Fade,right.Fade)&&SameTimer(left.Timer,right.Timer)&&left.ControlFlags==right.ControlFlags,"same manager continuation state");
                Check((flags.NativeControlFlags&8u)!=0,"source unrelated transition flag preserved");
            }
            liveBackend.Calls.Clear();backend.Calls.Clear();int lq=0,rq=0,lc=0,rc=0;
            bool lv=manager.TryBeginVoiceRestoration(()=>{lq++;return true;},1,0,()=>{lc++;return unchecked(origin+2001);});
            bool rv=isolated.Manager.TryBeginVoiceRestoration(()=>{rq++;return true;},1,0,()=>{rc++;return unchecked(origin+2001);});
            Check(lv==rv&&lq==rq&&lc==rc&&liveBackend.Calls.SequenceEqual(backend.Calls),"voice-restoration query/clock/backend order retained");
            var finalLive=manager.CaptureForCandidate730();var finalCandidate=isolated.Manager.CaptureForCandidate730();
            Check(SameFade(finalLive.Fade,finalCandidate.Fade)&&SameTimer(finalLive.Timer,finalCandidate.Timer)&&finalLive.ControlFlags==finalCandidate.ControlFlags,"voice-restoration state parity");
            var repeated=Sys4NativeBgmFadeManager.CreateIsolatedCandidate730(snapshot,new Backend());
            Check(SameFade(snapshot.Fade,repeated.Fade.CaptureForCandidate727())&&SameTimer(snapshot.Timer,repeated.Manager.CaptureForCandidate730().Timer),"original snapshot survives subsequent source/candidate mutation");
        }
        Refuse(()=>Sys4NativeDeadlineTimer.CreateIsolatedCandidate730(null!),"null timer snapshot");
        Refuse(()=>Sys4NativeBgmFadeManager.CreateIsolatedCandidate730(null!,new Backend()),"null manager snapshot");
        var freshManager=new Sys4NativeBgmFadeManager(new Sys4NativeBgmFade(new Backend()),new Sys4TransitionState());
        Refuse(()=>Sys4NativeBgmFadeManager.CreateIsolatedCandidate730(freshManager.CaptureForCandidate730(),null!),"null candidate backend");
        // Numeric-only authored caller audit. No string decode, VM execution,
        // content selection or protected-source resolution is involved.
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        var save=vfs.Resolve("SAVE.BIN").ReadAllBytes();string sha=Convert.ToHexString(SHA256.HashData(save)).ToLowerInvariant();
        Check(sha=="95c355ac9038558629ea6d3947c956c88166a488f7742c6f83d6f009e3cf0a06","effective Save identity from hash-matched709H/Readable evidence");
        Check(save.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ENG_Patched/patch/SAVE.BIN"))),"effective and Readable source bytes identical");
        using var numeric=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/Save709/PolicyH/SAVE.BIN.numeric.json")));
        using var inventory=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Doc/Game Systems/OpcodeInventory.json")));
        var arities=inventory.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(x=>x.GetProperty("opcode").GetUInt32(),x=>x.GetProperty("catalog_arity").GetInt32());
        var boundaries=Sys4NativeInstructionBoundaries711.Read(save,op=>arities.TryGetValue(op,out int n)?n:null);
        var instructions=numeric.RootElement.GetProperty("instructions").EnumerateArray().ToArray();
        Check(numeric.RootElement.GetProperty("sha256").GetString()==sha&&instructions.Length==boundaries.Count,"numeric listing identity/count matches actual framing");
        uint U(int at)=>BinaryPrimitives.ReadUInt32LittleEndian(save.AsSpan(at,4));
        foreach(var row in instructions)
        {
            int at=row.GetProperty("at").GetInt32();uint op=row.GetProperty("op").GetUInt32();
            Check(boundaries.Contains((uint)((at-60)/4))&&U(at)==op,"every numeric opcode independently matched to effective bytes");
            var args=row.GetProperty("args").EnumerateArray().ToArray();Check(args.Length==arities[op],"catalog arity");
            for(int i=0;i<args.Length;i++)Check(U(at+4+i*8)==args[i].GetProperty("type").GetUInt32()&&(U(at+4+i*8)==2||U(at+8+i*8)==args[i].GetProperty("value").GetUInt32()),"numeric operands matched; opaque strings not decoded");
        }
        var loads=instructions.Where(x=>x.GetProperty("op").GetUInt32()==0x1a1).ToArray();
        Check(loads.Length==1&&loads[0].GetProperty("at").GetInt32()==11560,"one actual1A1@11560, distinct from stale census source");
        var directMusic=instructions.Where(x=>new uint[]{0xb7,0xb8,0xb9,0xbf,0xc2,0x88}.Contains(x.GetProperty("op").GetUInt32())).ToArray();
        Check(directMusic.Length==0,"Save has no direct B7/B8/B9/BF/C2/088; absence does not prove transitive caller state");
        var selected=instructions.Where(x=>{uint op=x.GetProperty("op").GetUInt32();int at=x.GetProperty("at").GetInt32();return op==0x1a1||op==0x1a2||op is >=0xb4 and <=0xc8||at is >=11504 and <=11580||at is >=33004 and <=33092;}).ToArray();
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,timerCases,managerCases,caller=new{sha256=sha,instructions=instructions.Length,loadByte=11560,directMusicInstructions=directMusic.Length,numeric=selected},
            implementation="Immutable timer/manager/fade/selected-flag packet and isolated graph; no live backend reuse or callback effects on capture.",
            verification="Managed differential continuation with explicitly equivalent mock backend state; strict periodic boundaries, uint wrap, signed durations, pending quotient, flag and voice query ordering.",
            integration=false,actualResumedGameplay=false,activeRenderedFrames=0,
            remaining="Authored subroutine/native resource-helper closure; actual loader preservation/reset, clock domain and transaction-safe canonical VM binding; backend independence and physical resources remain separate."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS caller730: {checks} checks/{timerCases} timer/{managerCases} manager cases; hash-matched numeric Save audit, no load admission.");
    }
}
