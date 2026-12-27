using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// The two pictures of an attack that two units make together: BTL@11E40 (attacker, slot 43) and
// BTL@121B0 (partner, slot 44). Numbers, sizes and script names only.
internal static class PairBattle972Tests
{
    private const uint Active=0x53C16,Side=0x60CAE,Row=0x53BB2,Remap=0x2B6A94,Skills=0x546A2,Pair=0x3B0AC8,Usable=0x52C20,UsableCount=0x52C27;
    // Skills with a pair in SKINIT (base and patch, the same 35 rows) and in the first append; the table itself is not saved.
    private static readonly int[] Known=new[]{601,602,621,622,623}.Concat(Enumerable.Range(631,7)).Concat(Enumerable.Range(651,7)).Concat(Enumerable.Range(671,7)).Concat(Enumerable.Range(681,9)).Concat(new[]{691,692}).ToArray();
    // Which saves hold units with such a skill, on the map and in the party.
    private static void Saves(string root,string? folder)
    {
        folder??=Path.Combine(root,LoadAdmission946Tests.Inputs,"SAVE");
        foreach(string path in Directory.GetFiles(folder,"SAVE*.DAT").OrderBy(x=>x,StringComparer.Ordinal))
        {
            Sys4NativeSaveSlot710 slot;try{slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(File.ReadAllBytes(path),64*1024*1024));}catch(Exception e)when(e is InvalidDataException or NotSupportedException or ArgumentException){continue;}
            int G(uint c){try{return slot.Integer(c);}catch(InvalidDataException){return -1;}}var pairs=Known;
            var party=Enumerable.Range(1,99).Where(u=>(G(0x63BC1u+(uint)u)&3)!=0).Select(u=>(Unit:u,Row:G(0x6383Du+(uint)u))).ToArray();
            var live=Enumerable.Range(1,49).Where(n=>(G(Active+(uint)n)&1)!=0).ToArray();
            Console.WriteLine("PAIRSAVE "+Path.GetFileName(path)+" mode="+G(0)+" stage="+G(0x378B)+" option321D="+G(0x321D).ToString("X")+" party="+string.Join(",",party.Select(x=>x.Row))
                +" live="+string.Join(" ",live.Select(n=>n+":"+G(Side+(uint)n)+":"+G(Row+(uint)n)+"["+string.Join(",",Enumerable.Range(0,11).Select(k=>G(Skills+(uint)(n*11+k))).Where(s=>pairs.Contains(s)))+"]")));
        }
    }
    internal static void Run(string root,string output,string selection)
    {
        if(selection=="list"||selection.StartsWith("list:",StringComparison.Ordinal)){Saves(root,selection=="list"?null:selection[5..]);return;}
        ThreadPool.GetMaxThreads(out int maxWorkers,out int maxIo);ThreadPool.SetMinThreads(Math.Min(256,maxWorkers),Math.Min(256,maxIo));
        if(selection is "new" or "new-all"){NewGame(root,selection=="new");return;}
        // <save>:<attacker's row>:<skill>
        var part=selection.Split(':');int save=int.Parse(part[0]),row=int.Parse(part[1]),skill=int.Parse(part[2]);
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+save),save,(client,_)=>Fight(client,row,skill));
        Console.WriteLine("PASS972_PAIR_BATTLE "+selection);
    }
    private static void Must(bool ok,string why){if(!ok)throw new InvalidDataException("Pair battle 972: "+why);}
    private static int Named(Func<uint,int> g,int row,int column){int r=g(Remap+(uint)row),own=g(0x642C9u+(uint)(r!=0?r:row));return g(0x2D3018u+(uint)(own*17+column)) is var v&&v!=0?v:g(0x2B10BCu+(uint)(row*17+column));}
    // The exchange itself comes from FIELD's own opponents (963). Test input only: BTL then finds the named unit and its skill as the player's
    // side of that exchange; the partner is what BTL@8AE..9AD looks for itself among the units on the map.
    private static void Fight(Sys4CanonicalRestoreClient832 client,int row,int skill)
    {
        var s=client.Session;var vm=s.Core.Vm;int G(uint k)=>vm.TryGetGlobalInteger(k,out int v)?v:0;var p=new MenuEntries957Tests.Player(client);
        int first=G(Pair+(uint)skill*2),second=G(Pair+(uint)skill*2+1);Must(row==first||row==second,"skill "+skill+" belongs to "+first+","+second);int partner=row==first?second:first;
        int unit=Enumerable.Range(1,9).First(n=>(G(Active+(uint)n)&1)!=0&&G(Side+(uint)n)==1&&G(Row+(uint)n)==row);
        Console.WriteLine("PAIR skill="+skill+" rows="+row+","+partner+" slot="+unit+" owned="+Enumerable.Range(0,11).Any(k=>G(Skills+(uint)(unit*11+k))==skill));
        var btl=s.Closure[Sys4CanonicalMapImages.Btl].Script;int calls=0;var shown=new List<(int Site,int Id,int Slot,double Ms)>();var clock=new System.Diagnostics.Stopwatch();(int Site,int Id,int Slot) now=default;
        void Watch(Sys4Script source,Sys4Instruction i)
        {
            if(clock.IsRunning){clock.Stop();s.Core.Registry.Surfaces.TryReadResourceIdentity(now.Slot,out int held);Must(held==now.Id,"slot "+now.Slot+" holds "+held+" instead of "+now.Id);shown.Add((now.Site,now.Id,now.Slot,clock.Elapsed.TotalMilliseconds));clock.Reset();}
            if(!ReferenceEquals(source,btl))return;
            if(ReferenceEquals(i,btl.Instructions[0]))
            {
                vm.SetGlobalInteger(0x321D,G(0x321D)&~1); // the player's option: BTL@C06 shows the full battle scene only without this bit
                uint side=G(Side+(uint)G(0xF29C8))==1?0u:1u;int was=G(0xF29C8+side);Must(G(Side+(uint)was)==1,"no unit of the player in this exchange");
                foreach(uint cell in new[]{0x538C2u,0x538C3u})if(G(cell)==was)vm.SetGlobalInteger(cell,unit);
                vm.SetGlobalInteger(0xF29C8+side,unit);vm.SetGlobalInteger(0xF29CA+side,skill);vm.SetGlobalInteger(0x60C4Au+(uint)unit,skill);Console.WriteLine("EXCHANGE side="+side+" unit "+was+" -> "+unit+" attacks="+G(0xF29D6)+","+G(0xF29D7)+" option321D="+G(0x321D).ToString("X"));
            }
            if(i.ByteOffset==0xD2C0)calls++;
            if(i.ByteOffset is 0x11E40 or 0x121B0){now=(i.ByteOffset,vm.ReadReplayOperand698(i.Argument(0)),vm.ReadReplayOperand698(i.Argument(1)));clock.Start();}
        }
        vm.ManagedInstruction+=Watch;string result;
        try{result=RestoredPlay963Tests.Battle(client,p);}
        finally
        {
            vm.ManagedInstruction-=Watch;Console.WriteLine("TOGETHER calls="+calls+" pictures="+string.Join(" ",shown.Select(x=>x.Site.ToString("X")+":"+x.Id+">"+x.Slot+"="+x.Ms.ToString("F1"))));
            foreach(string slow in p.Slow.Where(x=>x.Contains("BTL.BIN")))Console.WriteLine("SLOW "+slow);
        }
        Must(calls>0,"the pair does not attack together");Must(!vm.NativeRestoreFaulted817,"the session is faulted");p.Detach();
        Must(shown.Any(x=>x.Site==0x11E40&&x.Id==Named(G,row,15))&&shown.Any(x=>x.Site==0x121B0&&x.Id==Named(G,partner,16)),"expected "+Named(G,row,15)+" and "+Named(G,partner,16));
        Console.WriteLine("RESULT "+result);
    }
    // What the plan costs a New Game, with and without its deferral, and whether each picture of both columns can be loaded.
    private static void NewGame(string root,bool defer)
    {
        var watch=System.Diagnostics.Stopwatch.StartNew();long before=GC.GetTotalMemory(true);using var costs=new Sys4ImagePreparationCosts938();
        using var client=SetupCosts941Tests.Fresh963(root,defer);var s=client.Prepared;double ms=watch.Elapsed.TotalMilliseconds;long memory=GC.GetTotalMemory(true)-before;
        var facts=s.MapImages!.BattleFacts.Where(f=>f.Kind==Sys4CanonicalMapImages.FactKind.Column15).ToArray();var ids=facts.Select(f=>f.Resource).ToHashSet();
        var wanted=s.Closure.Values.SelectMany(x=>x.Script.Instructions).Where(i=>i.Opcode==0x55&&i.ArgumentCount==2&&i.Argument(0).Type==3&&i.Argument(1).Type==0)
            .Where(i=>i.Argument(0).RawValue is var g&&(g>=0x2B10BC&&g<0x2B570C&&(g-0x2B10BC)%17 is 15 or 16||g>=0x2D3018&&g<0x2DB4E8&&(g-0x2D3018)%17 is 15 or 16)).Select(i=>(int)i.Argument(1).RawValue).Where(v=>v>0).ToHashSet();
        var missing=wanted.Where(id=>!s.Cold.Loader!.HasVariant(id,0,false)&&s.Cold.Images!.Deferred963?.Has(id,0,false)!=true).OrderBy(x=>x).ToArray();
        var mine=costs.Samples.Where(x=>ids.Contains(x.Resource)&&!x.Divided).ToArray();
        Console.WriteLine("NEWGAME deferred="+defer+" setupMs="+ms.ToString("F0")+" managedMB="+(memory>>20)+" pictures="+facts.Length+" decodedNow="+mine.Length+" ms="+mine.Sum(x=>x.TotalMilliseconds).ToString("F0")+" max="+mine.Select(x=>x.TotalMilliseconds).DefaultIfEmpty().Max().ToString("F1")
            +" MB="+(mine.Sum(x=>(long)x.Width*x.Height*4)>>20)+" wanted="+wanted.Count+" missing="+missing.Length+": "+string.Join(",",missing));
        Must(missing.Length==0,missing.Length+" pictures are not prepared");Console.WriteLine("PASS972_PAIR_BATTLE "+(defer?"new":"new-all"));
    }
}
