#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{
// Backend observations are replay inputs. Gameplay and RNG remain script-owned.
public sealed class WorkspaceMovieJournal
{
    private enum Kind : byte { Load, Configure, Schedule, Current, Stop, Started, Retired, HostWork, ManagerPolicy, NativeGraphicsWait, NativeMoviePolicy, NativeEffects, NativeMovieAudio,DirectSubmit,DirectComplete }
    private sealed class Item
    {
        internal Kind Kind; internal int Surface, A, B; internal long Update;
        internal uint Clock; internal double Seconds; internal string Hash = "";
    }
    private const int MaximumObservations = 100000; // Workspace resource bound.
    private readonly List<Item> items = new();
    private bool restoreFrameOnly817;
    internal static WorkspaceMovieJournal CreateRestoreFrameOnly817()=>new WorkspaceMovieJournal{restoreFrameOnly817=true};
    public int Count => items.Count;
    internal bool HasRetainedPicture => items.Exists(i=>i.Kind==Kind.Retired&&(i.A&3)==2);
    internal void Clear() => items.Clear();
    internal ISys4MovieRuntime Record(Sys4Vm vm,IReadOnlyVfs vfs,ISys4MovieRuntime backend,long update=0)
        => restoreFrameOnly817?throw new NotSupportedException("Restore frame-only owner has no playback recording grant."):new Runtime(this,vm,vfs,backend,false,update);
    internal ISys4MovieRuntime Replay(Sys4Vm vm,IReadOnlyVfs vfs) => restoreFrameOnly817?throw new NotSupportedException("Restore frame-only owner has no playback replay grant."):new Runtime(this,vm,vfs,null,true,0);
    internal ISys4MovieRuntime RecordFreshNative(Sys4Vm vm,IReadOnlyVfs vfs,ISys4MovieRuntime backend)
    {
        // 667: a fresh session starts at process start (VM+5927C=1) or after a native 0x009 engine reset (0); both are untouched roots.
        if(restoreFrameOnly817||items.Count!=0||!vm.TryReadNativeInitialRootRun(out var first)||first is not (0 or 1)||
            backend is not ISys4NativeDirectMovieRuntime||backend is not ISys4NativeMovieEffectsRuntime {NativeGraphicsWaitEnabled:true})
            throw new InvalidOperationException("Fresh native movie recording requires untouched root/native backend policy.");
        if(backend is ISys4AuthoredMoviePass {DeferInstructionContinuation:true})
            items.Add(new Item{Kind=Kind.ManagerPolicy,A=1});
        items.Add(new Item{Kind=Kind.NativeMoviePolicy,A=1});
        return new Runtime(this,vm,vfs,backend,false,0);
    }
    // 963: ordinary playback in a restored session. Nothing is kept: this journal can be neither written nor replayed (817).
    internal ISys4MovieRuntime RecordRestored963(Sys4Vm vm,IReadOnlyVfs vfs,ISys4MovieRuntime backend)
    {
        if(!restoreFrameOnly817||items.Count!=0||!vm.TryReadNativeInitialRootRun(out _)||
            backend is not ISys4NativeDirectMovieRuntime||backend is not ISys4NativeMovieEffectsRuntime {NativeGraphicsWaitEnabled:true})
            throw new InvalidOperationException("Restored movie playback requires an unused restore journal and native backend policy.");
        if(backend is ISys4AuthoredMoviePass {DeferInstructionContinuation:true})
            items.Add(new Item{Kind=Kind.ManagerPolicy,A=1});
        items.Add(new Item{Kind=Kind.NativeMoviePolicy,A=1});
        return new Runtime(this,vm,vfs,backend,false,0);
    }
    internal void Write(BinaryWriter writer)
    {
        if(restoreFrameOnly817)throw new NotSupportedException("Restore frame-only movie ownership needs versioned persistence before writing.");
        writer.Write(items.Count);
        foreach(var i in items)
        {
            writer.Write((byte)i.Kind);writer.Write(i.Surface);writer.Write(i.A);writer.Write(i.B);
            writer.Write(i.Update);writer.Write(i.Clock);writer.Write(i.Seconds);
            if(i.Kind==Kind.Load)
                for(var n=0;n<32;n++)writer.Write(Convert.ToByte(i.Hash.Substring(n*2,2),16));
        }
    }
    internal static WorkspaceMovieJournal Read(BinaryReader reader)
    {
        var value=new WorkspaceMovieJournal();var count=reader.ReadInt32();
        if(count<0||count>MaximumObservations)throw new InvalidDataException("Movie observation count invalid.");
        for(var n=0;n<count;n++)
        {
            var i=new Item {Kind=(Kind)reader.ReadByte(),Surface=reader.ReadInt32(),A=reader.ReadInt32(),B=reader.ReadInt32(),
                Update=reader.ReadInt64(),Clock=reader.ReadUInt32(),Seconds=reader.ReadDouble()};
            if(i.Kind>Kind.DirectComplete||i.Update<0||double.IsNaN(i.Seconds)||double.IsInfinity(i.Seconds))
                throw new InvalidDataException("Movie observation invalid.");
            if(i.Kind==Kind.ManagerPolicy&&(i.Surface!=0||i.A is not (0 or 1)||i.B!=0||i.Update!=0||i.Clock!=0||i.Seconds!=0))
                throw new InvalidDataException("Movie manager policy invalid.");
            if(i.Kind==Kind.NativeGraphicsWait&&(i.Surface!=0||i.A is not (0 or 1)||i.B!=0||i.Seconds!=0))
                throw new InvalidDataException("Native movie wait observation invalid.");
            if(i.Kind==Kind.NativeMoviePolicy&&(i.Surface!=0||i.A!=1||i.B!=0||i.Update!=0||i.Clock!=0||i.Seconds!=0))
                throw new InvalidDataException("Native movie policy invalid.");
            if(i.Kind==Kind.NativeEffects&&(i.Surface!=0||i.A is not (0 or 1)||i.B!=0||i.Seconds!=0))
                throw new InvalidDataException("Native movie effects observation invalid.");
            if(i.Kind==Kind.NativeMovieAudio&&(i.B is not (0 or 1)||i.Seconds!=0))
                throw new InvalidDataException("Native movie audio observation invalid.");
            if(i.Kind==Kind.DirectSubmit&&(i.B!=0||i.Seconds!=0)||i.Kind==Kind.DirectComplete&&(i.A is not (0 or 1)||i.Seconds!=0))
                throw new InvalidDataException("Native direct Run observation invalid.");
            if(i.Kind==Kind.Load)
            {
                var hash=reader.ReadBytes(32);if(hash.Length!=32)throw new EndOfStreamException();
                i.Hash=BitConverter.ToString(hash).Replace("-","");
            }
            value.items.Add(i);
        }
        return value;
    }
    internal static void RequireConsumed(ISys4MovieRuntime runtime)
    {
        if(runtime is Runtime r&&r.index!=r.journal.items.Count)
            throw new InvalidDataException("Movie replay has unconsumed observations.");
    }
    internal static long UpdateOrdinal(ISys4MovieRuntime runtime)=>runtime is Runtime r?r.update:0;
    private sealed class Runtime : ISys4MovieRuntime, ISys4MovieHostWork,ISys4AuthoredMoviePass,ISys4RecordedNativeMovieEffectsRuntime,ISys4NativeDirectMovieRuntime
    {
        internal readonly WorkspaceMovieJournal journal;
        internal int index;internal long update;
        private readonly Sys4Vm vm;private readonly IReadOnlyVfs vfs;
        private readonly ISys4MovieRuntime? backend;private readonly bool replay;
        private bool activated;
        private bool hostWork;
        private bool nativeMoviePolicy;
        public bool DeferInstructionContinuation{get;private set;}
        public bool HasPendingHostWork=>replay?hostWork:backend is ISys4MovieHostWork work&&work.HasPendingHostWork;
        private readonly Dictionary<int,int> flags=new();
        private readonly Dictionary<int,Sys4MovieSurfaceBinding> bindings=new();
        private int? directSurface;
        internal Runtime(WorkspaceMovieJournal journal,Sys4Vm vm,IReadOnlyVfs vfs,ISys4MovieRuntime? backend,bool replay,long update)
        {
            this.journal=journal;this.vm=vm;this.vfs=vfs;this.backend=backend;this.replay=replay;this.update=update;activated=update!=0;
            if(!replay)foreach(var item in journal.items)
            {
                if(item.Kind==Kind.ManagerPolicy)DeferInstructionContinuation=item.A!=0;
                if(item.Kind==Kind.NativeMoviePolicy)nativeMoviePolicy=true;
            }
        }
        private void Add(Item item)
        {
            if(journal.restoreFrameOnly817)return; // 963
            if(journal.items.Count>=MaximumObservations)throw new InvalidOperationException("Movie observation limit exceeded.");
            journal.items.Add(item);
        }
        private Item Next(Kind kind,int surface)
        {
            if(index>=journal.items.Count)throw new InvalidDataException("Movie replay observation missing.");
            var item=journal.items[index++];
            if(item.Kind!=kind||item.Surface!=surface)throw new InvalidDataException("Movie replay operation/order differs.");
            return item;
        }
        private ISys4NativeDirectMovieRuntime DirectBackend()
        {
            if(replay)throw new NotSupportedException("Canonical native movie replay requires full producer/source/picture persistence.");
            return backend as ISys4NativeDirectMovieRuntime??throw new InvalidOperationException("Native direct movie backend is unavailable.");
        }
        bool ISys4NativeDirectMovieRuntime.OwnsCanonicalDestination(Sys4Vm candidate,Sys4NativeSurfaceGeometryRegistry? sources,int slot)=>
            !replay&&ReferenceEquals(candidate,vm)&&DirectBackend().OwnsCanonicalDestination(candidate,sources,slot);
        void ISys4NativeModalMovieBank.ValidateModalBank()=>DirectBackend().ValidateModalBank();
        bool ISys4NativeModalMovieBank.HasModalOwner(int slot)=>DirectBackend().HasModalOwner(slot);
        System.Threading.Tasks.Task ISys4NativeModalMovieBank.CancelModalOwner(int slot)=>DirectBackend().CancelModalOwner(slot);
        void ISys4NativeDirectMovieRuntime.SubmitNativeDirectStart(int slot,int value)
        {
            if(!nativeMoviePolicy||directSurface.HasValue||journal.items.Count>=MaximumObservations)
                throw new InvalidOperationException("Recorded direct Run requires native idle policy and journal capacity.");
            DirectBackend().SubmitNativeDirectStart(slot,value);directSurface=slot;
            Add(new Item{Kind=Kind.DirectSubmit,Surface=slot,A=value,Update=update,Clock=unchecked((uint)vm.TimerState.VirtualTimeMilliseconds)});
        }
        bool ISys4NativeDirectMovieRuntime.CompleteNativeDirectStart()
        {
            if(!directSurface.HasValue||journal.items.Count>MaximumObservations-2)
                throw new InvalidOperationException("Recorded direct Run acknowledgment is absent or journal full.");
            var slot=directSurface.Value;var before=CapturePlaying();
            var complete=DirectBackend().CompleteNativeDirectStart();
            var clock=unchecked((uint)vm.TimerState.VirtualTimeMilliseconds);
            Add(new Item{Kind=Kind.DirectComplete,Surface=slot,A=complete?1:0,Update=update,Clock=clock});
            RecordPlaying(before,clock);if(complete)directSurface=null;return complete;
        }
        bool ISys4NativeMovieWaitRuntime.QueryNativeGraphicsWaitPending()
        {
            if(!vm.TimerState.NativeClockEnabled)throw new InvalidOperationException("Native movie wait query requires recorded timing.");
            var clock=unchecked((uint)vm.TimerState.VirtualTimeMilliseconds);
            if(replay)
            {
                var item=Next(Kind.NativeGraphicsWait,0);
                if(item.Update!=update||item.Clock!=clock)throw new InvalidDataException("Native movie wait query boundary differs.");
                return item.A!=0;
            }
            if(journal.items.Count>=MaximumObservations)throw new InvalidOperationException("Movie observation limit exceeded.");
            var pending=(backend as ISys4NativeMovieWaitRuntime??
                throw new InvalidOperationException("Native movie pending owner is unavailable.")).QueryNativeGraphicsWaitPending();
            Add(new Item{Kind=Kind.NativeGraphicsWait,Surface=0,A=pending?1:0,Update=update,Clock=clock});
            return pending;
        }
        bool ISys4NativeMovieEffectsRuntime.NativeGraphicsWaitEnabled=>nativeMoviePolicy;
        void ISys4NativeMovieEffectsRuntime.BeginNativeEffectCompletion()
        {
            if(!nativeMoviePolicy||!vm.TimerState.NativeClockEnabled||HasPendingHostWork)
                throw new InvalidOperationException("Native movie effect completion requires recorded completed native policy.");
            var clock=unchecked((uint)vm.TimerState.VirtualTimeMilliseconds);
            if(replay)
            {
                var item=Next(Kind.NativeEffects,0);
                if(item.Update!=update||item.Clock!=clock)throw new InvalidDataException("Native movie effect boundary differs.");
                hostWork=item.A!=0;
                ReplayManagerObservations(clock);
                return;
            }
            if(journal.items.Count>=MaximumObservations)throw new InvalidOperationException("Movie observation limit exceeded.");
            var before=CaptureNativeAudio();
            var playingBefore=CapturePlaying();
            (backend as ISys4NativeMovieEffectsRuntime??throw new InvalidOperationException("Native movie effect owner unavailable.")).BeginNativeEffectCompletion();
            hostWork=backend is ISys4MovieHostWork work&&work.HasPendingHostWork;
            Add(new Item{Kind=Kind.NativeEffects,Update=update,Clock=clock,A=hostWork?1:0});
            RecordNativeAudio(before,clock);
            RecordPlaying(playingBefore,clock);
        }
        private Dictionary<int,(int Volume,bool Enabled)> CaptureNativeAudio()
        {
            var before=new Dictionary<int,(int,bool)>();
            foreach(var pair in vm.RenderState.MovieState.Movies)before.Add(pair.Key,(pair.Value.RequestedSoundVolume,pair.Value.SoundEnabled));
            return before;
        }
        private void RecordNativeAudio(Dictionary<int,(int Volume,bool Enabled)> before,uint clock)
        {
            foreach(var pair in before)
                if(vm.RenderState.MovieState.TryGet(pair.Key,out var owner)&&
                    (owner.RequestedSoundVolume!=pair.Value.Volume||owner.SoundEnabled!=pair.Value.Enabled))
                    Add(new Item{Kind=Kind.NativeMovieAudio,Surface=pair.Key,A=owner.RequestedSoundVolume,B=owner.SoundEnabled?1:0,Update=update,Clock=clock});
        }
        private void ApplyNativeAudio(Item item)
        {
            if(!nativeMoviePolicy||!vm.RenderState.MovieState.TryGet(item.Surface,out var owner))throw new InvalidDataException("Native movie audio owner absent.");
            owner.RequestedSoundVolume=item.A;owner.SoundEnabled=item.B!=0;
        }
        private Dictionary<int,bool> CapturePlaying()
        {
            var before=new Dictionary<int,bool>();
            foreach(var pair in vm.RenderState.MovieState.Movies)before.Add(pair.Key,pair.Value.IsPlaying);
            return before;
        }
        private void RecordPlaying(Dictionary<int,bool> before,uint clock)
        {
            foreach(var pair in before)
            {
                var present=vm.RenderState.MovieState.TryGet(pair.Key,out var owner);
                if(!present||!pair.Value&&owner.IsPlaying)
                    Add(new Item{Kind=present?Kind.Started:Kind.Retired,Surface=pair.Key,
                        A=flags.TryGetValue(pair.Key,out var retained)?retained:0,Update=update,Clock=clock});
            }
        }
        private void ReplayManagerObservations(uint clock)
        {
            while(index<journal.items.Count)
            {
                var item=journal.items[index];
                if(item.Kind is not (Kind.Started or Kind.Retired or Kind.HostWork or Kind.NativeMovieAudio))break;
                if(item.Update>update)break;
                if(item.Update!=update||item.Clock!=clock)throw new InvalidDataException("Movie host observation clock/order differs.");
                index++;
                if(item.Kind==Kind.HostWork){hostWork=item.A!=0;continue;}
                if(item.Kind==Kind.NativeMovieAudio){ApplyNativeAudio(item);continue;}
                if(!vm.RenderState.MovieState.TryGet(item.Surface,out var owner))throw new InvalidDataException("Movie observation owner absent.");
                if(item.Kind==Kind.Started)
                {
                    if(nativeMoviePolicy){owner.NativePendingStart424=false;owner.NativeRetainedFlags440=item.A;}
                    vm.RenderState.MovieState.BeginBackendPlayback(item.Surface);
                }
                else
                {
                    if(bindings.TryGetValue(item.Surface,out var binding))vm.RenderState.RetireMoviePixels(binding,item.A);
                    vm.RenderState.MovieState.Retire(item.Surface);
                }
            }
        }
        public void Load(int resourceId,int surfaceId)
        {
            activated=true;
            // A typed observation preserves older v4 histories, which used
            // manager passes at every budget slice. Change at actual Load only.
            if(replay)
            {
                if(index<journal.items.Count&&journal.items[index].Kind==Kind.ManagerPolicy)
                    DeferInstructionContinuation=Next(Kind.ManagerPolicy,0).A!=0;
                if(index<journal.items.Count&&journal.items[index].Kind==Kind.NativeMoviePolicy)
                {Next(Kind.NativeMoviePolicy,0);nativeMoviePolicy=true;}
            }
            else
            {
                var deferred=backend is ISys4AuthoredMoviePass policy&&policy.DeferInstructionContinuation;
                if(deferred!=DeferInstructionContinuation)
                {Add(new Item{Kind=Kind.ManagerPolicy,A=deferred?1:0});DeferInstructionContinuation=deferred;}
                if(!nativeMoviePolicy&&backend is ISys4NativeMovieEffectsRuntime native&&native.NativeGraphicsWaitEnabled)
                {Add(new Item{Kind=Kind.NativeMoviePolicy,A=1});nativeMoviePolicy=true;}
            }
            if(replay)
            {
                using var hash=SHA256.Create();
                var sha=BitConverter.ToString(hash.ComputeHash(vfs.ResolveNumeric(resourceId).ReadAllBytes())).Replace("-","");
                var item=Next(Kind.Load,surfaceId);
                if(item.A!=resourceId||item.Hash!=sha)throw new InvalidDataException("Movie replay source differs.");
                bindings[surfaceId]=vm.RenderState.BindMoviePixelSource(surfaceId,vfs.ResolveNumeric(resourceId).LogicalId,sha,resourceId);
                vm.RenderState.MovieState.BindPreparedMovie(surfaceId,resourceId,true);
            }
            else
            {
                backend!.Load(resourceId,surfaceId);
                string sha;
                if(backend is ISys4PreparedMovieSourceIdentity prepared)
                    sha=prepared.LoadedPayloadSha256(resourceId,surfaceId);
                else
                {
                    using var hash=SHA256.Create();
                    sha=BitConverter.ToString(hash.ComputeHash(vfs.ResolveNumeric(resourceId).ReadAllBytes())).Replace("-","");
                }
                Add(new Item{Kind=Kind.Load,Surface=surfaceId,A=resourceId,Hash=sha});
            }
        }
        public void Configure(int surfaceId,int value,Sys4AudioState audio)
        {
            if(replay)
            {
                var i=Next(Kind.Configure,surfaceId);if(i.A!=value)throw new InvalidDataException("Movie flags differ.");
                if(!vm.RenderState.MovieState.TryGet(surfaceId,out var owner))throw new InvalidDataException("Movie audio owner absent.");
                owner.RequestedSoundVolume=i.B;owner.SoundEnabled=i.Seconds!=0;
            }
            else
            {
                backend!.Configure(surfaceId,value,audio);
                if(!vm.RenderState.MovieState.TryGet(surfaceId,out var owner))throw new InvalidOperationException("Movie audio owner absent.");
                Add(new Item{Kind=Kind.Configure,Surface=surfaceId,A=value,B=owner.RequestedSoundVolume,Seconds=owner.SoundEnabled?1:0});
            }
        }
        public void Schedule(int surfaceId,int value,int rawDelay)
        {
            flags[surfaceId]=value;
            if(replay)
            {
                var i=Next(Kind.Schedule,surfaceId);if(i.A!=value||i.B!=rawDelay)throw new InvalidDataException("Movie schedule differs.");
                if(nativeMoviePolicy)
                {
                    if(!vm.RenderState.MovieState.TryGet(surfaceId,out var owner))throw new InvalidDataException("Native movie schedule owner absent.");
                    owner.NativeScheduledFlags430=value;owner.NativeDelay428=unchecked((uint)rawDelay);
                    owner.NativeStart42C=0;owner.NativePendingStart424=true;
                }
            }
            else {backend!.Schedule(surfaceId,value,rawDelay);Add(new Item{Kind=Kind.Schedule,Surface=surfaceId,A=value,B=rawDelay});}
        }
        private double Query(int surface,Kind kind)
        {
            if(replay)return Next(kind,surface).Seconds;
            var result=kind==Kind.Current?backend!.QueryCurrentSeconds(surface):backend!.QueryStopSeconds(surface);
            Add(new Item{Kind=kind,Surface=surface,Seconds=result});return result;
        }
        public double QueryCurrentSeconds(int surfaceId)=>Query(surfaceId,Kind.Current);
        public double QueryStopSeconds(int surfaceId)=>Query(surfaceId,Kind.Stop);
        public void Update(uint clock,bool eligible)
        {
            if(!activated){if(!replay)backend!.Update(clock,eligible);return;}
            update++;
            if(replay)
            {
                ReplayManagerObservations(clock);
                return;
            }
            var before=CapturePlaying();
            var audioBefore=nativeMoviePolicy?CaptureNativeAudio():null;
            backend!.Update(clock,eligible);
            if(audioBefore!=null)RecordNativeAudio(audioBefore,clock);
            RecordPlaying(before,clock);
            var pending=backend is ISys4MovieHostWork work&&work.HasPendingHostWork;
            if(pending!=hostWork)
            {hostWork=pending;Add(new Item{Kind=Kind.HostWork,A=pending?1:0,Update=update,Clock=clock});}
        }
    }
}
}
