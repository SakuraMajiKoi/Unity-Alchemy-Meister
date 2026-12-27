using Kamidori.Runtime;
using Kamidori.Scripting;

// Which image resources can the authored scripts of a restored mode load without
// a story event, and is each of them available? The answer is derived from the
// script code and the session's own global tables, independently of the image
// plans: every 0x1F9/0x249 site of every script reachable by literal calls from
// the mode's own script, its resource operand traced to a literal or to a global
// table, and that table's cells enumerated up to the next table any script uses.
// The test fails on a column it cannot determine, and on an image that a menu of
// Map, Town or Workshop can load and the session would refuse.
// Prints IDs, offsets and counts only; nothing is resolved or decoded here.
internal static class MenuImageClosure957Tests
{
    private static readonly (int Mode,string Root)[] Modes={(2,"ALLMAP.BIN"),(3,"TOWN.BIN"),(4,"FIELD.BIN"),(6,"STUDIO.BIN")};
    private readonly record struct Source(string Kind,uint Base,int Stride,int Column,int Literal);
    internal static void Run(string root,string output,string slots)
    {
        if(slots.StartsWith("cache:",StringComparison.Ordinal))
        {
            int slot=int.Parse(slots.Substring("cache:".Length));
            MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot.ToString("000")),slot,(client,_)=>CachePlan(client.Session));
            Console.WriteLine("PASS957_MENU_PLAN_CACHE slot="+slot);return;
        }
        var failures=new List<string>();
        foreach(int slot in slots.Split(',').Select(int.Parse))MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot.ToString("000")),slot,(client,mode)=>Report(client,slot,mode,failures));
        Console.WriteLine((failures.Count==0?"PASS":"FAIL")+"957_MENU_IMAGE_CLOSURE saves="+slots+" failures="+failures.Count);
        if(failures.Count!=0)throw new InvalidDataException("Menu image closure 957:\n"+string.Join("\n",failures));
    }
    // Cost of preparing every admitted image, one by one, with the split by stage.
    internal static void Cost(string root,string output,string slots)
    {
        foreach(int slot in slots.Split(',').Select(int.Parse))MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot.ToString("000")),slot,(client,mode)=>
        {
            var menu=client.Session.MenuImages957??throw new InvalidDataException("menu image owner");var samples=new List<Sys4ImagePreparationCosts938.Sample>();long pixels=0;
            long memory=GC.GetTotalMemory(true);var watch=new System.Diagnostics.Stopwatch();
            for(int n=0;n<3;n++){watch.Restart();Sys4CanonicalMenuImages957.PlanUncached957(client.Session.Closure,Array.Empty<Sys4CanonicalMapImages.Fact>());double plan=watch.Elapsed.TotalMilliseconds;Console.WriteLine("PLAN uncached ms="+plan.ToString("F1"));}
            foreach(int id in menu.Classified.Resources.Where(menu.Admits)){using var costs=new Sys4ImagePreparationCosts938();menu.Demand(id,0);samples.AddRange(costs.Samples);}
            foreach(var x in samples)pixels+=(long)x.Width*x.Height;
            Console.WriteLine("COST save="+slot+" mode="+mode+" prepared="+samples.Count+" pixels="+pixels+" totalMs="+samples.Sum(x=>x.TotalMilliseconds).ToString("F0")+" managedBytes="+(GC.GetTotalMemory(true)-memory));
            foreach(var stage in samples.SelectMany(x=>x.Stages).GroupBy(x=>x.Stage))Console.WriteLine("  "+stage.Key+" total="+stage.Sum(x=>x.Milliseconds).ToString("F0")+" max="+stage.Max(x=>x.Milliseconds).ToString("F1"));
            foreach(var x in samples.OrderByDescending(x=>x.TotalMilliseconds).Take(14))Console.WriteLine("  "+x.Resource+" "+x.Width+"x"+x.Height+" ms="+x.TotalMilliseconds.ToString("F1")+" "+string.Join(" ",x.Stages.Select(y=>y.Stage+"="+y.Milliseconds.ToString("F1"))));
            foreach(double limit in new double[]{5,10,20})Console.WriteLine("  above "+limit+" ms: "+samples.Count(x=>x.TotalMilliseconds>limit));
            foreach(var plan in samples.GroupBy(x=>x.Width*x.Height>=200000?"large":"small"))Console.WriteLine("  "+plan.Key+" n="+plan.Count()+" ms="+plan.Sum(x=>x.TotalMilliseconds).ToString("F0")+" pixels="+plan.Sum(x=>(long)x.Width*x.Height));
        });
    }
    private static void CachePlan(Sys4CanonicalSession session)
    {
        var scripts=session.Closure;var facts=(IEnumerable<Sys4CanonicalMapImages.Fact>?)session.MapImages?.MapFacts??Array.Empty<Sys4CanonicalMapImages.Fact>();
        var beforeHits=Sys4CanonicalMenuImages957.PlanCacheHits957;
        var first=Sys4CanonicalMenuImages957.Plan(scripts,facts);var watch=System.Diagnostics.Stopwatch.StartNew();var second=Sys4CanonicalMenuImages957.Plan(scripts,facts);double cachedMs=watch.Elapsed.TotalMilliseconds;
        if(Sys4CanonicalMenuImages957.PlanCacheHits957<=beforeHits||ReferenceEquals(first,second)||!first.Resources.SetEquals(second.Resources)||
            !first.Order.SequenceEqual(second.Order)||!first.Sheets.SequenceEqual(second.Sheets)||!first.AppendUnprepared.SetEquals(second.AppendUnprepared)||
            first.PerPlan.Count!=second.PerPlan.Count||first.PerPlan.Any(p=>!second.PerPlan.TryGetValue(p.Key,out var value)||value!=p.Value))
            throw new InvalidDataException("menu plan exact-input hit did not return an equivalent fresh value");
        watch.Restart();var oracle=Sys4CanonicalMenuImages957.PlanUncached957(scripts,facts);double freshMs=watch.Elapsed.TotalMilliseconds;
        if(!first.Resources.SetEquals(oracle.Resources)||!first.Order.SequenceEqual(oracle.Order)||!first.Sheets.SequenceEqual(oracle.Sheets)||
            !first.AppendUnprepared.SetEquals(oracle.AppendUnprepared)||first.PerPlan.Count!=oracle.PerPlan.Count||
            first.PerPlan.Any(p=>!oracle.PerPlan.TryGetValue(p.Key,out var value)||value!=p.Value))
            throw new InvalidDataException("cached menu plan differs from uncached oracle");
        second.Resources.Add(900000001);var fresh=Sys4CanonicalMenuImages957.Plan(scripts,facts);
        if(fresh.Resources.Contains(900000001))throw new InvalidDataException("mutating returned menu plan changed cached value");

        var changedFacts=facts.Concat(new[]{new Sys4CanonicalMapImages.Fact(Sys4CanonicalMapImages.FactKind.Portrait,0,900000002,true,0,null)}).ToArray();
        var beforeMisses=Sys4CanonicalMenuImages957.PlanCacheMisses957;var changed=Sys4CanonicalMenuImages957.Plan(scripts,changedFacts);
        if(Sys4CanonicalMenuImages957.PlanCacheMisses957<=beforeMisses||!changed.Resources.Contains(900000002))
            throw new InvalidDataException("changed map facts did not miss and recompute menu plan");
        oracle=Sys4CanonicalMenuImages957.PlanUncached957(scripts,changedFacts);
        if(!changed.Resources.SetEquals(oracle.Resources)||!changed.Order.SequenceEqual(oracle.Order)||!changed.Sheets.SequenceEqual(oracle.Sheets)||
            !changed.AppendUnprepared.SetEquals(oracle.AppendUnprepared)||changed.PerPlan.Count!=oracle.PerPlan.Count||
            changed.PerPlan.Any(p=>!oracle.PerPlan.TryGetValue(p.Key,out var value)||value!=p.Value))
            throw new InvalidDataException("changed-input miss differs from uncached oracle");

        Sys4CanonicalMenuImages957.Plan(scripts,facts); // re-prime exact original map facts for closure-only invalidation
        var refusedClosure=new Dictionary<int,Sys4ResolvedScript>(scripts);var selstage=refusedClosure.Values.Single(x=>x.LogicalId=="SELSTAGE.BIN");
        refusedClosure.Remove(selstage.NumericId);beforeMisses=Sys4CanonicalMenuImages957.PlanCacheMisses957;bool refused=false;
        try{Sys4CanonicalMenuImages957.Plan(refusedClosure,facts);}catch(InvalidOperationException){refused=true;}
        if(!refused||Sys4CanonicalMenuImages957.PlanCacheMisses957<=beforeMisses)
            throw new InvalidDataException("changed closure did not miss and preserve missing-script refusal");
        Console.WriteLine("MENU_PLAN_CACHE957 hit=PASS mapFactMiss=PASS closureOnlyRefusal=PASS freshValue=PASS cachedMs="+cachedMs.ToString("F2")+" freshMs="+freshMs.ToString("F2")+" hits="+Sys4CanonicalMenuImages957.PlanCacheHits957+" misses="+Sys4CanonicalMenuImages957.PlanCacheMisses957);
    }
    private static void Report(Sys4CanonicalRestoreClient832 client,int slot,int restored,List<string> failures)
    {
        var s=client.Session;var vm=s.Core.Vm;var closure=s.Closure;var globals=vm.CaptureGlobalDataSnapshot().Integers;
        CachePlan(s);
        // Every global table base any prepared script indexes, for table extents.
        var bases=new SortedSet<uint>(closure.Values.SelectMany(x=>x.Script.Instructions).Where(i=>i.Opcode is 0x61 or 0x12C or 0x12F&&i.ArgumentCount>=3&&i.Argument(1).Type==3).Select(i=>i.Argument(1).RawValue));
        bases.Add(GalleryCgCatalog.CategoryTableBase); // the end of the Gallery's resource table, whose own scripts are not prepared here
        bool Available(int id,uint key,bool divided)=>s.Cold.Loader!.HasVariant(id,key,divided)||!divided&&key==0&&s.MenuImages957?.Admits(id)==true;
        bool Planned(int id,uint key,bool divided)=>s.Cold.Images!.Deferred963?.Has(id,key,divided)==true; // 972: prepared at its command
        Console.WriteLine("FIELDSTATE G0="+vm.CaptureGlobalDataSnapshot().Integers.GetValueOrDefault(0u)+" G428C="+globals.GetValueOrDefault(0x428Cu)+" G428D="+globals.GetValueOrDefault(0x428Du));
        if(restored!=4&&(globals.GetValueOrDefault(0u)==4||new[]{0x428Cu,0x428Du,0x320Au}.Any(cell=>globals.GetValueOrDefault(cell)!=0)))failures.Add("save "+slot+" holds a Field or event picture state outside Field");
        foreach(var (mode,name) in Modes)
        {
            var reach=new SortedSet<int>();var story=new SortedSet<int>();var absent=new SortedSet<int>();var computedCalls=new List<string>();
            var queue=new Queue<int>();queue.Enqueue(closure.Values.Single(x=>x.LogicalId==name).NumericId);
            while(queue.Count>0)
            {
                int id=queue.Dequeue();if(reach.Contains(id)||story.Contains(id)||absent.Contains(id))continue;
                if(s.Adv!.IsStory964(id)){story.Add(id);continue;} // the story owner prepares it at its call (user decision 2026-12-24)
                if(!closure.TryGetValue(id,out var script)){absent.Add(id);continue;}
                reach.Add(id);
                foreach(var i in script.Script.Instructions.Where(i=>i.Opcode==3))
                    if(i.ArgumentCount==1&&i.Argument(0).Type==0)queue.Enqueue(unchecked((int)i.Argument(0).RawValue));else computedCalls.Add(script.LogicalId+"@"+i.ByteOffset.ToString("X"));
            }
            int sites=0,literalSites=0,tableSites=0;var missing=new SortedDictionary<int,SortedSet<string>>();var unknown=new List<string>();var ids=new HashSet<int>();var tables=new SortedDictionary<string,int>();
            foreach(int id in reach)
            {
                var script=closure[id];var code=script.Script.Instructions;
                for(int n=0;n<code.Count;n++)
                {
                    var i=code[n];if(i.Opcode is not (0x1F9 or 0x249))continue;sites++;string at=script.LogicalId+"@"+i.ByteOffset.ToString("X")+(i.Opcode==0x249?"d":"");
                    var keys=Key(code,n,i.Argument(2));if(keys.Count==0){unknown.Add(at+":key");keys.Add(0);}
                    var sources=new HashSet<Source>();Trace(closure.Values,code,n,i.Argument(0),sources,new HashSet<string>(),0);
                    if(sources.Count==0)unknown.Add(at+":no producer");
                    foreach(var u in sources.Where(x=>x.Kind[0]=='?'))unknown.Add(at+":"+u.Kind);
                    if(sources.Any(x=>x.Kind=="table"))tableSites++;else if(sources.Any(x=>x.Kind=="literal"))literalSites++;
                    foreach(var source in sources)
                    {
                        IEnumerable<int> wanted=source.Kind switch{"literal"=>new[]{source.Literal},"table"=>Cells(source),_=>Array.Empty<int>()};
                        foreach(int want in wanted){ids.Add(want);foreach(uint key in keys)if(!Available(want,key,i.Opcode==0x249)&&!Planned(want,key,i.Opcode==0x249)){if(!missing.TryGetValue(want,out var where))missing[want]=where=new();where.Add(at+(source.Kind=="table"?"["+source.Base.ToString("X")+"/"+source.Stride+"+"+source.Column+"]":""));}}
                    }
                }
            }
            IEnumerable<int> Cells(Source t)
            {
                uint end=bases.Where(b=>b>t.Base).DefaultIfEmpty(t.Base+4096).Min();tables[t.Base.ToString("X")+"/"+t.Stride+"+"+t.Column]=(int)(end-t.Base);
                for(uint cell=t.Base+(uint)t.Column;cell<end;cell+=(uint)t.Stride)if(globals.TryGetValue(cell,out int value)&&value>0)yield return value;
            }
            Console.WriteLine("CLOSURE save="+slot+" restored="+restored+" mode="+mode+" scripts="+reach.Count+" story="+story.Count+" absentScripts=["+string.Join(",",absent)+"] computedCalls="+string.Join(",",computedCalls));
            Console.WriteLine("  sites="+sites+" literal="+literalSites+" table="+tableSites+" ids="+ids.Count+" missingIds="+missing.Count+" unknown="+unknown.Count);
            foreach(var group in missing.GroupBy(x=>string.Join(" ",x.Value)).OrderBy(x=>x.Key))Console.WriteLine("  MISSING "+group.Count()+" at "+group.Key+": "+string.Join(",",group.Take(12).Select(x=>x.Key)));
            foreach(string u in unknown)Console.WriteLine("  UNKNOWN "+u);
            failures.AddRange(unknown.Where(u=>u.Contains(":?column")).Select(u=>"save "+slot+" mode "+mode+" unresolved column "+u));
            // 972: a map can be entered after every load; there the party menu asks for the pictures that OtherState excuses elsewhere.
            // Its battles ask for both pictures of a common attack (BTL@11E40, @121B0). Only the companion of an event picture stays excused (SAVE@2FB8).
            if(mode==4)failures.AddRange(missing.SelectMany(m=>m.Value.Where(at=>!at.StartsWith("SAVE.BIN@312C",StringComparison.Ordinal)).Select(at=>"save "+slot+" mode "+mode+" not available: "+m.Key+" at "+at)));
            if(mode!=4)failures.AddRange(missing.SelectMany(m=>m.Value.Where(at=>!OtherState(at)).Select(at=>"save "+slot+" mode "+mode+" not available: "+m.Key+" at "+at)));
            Console.WriteLine("  tables "+string.Join(" ",tables.Select(x=>x.Key+":"+x.Value)));
        }
    }
    // Sites that Map, Town and Workshop reach by a call but never execute, each behind a test of its caller:
    // FELLOW columns 0..2 and DRAWCHP need G0==4 (FELLOW@8574, CONFIG1@4124, CONFIG2@7768, CONFIG3@36B4, CONFIG4@7BA0, CONFIG5@28C0) or G428D (FELLOW@7CCC),
    // DRAWCH through DRAWCHALL needs G428C (CONFIG1@18B0/@1998), the Gallery companion of an event picture needs one on screen, G320A (SAVE@2FB8, ALLMAP@1524).
    // Report checks that the session really has none of these states.
    private static bool OtherState(string at)=>System.Text.RegularExpressions.Regex.IsMatch(at,@"^((FELLOW\.BIN@[0-9A-F]+\[(2B10BC|2D3018)/17|DRAWCHP\.BIN@418d\[538C4/15)\+[012]\]|DRAWCH\.BIN@188\[538C4/15\+7\]|(SAVE\.BIN@312C|ALLMAP\.BIN@15DC)\[FEC76/2\+1\])$");
    // A global column is a general work cell: its value is what each caller wrote last before the call, in the same piece of
    // script, with no call or return between and no jump into it from elsewhere. Null when one caller does not show that.
    private static int[]? CallerColumns(IEnumerable<Sys4ResolvedScript> all,IReadOnlyList<Sys4Instruction> callee,uint cell)
    {
        var id=all.Where(x=>ReferenceEquals(x.Script.Instructions,callee)).Select(x=>x.NumericId).Cast<int?>().SingleOrDefault();if(id==null)return null;
        var columns=new SortedSet<int>();
        foreach(var code in all.Select(x=>x.Script.Instructions))for(int n=0;n<code.Count;n++)
        {
            if(code[n].Opcode!=3||code[n].ArgumentCount!=1||code[n].Argument(0).Type!=0||unchecked((int)code[n].Argument(0).RawValue)!=id)continue;
            int k=n-1;while(k>=0&&code[k].Opcode is not (2 or 3)&&!(code[k].ArgumentCount>0&&code[k].Argument(0).Type==3&&code[k].Argument(0).RawValue==cell))k--;
            if(k<0||code[k].Opcode!=0x55||code[k].Argument(1).Type!=0)return null;
            for(int j=0;j<code.Count;j++)
            {
                if(j>=k&&j<=n||code[j].Opcode is not (0x8C or 0xA0))continue;
                for(int a=code[j].Opcode==0x8C?0:1;a<code[j].ArgumentCount;a++)
                {
                    long to=0x3C+4L*code[j].Argument(a).RawValue; // jump targets count words behind the 0x3C byte header
                    if(code[j].Argument(a).Type==0&&code[j].Argument(a).RawValue!=uint.MaxValue&&to>code[k].ByteOffset&&to<=code[n].ByteOffset)return null;
                }
            }
            columns.Add(unchecked((int)code[k].Argument(1).RawValue));
        }
        return columns.Count==0?null:columns.ToArray();
    }
    private static HashSet<uint> Key(IReadOnlyList<Sys4Instruction> code,int at,Sys4Argument a)
    {
        var result=new HashSet<uint>();
        if(a.Type==0){result.Add(Sys4NativeImagePreparation701.PackKey(unchecked((int)a.RawValue)));return result;}
        for(int n=at-1;n>=0;n--){var i=code[n];if(i.ArgumentCount==0||i.Argument(0).Type!=a.Type||i.Argument(0).RawValue!=a.RawValue)continue;
            if(i.Opcode==0x55&&i.Argument(1).Type==0)result.Add(Sys4NativeImagePreparation701.PackKey(unchecked((int)i.Argument(1).RawValue)));
            else if(i.Opcode==0x51&&i.Argument(1).Type==0&&i.Argument(2).Type==0)result.Add(Sys4NativeImagePreparation701.PackKey(unchecked((int)i.Argument(1).RawValue-(int)i.Argument(2).RawValue)));
            break;}
        return result;
    }
    // Pointers (type 12) are followed to the nearest earlier producer; locals and
    // globals to every writer (of the script, or of all prepared scripts).
    private static void Trace(IEnumerable<Sys4ResolvedScript> all,IReadOnlyList<Sys4Instruction> code,int at,Sys4Argument a,HashSet<Source> result,HashSet<string> seen,int depth)
    {
        if(a.Type==0){int id=unchecked((int)a.RawValue);if(id>0)result.Add(new("literal",0,0,0,id));return;}
        if(depth>6){result.Add(new("?depth",0,0,0,0));return;}
        if(!seen.Add(a.Type+":"+a.RawValue+(a.Type==12?"@"+at:"")))return;
        bool Writes(Sys4Instruction i)=>i.ArgumentCount>=2&&i.Argument(0).Type==a.Type&&i.Argument(0).RawValue==a.RawValue&&i.Opcode is (>=0x50 and <=0x61) or 0x12C or 0x135 or 0x136;
        void From(IReadOnlyList<Sys4Instruction> source,int n)
        {
            var i=source[n];
            if(i.Opcode==0x61){if(i.Argument(1).Type==3)result.Add(new("table",i.Argument(1).RawValue,1,0,0));else result.Add(new("?local table "+i.ByteOffset.ToString("X"),0,0,0,0));}
            else if(i.Opcode==0x12C)
            {
                if(i.Argument(1).Type!=3||i.Argument(3).Type!=0){result.Add(new("?record "+i.ByteOffset.ToString("X"),0,0,0,0));return;}
                int stride=unchecked((int)i.Argument(3).RawValue);
                if(i.Argument(4).Type==0)result.Add(new("table",i.Argument(1).RawValue,stride,unchecked((int)i.Argument(4).RawValue),0));
                else // a column chosen at run time: every literal the script (for a global: every caller) gives it, otherwise unknown
                {
                    var columns=i.Argument(4).Type==3?CallerColumns(all,source,i.Argument(4).RawValue)??Array.Empty<int>():source.Where(x=>x.Opcode==0x55&&x.Argument(0).Type==i.Argument(4).Type&&x.Argument(0).RawValue==i.Argument(4).RawValue&&x.Argument(1).Type==0).Select(x=>unchecked((int)x.Argument(1).RawValue)).Where(c=>c>=0&&c<stride).Distinct().ToArray();
                    if(columns.Length==0)result.Add(new("?column "+i.ByteOffset.ToString("X"),0,0,0,0));
                    foreach(int c in columns)result.Add(new("table",i.Argument(1).RawValue,stride,c,0));
                }
            }
            else if(i.Opcode==0x55)Trace(all,source,n,i.Argument(1),result,seen,depth+1);
            else result.Add(new("?arithmetic "+i.Opcode.ToString("X")+"@"+i.ByteOffset.ToString("X"),0,0,0,0));
        }
        if(a.Type==12){for(int n=at-1;n>=0;n--)if(Writes(code[n])){From(code,n);return;}result.Add(new("?pointer",0,0,0,0));return;}
        bool any=false;
        foreach(var source in a.Type==3?all.Select(x=>x.Script.Instructions):new[]{code})for(int n=0;n<source.Count;n++)if(Writes(source[n])){any=true;From(source,n);}
        if(!any)result.Add(new("?no writer "+a.Type+":"+a.RawValue.ToString("X"),0,0,0,0));
    }
}
