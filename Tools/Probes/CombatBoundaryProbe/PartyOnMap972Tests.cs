using Kamidori.Runtime;
using Kamidori.Scripting;

// The party menu on the map after a load of a save that was made elsewhere. FELLOW draws the
// selected unit from other columns there (0..2 by its health, FELLOW@8574..8714) than in the Town
// (3), and SETCH's divided pictures of the same files do not serve it. Real clicks: every listed
// unit, both arrows, back to the map, a move, and the same again. Numbers, sizes and script names only.
// selection: saves joined by "+", loaded one after the other in this process. "5" is a save of the
// corpus, a trailing "!" first points at the own units (the map then loads their divided pictures), a leading "health:" shows hurt units instead of a move, "first:" ends after the first visit, "copy:<folder>/<slot>" a copy of
// a save made in play; "@n" enters a later stage of the lists; a leading "timed:" only measures passes: a move, then the menu and back five times.
internal static class PartyOnMap972Tests
{
    private const uint Mode=0,Unit=0x2D2843,Selected=0xF3595,Listed=0x3C5D45,Pages=0x3C5D44,Count=0x3C5D4B,Flags=0x63BC1,Health=0x63E19,HealthMaximum=0x5406C,
        Definition=0x6383D,Remap=0x2B6A94,Clothing=0x642C9,Clothes=0x2D3018,Units=0x2B10BC;
    private const int Field=4,Portrait=0x88AC,Slot=194,FirstUnit=9,NextPage=7,Party=10; // FELLOW@57A8..5834: entries 9..14 are the listed units, 6 and 7 the arrows
    // Mode, day and number of units of each corpus save, to choose one with a large roster.
    private static void Rosters(string root)
    {
        foreach(string path in Directory.GetFiles(Path.Combine(root,LoadAdmission946Tests.Inputs,"SAVE"),"SAVE*.DAT").OrderBy(x=>x,StringComparer.Ordinal))
        {
            Sys4NativeSaveSlot710 slot;try{slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(File.ReadAllBytes(path),64*1024*1024));}catch(Exception e)when(e is InvalidDataException or NotSupportedException or ArgumentException){continue;}
            int V(uint cell)=>slot.Integer(cell);Console.WriteLine("ROSTER "+Path.GetFileName(path)+" mode="+V(Mode)+" day="+V(0x3697)+" units="+Enumerable.Range(1,99).Count(u=>(V(Flags+(uint)u)&3)!=0)+" flags="+string.Join(",",Enumerable.Range(1,99).Select(u=>V(Flags+(uint)u)&0xF).Where(f=>f!=0).GroupBy(f=>f).Select(g=>g.Key.ToString("X")+"x"+g.Count())));
        }
    }
    internal static void Run(string root,string output,string selection)
    {
        if(selection=="list"){Rosters(root);return;}
        ThreadPool.GetMaxThreads(out int maxWorkers,out int maxIo);ThreadPool.SetMinThreads(Math.Min(256,maxWorkers),Math.Min(256,maxIo));
        int n=0;foreach(string next in selection.Split('+'))
        {
            string one=next;bool timed=one.StartsWith("timed:",StringComparison.Ordinal);if(timed)one=one[6..];bool first=one.StartsWith("first:",StringComparison.Ordinal);if(first)one=one[6..];bool health=one.StartsWith("health:",StringComparison.Ordinal);if(health)one=one[7..];bool pointed=one.EndsWith("!",StringComparison.Ordinal);string item=one.TrimEnd('!');int skip=0;if(item.LastIndexOf('@') is >0 and var mark){skip=int.Parse(item[(mark+1)..]);item=item[..mark];}
            string? copy=null;int slot;if(item.StartsWith("copy:",StringComparison.Ordinal)){int cut=item.LastIndexOf('/');slot=int.Parse(item[(cut+1)..]);copy=Path.Combine(Path.GetFullPath(item[5..cut]),"SAVE","SAVE"+slot.ToString("00")+".DAT");}else slot=int.Parse(item);
            string folder=Path.Combine(output,"Load"+n++);MenuEntries957Tests.Restore(root,folder,slot,(client,mode)=>One(client,mode,item,pointed,skip,health,first,timed),fixture972:copy);
        }
        Console.WriteLine("PASS972_PARTY_ON_MAP "+selection);
    }
    private static void Must(bool ok,string why){if(!ok)throw new InvalidDataException("Party on the map 972: "+why);}
    private static void One(Sys4CanonicalRestoreClient832 client,int mode,string name,bool pointed,int skip,bool health,bool first,bool timed)
    {
        var s=client.Session;var vm=s.Core.Vm;int G(uint k)=>vm.TryGetGlobalInteger(k,out int v)?v:0;var p=new MenuEntries957Tests.Player(client);
        var loads=new List<(int Resource,int Column,bool Ready,double Ms)>();var clock=new System.Diagnostics.Stopwatch();int wanted=0;bool ready=false;
        void Watch(Sys4Script source,Sys4Instruction i)
        {
            if(clock.IsRunning){clock.Stop();s.Core.Registry.Surfaces.TryReadResourceIdentity(Slot,out int now);Must(now==wanted,"slot "+Slot+" holds "+now+" instead of "+wanted);loads.Add((wanted,Column(wanted),ready,clock.Elapsed.TotalMilliseconds));clock.Reset();}
            if(i.ByteOffset!=Portrait||i.Opcode!=0x1F9||!ReferenceEquals(source,s.Closure[Sys4CanonicalPartyImages.FellowResource].Script))return;
            wanted=vm.ReadReplayOperand698(i.Argument(0));ready=s.Cold.Loader!.HasVariant(wanted,0,false)&&s.Cold.Images!.Deferred963?.Has(wanted,0,false)!=true;clock.Start();
        }
        // The cell that FELLOW reads for this unit, computed here from the tables alone.
        int[] Row(int unit){int d=G(Definition+(uint)unit),r=G(Remap+(uint)d);int own=G(Clothing+(uint)(r!=0?r:d));return Enumerable.Range(0,3).Select(c=>G(Clothes+(uint)(own*17+c)) is var v&&v!=0?v:G(Units+(uint)(d*17+c))).ToArray();}
        int Column(int id)=>Array.IndexOf(Row(G(Unit)),id);
        Console.WriteLine("FLAGS "+string.Join(" ",Enumerable.Range(1,99).Where(u=>G(Flags+(uint)u)!=0).Select(u=>u+":"+G(Flags+(uint)u).ToString("X"))));
        if(mode!=Field)Console.WriteLine("ENTERED "+RestoredPlay963Tests.Stage(client,p,mode,skip));
        Console.WriteLine("OWN "+Own()+" listed="+string.Join(",",Enumerable.Range(1,99).Where(u=>(G(Flags+(uint)u)&3)==3)));        string home=p.Settle();Must(home=="FIELD.BIN@5284"&&G(Mode)==Field,"not on the map: "+home);p.Slow.Clear();p.Label=name;
        if(timed){Timed();p.Detach();return;}
        vm.ManagedInstruction+=Watch;
        try
        {
            if(Own()==0&&pointed){s.PreparePictureForCommand964(Row(1)[0],0,true);Console.WriteLine("DRAWN the divided picture of unit 1, as DRAWCHP@418 loads it");} // no own unit stands on this map yet
            else if(pointed)Point();
            if(!health)Visit("before a move");
            if(first)return;
            if(Own()==0){Deploy();home=p.Settle();Point();if(!health)Visit("after a deployment");}
            // Test input only: the health of the units on the map, for the pictures of a hurt and of a badly hurt unit (FELLOW@8600..8714).
            if(health)foreach(var (percent,column) in new[]{(40,1),(20,2)})
            {
                var kept=new List<(uint,int)>();for(uint u=1;u<100;u++)if((G(Flags+u)&3)==3){uint cell=Health+u*3;kept.Add((cell,G(cell)));}
                Visit("health "+percent,percent,column);foreach(var (cell,v) in kept)vm.SetGlobalInteger(cell,v);
            }
            if(!health){Console.WriteLine("MOVED "+RestoredPlay963Tests.Move(client,p));home=p.Settle();
            if(p.last=="SELBOMB.BIN"){Pick(8-FirstUnit);home=p.Settle();} // the first command ends the move (SELBOMB entry 8)
            Must(home=="FIELD.BIN@5284","the map does not come back: "+home);Visit("after a move");}
        }
        finally
        {
            vm.ManagedInstruction-=Watch;Console.WriteLine("MEMORY managedMB="+(GC.GetTotalMemory(true)>>20)+" workingSetMB="+(Environment.WorkingSet>>20));foreach(string slow in p.Slow)Console.WriteLine("SLOW "+slow);
            var d=s.Cold.Images!.Deferred963;Console.WriteLine("PREPARED menuAhead="+s.MenuImages957?.Adopted+" menuAtCommand="+s.MenuImages957?.OnDemand+" worst="+s.MenuImages957?.OnDemandWorstMilliseconds.ToString("F1")+" playAtCommand="+d?.OnDemand+" worst="+d?.OnDemandWorstMilliseconds.ToString("F1")+" pictures="+string.Join(" ",loads.Select(l=>l.Resource).Distinct().Select(id=>{var i=s.Cold.Loader!.CopyPreparedImageForSetup(id,0,s.Raster);return id+"="+i.Width+"x"+i.Height;})));
            Console.WriteLine("LOADS "+string.Join(" ",loads.Select(l=>l.Resource+"/"+l.Column+(l.Ready?"":"*")+"="+l.Ms.ToString("F1"))));
        }
        Must(!vm.NativeRestoreFaulted817,"the session is faulted");p.Detach();
        Must((health?new[]{0,1,2}:new[]{0}).All(c=>loads.Any(l=>l.Column==c)),"columns seen: "+string.Join(",",loads.Select(l=>l.Column).Distinct()));

        void Timed()
        {
            if(Own()==0){Deploy();p.Settle();}
            for(int run=1;run<=5;run++)
            {
                p.Passes972=new();p.Slow.Clear();string moved="no move";if(run==1){moved=RestoredPlay963Tests.Move(client,p);p.Settle();if(p.last=="SELBOMB.BIN"){Pick(8-FirstUnit);p.Settle();}}Must(p.last=="FIELD.BIN","the move ends at "+p.last);
                p.Click(new('F',Party));Must(p.Settle().StartsWith("FELLOW.BIN",StringComparison.Ordinal),"the menu does not open");for(int n=0;p.last!="FIELD.BIN"&&n<4;n++){p.Press(true);p.Settle();}Must(p.last=="FIELD.BIN","the menu does not close");
                var all=p.Passes972;p.Passes972=null;Console.WriteLine("RUN "+run+" "+moved+" passes="+all.Count+" above16="+all.Count(x=>x.Ms>16.67)+" above33="+all.Count(x=>x.Ms>33));
                foreach(var g in all.GroupBy(x=>x.At).Where(g=>g.Any(x=>x.Ms>16.67)||g.Key.EndsWith("FELLOW.BIN@EC0")||g.Key.Contains("DRAWMINIMAP.BIN@3B54")||g.Key.Contains("DRAWMAP.BIN@12C")||g.Key.StartsWith("FELLOW.BIN>FIELD")))
                    Console.WriteLine("AT "+run+" "+g.Key+" passes="+g.Count()+" max="+g.Max(x=>x.Ms).ToString("F1"));
                foreach(string slow in p.Slow)Console.WriteLine("SLOW "+run+slow);
            }
        }
        int Own()=>Enumerable.Range(1,9).Count(u=>(G(0x53C16+(uint)u)&1)!=0&&G(0x60CAE+(uint)u)==1);
        // The unit of the first card, by the Deploy button (entry 51), on a cell beside the gate, which the map then shows in its centre (fixture 670).
        void Deploy()
        {
            int before=Own();p.Click(new('F',before));p.Settle();Must(p.last=="FELLOW.BIN","the empty place of the unit bar opens "+p.last);Pick(0);Console.WriteLine("CARD "+p.last+" own="+Own());if(p.last=="FELLOW.BIN")Pick(51-FirstUnit);Must(p.last=="FIELD.BIN","Deploy leads to "+p.last);
            foreach(var (dx,dy) in new[]{(0,80),(-80,0),(80,0),(0,-80)})
            {
                int e=Enumerable.Range(0,p.L(0x2EE4)).FirstOrDefault(n=>{try{var q=Kamidori.Runtime.Fixtures.CanonicalPartyEntry623.ReadFieldPoint(vm,n);return Math.Abs(q[0]-512-dx)<20&&Math.Abs(q[1]-288-dy)<20;}catch(InvalidOperationException){return false;}},-1);if(e<0)continue;
                int[] cell=Kamidori.Runtime.Fixtures.CanonicalPartyEntry623.ReadFieldPoint(vm,e);p.Hover(cell);p.Press(false,cell);string at=p.Settle();Console.WriteLine("DEPLOY entry "+e+" "+at+" own="+Own());if(Own()>before)return;
            }
            Must(false,"no unit deployed");
        }
        void Point()
        {
            p.Settle();int seen=0;Console.WriteLine("FLAGS "+string.Join(" ",Enumerable.Range(1,99).Where(u=>G(Flags+(uint)u)!=0).Select(u=>u+":"+G(Flags+(uint)u).ToString("X"))));
            for(int e=p.L(0x5338);e<p.L(0x2EE4);e++)
            {
                int[] q;try{q=Kamidori.Runtime.Fixtures.CanonicalPartyEntry623.ReadFieldPoint(vm,e);}catch(InvalidOperationException){continue;}
                uint k=(uint)p.L(0x4B68u+(uint)e);int x=p.L(0x467Fu+k),y=p.L(0x48F0u+k);
                if(!Enumerable.Range(1,48).Any(u=>(G(0x53C16+(uint)u)&1)!=0&&G(0x60CAE+(uint)u)==1&&G(0x60CE0+(uint)u)==x&&G(0x60D12+(uint)u)==y))continue;
                p.Hover(q);seen++;
            }
            Console.WriteLine("POINTED units="+seen+" dividedPictures="+Enumerable.Range(1,99).Where(u=>(G(Flags+(uint)u)&3)==3).Count(u=>Row(u).Any(id=>s.Cold.Loader!.HasVariant(id,0,true)&&s.Cold.Images!.Deferred963?.Has(id,0,true)!=true)));Must(seen>0,"no own unit on the map");
        }
        void Visit(string when,int percent=0,int column=0)
        {
            int Hurt()=>Math.Max(1,G(HealthMaximum)*percent/100);
            int before=loads.Count;uint random=vm.RandomState;var shown=new List<int>();
            if(percent!=0)for(uint u=1;u<100;u++)if((G(Flags+u)&3)==3)vm.SetGlobalInteger(Health+u*3,Hurt());
            p.Label=name+" "+when;p.Click(new('F',Party));string at=p.Settle();Must(p.last=="FELLOW.BIN","the menu does not open: "+at);
            var state=vm.CaptureGlobalDataSnapshot();
            for(int page=0;page<Math.Max(1,G(Pages));page++)
            {
                for(int n=0;n<G(Count);n++)
                {
                    int unit=G(Listed+(uint)n);
                    if(percent!=0&&(G(Flags+(uint)unit)&3)==3)vm.SetGlobalInteger(Health+(uint)unit*3,Hurt());
                    if(n!=G(Selected)||percent!=0){if(n==G(Selected)&&G(Count)>1)Pick(n==0?1:0);if(G(Count)>1)Pick(n);}
                    Must(G(Unit)==unit,"unit "+unit+" is not selected but "+G(Unit));shown.Add(unit);
                }
                if(G(Pages)>1)Pick(NextPage-FirstUnit);
            }
            var again=vm.CaptureGlobalDataSnapshot();
            for(int n=0;p.last!="FIELD.BIN"&&n<4;n++){p.Press(true);at=p.Settle();}
            Must(at==home,"the menu does not close: "+at);Must(vm.RandomState==random,"the menu changed the random state");
            foreach(uint cell in Enumerable.Range(0,2000).Select(n=>0x7EA4F+(uint)n).Append(0x7EA39u).Append(0x3697u))
                Must((state.Integers.TryGetValue(cell,out int a)?a:0)==G(cell),"gameplay cell "+cell.ToString("X")+" changed");
            var mine=loads.Skip(before).ToArray();Must(mine.Length>=shown.Count,"pictures "+mine.Length+" of "+shown.Count+" units");
            if(percent!=0)Must(mine.Any(l=>l.Column==column),"no picture of column "+column+": "+string.Join(",",mine.Select(l=>l.Column)));
            Console.WriteLine("VISIT "+name+" "+when+" units="+string.Join(",",shown)+" pages="+G(Pages)+" loads="+mine.Length+" notReady="+mine.Count(l=>!l.Ready)+" worstLoad="+mine.Max(l=>l.Ms).ToString("F1"));
        }
        void Pick(int n){int[] q=CanonicalWorkshop674Point(FirstUnit+n);p.Hover(q);p.Press(false,q);p.Settle();}
        int[] CanonicalWorkshop674Point(int e)=>Kamidori.Runtime.Fixtures.CanonicalWorkshop674.Point(p.L,e,1,5,0x195,0x1F9,0);
    }
}
