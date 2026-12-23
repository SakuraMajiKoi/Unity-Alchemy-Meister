using System.Diagnostics;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Field=Kamidori.Scripting.Sys4NativeSaveField948;
using Section=NativeSaveSections947.Section;

// Live-session producer: genuine original save ->restore ->authored route to
// the held19E ->typed packet ->payload, compared by section with the original.
// Reports indices, lengths, hashes and numeric words only, never saved text.
internal static partial class NativeSaveLive948Tests
{
    internal const string Fixture="Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE32.DAT";
    // Runs on the property-admitted restore, the same admission as the real load.
    internal static void Start(string root,string output)=>RestoreSession788Tests.Run(root,output,true,true,owned832:true,fixture907:Fixture,
        live946:(prep,caller,music,sound,files,catalog,_)=>Run(prep,caller,music,sound,files,catalog,File.ReadAllBytes(Path.Combine(root,Fixture)),output));
    private static readonly ushort[] SyntheticTime={2026,12,1,21,1,2,3,4}; // Stands for the host's GetLocalTime.
    private static string Hash(ReadOnlySpan<byte> b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();

    internal static void Run(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,
        Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,byte[] file,string output)
    {
        if(preparation.SavedMode834!=Sys4CanonicalRestoreModes837.Workshop871)
            throw new NotSupportedException("Live948: only the restored Workshop has an authored input route to the save command.");
        var original=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(file,1<<27));
        var watch=new Watch(Environment.GetEnvironmentVariable("KAMIDORI948_WATCH"));watch.AttachCandidate(preparation.Candidate);
        string empty=Path.Combine(output,"EmptyListing");Directory.CreateDirectory(empty);
        using var client=Sys4CanonicalRestoreClient832.Prepare(preparation,caller,music,sound,files,catalog,
            beforeFirst834:s=>{Sys4CanonicalSaveCaller945.Attach(s,empty);watch.AttachSession(s);},prepareHostInput834:true);
        watch.Mark("first complete frame");
        ReachSave(client);
        var examined=new Examination(client.Session,preparation,original,output,watch);examined.Execute();
        bool closed=false;try{client.Game.ValidateNativeSavePolicy();}catch(InvalidOperationException){closed=true;}
        examined.Check(closed,"production save gate stays closed");
        examined.Check(!Directory.EnumerateFileSystemEntries(empty).Any(),"no save file or thumbnail was written");
        client.Dispose();examined.Check(client.Lifetime.Complete,"all owners retire");
        examined.Finish("WORKSHOP32");
    }

    // Workshop -> System -> Save -> empty row -> confirmation, by input only.
    internal static void ReachSave(Sys4CanonicalRestoreClient832 client,bool town=false)
    {
        var bridge=client.Session.RestoreInputBridge834!;var input=Sys4InputSnapshot.AvailableIdle;
        using var route=town?null:new CanonicalSaveCapture945(client.Session,s=>input=s,()=>client.Session.RestoreNativePresents827);
        using var menu=town?new TownSaveRoute954(client.Session,s=>input=s,()=>client.Session.RestoreNativePresents827):null;
        var clock=Stopwatch.StartNew();
        while(!(route?.Reached??menu!.Reached))
        {
            if(clock.Elapsed.TotalSeconds>=60)throw new TimeoutException("Live948 did not reach the held save command.");
            var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:bridge.Observe(input));var t=tick.Trace;
            if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("Live948 route stopped: "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+"/"+t.StopLabel);
            if(!client.Game.CanonicalWorkPending)client.Game.PresentCanonicalFrame();
            route?.Step(t);menu?.Step(t);if(t.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(t))Thread.Sleep(1);
        }
    }

    // Attributes changes to instructions: every owner is read before each managed
    // instruction, so a change belongs to the instruction before. Integer cells
    // come from KAMIDORI948_WATCH; only then is the integer kernel switched off.
    internal sealed class Watch
    {
        private readonly uint[] cells;private Sys4Vm? vm;private string previous="restore";
        private readonly List<(string Name,Func<long?> Read)> probes=new();private long?[] last=Array.Empty<long?>();
        internal readonly List<string> Log=new(),Initial=new();internal readonly List<(string Label,int[] Values)> Marks=new();
        internal readonly Dictionary<string,int> Opcode71=new();internal int Instructions;
        internal Watch(string? list){cells=string.IsNullOrEmpty(list)?Array.Empty<uint>():list.Split(',').Select(x=>uint.Parse(x)).ToArray();}
        // The prepared candidate holds the values as loaded, before any restore stage.
        internal void AttachCandidate(Sys4Vm candidate)
        {
            vm=candidate;if(cells.Length!=0)vm.UseNativeIntegerKernel=false;
            foreach(uint c in cells)probes.Add(("integer "+c,()=>vm.TryGetGlobalInteger(c,out int v)?v:null));
            for(int n=0;n<10;n++){int channel=n;probes.Add(("sound effect "+n,()=>vm.AudioState.NativeSavedSeManager729?.ReadIdentity(channel)));}
            foreach(uint n in new uint[]{210,211})probes.Add(("string "+n+" length",()=>vm.TryGetGlobalString(n,out var t)?t.Length:null));
            Start("candidate as loaded");
            vm.ManagedInstruction+=(source,i)=>
            {
                Instructions++;Poll();previous=vm.ReplayActiveScript698+":"+i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X");
                if(i.Opcode==0x71)Opcode71[previous]=Opcode71.GetValueOrDefault(previous)+1;
            };
        }
        private void Start(string label)
        {
            int from=last.Length;Array.Resize(ref last,probes.Count);
            for(int n=from;n<last.Length;n++){last[n]=probes[n].Read();Initial.Add(label+": "+probes[n].Name+" = "+last[n]);}
            Mark(label);
        }
        internal void AttachSession(Sys4CanonicalSession s)
        {
            if(!ReferenceEquals(vm,s.Core.Vm))throw new InvalidDataException("Live948: the session does not own the prepared candidate.");
            Poll();var registry=s.Core.Registry;var surfaces=registry.Surfaces;
            foreach(int id in new[]{0,1})probes.Add(("record "+id+" present",()=>Enumerable.Range(0,registry.Count).Any(n=>registry.IdAt(n)==id)?1:0));
            var live=Get<int[]>(surfaces,"createdFlags");var keys=Get<uint[]>(surfaces,"colorKeys");var ids=Get<int[]>(surfaces,"resourceIds");
            foreach(int slot in new[]{1,2,14,52,67,70,141,182,193,196,600,606})probes.Add(("live created flag "+slot,()=>live[slot]));
            foreach(int slot in new[]{143,171})probes.Add(("live color key "+slot,()=>keys[slot]));
            probes.Add(("live descriptor bank sum",()=>live.Sum(x=>(long)x)*1000000+ids.Count(x=>x>=0)));
            probes.Add(("descriptor backup known flag sum",()=>{long sum=0;for(int n=0;n<1000;n++)if(surfaces.TryReadDescriptorBackup(n,4,out uint f))sum+=f;return sum;}));
            var layouts=Get<Sys4NativeAdvLayouts>(vm!,"nativeAdvLayouts");var messages=Get<System.Collections.ICollection>(layouts,"textHistory");probes.Add(("history records",()=>messages.Count));
            Start("restore complete, before the first frame");
        }
        internal void Poll()
        {for(int n=0;n<last.Length;n++){long? now=probes[n].Read();if(now!=last[n]){Log.Add(probes[n].Name+": "+last[n]+" -> "+now+" by "+previous);last[n]=now;}}}
        internal void Mark(string label)=>Marks.Add((label,Get<Sys4IntegerCells>(vm!,"_globalIntegers").NativeValues.ToArray()));
    }
    private const BindingFlags All=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public|BindingFlags.DeclaredOnly;
    private static FieldInfo Info(object owner,string name)
    {for(var t=owner.GetType();t!=null;t=t.BaseType)if(t.GetField(name,All) is {} f)return f;throw new MissingFieldException(owner.GetType().Name,name);}
    internal static T Get<T>(object owner,string name)=>(T)Info(owner,name).GetValue(owner)!;
    internal static void Set(object owner,string name,object? value)=>Info(owner,name).SetValue(owner,value);
}
