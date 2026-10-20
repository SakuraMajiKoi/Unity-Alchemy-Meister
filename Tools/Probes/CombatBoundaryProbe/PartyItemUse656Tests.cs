using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class PartyItemUse656Tests
{
    private sealed class Owner:ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs{get;}public Sys4Vm Vm{get;}
        internal Owner(IReadOnlyVfs vfs,Sys4Vm vm){Vfs=vfs;Vm=vm;}
        public void ApplyInput(Sys4InputSnapshot value)=>throw new InvalidOperationException("Numeric fixture has no input");
        public Sys4VmTrace StepFrame(int budget)=>Vm.StepFrame(budget);
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame()=>throw new InvalidOperationException("Numeric fixture has no rendering");
        public void Dispose(){}
    }
    private sealed class Se:ISys4NativeSeOwner
    {
        internal readonly List<string> Calls=new();private int identity;
        public int Load(int channel,int id){if(channel!=1||id!=13637)throw new Exception("Unexpected fixture SE load");Calls.Add("Load:1:13637");identity=id;return 1;}
        public int Start(int channel,int mode){if(channel!=1||mode!=0||identity!=13637)throw new Exception("Unexpected fixture SE start");Calls.Add("Start:1:0");return 1;}
        public int Stop(int channel)=>throw new Exception("Unexpected fixture SE stop");
        public int ReadIdentity(int channel)=>channel==1?identity:throw new Exception("Unexpected fixture SE channel");
    }
    internal static void Run(string root,string output)
    {
        var checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new Exception("PartyItemUse656: "+why);}
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);
        Sys4Script Read(int id,string hash)
        {var bytes=vfs.ResolveNumeric(id).ReadAllBytes();Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==hash,"effective entire helper identity");return Sys4ScriptParser.Parse(bytes);}
        var eligible=Read(17509,"f7b2880740cbb96e9bffa64e4cd46d906035c62f6206264b43804a2de20119a4");
        var use=Read(17510,"c4e99cee61ec2292b8aeff77337c2754cedaee96c4fd912f4bed1105a4b7fc33");
        Check(use.Instructions.All(i=>i.Opcode is not (0x53 or 0x54)),"this helper contains no divide/remainder operation");
        var rows=new List<object>();
        Sys4VmTrace Execute(Sys4Vm vm,Sys4Script script,string name)
        {
            vm.ExternalScriptResolver=id=>throw new Exception("Unexpected child: "+id);
            var game=new GameSession(vfs,1);game.AttachCanonicalOwner(new Owner(vfs,vm));vm.StartRootScript(script,name);
            var trace=game.StepFrame(1000);var passes=1;
            while(trace.StopReason==Sys4VmStopReason.StepLimit&&passes++<1000)trace=game.StepFrame(1000);
            Check(trace.StopReason==Sys4VmStopReason.Completed,"whole helper completed: "+trace.StopReason+" "+trace.StopOpcode.ToString("X")+"@"+trace.StopByteOffset.ToString("X")+" "+trace.StopLabel);
            Check(game.TryReadCanonicalItemQuantity(200,out var stock)&&stock==7,"helper does not own stock consumption");
            game.EndCanonicalSession();return trace;
        }
        foreach(var scenario in new[]{"below-maximum","all-full","event-flag-refused","usage-limit-refused"})
        {
            var vm=new Sys4Vm();void G(uint key,int value)=>vm.SetGlobalInteger(key,value);
            G(0x7EA4F+200,7);G(0x4FDC5,1);G(0x1404AA+1,15);G(0x2A9B89,1);G(0x378B,0);G(0x428A,0);
            G(0x2A38FA+15,scenario=="usage-limit-refused"?1:0);G(0x2A39C2+15,scenario=="event-flag-refused"?1:0);G(0x50D,0);G(0x37305+1,1);
            G(0x2A3A26+15,0);G(0x2A3BB6+15,0);
            for(uint c=0;c<3;c++){G(0x2A3A8A+15*3+c,0);G(0x2A3C1A+15*3+c,0);G(0x545DA+3+c,scenario=="all-full"?18:c==0?5:18);G(0x54062+14+10+c,18);}
            var rng=vm.RandomState;Execute(vm,eligible,"CHECKOBJ.BIN");
            Check(vm.TryGetGlobalInteger(0x2A2DDD,out var result)&&result==(scenario=="below-maximum"?0:1),"eligibility result: "+scenario);
            Check(vm.RandomState==rng&&vm.RandomModuloCount==0,"eligibility uses no RNG");rows.Add(new{scenario,result});
        }
        foreach(var current in new[]{5,18})
        {
            var vm=new Sys4Vm();void G(uint key,int value)=>vm.SetGlobalInteger(key,value);var se=new Se();vm.AudioState.AttachNativeSe(se);
            G(0x7EA4F+200,7);G(0x2D2846,200);G(0x2DD428+200,4);G(0x2A9B89,1);G(0x2D2843,1);G(0x428C,1);G(0x63BC1+1,0);G(0x30E168+200,0);G(0x53C16+1,1);
            for(uint c=0;c<3;c++){G(0x30C9F8+200*3+c,c==0?10:0);G(0x545DA+3+c,c==0?current:18);G(0x54062+14+10+c,18);G(0x2A2DA4+c,0);}
            for(uint s=0;s<30;s++){G(0x2E7838+200*30+s,0);G(0x60D44+30+s,0);G(0x61320+30+s,0);}
            var rng=vm.RandomState;Execute(vm,use,"USEITEM.BIN");
            Check(vm.TryGetGlobalInteger(0x545DA+3,out var after)&&after==(current==5?15:18),"resource delta/clamp result");
            Check(vm.TryGetGlobalInteger(0x2D2846,out var returned)&&returned==(current==5?200:0),"successful/no-effect return controls parent consumption");
            Check(se.Calls.SequenceEqual(current==5?new[]{"Load:1:13637","Start:1:0"}:Array.Empty<string>()),"B4 loads then B5 starts only on effect");
            Check(vm.RandomState==rng&&vm.RandomModuloCount==0,"explicit zero spread bypasses the sole RNG branch");
            for(uint s=0;s<30;s++)Check(vm.TryGetGlobalInteger(0x60D44+30+s,out var status)&&status==0,"zero status effects preserve target status");
            Check(vm.RenderState.AtomicUpdateDepth==0,"whole helper ends atomic update");rows.Add(new{current,after,returned,sound=se.Calls});
        }
        File.WriteAllText(Path.Combine(output,"party-item-use656.json"),JsonSerializer.Serialize(new{status="PASS",checks,rows,scope="Whole authored CHECKOBJ/USEITEM via canonical GameSession with explicit synthetic numeric state and recording SE seam; no child stubs, real audio/rendered UI/consumption/production inventory seeding/save/native acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" whole item eligibility/use checks");
    }
}
