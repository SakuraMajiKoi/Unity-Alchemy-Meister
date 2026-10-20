using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CanonicalParsedInput548Tests
{
    sealed class FixtureVfs : IReadOnlyVfs
    {
        internal readonly string Path;internal int Resolves;
        internal FixtureVfs(string path){Path=path;}
        public VfsEntry ResolveNumeric(int id){Resolves++;return new VfsEntry("NUMERIC.BIN",VfsSourceKind.Mod,Path,0,checked((int)new FileInfo(Path).Length));}
        public VfsEntry Resolve(string id)=>throw new NotSupportedException();
        public bool TryResolve(string id,out VfsEntry entry){entry=null!;return false;}
        public byte[] ReadAllBytes(string id)=>throw new NotSupportedException();
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;void Check(bool x,string label){checks++;if(!x)throw new InvalidOperationException("Parsed-input548: "+label);}
        var words=new List<uint>();void Op(uint op,params uint[] args){words.Add(op);words.AddRange(args);}
        Op(0x55,9,0x1001,0,100);Op(0x55,9,0x1002,0,700);Op(0xd3);
        Op(0xd4,0,16,0,3,0,uint.MaxValue,0,uint.MaxValue);Op(0xd4,0,1,0,1,0,uint.MaxValue,0,uint.MaxValue);Op(0xd5,0,uint.MaxValue);Op(2);
        byte[] Fixture()
        {
            var data=new byte[Sys4Header.Size+words.Count*4];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(data,0);
            void W(int at,uint value)=>System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(at,4),value);
            W(0x20,0x1c);foreach(var at in new[]{0x28,0x30,0x38})W(at,(uint)words.Count);
            for(var k=0;k<words.Count;k++)W(Sys4Header.Size+k*4,words[k]);return data;
        }
        var bytes=Fixture();var path=System.IO.Path.Combine(output,"numeric-input.bin");File.WriteAllBytes(path,bytes);var vfs=new FixtureVfs(path);
        var plain=Sys4CanonicalScriptClosure.ReadInput(7,vfs);Check(vfs.Resolves==1,"one original resolution");
        var observedCount=0;string? digest=null;Sys4Script? seen=null;
        var observed=Sys4CanonicalScriptClosure.ReadInput(7,vfs,(id,entry,input,script)=>{
            observedCount++;Check(id==7&&entry.LogicalId=="NUMERIC.BIN"&&entry.Length==bytes.Length,"observer source metadata");
            Check(input.SequenceEqual(bytes),"observer sees exact expected byte buffer");digest=Convert.ToHexString(SHA256.HashData(input));seen=script;});
        Check(vfs.Resolves==2&&observedCount==1,"one observation per uncached read");Check(ReferenceEquals(seen,observed.Script),"same parsed script returned to caller");
        Check(digest==Convert.ToHexString(SHA256.HashData(bytes)),"exact parsed-input digest");
        Check(plain.NumericId==observed.NumericId&&plain.LogicalId==observed.LogicalId,"resolution identity unchanged");
        Check(plain.Script.Instructions.Count==7&&observed.Script.Instructions.Count==7,"numeric instructions parsed");
        foreach(var pair in plain.Script.Instructions.Zip(observed.Script.Instructions))
            Check(pair.First.ByteOffset==pair.Second.ByteOffset&&pair.First.Opcode==pair.Second.Opcode&&pair.First.Arguments.SequenceEqual(pair.Second.Arguments),"parsed instruction equivalence");
        var bad=bytes.ToArray();Array.Clear(bad,Sys4Header.Size,4);File.WriteAllBytes(path,bad);var rejected=false;
        try{Sys4CanonicalScriptClosure.ReadInput(7,vfs,(_,_,_,_)=>observedCount++);}catch(Sys4FormatException){rejected=true;}
        Check(rejected&&observedCount==1,"failed parse does not publish input observation");File.WriteAllBytes(path,bytes);
        var fixtureException=new InvalidOperationException("synthetic observer exception");rejected=false;
        try{Sys4CanonicalScriptClosure.ReadInput(7,vfs,(_,_,_,_)=>throw fixtureException);}catch(InvalidOperationException e){rejected=ReferenceEquals(e,fixtureException);}
        Check(rejected,"observer failure is explicit");
        object Execute(Sys4Script script,bool trace)
        {
            var vm=new Sys4Vm();vm.Start(script);vm.SetRandomSeed(123456u);var points=new List<string>();var kernel=Sys4NativeIntegerKernel.Available;var callbacks=0;
            if(trace)vm.ManagedInstruction+=(owner,ins)=>{
                if(ins.Opcode is not (0xd3 or 0xd4 or 0xd5))return;callbacks++;
                Check(ReferenceEquals(owner,script),"observed owner is executing parsed script");var before=vm.TimerState.VirtualTimeMilliseconds;
                var present=vm.TryGetLocalInteger(0x1001,out var value);Check(present&&value==100,"already-held local read");
                Check(vm.TimerState.VirtualTimeMilliseconds==before,"observer getter did not advance time");};
            for(var pass=0;pass<30;pass++)
            {
                var t=vm.StepFrame(100);points.Add(t.StopReason+":"+t.StopOpcode+":"+t.StopByteOffset+":"+t.FrameExecutedInstructionCount+":"+t.VirtualTimeMilliseconds);
                if(t.StopReason is Sys4VmStopReason.Completed or Sys4VmStopReason.EngineTermination)break;
                vm.TimerState.AdvanceHostTime(16);
            }
            Check(points.Count<30,"bounded synthetic timed route completes");Check(vm.RandomState==123456u&&vm.RandomModuloCount==0,"no RNG mutation");
            if(trace)Check(callbacks>=4,"D3 D4 D5 managed observation present");
            Check(!kernel||vm.NativeIntegerInstructionCount>0,"available native integer kernel remains used");
            return new{points,clock=vm.TimerState.VirtualTimeMilliseconds,vm.RandomState,vm.RandomModuloCount,vm.NativeIntegerInstructionCount,vm.NativeIntegerCallCount};
        }
        var off=JsonSerializer.Serialize(Execute(plain.Script,false));var on=JsonSerializer.Serialize(Execute(observed.Script,true));Check(off==on,"observer on/off VM stop/state/RNG/clock/kernel traces identical");
        File.WriteAllText(System.IO.Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Synthetic exact-read observer/parse equivalence and normal D3 D4 D5 trace-on/off state/clock/RNG/kernel proof only; no rendering/live latency/native semantics acceptance",kernelAvailable=Sys4NativeIntegerKernel.Available,digest},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} exact parsed-input and normal timed-observer checks");
    }
}
