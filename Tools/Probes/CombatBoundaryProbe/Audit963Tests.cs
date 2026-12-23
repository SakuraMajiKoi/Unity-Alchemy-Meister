using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
// Owner comparison of a session from the Title and a restored session: names of
// attached fields only, and the authored sites of the opcodes behind them.
internal static class Audit963Tests
{
    private static string State(object? v)
    {
        if(v==null)return "null";
        if(v is Delegate d)return "set";
        if(v is bool b)return b?"true":"false";
        if(v is System.Collections.ICollection c)return "count "+(c.Count==0?"0":"n");
        return "set";
    }
    private static SortedDictionary<string,string> Snapshot(Sys4CanonicalSession s)
    {
        var r=new SortedDictionary<string,string>(StringComparer.Ordinal);var vm=s.Core.Vm;
        void Dump(string name,object? o)
        {
            r[name]=o==null?"null":"set";if(o==null)return;
            for(var t=o.GetType();t!=null&&t!=typeof(object);t=t.BaseType)
                foreach(var f in t.GetFields(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly))
                {
                    if(f.FieldType.IsValueType&&f.FieldType!=typeof(bool)&&Nullable.GetUnderlyingType(f.FieldType)==null)continue;
                    if(f.FieldType==typeof(string))continue;
                    r[name+"."+f.Name.Replace("k__BackingField","")]=State(f.GetValue(o));
                }
        }
        Dump("vm",vm);Dump("audio",vm.AudioState);Dump("text",vm.TextState);Dump("input",vm.InputState);Dump("render",vm.RenderState);Dump("timer",vm.TimerState);Dump("entry",vm.EntryControlState);Dump("voice",vm.VoiceTextPlaybackState);Dump("transition",vm.TransitionState);
        Dump("session",s);Dump("movies",s.Movies);Dump("movieRuntime",s.Movies?.Runtime);Dump("cold",s.Cold);Dump("adv",s.Adv);Dump("advText",s.Adv?.Text);Dump("creator",s.Creator);Dump("host",s.Host);Dump("raster",s.Raster);Dump("sprite",s.Sprite);Dump("device",s.Device);Dump("core",s.Core);Dump("queue",s.Core.Queue);Dump("fonts",s.Fonts);Dump("direct",s.Direct);Dump("wait",s.Wait);Dump("loader",s.Cold?.Loader);
        return r;
    }
    private static readonly HashSet<uint> Watched=new(){0x86,0x87,0x19D,0x20F,0x140,0x236,0x237,0x238,0x239,0x21,0x22,0x24,0x25,0x28,7,6,9,0x143,0x25A,0x1D3,0x1D4};
    private static void Sites(string who,Sys4CanonicalSession s)
    {
        foreach(var g in s.Closure.Values.OrderBy(x=>x.LogicalId,StringComparer.Ordinal).SelectMany(x=>x.Script.Instructions.Where(i=>Watched.Contains(i.Opcode)).Select(i=>(x.LogicalId,i))).GroupBy(x=>x.i.Opcode).OrderBy(g=>g.Key))
            Console.WriteLine("SITES "+who+" op"+g.Key.ToString("X")+" n="+g.Count()+" "+string.Join(" ",g.Select(x=>x.LogicalId+"@"+x.i.ByteOffset.ToString("X")+(g.Key is 0x86 or 0x20F or 0x19D?"("+string.Join(",",x.i.Arguments.Select(a=>a.Type+":"+a.RawValue))+")":"")).Take(60)));
    }
    private static object Field(object o,string name)=>o.GetType().GetField(name,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)!.GetValue(o)!;
    private static HashSet<(int Id,uint Key,bool Divided)> Images(Sys4CanonicalSession s)
    {
        var r=new HashSet<(int,uint,bool)>();
        foreach(System.Collections.DictionaryEntry p in (System.Collections.IDictionary)Field(s.Cold.Loader!,"images"))
            foreach(var k in ((System.Collections.IDictionary)Field(p.Value!,"Variants")).Keys){var v=((uint,bool))k;r.Add(((int)p.Key,v.Item1,v.Item2));}
        return r;
    }
    private static HashSet<(int Slot,int Width,int Height,int Kind)> Created(Sys4CanonicalSession s)
        =>new[]{"prepared","occurrences"}.SelectMany(n=>((System.Collections.IDictionary)Field(s.Creator,n)).Keys.Cast<(int,int,int,int)>()).ToHashSet();
    internal static void Coverage(string root,string output,string slots)
    {
        HashSet<(int Id,uint Key,bool Divided)> images;HashSet<(int,int,int,int)> created;List<(string Name,(int Id,uint Key,bool Divided) Image)> facts;
        using(var client=SetupCosts941Tests.Fresh963(root))
        {
            var f=client.Prepared;images=Images(f);created=Created(f);
            facts=f.MapImages!.MapFacts.Concat(f.MapImages.BattleFacts).Select(x=>(x.Kind+(x.Site!=0?"@"+x.Site.ToString("X"):""),(x.Resource,x.Key,x.Divided))).ToList();
            Console.WriteLine("FRESH images="+images.Count+" created="+created.Count+" facts="+facts.Count+" scriptPrepared="+string.Join(",",f.Closure.Values.Where(x=>x.Script.Instructions.Any(i=>i.Opcode==0x251)).Select(x=>x.LogicalId+":"+string.Join("/",x.Script.Instructions.Where(i=>i.Opcode==0x251).Select(i=>i.ByteOffset.ToString("X"))))));
        }
        foreach(var slot in slots.Split(',').Select(int.Parse))
            MenuEntries957Tests.Restore(root,Path.Combine(output,"S"+slot),slot,(client,mode)=>
            {
                var s=client.Session;var have=Images(s);var menu=s.MenuImages957!;
                var play=s.Cold.Images!.Deferred963!;bool Ok((int Id,uint Key,bool Divided) x)=>have.Contains(x)||x.Key==0&&!x.Divided&&menu.Admits(x.Id)||play.Has(x.Id,x.Key,x.Divided);
                Console.WriteLine("COVER save "+slot+" mode "+mode+" images="+have.Count+" missing="+images.Count(x=>!Ok(x))+" ofWhichDivided="+images.Count(x=>!Ok(x)&&x.Divided)+" keyed="+images.Count(x=>!Ok(x)&&x.Key!=0));
                foreach(var g in facts.GroupBy(x=>x.Name))Console.WriteLine("  FACT "+g.Key+" n="+g.Count()+" missing="+g.Count(x=>!Ok(x.Image)));
                var other=images.Where(x=>!Ok(x)).Except(facts.Select(x=>x.Image)).ToArray();Console.WriteLine("  OTHER missing="+other.Length+" "+string.Join(" ",other.Take(80).Select(x=>x.Id+"/"+x.Key.ToString("X")+"/"+(x.Divided?"d":"p"))));
                var lost=other.Select(x=>x.Id).ToHashSet();
                foreach(var g in s.Closure.Values.SelectMany(x=>x.Script.Instructions.SelectMany(i=>i.Arguments.Where(a=>a.Type==0&&lost.Contains(unchecked((int)a.RawValue))).Select(a=>(x.LogicalId,i.Opcode,Cell:i.Opcode==0x55&&i.Argument(0).Type==3?i.Argument(0).RawValue:0,Id:unchecked((int)a.RawValue))))).Where(x=>x.Opcode is 0x55 or 0x1F9 or 0x249).GroupBy(x=>(x.LogicalId,x.Opcode)))
                    Console.WriteLine("  OTHERBY "+g.Key.LogicalId+" op"+g.Key.Opcode.ToString("X")+" ids="+g.Select(x=>x.Id).Distinct().Count()+" cells="+(g.Max(x=>x.Cell)==0?"":g.Where(x=>x.Cell!=0).Min(x=>x.Cell).ToString("X")+".."+g.Max(x=>x.Cell).ToString("X"))+" first="+string.Join(",",g.Select(x=>x.Id).Distinct().Take(6)));
                // Every map, unit and battle image and both battle targets of a new game are available after the load; nothing else is admitted.
                void Check(bool ok,string why){if(!ok)throw new InvalidDataException("Audit 963, save "+slot+": "+why);}
                var gaps=facts.Where(x=>!Ok(x.Image)).ToArray();Check(gaps.Length==0,gaps.Length+" planned images are not available, first "+gaps.FirstOrDefault());
                Check(new[]{45,46}.All(n=>new[]{1,2}.Any(kind=>s.Creator.HasOccurrenceRecipe(n,1024,576,kind))),"battle targets");
                var sources=Sys4CanonicalMenuImages957.ProtectedSources(s.Core.Vm,s.Vfs);var guarded=sources.Full.Concat(sources.Thumbnails).Concat(sources.Replay696!.Thumbnails).Distinct().ToArray();
                Check(guarded.Length>0&&!guarded.Any(id=>new uint[]{0,0xff00ff00}.Any(k=>play.Has(id,k,false)||play.Has(id,k,true))),"no protected picture is admitted");
                var one=facts.First(x=>play.Has(x.Image.Id,x.Image.Key,x.Image.Divided)&&!have.Contains(x.Image)).Image;int before=play.OnDemand;
                play.Demand(one.Id,0xff123456,one.Divided);Check(play.OnDemand==before,"another colour key stays refused");
                var pictures=s.Cold.Images!;var prior=pictures.ExcludedPixelSource693;pictures.ExcludedPixelSource693=id=>id==one.Id;string refusal="";
                try{play.Demand(one.Id,one.Key,one.Divided);}catch(InvalidOperationException e){refusal=e.Message;}pictures.ExcludedPixelSource693=prior;
                Check(refusal.StartsWith("Quarantined collection source refused before pixel VFS"),"the exclusion hook refuses before the file is read");
                one=facts.First(x=>play.Has(x.Image.Id,x.Image.Key,x.Image.Divided)&&x.Image.Id!=one.Id&&!have.Contains(x.Image)).Image;
                play.Demand(one.Id,one.Key,one.Divided);play.Demand(one.Id,one.Key,one.Divided);Check(play.OnDemand==before+1&&s.Cold.Loader!.HasVariant(one.Id,one.Key,one.Divided),"exactly one preparation");
                var cursors=s.Closure.Values.SelectMany(x=>x.Script.Instructions).Where(i=>i.Opcode==0x86&&i.Arguments.Any(a=>a.Type==0&&a.RawValue>1000)).Select(i=>unchecked((int)i.Arguments.First(a=>a.Type==0&&a.RawValue>1000).RawValue)).Distinct().ToArray();
                Check(cursors.Length>0&&cursors.All(id=>s.Core.Vm.ResourceCursorAvailable?.Invoke(id)==true),"authored cursors are available");Console.WriteLine("  CURSORS "+string.Join(",",cursors)+" protected="+guarded.Length+" play="+s.PlayImagesPlanned963);
                var own=Created(s);Console.WriteLine("  CREATED kind1/2 missing="+string.Join(" ",created.Where(x=>x.Item4!=0&&!own.Contains(x)))+" kind0 missing="+created.Count(x=>x.Item4==0&&!own.Contains(x)));
            });
        Console.WriteLine("PASS963_AUDIT_COVERAGE");
    }
    // The look-ahead of a New Game alone, one step per 16 ms: which part of a slow step is the collector, which the work itself. A measurement.
    internal static void Ahead(string root)
    {
        using var client=SetupCosts941Tests.Fresh963(root,true);var d=client.Prepared.Cold.Images!.Deferred963!;
        var steps=new List<(double Ms,double Pause,int Gen0,int Full)>();long bytes=GC.GetTotalAllocatedBytes();var run=System.Diagnostics.Stopwatch.StartNew();
        while(d.PendingCount>0&&run.Elapsed.TotalSeconds<25)
        {
            int g0=GC.CollectionCount(0),g2=GC.CollectionCount(2);var pause=GC.GetTotalPauseDuration();var w=System.Diagnostics.Stopwatch.StartNew();
            d.Idle();steps.Add((w.Elapsed.TotalMilliseconds,(GC.GetTotalPauseDuration()-pause).TotalMilliseconds,GC.CollectionCount(0)-g0,GC.CollectionCount(2)-g2));Thread.Sleep(2);
        }
        Console.WriteLine("AHEAD adopted="+d.Adopted+" pending="+d.PendingCount+" s="+run.Elapsed.TotalSeconds.ToString("F1")+" steps="+steps.Count+" over16="+steps.Count(x=>x.Ms>16.67)+" over33="+steps.Count(x=>x.Ms>33)+" allocatedMB="+((GC.GetTotalAllocatedBytes()-bytes)>>20)+" gen0="+steps.Sum(x=>x.Gen0)+" full="+steps.Sum(x=>x.Full)+" worstAdopt="+d.AdoptedWorstMilliseconds.ToString("F1"));
        foreach(var x in steps.OrderByDescending(x=>x.Ms).Take(8))Console.WriteLine("STEP ms="+x.Ms.ToString("F1")+" pause="+x.Pause.ToString("F1")+" gen0="+x.Gen0+" full="+x.Full);
        Console.WriteLine("PASS963_AUDIT_AHEAD");
    }
    internal static void Run(string root,string output,string slots)
    {
        SortedDictionary<string,string> fresh;HashSet<string> closure;HashSet<(int,uint,bool)> none=new();
        var folder=Path.Combine(output,"Fresh");Directory.CreateDirectory(folder);
        using(var client=SetupCosts941Tests.Fresh963(root))
        {fresh=Snapshot(client.Prepared);closure=client.Prepared.Closure.Values.Select(x=>x.LogicalId).ToHashSet();Console.WriteLine("FRESH fields="+fresh.Count+" closure="+closure.Count);}
        foreach(var slot in slots.Split(',').Select(int.Parse))
            MenuEntries957Tests.Restore(root,Path.Combine(output,"S"+slot),slot,(client,mode)=>
            {
                var s=client.Session;var mine=Snapshot(s);
                foreach(var p in fresh)if(!mine.TryGetValue(p.Key,out var v)||v!=p.Value)Console.WriteLine("DIFF save "+slot+" "+p.Key+" fresh="+p.Value+" restored="+(v??"absent"));
                foreach(var p in mine)if(!fresh.ContainsKey(p.Key))Console.WriteLine("DIFF save "+slot+" "+p.Key+" fresh=absent restored="+p.Value);
                var names=s.Closure.Values.Select(x=>x.LogicalId).ToHashSet();
                Console.WriteLine("CLOSURE save "+slot+" n="+names.Count+" onlyFresh="+string.Join(",",closure.Except(names).OrderBy(x=>x))+" onlyRestored="+string.Join(",",names.Except(closure).OrderBy(x=>x)));
                if(slot==int.Parse(slots.Split(',')[0]))Sites("restored",s);
            });
        Console.WriteLine("PASS963_AUDIT_FIELDS");
    }
}
