using System.Collections;
using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Scripting;

// 974: the voices of an exchange in the battle scene and of a raised level (SHOWGROW@3B0): was the voice decoded before its command ran, and
// what did the command cost. selection: scripts, or <Field save>[:grow][:small]. small: without the full scene. grow: every unit of the party stands before its next level and its opponent has one point left. Ids, places and times only.
internal static class VoiceBattle974Tests
{
    private const uint Active=0x53C16,Side=0x60CAE,Row=0x53BB2,Remap=0x2B6A94,Experience=0x64391,Level=0x6432D,Health=0x545DA;
    internal static void Run(string root,string output,string selection)
    {
        if(selection=="scripts"){Scripts(root,output);return;}
        var part=selection.Split(':');int slot=int.Parse(part[0]);bool grow=part.Contains("grow");string result="";
        ThreadPool.GetMaxThreads(out int workers,out int io);ThreadPool.SetMinThreads(Math.Min(256,workers),Math.Min(256,io));
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,_)=>result=Play(client,grow,part.Contains("small")));
        Console.WriteLine("PASS974_VOICE_BATTLE "+selection+" "+result);
    }
    // The effective scripts behind the rules of 974: identities, the places that read or write the day cell, and that ROOM never writes its voices.
    private static void Scripts(string root,string output)
    {
        var vfs=Kamidori.Vfs.LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        foreach(string name in new[]{"TOWN","ALLMAP","FIELD","SELSTAGE","CHECKREWARD","ROOM","SHOWGROW","SHOWCC","ADDEXP","BTL","COMMITBTL"})
        {
            byte[] bytes=vfs.ReadAllBytes(name+".BIN");var script=Sys4ScriptParser.Parse(bytes);
            Console.WriteLine("SCRIPT974 "+name+" "+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant()+" day="+string.Join(" ",script.Instructions.Where(i=>Enumerable.Range(0,i.ArgumentCount).Any(n=>i.Argument(n) is{Type:3,RawValue:0x3697})).Select(i=>i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X")))
                +" voices="+string.Join(" ",script.Instructions.Where(i=>i.Opcode is 0xC4 or 0x1BD or 0x2C0).Select(i=>i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X"))));
            if(name=="ROOM")Console.WriteLine("ROOM974 "+string.Join(" ",script.Instructions.Where(i=>Enumerable.Range(0,i.ArgumentCount).Any(n=>i.Argument(n) is{Type:not 0,RawValue:>=0x111 and <=0x117})).Select(i=>i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X")+"("+string.Join(",",Enumerable.Range(0,i.ArgumentCount).Select(n=>i.Argument(n).Type+":"+i.Argument(n).RawValue.ToString("X")))+")")));
        }
        Console.WriteLine("PASS974_VOICE_BATTLE scripts");
    }
    private static string Play(Sys4CanonicalRestoreClient832 client,bool grow,bool small)
    {
        var s=client.Session;var vm=s.Core.Vm;int G(uint k)=>vm.TryGetGlobalInteger(k,out int v)?v:0;var p=new MenuEntries957Tests.Player(client);var streams=client.Sound.VoiceStreams968;
        var kept=(IDictionary)typeof(Sys4NativeOggPreparedStreams).GetField("kept968",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(streams)!;
        string State(int id)
        {
            object? k;lock(typeof(Sys4NativeOggPreparedStreams).GetField("gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(streams)!)k=kept.Contains(id)?kept[id]:null;if(k==null)return "unforeseen";
            var ready=k.GetType().GetField("Ready",BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)!.GetValue(k)!;return ((Task)ready.GetType().GetProperty("Task")!.GetValue(ready)!).IsCompleted?"ready":"decoding";
        }
        var btl=s.Closure[Sys4CanonicalMapImages.Btl].Script;var plays=new List<(string At,int Id,string State,double Ms,double After)>();
        var clock=System.Diagnostics.Stopwatch.StartNew();double began=-1,entered=0;string at="",state="";int id=0;Sys4Script? last=null;
        string Name(Sys4Script x)=>s.Closure.Values.FirstOrDefault(c=>ReferenceEquals(c.Script,x))?.LogicalId??"?";
        void Before(Sys4Script source,Sys4Instruction i)
        {
            if(began>=0){plays.Add((at,id,state,clock.Elapsed.TotalMilliseconds-began,began-entered));began=-1;}
            if(!ReferenceEquals(last,source)){last=source;string n=Name(source);if(n is "ADDEXP.BIN" or "SHOWGROW.BIN" or "SHOWCC.BIN" or "COMMITBTL.BIN")Console.WriteLine("RUN974 "+n+" unit="+G(0x2A9B89)+" side="+G(Side+(uint)G(0x2A9B89))+" gain="+G(0xFEC0C)+" kind="+G(0x2A9B8B)+" exp="+G(Experience+(uint)G(0x2D2845)));if(n is "ADDEXP.BIN" or "SHOWCC.BIN"&&ReferenceEquals(i,source.Instructions[0])||n=="BTL.BIN"&&ReferenceEquals(i,btl.Instructions[0]))entered=clock.Elapsed.TotalMilliseconds;}
            if(ReferenceEquals(source,btl)&&ReferenceEquals(i,btl.Instructions[0]))
            {
                vm.SetGlobalInteger(0x321D,small?G(0x321D)|1:G(0x321D)&~1); // the player's option: BTL@C06 shows the full battle scene only without this bit
                if(grow)foreach(int n in Enumerable.Range(1,49).Where(n=>(G(Active+(uint)n)&1)!=0&&G(Side+(uint)n)==1)){int kind=G(Row+(uint)n),own=G(Remap+(uint)kind);uint who=(uint)(own!=0?own:kind);vm.SetGlobalInteger(Experience+who,99);if(G(Level+who)>1)vm.SetGlobalInteger(Level+who,G(Level+who)-1);}
                if(grow)foreach(uint n in new[]{(uint)G(0xF29C8),(uint)G(0xF29C9)})if(G(Side+n)!=1)vm.SetGlobalInteger(Health+n*3,1); // the answer ends it, so the unit of the party gains experience
            }
            if(i.Opcode is not(0xC4 or 0x2C0)||i.ArgumentCount==0)return;string name=Name(source);if(name.StartsWith("SC",StringComparison.Ordinal))return;
            id=vm.ReadReplayOperand698(i.Argument(0));at=name+"@"+i.ByteOffset.ToString("X");state=State(id);began=clock.Elapsed.TotalMilliseconds;
        }
        vm.ManagedInstruction+=Before;string result;
        try
        {
            result=RestoredPlay963Tests.Battle(client,p);
            // The experience and the raised values follow on the map; their page waits for a click.
            var after=System.Diagnostics.Stopwatch.StartNew();int page=0,clicked=-1;string was="";
            while(grow&&after.Elapsed.TotalSeconds<25&&!(plays.Any(x=>x.At.StartsWith("SHOWGROW.BIN",StringComparison.Ordinal))&&p.last=="FIELD.BIN"))
            {
                var t=p.Step();if(t.StopLabel=="native-message-wait-pending"&&vm.NativeMessageWaitCompletions!=clicked){clicked=vm.NativeMessageWaitCompletions;s.RestoreDeviceInput788!.QueueMouseMessage(0,true);s.RestoreDeviceInput788.QueueMouseMessage(0,false);}
                if(p.last!=was){was=p.last;Console.WriteLine("AFTER974 "+was);}if(p.last is "SHOWGROW.BIN" or "REWARD.BIN"&&++page%40==0)p.Press(false);
            }
        }
        finally{vm.ManagedInstruction-=Before;foreach(var x in plays)Console.WriteLine("VOICE974 "+x.At+" id="+x.Id+" "+x.State+" ms="+x.Ms.ToString("F1")+" afterEntryMs="+x.After.ToString("F0"));}
        p.Detach();if(vm.NativeRestoreFaulted817)throw new InvalidDataException("VoiceBattle974: the session is faulted");
        if(!small&&!plays.Any(x=>x.At.StartsWith("BTL.BIN",StringComparison.Ordinal)))throw new InvalidDataException("VoiceBattle974: no voice in the battle scene");
        if(grow&&!plays.Any(x=>x.At.StartsWith("SHOWGROW.BIN",StringComparison.Ordinal)))throw new InvalidDataException("VoiceBattle974: no voice of a raised level");
        var late=plays.Where(x=>x.State!="ready").ToArray();if(late.Length!=0)throw new InvalidDataException("VoiceBattle974: not decoded before the command: "+string.Join(" ",late.Select(x=>x.At+"/"+x.Id+"="+x.State+":"+x.Ms.ToString("F1"))));
        return result+" plays="+plays.Count+" worst="+plays.Select(x=>x.Ms).DefaultIfEmpty().Max().ToString("F1");
    }
}
