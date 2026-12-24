using Kamidori.Runtime;
using Kamidori.Scripting;

// 964: a loaded game keeps the shader level of the running process, so opcode
// 251 reaches the type-3 queue and its blur is drawn until its authored end.
// The route is the stage entry of RestoredPlay963Tests. Numbers only.
internal static class Blur964Tests
{
    // The effect files of the calling session. The probes have no Title session
    // with a device, so they supply what the development host reads.
    // PROBE_EFFECTS964=0: a caller at shader level 0, as every load before 964.
    internal static (byte[],byte[])? Effects(string root)
    {
        if(Environment.GetEnvironmentVariable("PROBE_EFFECTS964")=="0")return null;
        string folder=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeQueueEffectPayload188Final");
        return(File.ReadAllBytes(Path.Combine(folder,"rcdata-201-1041.bin")),File.ReadAllBytes(Path.Combine(folder,"rcdata-203-1041.bin")));
    }
    internal sealed class Seen
    {
        private readonly Sys4CanonicalSession session;internal readonly List<string> Sites=new();internal readonly List<(int Length,bool Complete)> Drawn=new();
        internal int Level=>session.Device!.QueueHost.ShaderLevelB614;internal bool Enabled=>session.Core.Queue.Type3Enabled;
        internal Seen(Sys4CanonicalSession session)
        {
            this.session=session;var vm=session.Core.Vm;
            vm.ManagedInstruction+=(_,i)=>{if(i.Opcode==0x251)Sites.Add(vm.NativeRestoreActiveSource857+"@"+i.ByteOffset.ToString("X"));};
            session.Device!.QueueHost.DiagnosticType3=(_,sample)=>Drawn.Add(((int)sample.Length,sample.Complete));
        }
        public override string ToString()=>"level="+Level+" type3="+Enabled+" commands="+string.Join(",",Sites)+" drawn="+Drawn.Count+" first="+(Drawn.Count==0?"none":Drawn[0].Length)+" ended="+Drawn.Count(d=>d.Complete);
    }
    internal static Seen? Last;
    internal static void Run(string root,string output,string slot)
    {
        RestoredPlay963Tests.Run(root,output,slot+":stage");var s=Last!;var failures=new List<string>();
        void Check(bool ok,string what){if(!ok)failures.Add(what);}
        Check(s.Level==2&&s.Enabled,"the loaded session has shader level 2 and the type-3 queue");
        Check(s.Sites.Contains("AIM.BIN@2F4"),"the route reaches the blur of the mission page");
        Check(s.Drawn.Count>1&&s.Drawn[0].Length>0,"the blur is drawn with a length");
        Check(s.Drawn.Count(d=>d.Complete)>=1&&s.Drawn.Count>0&&s.Drawn[^1] is{Complete:true,Length:0},"the blur ends at length 0");
        Check(s.Drawn.Zip(s.Drawn.Skip(1)).All(p=>p.Second.Length<=p.First.Length),"the length only falls");
        if(failures.Count!=0)throw new InvalidDataException("Blur964 "+s+"\n"+string.Join("\n",failures));
        Console.WriteLine("PASS964_BLUR "+s+" lengths="+string.Join(",",s.Drawn.Select(d=>d.Length)));
    }
}
