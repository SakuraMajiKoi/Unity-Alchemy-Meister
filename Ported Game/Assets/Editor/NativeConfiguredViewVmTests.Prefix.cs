using System;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Legacy;

internal static partial class NativeConfiguredViewVmTests
{
    // Cold ownership inventory, deliberately no record draw/aging/native clock
    // reconstruction. Legacy elapsed time must never settle these native words.
    private static void RunWitnessedRawPrefix(Sys4Header header,string output)
    {
        var candidate=new DirectoryInfo(Path.GetFullPath(output));
        while(candidate!=null&&!File.Exists(Path.Combine(candidate.FullName,".github/workspace.instructions.md")))candidate=candidate.Parent;
        var root=candidate?.FullName??throw new InvalidOperationException("Prefix requires owned workspace artifact path");
        var fixture=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeRecordPrefix299Fixture/commands.bin");
        var packet=File.ReadAllBytes(fixture);
        using(var sha=SHA256.Create())
            if(BitConverter.ToString(sha.ComputeHash(packet)).Replace("-","")!="D2AEBDECDD48EA3C1D672C8D198249D91F9642F53AB758E5B396C4EF3D6662E4")
                throw new InvalidOperationException("Witnessed prefix packet identity changed");

        var vm=new Sys4Vm();vm.EnableNativeInputBankShadow();
        var empty=new Sys4Script(header,new[]{new Sys4Instruction(60,0x1f6,"cold-setup",Array.Empty<Sys4Argument>())},64);
        vm.StartRootScript(empty,"COLD_NATIVE_RECORD_PREFIX.BIN");
        var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var records=new Sys4NativeRecordRegistry(manager);
        records.PrepareRotationCommands();
        var state=new Sys4NativeConfiguredViewState(manager);var identity=new uint[16];for(var n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0u;
        var pivot=new Sys4PreparedWindowPivotHost(state,manager,()=>1,()=>throw new InvalidOperationException("Cold target query"),()=>throw new InvalidOperationException("Cold window query"));
        var prepared=Sys4PreparedConfiguredViewHost.CreateWindowAdjusted(state,manager,identity,pivot);
        var host=new RangeHost(prepared,manager,state,records);
        var range=new Sys4NativeRangeRenderPass(vm.RenderState,records,new Sys4NativeDeviceSceneState(0,0,0),manager,host);
        var queue=new Sys4NativeSurfaceTransitionQueue(manager);var wait=new Sys4PreparedGraphicsWaitHost(vm,manager,range,()=>0);
        var (_,journal)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new InvalidOperationException("Cold native sleep"));
        vm.AttachRecordedNativePresentation(journal.Bind(()=>0),(ISys4NativeFlaggedInputHost)journal.BindInput(()=>0,new Input()),journal.BindBgm(()=>0,new Bgm()),()=>true,wait,queue,_=>{},range);
        var rng=vm.RandomState;var checks=0;var commands=0;
        void Check(bool yes,string message){checks++;if(!yes)throw new InvalidOperationException("Witnessed raw prefix: "+message);}
        using(var reader=new BinaryReader(new MemoryStream(packet,false)))
        {
            Check(Encoding.ASCII.GetString(reader.ReadBytes(8))=="NRPF299\0","versioned numeric fixture header");
            var count=reader.ReadInt32();Check(count==10563,"bounded witnessed command count");
            for(var index=0;index<count;index++)
            {
                var opcode=reader.ReadUInt32();var originalOffset=reader.ReadInt32();var length=reader.ReadInt32();
                Check(length>=0&&length<=8,"bounded numeric operand count");
                var arguments=new Sys4Argument[length];for(var n=0;n<length;n++)arguments[n]=new Sys4Argument(0,unchecked((uint)reader.ReadInt32()));
                var instruction=new Sys4Instruction(60,opcode,"witnessed-raw-command",arguments);
                vm.StartRootScript(new Sys4Script(header,new[]{instruction},64+8*length),"COLD_NATIVE_RECORD_PREFIX.BIN");
                var trace=vm.StepFrame(1);
                Check(trace.FrameExecutedInstructionCount==1&&trace.StopReason!=Sys4VmStopReason.InvalidOperand&&trace.StopReason!=Sys4VmStopReason.UnsupportedOpcode,
                    "canonical numeric command at original byte "+originalOffset+" opcode "+opcode.ToString("X"));commands++;
            }
            Check(reader.BaseStream.Position==reader.BaseStream.Length,"exact packet consumed");
        }
        var active=0;var finite=0;var ambient=0;
        using(var stream=new MemoryStream())
        {
            using(var writer=new BinaryWriter(stream,Encoding.UTF8,true))
            {
                writer.Write(records.Count);
                for(var index=0;index<records.Count;index++)
                {
                    var id=records.IdAt(index);var record=records.RequireExisting(id);var flags=record.Word(0);
                    if((flags&1)!=0)active++;if((flags&2)!=0)finite++;if((flags&4)!=0)ambient++;
                    writer.Write(id);for(var word=0;word<185;word++)writer.Write(record.Word(word*4));
                    //No actual draw means no finite start timestamp may be inferred.
                    Check(record.Word(0x34)==0,"cold finite channels retain zero native start timestamp");
                }
            }
            var bytes=stream.ToArray();File.WriteAllBytes(Path.Combine(output,"native-record-prefix-cold.bin"),bytes);
            using(var sha=SHA256.Create())
            {
                var digest=BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","");
                Check(vm.RandomState==rng&&vm.RandomModuloCount==0&&vm.RenderState.Layers.Count==0&&host.Begins==0&&host.Visits==0,
                    "cold inventory changes no gameplay RNG/legacy layers and executes no native draw");
                File.WriteAllText(Path.Combine(output,"native-record-prefix-cold-tests.json"),"{\"status\":\"PASS\",\"commands\":"+commands+",\"checks\":"+checks+",\"records\":"+records.Count+",\"active\":"+active+",\"unagedFinite\":"+finite+",\"ambient\":"+ambient+",\"words\":"+(records.Count*185)+",\"sha256\":\""+digest+"\",\"scope\":\"Witnessed10563 numeric commands through canonical VM setters; complete cold185-word records. No clock aging/surface/font bootstrap, native boundary reconstruction, factory/save/video/gameplay acceptance.\"}");
            }
        }
    }
}
