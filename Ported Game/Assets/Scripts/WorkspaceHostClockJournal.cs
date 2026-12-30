#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Recorded host observations for the forthcoming native timing policy.
// Not attached to GameSession or workspace savev4. Legacy replay is untouched.
internal sealed class WorkspaceHostClockJournal
{
    internal enum Purpose : byte { Manager, SleepOrigin, SystemClock, ClockSample, InputTimer, ShortSleep, CompletionTail, WaitCompletion, Rebase, ShortSleepCompletion, HeldInput, ConsumeInput, FlaggedInput, EdgeInput,
        BgmReadBase, BgmSetBaseAndPhysical, BgmStoreBase, BgmApplyPhysical, BgmStart, BgmStartLoop, BgmPlaying, BgmStop, VoiceEnded,
        RawMouseHeld, SuppressMouseEvent, ModalSleep, SoundQueryChannel, SoundQueryResult, TimedBranchSleep,
        BgmSetPaired,
        DataInitialization770,DataCompletion770,DataSave770 } //29 music;30..32 opt-in raw Data samples, workspace policy IDs.
    private readonly struct Observation
    {
        internal readonly int Input;
        internal readonly Purpose Purpose;
        internal readonly uint Value;
        internal readonly uint Repetitions;
        internal Observation(int input,Purpose purpose,uint value,uint repetitions=1)
        {Input=input;Purpose=purpose;Value=value;Repetitions=repetitions;}
    }
    // Workspace journal resource bound, not native timing. 100,000 (the first bound) ran out right after the first FIELD keyboard
    // approach (526: Manager/Edge/Held/WaitCompletion per-frame observations dominate), so a route to the first battle needs more.
    // 4,000,000 = 64 MiB in memory, ~36 MB serialized worst case. Run-length compression of repeated observations is the follow-up.
    private const int MaximumObservations=4_000_000;
    private const byte PolicyVersion=1;
    private const byte RawPolicyVersion770=2;
    private readonly List<Observation> observations=new();
    private bool developmentLiveUnrecorded,unrecordedDataSaves956;
    private readonly int activationInput;
    private readonly uint hostOrigin;
    private readonly ulong virtualOrigin;
    private readonly Sys4RawClockSource770 rawSource770;
    private WorkspaceHostClockJournal(int input,uint host,ulong virtualTime,Sys4RawClockSource770 rawSource=Sys4RawClockSource770.Unavailable)
    {activationInput=input;hostOrigin=host;virtualOrigin=virtualTime;rawSource770=rawSource;}
    internal int Count=>observations.Count;
    // Diagnostics only: observation count per purpose (no values), e.g. to explain a resource-bound stop.
    internal System.Collections.Generic.IReadOnlyDictionary<string,int> PurposeHistogram()
    {
        var result=new System.Collections.Generic.SortedDictionary<string,int>(StringComparer.Ordinal);
        foreach(var item in observations){var key=item.Purpose.ToString();result[key]=result.TryGetValue(key,out var c)?c+1:1;}
        return result;
    }
    internal int ActivationInput=>activationInput;
    internal ulong VirtualOrigin=>virtualOrigin;
    internal sealed class Clock
    {
        private readonly WorkspaceHostClockJournal journal;
        private readonly Func<uint>? sample;
        private readonly Action<uint>? sleep;
        private readonly Func<bool>? shortSleepCompleted;
        private readonly Action<uint>? sleepTail,modalSleep,timedBranchSleep;
        private readonly Func<IDisposable>? observationLease775;
        private bool rawTransactionActive778;
        private int consumed;
        private uint consumedRepetitions;
        private int lastInput;
        private uint lastHost;
        internal ulong Time {get;private set;}
        internal bool IsReplay=>sample==null;
        internal void StopRecordingForDevelopmentLive()
        {
            RequireNoDataTransaction778();
            if(IsReplay||journal.developmentLiveUnrecorded)throw new InvalidOperationException("Only a live development clock can detach its initialization journal once.");
            journal.developmentLiveUnrecorded=true;
        }
        // 956: a session that really saves needs the play time of the header
        // (430500) also after its journal was detached. The value still comes from
        // the same admitted raw source; only its journal row is missing, so such a
        // session keeps having no replay. Initialization and completion stay refused.
        internal void AllowUnrecordedDataSaves956()
        {
            if(dataSample974!=null)return;
            if(IsReplay||journal.rawSource770==Sys4RawClockSource770.Unavailable)throw new InvalidOperationException("Development saves require the live admitted raw clock.");
            journal.unrecordedDataSaves956=true;
        }
        // 974: a started development session runs on an accelerated or shifted clock without a journal. Its Data owner (play time)
        // still samples the real uptime, as native 4304C0 and 430500 do; the session's own time is not touched by it.
        private Func<uint>? dataSample974;
        internal void UseDataSource974(Func<uint> uptime)
        {
            if(uptime==null)throw new ArgumentNullException(nameof(uptime));
            if(IsReplay||!journal.developmentLiveUnrecorded||dataSample974!=null||journal.rawSource770!=Sys4RawClockSource770.Unavailable)throw new InvalidOperationException("A separate Data source is only for one unrecorded development clock.");
            dataSample974=uptime;
        }
        private uint ObserveData974(int input,Action? beforeSample,Action<uint,ulong>? publish,Action? fault)
        {
            if(input<lastInput)throw new InvalidDataException("Host-clock input order regressed.");
            rawTransactionActive778=true;
            try{beforeSample?.Invoke();uint raw=dataSample974!();publish?.Invoke(raw,Time);return raw;}
            catch{fault?.Invoke();throw;}
            finally{rawTransactionActive778=false;}
        }
        internal uint NativeSample=>lastHost;
        internal ISys4RecordedHostClock Bind(Func<int> inputIndex)=>new BoundClock(this,inputIndex);
        internal bool OwnsBinding(ISys4RecordedHostClock? binding)=>binding is BoundClock bound&&ReferenceEquals(bound.clock,this);
        internal ISys4NativeInputHost BindInput(Func<int> inputIndex,ISys4NativeInputHost? live=null,ISys4NativeDeviceBindingHost? replayBindings=null)
        {
            if(inputIndex==null)throw new ArgumentNullException(nameof(inputIndex));
            if(!IsReplay&&live==null)throw new ArgumentNullException(nameof(live));
            if(!IsReplay&&replayBindings!=null&&!ReferenceEquals(replayBindings,live))throw new InvalidOperationException("Recorded input bindings require same live device owner");
            return new BoundInput(this,inputIndex,live,IsReplay?replayBindings:live as ISys4NativeDeviceBindingHost);
        }
        internal ISys4NativeBgmFadeBackend BindBgm(Func<int> inputIndex,ISys4NativeBgmFadeBackend? live=null)
        {
            if(inputIndex==null)throw new ArgumentNullException(nameof(inputIndex));
            if(!IsReplay&&live==null)throw new ArgumentNullException(nameof(live));
            return new BoundBgm(this,inputIndex,live);
        }
        internal ISys4NativeSoundPlayingQuery BindSoundPlaying(Func<int> inputIndex,ISys4NativeSoundPlayingQuery? live=null)
        {
            if(inputIndex==null||!IsReplay&&live==null)throw new ArgumentNullException();
            return new BoundSoundPlaying(this,inputIndex,live);
        }
        private sealed class BoundSoundPlaying : ISys4RecordedNativeSoundPlayingQuery, ISys4NativeSoundLoopQuery968
        {
            private readonly Clock clock;private readonly Func<int> input;
            private readonly ISys4NativeSoundPlayingQuery? live;
            internal BoundSoundPlaying(Clock clock,Func<int> input,ISys4NativeSoundPlayingQuery? live)
            {this.clock=clock;this.input=input;this.live=live;}
            public int Query(int channel)
            {
                var index=input();clock.PrepareAudio(index,2);
                clock.Next(index,Purpose.SoundQueryChannel,unchecked((uint)channel));
                return unchecked((int)clock.Next(index,Purpose.SoundQueryResult,
                    clock.IsReplay?null:unchecked((uint)live!.Query(channel))).Value);
            }
            // The refill worker changes this count, so it is recorded like the playing word. The mark in the channel word keeps both questions apart.
            private const uint LoopMark=0x24700000;
            public int QueryLoops968(int channel)
            {
                var count=clock.IsReplay?null:live as ISys4NativeSoundLoopQuery968??throw new NotSupportedException("The Sound owner has no loop count.");
                var index=input();clock.PrepareAudio(index,2);
                clock.Next(index,Purpose.SoundQueryChannel,LoopMark|unchecked((uint)channel));
                return unchecked((int)clock.Next(index,Purpose.SoundQueryResult,
                    count==null?null:unchecked((uint)count.QueryLoops968(channel))).Value);
            }
        }
        internal bool VoiceEnded(int input,Func<bool>? live=null)
        {
            PrepareAudio(input,1);
            if(!IsReplay&&live==null)throw new ArgumentNullException(nameof(live));
            return Next(input,Purpose.VoiceEnded,IsReplay?null:live!()?1u:0u).Value!=0;
        }
        // Audio and input share the clock's operation order. Queries retain actual
        // backend completion; commands replay without touching physical devices.
        private sealed class BoundBgm : ISys4NativeBgmFadeBackend,ISys4NativePairedMusicVolume
        {
            private readonly Clock clock;private readonly Func<int> input;
            private readonly ISys4NativeBgmFadeBackend? live;
            private readonly ISys4NativePairedMusicVolume? paired;
            internal BoundBgm(Clock clock,Func<int> input,ISys4NativeBgmFadeBackend? live)
            {this.clock=clock;this.input=input;this.live=live;paired=live as ISys4NativePairedMusicVolume;}
            // Only a live music base with backend selection has a paired slot; other backends record nothing,
            // so their journals are unchanged. Replay has no live owner and cannot reproduce a paired write.
            public bool HasPairedVolume=>paired!=null;
            public void SetPairedVolume(int volume)
            {
                if(paired==null)throw new InvalidOperationException("Paired music volume requires a live music base.");
                Command(Purpose.BgmSetPaired,volume);
            }
            public int ReadStoredBaseVolume()
            {
                var index=input();clock.PrepareAudio(index,1);
                return unchecked((int)clock.Next(index,Purpose.BgmReadBase,
                    clock.IsReplay?null:unchecked((uint)live!.ReadStoredBaseVolume())).Value);
            }
            public bool IsPlaying()
            {
                var index=input();clock.PrepareAudio(index,1);
                return clock.Next(index,Purpose.BgmPlaying,clock.IsReplay?null:live!.IsPlaying()?1u:0u).Value!=0;
            }
            private void Command(Purpose purpose,int value)
            {
                var index=input();clock.PrepareAudio(index,1);
                clock.Next(index,purpose,unchecked((uint)value));
                if(clock.IsReplay)return;
                // Fade updates are gameplay work. Avoid a captured delegate on
                // every physical-gain command while retaining exact ordering.
                switch(purpose)
                {
                    case Purpose.BgmSetBaseAndPhysical:live!.SetBaseAndPhysicalVolume(value);break;
                    case Purpose.BgmStoreBase:live!.StoreBaseVolume(value);break;
                    case Purpose.BgmApplyPhysical:live!.ApplyPhysicalVolume(value);break;
                    case Purpose.BgmStop:live!.Stop();break;
                    case Purpose.BgmSetPaired:paired!.SetPairedVolume(value);break;
                    default:throw new InvalidOperationException("Invalid BGM command purpose.");
                }
            }
            public void SetBaseAndPhysicalVolume(int volume)=>Command(Purpose.BgmSetBaseAndPhysical,volume);
            public void StoreBaseVolume(int volume)=>Command(Purpose.BgmStoreBase,volume);
            public void ApplyPhysicalVolume(int volume)=>Command(Purpose.BgmApplyPhysical,volume);
            public void Stop()=>Command(Purpose.BgmStop,0);
            public void Start(int soundId,int loopMode)
            {
                var index=input();clock.PrepareAudio(index,2);
                clock.Next(index,Purpose.BgmStart,unchecked((uint)soundId));
                clock.Next(index,Purpose.BgmStartLoop,unchecked((uint)loopMode));
                if(!clock.IsReplay)live!.Start(soundId,loopMode);
            }
        }
        private void PrepareAudio(int input,int count)
        {
            RequireNoDataTransaction778();
            if(input<lastInput)throw new InvalidDataException("Host-clock input order regressed.");
            ConsumeRebases(input);
            // Reject before a query or command can have an external effect.
            if(!IsReplay&&!journal.developmentLiveUnrecorded&&journal.observations.Count>MaximumObservations-count)
                throw new InvalidOperationException("Host-clock observation limit exceeded.");
        }
        private sealed class BoundInput : ISys4NativeDeviceInputHost,ISys4NativeDeviceBindingHost
        {
            private readonly Clock clock;private readonly Func<int> inputIndex;
            private readonly ISys4NativeInputHost? live;
            private readonly ISys4NativeDeviceBindingHost? bindings;
            internal BoundInput(Clock clock,Func<int> inputIndex,ISys4NativeInputHost? live,ISys4NativeDeviceBindingHost? bindings)
            {this.clock=clock;this.inputIndex=inputIndex;this.live=live;this.bindings=bindings;}
            public bool BindingsAvailable=>bindings?.BindingsAvailable==true;
            public bool TryBindScanCode(int action,int scan,out string? error){error=null;return bindings!=null&&bindings.TryBindScanCode(action,scan,out error);}
            public bool TryBindMouse(int action,int index,out string? error){error=null;return bindings!=null&&bindings.TryBindMouse(action,index,out error);}
            public uint ReadHeldActionMask()=>clock.Input(inputIndex(),Purpose.HeldInput,live);
            public void ConsumeEdges()=>clock.Input(inputIndex(),Purpose.ConsumeInput,live);
            public uint ReadFlaggedActionMask()=>clock.Input(inputIndex(),Purpose.FlaggedInput,live);
            public uint ReadConsumingActionMask()=>clock.Input(inputIndex(),Purpose.EdgeInput,live);
            public uint ReadRawMouseHeldMask()=>clock.Input(inputIndex(),Purpose.RawMouseHeld,live);
            public void SuppressNextMouseEvent()=>clock.Input(inputIndex(),Purpose.SuppressMouseEvent,live);
        }
        private sealed class BoundClock : ISys4RecordedHostClock,ISys4RecordedRawDataTransaction778
        {
            internal readonly Clock clock;
            private readonly Func<int> inputIndex;
            internal BoundClock(Clock clock,Func<int> inputIndex)
            {this.clock=clock;this.inputIndex=inputIndex??throw new ArgumentNullException(nameof(inputIndex));}
            public ulong Time=>clock.Time;
            public uint Observe(Sys4ClockOperation operation)=>clock.Observe(inputIndex(),(Purpose)operation);
            public Sys4RawClockSource770 RawSource770=>clock.dataSample974!=null?Sys4RawClockSource770.NativeWinmmTimeGetTime:clock.journal.rawSource770;
            public uint ObserveRaw770(Sys4DataClockOperation770 operation)=>clock.ObserveRaw770(inputIndex(),(Purpose)operation);
            public uint ObserveData778(Sys4DataClockOperation770 operation,Action beforeSample,Action<uint,ulong> publish,Action fault)
            {
                if(beforeSample==null||publish==null||fault==null)throw new ArgumentNullException();
                return clock.ObserveRawCore778(inputIndex(),(Purpose)operation,beforeSample,publish,fault);
            }
            public void Sleep(Sys4ClockOperation operation,int milliseconds)=>clock.Sleep(inputIndex(),(Purpose)operation,milliseconds);
            public bool ShortSleepCompleted()=>clock.CheckShortSleepCompletion(inputIndex());
        }
        internal Clock(WorkspaceHostClockJournal journal,Func<uint>? sample,Action<uint>? sleep,Func<bool>? shortSleepCompleted=null,Action<uint>? sleepTail=null,Action<uint>? modalSleep=null,Action<uint>? timedBranchSleep=null,Func<IDisposable>? observationLease775=null)
        {this.journal=journal;this.sample=sample;this.sleep=sleep;this.shortSleepCompleted=shortSleepCompleted;this.sleepTail=sleepTail??sleep;this.modalSleep=modalSleep??sleep;this.timedBranchSleep=timedBranchSleep??sleep;lastInput=journal.activationInput;
            this.observationLease775=observationLease775;lastHost=journal.hostOrigin;Time=journal.virtualOrigin;}
        private Observation Next(int input,Purpose purpose,uint? value,bool rawCommit778=false)
        {
            if(rawTransactionActive778&&!rawCommit778)throw new InvalidOperationException("A Data publication cannot reenter its recorded clock.");
            if(input<lastInput)throw new InvalidDataException("Host-clock input order regressed.");
            if(IsReplay)
            {
                if(consumed>=journal.observations.Count)throw new InvalidDataException("Host-clock observation missing.");
                var item=journal.observations[consumed];
                if(item.Input!=input||item.Purpose!=purpose||value.HasValue&&item.Value!=value.Value)
                    throw new InvalidDataException("Host-clock operation/order differs.");
                consumedRepetitions++;
                if(consumedRepetitions==item.Repetitions){consumed++;consumedRepetitions=0;}
                lastInput=input;return item;
            }
            if(journal.developmentLiveUnrecorded)
            {lastInput=input;return new Observation(input,purpose,value!.Value);}
            if(purpose==Purpose.FlaggedInput&&journal.observations.Count!=0)
            {
                var previous=journal.observations[journal.observations.Count-1];
                if(previous.Input==input&&previous.Purpose==purpose&&previous.Value==value&&previous.Repetitions<uint.MaxValue)
                {
                    var repeated=new Observation(input,purpose,value!.Value,previous.Repetitions+1);
                    journal.observations[journal.observations.Count-1]=repeated;lastInput=input;return repeated;
                }
            }
            if(journal.observations.Count>=MaximumObservations)throw new InvalidOperationException("Host-clock observation limit exceeded.");
            var observation=new Observation(input,purpose,value!.Value);
            journal.observations.Add(observation);lastInput=input;return observation;
        }
        internal uint Observe(int input,Purpose purpose)
        {
            RequireNoDataTransaction778();
            if(purpose is Purpose.ShortSleep or Purpose.CompletionTail or Purpose.Rebase or Purpose.ShortSleepCompletion||purpose>Purpose.ShortSleepCompletion)
                throw new ArgumentException("Sleep requests are not clock samples.",nameof(purpose));
            if(input<lastInput)throw new InvalidDataException("Host-clock input order regressed.");
            using var lease=observationLease775?.Invoke();
            ConsumeRebases(input);
            var observation=Next(input,purpose,IsReplay?null:sample!());
            Time=unchecked(Time+unchecked(observation.Value-lastHost));
            lastHost=observation.Value;
            return unchecked((uint)Time);
        }
        internal uint ObserveRaw770(int input,Purpose purpose)
            =>ObserveRawCore778(input,purpose,null,null,null);
        private void RequireNoDataTransaction778()
        {if(rawTransactionActive778)throw new InvalidOperationException("A Data publication cannot reenter its recorded clock.");}
        private uint ObserveRawCore778(int input,Purpose purpose,Action? beforeSample,Action<uint,ulong>? publish,Action? fault)
        {
            RequireNoDataTransaction778();
            if(purpose is not (Purpose.DataInitialization770 or Purpose.DataCompletion770 or Purpose.DataSave770))
                throw new ArgumentException("A raw Data observation requires its explicit operation.",nameof(purpose));
            if(dataSample974!=null)return ObserveData974(input,beforeSample,publish,fault);
            if(journal.rawSource770==Sys4RawClockSource770.Unavailable||journal.developmentLiveUnrecorded&&!(journal.unrecordedDataSaves956&&purpose==Purpose.DataSave770))
                throw new InvalidOperationException("Recorded raw Data-clock provenance is unavailable.");
            if(input<lastInput)throw new InvalidDataException("Host-clock input order regressed.");
            // Refuse before an external query. Ordinary normalized observations
            // retain their existing policy and byte representation.
            if(!IsReplay&&journal.observations.Count>=MaximumObservations)
                throw new InvalidOperationException("Host-clock observation limit exceeded.");
            // Replay mismatch must refuse before native pre-sample Data stores.
            // Raw rows are not run-length compressed and never consume rebases.
            if(IsReplay&&(consumed>=journal.observations.Count||
                journal.observations[consumed].Input!=input||journal.observations[consumed].Purpose!=purpose))
                throw new InvalidDataException("Host-clock raw operation/order differs or is missing.");
            rawTransactionActive778=true;
            try
            {
                using var lease=observationLease775?.Invoke();
                try
                {
                    beforeSample?.Invoke();
                    var observation=Next(input,purpose,IsReplay?null:sample!(),true);
                    Time=unchecked(Time+unchecked(observation.Value-lastHost));
                    lastHost=observation.Value;
                    publish?.Invoke(observation.Value,Time);
                    return observation.Value;
                }
                catch(Exception original)
                {
                    // A row may already have advanced. Poison the owning Data
                    // component rather than pretending to roll back host time.
                    try{fault?.Invoke();}
                    catch(Exception faultError){throw new AggregateException(original,faultError);}
                    throw;
                }
            }
            finally{rawTransactionActive778=false;}
        }
        internal void Sleep(int input,Purpose purpose,int milliseconds)
        {
            RequireNoDataTransaction778();
            if(purpose is not (Purpose.ShortSleep or Purpose.CompletionTail or Purpose.ModalSleep or Purpose.TimedBranchSleep))
                throw new ArgumentException("Clock samples are not sleep requests.",nameof(purpose));
            if(purpose==Purpose.ShortSleep&&(milliseconds<0||milliseconds>=10)||
                purpose==Purpose.CompletionTail&&(milliseconds<1||milliseconds>4)||
                purpose==Purpose.ModalSleep&&milliseconds!=0||
                purpose==Purpose.TimedBranchSleep&&(milliseconds<0||milliseconds>=50))
                throw new ArgumentOutOfRangeException(nameof(milliseconds),"Authored sleep kind/duration is unsupported.");
            if(input<lastInput)throw new InvalidDataException("Host-clock input order regressed.");
            ConsumeRebases(input);
            Next(input,purpose,(uint)milliseconds);
            if(!IsReplay)
            {
                var callback=purpose switch {Purpose.CompletionTail=>sleepTail,Purpose.ModalSleep=>modalSleep,Purpose.TimedBranchSleep=>timedBranchSleep,_=>sleep};
                callback!((uint)milliseconds);
            }
            // Native Sleep does not sample timeGetTime. The next actual sample
            // supplies elapsed time; never invent exact duration or count twice.
        }
        internal void RequireConsumed()
        {
            if(!IsReplay||consumed!=journal.observations.Count)
                throw new InvalidDataException("Host-clock replay has unconsumed observations.");
        }
        internal void RequireConsumed(int input)
        {ConsumeRebases(input);RequireConsumed();}
        internal bool CheckShortSleepCompletion(int input)
        {
            RequireNoDataTransaction778();
            if(input<lastInput)throw new InvalidDataException("Host-clock input order regressed.");
            ConsumeRebases(input);
            var observation=Next(input,Purpose.ShortSleepCompletion,
                IsReplay?null:(shortSleepCompleted?.Invoke()??true)?1u:0u);
            return observation.Value!=0;
        }
        private uint Input(int input,Purpose purpose,ISys4NativeInputHost? live)
        {
            RequireNoDataTransaction778();
            if(input<lastInput)throw new InvalidDataException("Host-clock input order regressed.");
            ConsumeRebases(input);
            if(IsReplay)return Next(input,purpose,purpose is Purpose.ConsumeInput or Purpose.SuppressMouseEvent?0u:null).Value;
            // Consuming edges has host effects: reject capacity/order first.
            if(!journal.developmentLiveUnrecorded&&journal.observations.Count>=MaximumObservations)
                throw new InvalidOperationException("Host-clock observation limit exceeded.");
            uint value;
            if(purpose==Purpose.HeldInput)value=live!.ReadHeldActionMask();
            else if(purpose==Purpose.FlaggedInput)value=(live as ISys4NativeFlaggedInputHost??
                throw new InvalidOperationException("Flagged input host is unavailable.")).ReadFlaggedActionMask();
            else if(purpose==Purpose.EdgeInput)value=(live as ISys4NativeFlaggedInputHost??
                throw new InvalidOperationException("Consuming input host is unavailable.")).ReadConsumingActionMask();
            else if(purpose==Purpose.RawMouseHeld)value=(live as ISys4NativeDeviceInputHost??
                throw new InvalidOperationException("Physical mouse host is unavailable.")).ReadRawMouseHeldMask();
            else if(purpose==Purpose.SuppressMouseEvent)
            {
                (live as ISys4NativeDeviceInputHost??throw new InvalidOperationException("Physical mouse host is unavailable.")).SuppressNextMouseEvent();value=0;
            }
            else {live!.ConsumeEdges();value=0;}
            return Next(input,purpose,value).Value;
            // Input observations do not sample or age the VM clock. ConsumeInput
            // records the native discard operation, not a fabricated action mask.
        }
        private void ConsumeRebases(int input)
        {
            if(!IsReplay)return;
            while(consumed<journal.observations.Count&&journal.observations[consumed].Purpose==Purpose.Rebase&&
                journal.observations[consumed].Input<=input)
            {
                // A restore can occur after the final operation of the preceding
                // input. Consume that boundary before the next input's operation;
                // ordinary observations still require their exact input index.
                var item=Next(journal.observations[consumed].Input,Purpose.Rebase,null);
                lastHost=item.Value; // Restored pause time is not gameplay elapsed.
            }
        }
        internal Clock Resume(int input,Func<uint> sample,Action<uint> sleep,Func<bool>? shortSleepCompleted=null,Action<uint>? sleepTail=null,Action<uint>? modalSleep=null,Action<uint>? timedBranchSleep=null)
        {
            if(sample==null)throw new ArgumentNullException(nameof(sample));
            if(sleep==null)throw new ArgumentNullException(nameof(sleep));
            // An arbitrary replacement delegate/rebase cannot establish the
            // original raw epoch. A typed native resume contract is still R15.
            if(journal.rawSource770!=Sys4RawClockSource770.Unavailable)
                throw new InvalidOperationException("Raw Data-clock resume provenance is not established.");
            if(input<lastInput)throw new InvalidDataException("Host-clock input order regressed.");
            RequireConsumed(input);
            var resumed=new Clock(journal,sample,sleep,shortSleepCompleted,sleepTail,modalSleep,timedBranchSleep){Time=Time,lastHost=lastHost,lastInput=lastInput};
            var observation=resumed.Next(input,Purpose.Rebase,sample());
            resumed.lastHost=observation.Value;
            return resumed;
        }
    }
    internal static (WorkspaceHostClockJournal Journal,Clock Clock) Record(int input,ulong virtualTime,
        Func<uint> sample,Action<uint> sleep,Func<bool>? shortSleepCompleted=null,Action<uint>? sleepTail=null,Action<uint>? modalSleep=null,Action<uint>? timedBranchSleep=null)
    {
        if(input<0)throw new ArgumentOutOfRangeException(nameof(input));
        if(sample==null)throw new ArgumentNullException(nameof(sample));
        if(sleep==null)throw new ArgumentNullException(nameof(sleep));
        var journal=new WorkspaceHostClockJournal(input,sample(),virtualTime);
        return (journal,new Clock(journal,sample,sleep,shortSleepCompleted,sleepTail,modalSleep,timedBranchSleep));
    }
    // Explicit opt-in seam. Native admission is supplied only by the owned
    // Sys4NativeTimingHost factory; fixtures must label SyntheticTest. Existing
    // Record/default/development clocks remain policy1 with no raw capability.
    internal static (WorkspaceHostClockJournal Journal,Clock Clock) RecordRaw770(int input,ulong virtualTime,
        Sys4RawClockSource770 source,Func<uint> sample,Action<uint> sleep,Func<bool>? shortSleepCompleted=null,
        Action<uint>? sleepTail=null,Action<uint>? modalSleep=null,Action<uint>? timedBranchSleep=null,Func<IDisposable>? observationLease775=null)
    {
        if(input<0)throw new ArgumentOutOfRangeException(nameof(input));
        if(source is not (Sys4RawClockSource770.NativeWinmmTimeGetTime or Sys4RawClockSource770.SyntheticTest))
            throw new ArgumentException("An explicit raw clock source is required.",nameof(source));
        if(sample==null)throw new ArgumentNullException(nameof(sample));
        if(sleep==null)throw new ArgumentNullException(nameof(sleep));
        using var lease=observationLease775?.Invoke();
        var journal=new WorkspaceHostClockJournal(input,sample(),virtualTime,source);
        return (journal,new Clock(journal,sample,sleep,shortSleepCompleted,sleepTail,modalSleep,timedBranchSleep,observationLease775));
    }
    internal Clock Replay()=>developmentLiveUnrecorded?throw new InvalidOperationException("Development live continuation is not a replay journal."):new(this,null,null);
    private static void Validate(Observation observation,int previousInput,int inputCount,Sys4RawClockSource770 rawSource)
    {
        if(observation.Input<previousInput||observation.Input>inputCount||observation.Purpose>Purpose.DataSave770||
            observation.Purpose>=Purpose.DataInitialization770&&rawSource==Sys4RawClockSource770.Unavailable||
            observation.Purpose==Purpose.Rebase&&rawSource!=Sys4RawClockSource770.Unavailable||
            observation.Repetitions==0||observation.Purpose!=Purpose.FlaggedInput&&observation.Repetitions!=1||
            observation.Purpose==Purpose.ConsumeInput&&observation.Value!=0||
            observation.Purpose==Purpose.ShortSleepCompletion&&observation.Value>1||
            observation.Purpose is Purpose.BgmPlaying or Purpose.VoiceEnded&&observation.Value>1||
            observation.Purpose==Purpose.BgmStop&&observation.Value!=0||
            observation.Purpose==Purpose.RawMouseHeld&&observation.Value>3||
            observation.Purpose is Purpose.SuppressMouseEvent or Purpose.ModalSleep&&observation.Value!=0||
            observation.Purpose==Purpose.ShortSleep&&observation.Value>=10||
            observation.Purpose==Purpose.TimedBranchSleep&&observation.Value>=50||
            observation.Purpose==Purpose.CompletionTail&&(observation.Value<1||observation.Value>4))
            throw new InvalidDataException("Host-clock observation is invalid.");
    }
    private void ValidateAudioPairs()
    {
        for(var index=0;index<observations.Count;index++)
        {
            var item=observations[index];
            if(item.Purpose==Purpose.BgmStart)
            {
                if(index+1>=observations.Count||observations[index+1].Purpose!=Purpose.BgmStartLoop||
                    observations[index+1].Input!=item.Input)
                    throw new InvalidDataException("BGM start loop observation is missing.");
                index++;
            }
            else if(item.Purpose==Purpose.BgmStartLoop)
                throw new InvalidDataException("BGM start loop observation has no start.");
            else if(item.Purpose==Purpose.SoundQueryChannel)
            {
                if(index+1>=observations.Count||observations[index+1].Purpose!=Purpose.SoundQueryResult||
                    observations[index+1].Input!=item.Input)
                    throw new InvalidDataException("Sound channel result observation is missing.");
                index++;
            }
            else if(item.Purpose==Purpose.SoundQueryResult)
                throw new InvalidDataException("Sound channel result observation has no channel.");
        }
    }
    internal void Write(BinaryWriter writer,int inputCount)
    {
        if(developmentLiveUnrecorded)throw new InvalidOperationException("Development live continuation has no save/replay journal.");
        if(activationInput<0||activationInput>inputCount||observations.Count>MaximumObservations)
            throw new InvalidDataException("Host-clock activation/count is invalid.");
        var previous=activationInput;
        foreach(var item in observations){Validate(item,previous,inputCount,rawSource770);previous=item.Input;}
        ValidateAudioPairs();
        writer.Write(rawSource770==Sys4RawClockSource770.Unavailable?PolicyVersion:RawPolicyVersion770);
        if(rawSource770!=Sys4RawClockSource770.Unavailable)writer.Write((byte)rawSource770);
        writer.Write(activationInput);writer.Write(hostOrigin);
        writer.Write(virtualOrigin);writer.Write(observations.Count);
        foreach(var item in observations)
        {
            writer.Write(item.Input);writer.Write((byte)item.Purpose);writer.Write(item.Value);
            if(item.Purpose==Purpose.FlaggedInput)writer.Write(item.Repetitions);
        }
    }
    internal static WorkspaceHostClockJournal Read(BinaryReader reader,int inputCount)
    {
        var version=reader.ReadByte();
        if(version!=PolicyVersion&&version!=RawPolicyVersion770)throw new InvalidDataException("Host-clock policy version unsupported.");
        var rawSource=version==RawPolicyVersion770?(Sys4RawClockSource770)reader.ReadByte():Sys4RawClockSource770.Unavailable;
        if(version==RawPolicyVersion770&&rawSource is not (Sys4RawClockSource770.NativeWinmmTimeGetTime or Sys4RawClockSource770.SyntheticTest))
            throw new InvalidDataException("Host-clock raw source unsupported.");
        var input=reader.ReadInt32();var host=reader.ReadUInt32();var virtualTime=reader.ReadUInt64();var count=reader.ReadInt32();
        if(input<0||input>inputCount||count<0||count>MaximumObservations)
            throw new InvalidDataException("Host-clock activation/count is invalid.");
        var journal=new WorkspaceHostClockJournal(input,host,virtualTime,rawSource);var previous=input;
        for(var index=0;index<count;index++)
        {
            var itemInput=reader.ReadInt32();var purpose=(Purpose)reader.ReadByte();var value=reader.ReadUInt32();
            var item=new Observation(itemInput,purpose,value,purpose==Purpose.FlaggedInput?reader.ReadUInt32():1);
            Validate(item,previous,inputCount,rawSource);previous=item.Input;journal.observations.Add(item);
        }
        journal.ValidateAudioPairs();return journal;
    }
}
}
