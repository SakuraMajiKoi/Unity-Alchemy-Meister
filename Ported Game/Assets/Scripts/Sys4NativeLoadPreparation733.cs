#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using Kamidori.Scripting;
using Kamidori.Vfs;

namespace Kamidori.Runtime
{
// Read-only development load transaction preparation. One effective VFS and
// immutable byte snapshot bind every saved frame and CALLBACK_LOAD before any
// device, decoder, instruction or active-session mutation. This is deliberately
// NOT an adoption permit or a replacement for initialized canonical caller state.
internal sealed class Sys4NativeLoadPreparation733
{
    internal sealed class SourceIdentity
    {
        internal readonly uint Id;
        internal readonly string LogicalId, Sha256;
        internal SourceIdentity(uint id,string name,byte[] bytes)
        {
            Id=id;LogicalId=name;
            Sha256=Text972(Sys4Sha256Bytes961.Hash(bytes));
        }
        private static string Text972(byte[] sha256)=>BitConverter.ToString(sha256).Replace("-","").ToLowerInvariant();
        private SourceIdentity(uint id,string name,string sha256){Id=id;LogicalId=name;Sha256=sha256;}
        // 972: the same identity from the SHA-256 that the script store has just computed.
        internal static SourceIdentity Of972(uint id,string name,byte[] sha256)=>new SourceIdentity(id,name,Text972(sha256));
    }
    internal Sys4Vm Candidate {get;}
    internal Sys4NativeSoundInput724 SoundInput {get;}
    internal IReadOnlyList<SourceIdentity> Sources {get;}
    internal int Cutoff {get;}
    internal uint RootScriptId {get;}
    // Independent raw saved-word witnesses retained from the admitted immutable
    // payload;never read back from the reconstructed VM's banks.
    internal int? SavedMode834{get;}
    internal int? SavedDays834{get;}
    private Sys4CanonicalStoryRestoreProfile907? storyProfile907;
    internal Sys4CanonicalStoryRestoreProfile907 StoryProfile907=>storyProfile907??=Sys4CanonicalStoryRestoreProfile907.Validate(this);
    internal Sys4NativeLoadBufferPlan753 BufferPlan753 {get;}
    internal Sys4NativeSaveResources764 SavedResources764 {get;}
    internal Sys4NativeHistory950 SavedHistory950 {get;private set;}=null!; //Untrimmed, as saved.
    internal bool PrefixAttempted {get;private set;}
    // Admitted by its proved properties (946) instead of a file hash.
    internal bool PropertyAdmitted946{get;}
    internal bool StoredSoundAttempted738 {get;private set;}
    internal Sys4NativeSaveSound738? StoredSound738 {get;private set;}
    private readonly Thread thread=Thread.CurrentThread;
    private readonly Dictionary<uint,ReadOnlyMemory<byte>> pinnedSources787;
    private readonly PinnedCatalog787 pinnedCatalog787;
    private readonly IReadOnlyVfs guardedVfs788;
    internal Sys4CanonicalRegisteredSources RegisteredAdmission820 {get;}
    private readonly byte[] index788;
    private readonly Dictionary<int,Sys4NativeAuxiliarySource791> auxiliary791=new();
    private readonly List<SourceIdentity> auxiliaryIdentities791=new();
    private readonly Dictionary<int,SourceIdentity> supportIdentities793=new();
    internal int PreparedSupportSourceCount798=>supportIdentities793.Count;
    internal IReadOnlyList<SourceIdentity> PreparedSupportIdentities802=>supportIdentities793.Values.ToArray();
    internal IReadOnlyList<SourceIdentity> AuxiliarySources791=>auxiliaryIdentities791.AsReadOnly();
    private int remainingSourceBytes791;
    private readonly int maximumNativeWords791;
    internal IReadOnlyVfs GuardedVfs788=>guardedVfs788;
    internal byte[] CopyIndex788()=>(byte[])index788.Clone();
    // Independent codec verification against this preparation's original
    // immutable source bytes; never re-resolve changed VFS input.
    internal byte[] CopyPinnedSource944(uint id)=>pinnedSources787.TryGetValue(id,out var bytes)?bytes.ToArray():throw new InvalidOperationException("Native frame source is outside this pinned preparation.");
    internal Sys4Script ReadPinnedSource788(string name)
    {
        var identity=Sources.Single(s=>string.Equals(s.LogicalId,name,StringComparison.OrdinalIgnoreCase));
        return Sys4ScriptSources953.Parse(unchecked((int)identity.Id),identity.LogicalId,pinnedSources787[identity.Id].ToArray());
    }
    private sealed class PinnedCatalog787:IReadOnlyVfsResourceCatalog
    {
        private readonly Dictionary<int,string> names=new();
        public bool HasActiveAppendLayers{get;}
        internal PinnedCatalog787(List<SourceIdentity> sources,bool append)
        {foreach(var s in sources)names.Add(unchecked((int)s.Id),s.LogicalId);HasActiveAppendLayers=append;}
        public string GetNumericLogicalId(int id)=>names.TryGetValue(id,out var name)?name:throw new InvalidDataException("Source outside prepared immutable load closure.");
    }
    private Sys4NativeLoadPreparation733(Sys4Vm candidate,Sys4NativeSoundInput724 input,
        List<SourceIdentity> identities,Sys4NativeSaveSlot710 slot,Sys4NativeLoadBufferPlan753 buffers,
        Dictionary<uint,ReadOnlyMemory<byte>> sourceBytes,bool append,IReadOnlyVfs guarded,byte[] index,int remainingSourceBytes,int maximumNativeWords,Sys4CanonicalRegisteredSources admission,bool propertyAdmitted946)
    {
        PropertyAdmitted946=propertyAdmitted946;Candidate=candidate;SoundInput=input;Sources=identities.AsReadOnly();Cutoff=slot.Cutoff;RootScriptId=slot.Frames[0].ScriptId;BufferPlan753=buffers;SavedResources764=slot.Resources764;
        SavedMode834=slot.BankCounts[0]>0?slot.Integer(0):(int?)null;
        SavedDays834=slot.BankCounts[0]>Sys4CanonicalRestoreAction829.ElapsedDays?slot.Integer(Sys4CanonicalRestoreAction829.ElapsedDays):(int?)null;
        pinnedSources787=sourceBytes;pinnedCatalog787=new PinnedCatalog787(identities,append);
        guardedVfs788=guarded;index788=(byte[])index.Clone();
        RegisteredAdmission820=admission;
        remainingSourceBytes791=remainingSourceBytes;maximumNativeWords791=maximumNativeWords;
    }

    // Budgets are explicit host limits, never claims about native allocation.
    // No file/save root argument: caller supplies immutable DAT/INI bytes.
    internal static Sys4NativeLoadPreparation733 Prepare(IReadOnlyVfs vfs,
        ReadOnlySpan<byte> numberedFile,ReadOnlySpan<byte> ini,Func<uint,int?> arity,
        int maximumBytes,int maximumSourceBytes,Sys4NativeSoundPreferenceSnapshot923? preferences923=null,
        Action<Sys4NativeSaveSlot710,IReadOnlyVfsResourceCatalog>? frameAdmission946=null)
    {
        if(vfs==null||arity==null)throw new ArgumentNullException();
        if(vfs is not IReadOnlyVfsResourceCatalog)throw new NotSupportedException("Load preparation requires catalogue metadata.");
        if(maximumBytes<8||maximumSourceBytes<0)throw new ArgumentOutOfRangeException();
        if(numberedFile.Length>maximumBytes||ini.Length>maximumBytes)
            throw new InvalidDataException("Load input exceeds explicit host budget.");
        var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.ReadKept966(numberedFile,maximumBytes));
        return PrepareSlot(vfs,slot,ini,arity,maximumBytes,maximumSourceBytes,preferences923,frameAdmission946);
    }
    // Catalogue metadata of every saved frame, before the first source is resolved.
    internal static void DemandSavedFrames(Sys4CanonicalRegisteredSources admission,IReadOnlyVfsResourceCatalog catalogue,Sys4NativeSaveSlot710 slot)
    {
        foreach(var frame in slot.Frames)
        {
            admission.DemandNumeric(unchecked((int)frame.ScriptId));
            string name=catalogue.GetNumericLogicalId(unchecked((int)frame.ScriptId));
            if(string.IsNullOrWhiteSpace(name))
                throw new InvalidDataException("Saved frame source has no catalogue name.");
        }
    }
    internal static Sys4NativeLoadPreparation733 PrepareSlot(IReadOnlyVfs vfs,Sys4NativeSaveSlot710 slot,
        ReadOnlySpan<byte> ini,Func<uint,int?> arity,int maximumBytes,int maximumSourceBytes,Sys4NativeSoundPreferenceSnapshot923? preferences923=null,
        Action<Sys4NativeSaveSlot710,IReadOnlyVfsResourceCatalog>? frameAdmission946=null)
    {
        if(vfs==null||slot==null||arity==null)throw new ArgumentNullException();
        if(vfs is not IReadOnlyVfsResourceCatalog)throw new NotSupportedException("Load preparation requires catalogue metadata.");
        if(maximumBytes<8||maximumSourceBytes<0)throw new ArgumentOutOfRangeException();
        if(ini.Length>maximumBytes||slot.Container.Payload.Length>maximumBytes)
            throw new InvalidDataException("Load input exceeds explicit host budget.");
        // Validate raw sound syntax before publishing any partial candidate.
        var input=Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(ini));
        if(preferences923!=null)input=preferences923.Apply(input);
        var admission=Sys4CanonicalRegisteredSources.Read(vfs);
        var guarded=admission.Guard(vfs);
        var catalogue=(IReadOnlyVfsResourceCatalog)guarded;
        DemandSavedFrames(admission,catalogue,slot);
        // Optional stricter metadata admission, before the first index/callback/frame source is resolved.
        frameAdmission946?.Invoke(slot,catalogue);
        int remaining=maximumSourceBytes;
        byte[] Read(VfsEntry entry)
        {
            if(entry.Length<0||entry.Length>remaining)throw new InvalidDataException("Load source closure exceeds explicit host budget.");
            remaining-=entry.Length;return entry.ReadAllBytes();
        }
        byte[] index=Read(guarded.Resolve("SYS4INI.BIN"));
        var game=Sys4NativeGameAdmission711.FromIndex(index);game.RequireSlot(slot);
        var buffers=Sys4NativeLoadBufferPlan753.Prepare(slot,game,maximumBytes);
        // Before any candidate exists, so a refusal cannot touch a session.
        var history950=Sys4NativeHistory950.Read(slot.Container.Trailer.Span,maximumBytes);
        var callbacks=Sys4IndexReader.Read(index).Entries.Select((entry,id)=>(entry,id))
            .Where(x=>string.Equals(x.entry.Name,"CALLBACK_LOAD.BIN",StringComparison.OrdinalIgnoreCase)).ToArray();
        if(callbacks.Length!=1)throw new InvalidDataException("Load requires one explicit CALLBACK_LOAD catalogue entry.");
        var sources=new Dictionary<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)>();
        var identities=new List<SourceIdentity>();
        (ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries) Resolve(uint id)
        {
            if(sources.TryGetValue(id,out var cached))return cached;
            string name=catalogue.GetNumericLogicalId(unchecked((int)id));
            if(string.IsNullOrWhiteSpace(name))
                throw new InvalidDataException("Load source has no catalogue name.");
            byte[] bytes=Read(guarded.ResolveNumeric(unchecked((int)id)));
            var row=(Source:(ReadOnlyMemory<byte>)bytes,Boundaries:Sys4NativeInstructionBoundaries711.Read(bytes,arity));
            sources.Add(id,row);identities.Add(new SourceIdentity(id,name,bytes));return row;
        }
        var callback=Resolve(unchecked((uint)callbacks[0].id));
        var candidate=Sys4Vm.CreateNativeSaveCandidate729(slot,game,maximumBytes/4,maximumBytes/4,
            maximumBytes,maximumBytes/4,maximumBytes,Resolve);
        candidate.StageNativeSaveCallback717(callbacks[0].id,catalogue,callback.Source.Span,callback.Boundaries,maximumBytes/4);
        candidate.BindNativeSaveSettings720(ini,maximumBytes);candidate.BindNativeSaveSoundInput724(preferences923);
        var pinned=sources.ToDictionary(p=>p.Key,p=>p.Value.Source);
        return new Sys4NativeLoadPreparation733(candidate,input,identities,slot,buffers,pinned,catalogue.HasActiveAppendLayers,guarded,index,remaining,maximumBytes/4,admission,frameAdmission946!=null){SavedHistory950=history950};
    }

    // Cold continuation planning shares the exact admitted packets/cache used by
    // the restore interpreter. Saved sources come from their immutable snapshot;
    // support sources retain the common budget.
    internal Sys4ResolvedScript PrepareContinuationSource820(int id)
    {
        if(!ReferenceEquals(thread,Thread.CurrentThread)||PrefixAttempted||Candidate.NativeInitializationInstructions718!=0)
            throw new InvalidOperationException("Continuation planning requires its fresh owning preparation.");
        RegisteredAdmission820.DemandNumeric(id);
        if(pinnedSources787.TryGetValue(unchecked((uint)id),out var bytes))
        {
            var source=Sources.Single(s=>s.Id==unchecked((uint)id));
            return new Sys4ResolvedScript(id,source.LogicalId,Sys4ScriptSources953.Parse(id,source.LogicalId,bytes.ToArray()));
        }
        return PrepareSupportSource793(id).Resolved;
    }

    internal Sys4NativeAuxiliarySource791 PrepareAuxiliary791(int id)
    {
        if(!ReferenceEquals(thread,Thread.CurrentThread)||!PrefixAttempted||!Candidate.NativeRestoreCallbackReturned787)
            throw new InvalidOperationException("Auxiliary preparation requires this returned callback and owning thread.");
        Candidate.RunNativeSaveInitialization718(0);
        var result=ReadSupportSource793(id);
        if(!auxiliaryIdentities791.Any(s=>s.Id==unchecked((uint)id)))auxiliaryIdentities791.Add(supportIdentities793[id]);
        return result;
    }
    internal Sys4NativeLoadSequence713.MarkerResult CompleteMarker806()
    {
        if(!ReferenceEquals(thread,Thread.CurrentThread)||!PrefixAttempted||!Candidate.NativeRestoreCallbackReturned787)
            throw new InvalidOperationException("Saved-source marker requires its returned callback and preparation owner.");
        return Candidate.ExecuteNativeRestoreMarker806(pinnedCatalog787,id=>pinnedSources787.TryGetValue(id,out var bytes)?bytes:
            throw new InvalidDataException("Next saved source outside pinned closure."));
    }
    internal Sys4NativeAuxiliarySource791 PrepareSupportSource793(int id)
    {
        if(!ReferenceEquals(thread,Thread.CurrentThread)||PrefixAttempted||Candidate.NativeInitializationInstructions718!=0)
            throw new InvalidOperationException("Cold support source preparation requires its fresh owning callback.");
        Candidate.RunNativeSaveInitialization718(0);
        return ReadSupportSource793(id);
    }
    private Sys4LoadSources972? ahead972;
    // 972: owner thread, before the closure is planned. The returned scope ends the reading.
    internal IDisposable? ReadSourcesAhead972()
    {
        if(ahead972!=null)return null;
        ahead972=Sys4LoadSources972.Begin(guardedVfs788,id=>pinnedSources787.ContainsKey(unchecked((uint)id))||auxiliary791.ContainsKey(id),maximumNativeWords791);
        return ahead972==null?null:new AheadScope972(this);
    }
    private sealed class AheadScope972:IDisposable // the running session keeps nothing of the reading
    {
        private readonly Sys4NativeLoadPreparation733 owner;internal AheadScope972(Sys4NativeLoadPreparation733 owner){this.owner=owner;}
        public void Dispose(){owner.ahead972?.Dispose();owner.ahead972=null;}
    }
    internal Sys4NativeAuxiliarySource791 PrepareRuntimeSupport797(int id)
    {
        if(!ReferenceEquals(thread,Thread.CurrentThread)||!PrefixAttempted||!Candidate.NativeRestoreCallbackReturned787)
            throw new InvalidOperationException("Runtime support preparation requires its returned callback and owner.");
        Candidate.RunNativeSaveInitialization718(0);return ReadSupportSource793(id);
    }
    private Sys4NativeAuxiliarySource791 ReadSupportSource793(int id)
    {
        if(auxiliary791.TryGetValue(id,out var found))return found;
        var catalog=(IReadOnlyVfsResourceCatalog)guardedVfs788;
        var name=catalog.GetNumericLogicalId(id);
        if(string.IsNullOrWhiteSpace(name))
            throw new InvalidDataException("Auxiliary source has no catalogue name.");
        if(ahead972?.Take(id) is {} ready&&string.Equals(ready.Name,name,StringComparison.Ordinal)&&ready.Length<=remainingSourceBytes791)
        {
            remainingSourceBytes791-=ready.Length;
            supportIdentities793.Add(id,ready.Identity);auxiliary791.Add(id,ready.Prepared);return ready.Prepared;
        }
        var entry=guardedVfs788.ResolveNumeric(id);
        if(entry.Length<0||entry.Length>remainingSourceBytes791)throw new InvalidDataException("Auxiliary closure exceeds remaining source budget.");
        remainingSourceBytes791-=entry.Length;
        var bytes=entry.ReadAllBytes();
        var result=Sys4ScriptSources953.Auxiliary(id,name,bytes,maximumNativeWords791,out var sha972);
        supportIdentities793.Add(id,SourceIdentity.Of972(unchecked((uint)id),name,sha972));
        auxiliary791.Add(id,result);return result;
    }

    // Uses only the already admitted immutable source closure. No VFS lookup,
    // normal frame, source-entry shortcut or session adoption occurs here.
    internal (WorkspaceHostClockJournal Journal,WorkspaceHostClockJournal.Clock Clock) CompleteCallback787(Sys4NativeTimingHost timing)
    {
        if(!ReferenceEquals(thread,Thread.CurrentThread)||!PrefixAttempted||timing==null)
            throw new InvalidOperationException("Callback completion requires its owning preparation and Timing host.");
        Candidate.RequireNativeCallbackReturn787(); // Before a host observation or clock binding.
        var packet=timing.RecordRawData770(0,Candidate.TimerState.VirtualTimeMilliseconds);
        Candidate.ExecuteNativeCallbackReturn787(pinnedCatalog787,id=>pinnedSources787.TryGetValue(id,out var bytes)?bytes:
            throw new InvalidDataException("Saved source outside pinned closure."),packet.Clock.Bind(()=>0));
        return packet;
    }

    internal void CompleteCallback788(ISys4RecordedHostClock clock)
    {
        if(!ReferenceEquals(thread,Thread.CurrentThread)||!PrefixAttempted)
            throw new InvalidOperationException("Callback completion requires its owning preparation.");
        Candidate.ExecuteNativeCallbackReturn788(pinnedCatalog787,id=>pinnedSources787.TryGetValue(id,out var bytes)?bytes:
            throw new InvalidDataException("Saved source outside pinned closure."),clock);
    }

    internal Sys4NativeSaveSound738 PrepareStoredSound738(Sys4CanonicalSoundHost sound,Sys4NativeSaveGraphics722 graphics,
        WorkspaceHostClockJournal.Clock? journal788=null,Func<int>? ordinal788=null)
    {
        if(!ReferenceEquals(thread,Thread.CurrentThread)||PrefixAttempted||StoredSoundAttempted738)
            throw new InvalidOperationException("Stored Sound requires its unused owning preparation thread.");
        Sys4NativeSaveSound738.Validate(Candidate,sound,SoundInput,graphics);
        StoredSoundAttempted738=true; // Partial physical setting effects cannot retry as fresh.
        if(journal788!=null&&(ordinal788==null||!journal788.OwnsBinding(Candidate.TimerState.RecordedClock)))
            throw new InvalidOperationException("Recorded Sound must share the candidate's exact clock.");
        var prepared=Sys4NativeSaveSound738.Create(Candidate,sound,SoundInput,graphics,
            journal788==null?null:(ISys4RecordedNativeSoundPlayingQuery)journal788.BindSoundPlaying(ordinal788!,sound.Protocol));
        StoredSound738=prepared;return prepared;
    }

    // One shot, same candidate SE and graphics owners. Do not use live caller
    // resources: Sound must have been freshly constructed for this candidate.
    // Existing unknown caller/fade/clock B7 refusal remains in force.
    internal Sys4NativeInitializationResult718 RunAdmittedPrefix(Sys4CanonicalSoundHost sound,
        Sys4NativeSaveGraphics722 graphics,int instructions,int maximumEraseSpan)
    {
        if(!ReferenceEquals(thread,Thread.CurrentThread)||PrefixAttempted||instructions<0||maximumEraseSpan<0||
            sound==null||sound.Retired729||!sound.StoredBootInput726||
            !ReferenceEquals(sound.Se,Candidate.AudioState.NativeSavedSeManager729)||
            graphics==null||!graphics.Live||!ReferenceEquals(graphics.Registry,Candidate.NativeSavedRecordGraph723?.Registry)||
            Candidate.NativeInitializationInstructions718!=0||Candidate.NativeSavedSeReloadAttempted729||
            (StoredSoundAttempted738&&(StoredSound738==null||!ReferenceEquals(StoredSound738.Sound,sound))))
            throw new InvalidOperationException("Load prefix requires its fresh owned Sound/graphics/thread before execution.");
        PrefixAttempted=true; // A partial resource or instruction failure is terminal.
        Candidate.ReloadNativeSavedSeResources729(sound);
        Candidate.ResetNativeSavedMouse886();
        return Candidate.RunNativeSaveInitialization724(instructions,maximumEraseSpan);
    }
}
}
