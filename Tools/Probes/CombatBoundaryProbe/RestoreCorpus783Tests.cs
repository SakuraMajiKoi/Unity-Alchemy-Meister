using System.Security.Cryptography;
using System.Text.Json;
using System.Text.RegularExpressions;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class RestoreCorpus783Tests
{
    // Metadata construction cannot render, present, sample input or audio.
    private sealed class Range:ISys4NativeRangeRenderHost,ISys4NativeRawRecordOwner,ISys4NativeConfiguredViewOwner
    {
        public Sys4NativeRecordRegistry NativeRecordRegistry{get;}
        public Sys4NativeConfiguredViewState ConfiguredViewState{get;}
        internal Range(Sys4NativeConfiguredViewState state,Sys4NativeRecordRegistry registry)
        {ConfiguredViewState=state;NativeRecordRegistry=registry;}
        public int SelectedTargetB548=>throw new InvalidOperationException("No restored target yet");
        public int OuterCompositeB61C=>throw new InvalidOperationException("No restored composite yet");
        public int DeviceMode48C=>throw new InvalidOperationException("No device yet");
        public int OverlayB634=>throw new InvalidOperationException("No restored overlay yet");
        private static void Refuse()=>throw new InvalidOperationException("Construction-only range cannot render");
        public int PhysicalBeginScene(){Refuse();return 0;}public int PhysicalEndScene(){Refuse();return 0;}
        public void SelectTarget(int id)=>Refuse();public void SaveAndResetOuterMatrix()=>Refuse();public void RestoreOuterMatrix()=>Refuse();
        public void UpdateConfiguredView()=>Refuse();public void UpdateQueuedWork(uint c,Sys4NativeGraphicsWaitState s)=>Refuse();
        public void UpdateRecordAndDraw(int id,uint c,Sys4NativeGraphicsWaitState s)=>Refuse();
        public void DrawOverlay()=>Refuse();public void PublishTarget38()=>Refuse();public void PresentBackbuffer()=>Refuse();public void ClearQueuedWork()=>Refuse();
    }
    private sealed record Case(string Fixture,string DatSha256,string IniSha256,string Group,int Resources,int Frames,int Records,int Bytes,string LastSource,
        string Stage,string? Failure,object[] Sources);
    internal static void Run(string root,string output,Action<Sys4NativeLoadPreparation733,string,string,string,int,int>? afterAdmission904=null)
    {
        Directory.CreateDirectory(output);const int Budget=64*1024*1024;int checks=0,joined=0;var cases=new List<Case>();
        string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Restore783: "+why);}
        void Reject(Action a,string why)
        {bool refused=false;try{a();}catch(InvalidOperationException){refused=true;}Check(refused,why);}
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        using var inv=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"Doc/Game Systems/OpcodeInventory.json")));
        var arities=inv.RootElement.GetProperty("rows").EnumerateArray().ToDictionary(x=>x.GetProperty("opcode").GetUInt32(),x=>x.GetProperty("catalog_arity").GetInt32());
        int? Arity(uint op)=>arities.TryGetValue(op,out int n)?n:null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games/神採りアルケミーマイスター"})
        {
            string iniPath=Path.Combine(root,corpus,"SYS4REG.INI");byte[] ini=File.ReadAllBytes(iniPath);string iniHash=Hash(ini);
            foreach(string path in Directory.EnumerateFiles(Path.Combine(root,corpus,"SAVE")).Where(p=>Regex.IsMatch(Path.GetFileName(p),@"^SAVE\d+\.DAT$",RegexOptions.IgnoreCase)).OrderBy(p=>p,StringComparer.Ordinal))
            {
                byte[] bytes=File.ReadAllBytes(path);string sha=Hash(bytes),fixture=Path.GetRelativePath(root,path);string stage="parse",group="unknown",last="unknown";int resources=0,frames=0,records=0;object[] sources=Array.Empty<object>();string? failure=null;
                try
                {
                    var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));
                    frames=slot.Frames.Length;records=slot.RecordCount;resources=slot.Resources764.PrimaryReloadCount+slot.Resources764.SecondaryReloadCount;
                    last=vfs.GetNumericLogicalId(unchecked((int)slot.Frames[^1].ScriptId));
                    // Actual saved source sequence and required resource shape, not slot number.
                    group=string.Join(",",slot.Frames.Select(f=>f.ScriptId))+"/resources="+resources+"/banks="+string.Join(",",slot.BankCounts);
                    stage="admission";var prep=Sys4NativeLoadPreparation733.PrepareSlot(vfs,slot,ini,Arity,Budget,Budget);
                    sources=prep.Sources.Select(s=>(object)new{s.Id,s.LogicalId,s.Sha256}).ToArray();
                    afterAdmission904?.Invoke(prep,fixture,sha,iniHash,slot.Resources764.PrimaryReloadCount,slot.Resources764.SecondaryReloadCount);
                    stage="core-join";var vm=prep.Candidate;var saved=vm.NativeSavedRecordGraph723!;
                    uint rng=vm.RandomState;int pc=vm.NativeSavedResumeByte717(0)!.Value;
                    var core=Sys4CanonicalSessionCore.CreateNativeRestore783(vm,(_,_,state,registry)=>new Range(state,registry));
                    Check(ReferenceEquals(core.Vm,vm)&&ReferenceEquals(core.Registry,saved.Registry)&&ReferenceEquals(core.Manager,saved.Manager),"single VM/record/manager owner graph");
                    Check(core.ViewState.First428==unchecked((int)saved.Input.Manager4ACAC)&&core.ViewState.Count42C==unchecked((int)saved.Input.Manager4ACB0),"saved configured range exact signed bits");
                    uint[] copied=new uint[185];saved.Input.CopyCopiedRecord(copied);
                    for(int i=0;i<copied.Length;i++)Check(core.ViewState.RecordWord(i*4)==copied[i],"saved embedded view coefficient");
                    Check(!core.View.MatrixReady,"no fabricated retained physical matrix");
                    Reject(()=>core.View.MatrixWord(0),"missing physical matrix read refuses");
                    Reject(()=>Sys4CanonicalSessionCore.CreateNativeRestore783(vm,(_,_,state,registry)=>new Range(state,registry)),"duplicate core claim refuses");
                    Reject(()=>vm.StepFrame(),"incomplete session still refuses ordinary execution");
                    Check(vm.RandomState==rng&&vm.NativeSavedResumeByte717(0)==pc&&vm.NativeInitializationInstructions718==0&&vm.FrameCount==0,"construction preserves VM execution/RNG");
                    joined++;stage="canonical-core-joined";
                    // Deliberately no complete-session/L1/continuation claim here.
                }
                catch(Exception e) when(e is InvalidDataException or InvalidOperationException or ArgumentException or NotSupportedException)
                {failure=e.GetType().Name+": "+e.Message;}
                Check(Hash(File.ReadAllBytes(path))==sha,"immutable DAT hash after case");
                cases.Add(new(fixture,sha,iniHash,group,resources,frames,records,bytes.Length,last,stage,failure,sources));
            }
            Check(Hash(File.ReadAllBytes(iniPath))==iniHash,"immutable INI hash after corpus");
        }
        // Stable automatic ranking: source/resource complexity first, then size;
        // path breaks ties only. No coverage inference from numbered slot IDs.
        var ranked=cases.Where(c=>c.Failure==null).OrderBy(c=>c.Resources).ThenBy(c=>c.Frames).ThenBy(c=>c.Records).ThenBy(c=>c.Bytes).ThenBy(c=>c.Fixture,StringComparer.Ordinal).ToArray();
        var representatives=ranked.GroupBy(c=>c.Group).Select(g=>g.First()).ToArray();
        File.WriteAllText(Path.Combine(output,"case-diagnostics783.json"),JsonSerializer.Serialize(cases,new JsonSerializerOptions{WriteIndented=true}));
        Check(cases.Count==331&&joined==329&&cases.Count(c=>c.Failure!=null)==2,"bounded known corpus, protected refusals isolated");
        Reject(()=>Sys4CanonicalSessionCore.CreateNativeRestore783(new Sys4Vm(),(_,_,state,registry)=>new Range(state,registry)),"ordinary VM rejected");
        var report=new{status="PASS_CORE_JOIN_ONLY",checks,total=cases.Count,joined,firstRanked=ranked.First(),representatives,cases,
            milestones=new{L1=false,L2=false,L3=false,L4="corpus admission/core only",L5=false,L6=false},
            nextBoundary="Full canonical services/device/clock/audio join; callback remains B7@228, no callback execution attempted by this harness.",
            scope="Read-only genuine corpus, automatic actual-metadata ranking, same canonical VM/registry/manager/core, saved view restoration, no default physical matrix. Construction only, no device/asset pixels/audio/text output, no adoption/ordinary execution/gameplay/performance acceptance."};
        File.WriteAllText(Path.Combine(output,"restore-corpus783.json"),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS783 core join {joined}/{cases.Count}; first={ranked.First().Fixture}; representative groups={representatives.Length}; L1/L2 remain open.");
    }
}
