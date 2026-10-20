using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CompatibilitySources639Tests
{
    private sealed class RootVfs : IReadOnlyVfs
    {
        private readonly byte[] bytes;
        internal RootVfs(byte[] bytes){this.bytes=bytes;}
        public byte[] ReadAllBytes(string id)=>id is "SYSTEM4.BIN" or "GAMESTART.BIN"?(byte[])bytes.Clone():throw new Exception("Unexpected script");
        public VfsEntry ResolveNumeric(int id)=>throw new Exception("No resources allowed");
        public VfsEntry Resolve(string id)=>throw new Exception("No resources allowed");
        public bool TryResolve(string id,out VfsEntry entry){entry=null!;throw new Exception("No resources allowed");}
    }
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("CompatibilitySources639: "+why);}
        var path=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativePrefixOwnership300Targets/repeat-0/native-prefix-ownership-inventory.json");var bytes=File.ReadAllBytes(path);
        Check(Convert.ToHexString(SHA256.HashData(bytes))=="B560E4DA99FE9EE75F95A9CDD05EAF1B222E03839022ADC542260D09FBCB6736","independent inventory identity");
        using var document=JsonDocument.Parse(bytes);
        var expected=document.RootElement.GetProperty("events").EnumerateArray().Where(e=>e.GetProperty("boundary").GetString()=="before"&&Sys4CompatibilitySourceCapture.IsSourceCommand(e.GetProperty("opcode").GetUInt32())).ToArray();
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var save=Path.Combine(root,"Ported Game/Saves/QUICKSAVE.KPS");var original=SHA256.HashData(File.ReadAllBytes(save));
        var prior=TitleAssetResolver.WorkspaceRoot;TitleAssetResolver.WorkspaceRoot=root;
        Sys4CompatibilitySourceCapture? capture=null;
        var session=new GameSession(vfs){InstructionLimitPerFrame=500,InteractiveMessageWaits=true,TrackNativeInputBanks=true};
        session.PreparedPrologueVmObserver=vm=>capture=new Sys4CompatibilitySourceCapture(vm,expected.Length);
        try
        {
            var oracleOutput=Path.Combine(output,"Profile500Oracle");Directory.CreateDirectory(oracleOutput);
            NativePrefixOwnershipInventory.Run(vfs,oracleOutput,500);
            using var oracle=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(oracleOutput,"native-prefix-ownership-inventory.json")));
            var historical=expected;
            expected=oracle.RootElement.GetProperty("events").EnumerateArray().Where(e=>e.GetProperty("boundary").GetString()=="before"&&Sys4CompatibilitySourceCapture.IsSourceCommand(e.GetProperty("opcode").GetUInt32())).ToArray();
            WorkspaceSaveService.LoadQuick(session,vfs);capture!.Dispose();capture.Dispose();var vm=session.ActiveVm!;
            Check(ReferenceEquals(vm,capture.Vm)&&capture.Commands.Count==expected.Length,"one actual restored VM and complete bounded prefix");
            var provenance=new Sys4CompatibilitySourceProvenance(vfs);var scriptHashes=new SortedDictionary<string,string>();
            for(var n=0;n<expected.Length;n++)
            {
                var actual=capture.Commands[n];var e=expected[n];
                Check(actual.Opcode==e.GetProperty("opcode").GetUInt32()&&actual.Offset==e.GetProperty("offset").GetInt32()&&actual.InstructionCount==e.GetProperty("ExecutedInstructionCount").GetInt32(),$"exact profile500 source chronology at{n}: actual{actual.Opcode:X}@{actual.Offset:X} count{actual.InstructionCount}; expected{e.GetProperty("opcode").GetUInt32():X}@{e.GetProperty("offset").GetInt32():X} count{e.GetProperty("ExecutedInstructionCount").GetInt32()}");
                Check(actual.Arguments.SequenceEqual(e.GetProperty("arguments").EnumerateArray().Select(a=>a.GetProperty("integer").GetInt32())),"runtime integer resolution equals independent inventory");
                Check(actual.DivisionEdge==e.GetProperty("divisionEdge").GetInt32()&&actual.PortClockObservation==e.GetProperty("legacyClockObservationOnly").GetUInt64(),"exact division edge and labelled current-profile port clock observation");
                Check(actual.ScriptName=="root"||actual.ScriptName==e.GetProperty("script").GetString(),"named script identity; anonymous roots remain explicit");
                var resolved=provenance.ResolveScript(actual);Check(resolved==e.GetProperty("script").GetString(),"runtime effective-byte provenance, including anonymous root");
                if(!scriptHashes.ContainsKey(resolved))scriptHashes.Add(resolved,provenance.ScriptSha256(resolved));
            }
            Check(vm.RandomState==2888055511&&session.RecordedInputs.Count==142371&&session.Prologue!.VmTrace.StopByteOffset==0x5284,"saved outcome preserved");
            var rejected=false;try{new Sys4CompatibilitySourceCapture(vm,1);}catch(InvalidOperationException){rejected=true;}Check(rejected,"late capture cannot claim a complete prefix");
            Check(SHA256.HashData(File.ReadAllBytes(save)).SequenceEqual(original),"selected state unchanged");
            var firstHistoricalDifference=Enumerable.Range(0,Math.Min(historical.Length,capture.Commands.Count)).FirstOrDefault(n=>capture.Commands[n].Opcode!=historical[n].GetProperty("opcode").GetUInt32()||capture.Commands[n].Offset!=historical[n].GetProperty("offset").GetInt32()||capture.Commands[n].InstructionCount!=historical[n].GetProperty("ExecutedInstructionCount").GetInt32(),-1);
            Check(!capture.Failed,"complete supported prefix has no capture failure");
            checks+=CompatibilityRecipes641Tests.Validate(root,vfs,capture,provenance);
            var rootCommand=capture.Commands.First(c=>c.ScriptName=="root");
            var raw=rootCommand.OriginalInstruction;var synthetic=new byte[raw.ByteOffset+4+8*raw.ArgumentCount];
            BitConverter.GetBytes(raw.Opcode).CopyTo(synthetic,raw.ByteOffset);
            for(var n=0;n<raw.ArgumentCount;n++){BitConverter.GetBytes(raw.Arguments[n].Type).CopyTo(synthetic,raw.ByteOffset+4+8*n);BitConverter.GetBytes(raw.Arguments[n].RawValue).CopyTo(synthetic,raw.ByteOffset+8+8*n);}
            rejected=false;try{new Sys4CompatibilitySourceProvenance(new RootVfs(synthetic)).ResolveScript(rootCommand);}catch(InvalidOperationException){rejected=true;}Check(rejected,"ambiguous anonymous root rejected before adoption");
            rejected=false;try{new Sys4CompatibilitySourceProvenance(new RootVfs(new byte[Sys4Header.Size])).ResolveScript(rootCommand);}catch(InvalidOperationException){rejected=true;}Check(rejected,"unresolved anonymous root rejected before adoption");
            var header=Sys4Header.Parse(vfs.ReadAllBytes("GAMESTART.BIN"));
            static Sys4Argument L(int n)=>new(0,unchecked((uint)n));
            var boundedVm=new Sys4Vm();using(var bounded=new Sys4CompatibilitySourceCapture(boundedVm,1))
            {
                boundedVm.StartRootScript(new Sys4Script(header,new[]{new Sys4Instruction(60,0x1FA,"free",new[]{L(0)}),new Sys4Instruction(72,0x1FA,"free",new[]{L(1)})},84),"BOUND639.BIN");
                rejected=false;try{boundedVm.StepFrame(10);}catch(InvalidOperationException){rejected=true;}
                Check(rejected&&bounded.Failed&&bounded.Commands.Count==1,"bounded failure keeps incomplete prefix explicitly failed");
                bounded.Dispose();boundedVm.StepFrame(10);Check(bounded.Commands.Count==1,"disposed observer stays detached when VM continues");
            }
            var invalidVm=new Sys4Vm();using(var invalid=new Sys4CompatibilitySourceCapture(invalidVm,1))
            {
                invalidVm.StartRootScript(new Sys4Script(header,new[]{new Sys4Instruction(60,0x1FA,"invalid",new[]{new Sys4Argument(2,0)})},72),"INVALID639.BIN");
                rejected=false;try{invalidVm.StepFrame(1);}catch(InvalidOperationException){rejected=true;}
                Check(rejected&&invalid.Failed&&invalid.Commands.Count==0,"unresolved operand cannot become a guessed capture value");
            }
            File.WriteAllText(Path.Combine(output,"compatibility-sources639.json"),JsonSerializer.Serialize(new{status="PASS_PROFILE500_HISTORICAL_REUSE_UNRESOLVED",checks,commands=capture.Commands.Count,historicalCount=historical.Length,firstHistoricalDifference,anonymousRootCommands=capture.Commands.Count(c=>c.ScriptName=="root"),imageLoads=capture.Commands.Count(c=>c.Opcode is 0x1f9 or 0x249),scriptHashes,scope="Runtime source capture and full effective-byte provenance on actual restored VM, exact independent reflection-based profile500inventory. Historical300chronology differs and is not silently adopted. No Tool artifact dependency in runtime, source decode/upload/ownership adoption, native clocks, rendering or gameplay acceptance."}));
            Console.WriteLine($"PASS {checks} runtime source capture checks; {capture.Commands.Count} commands");
        }
        finally{capture?.Dispose();session.ReturnToTitle();TitleAssetResolver.WorkspaceRoot=prior;}
    }
}
