using Kamidori.Runtime;
using Kamidori.Scripting;

// 962: what the ahead preparation of the menu images costs the first passes of a restored session.
// 1. The load itself adopts the two full menu sheets, before the first instruction runs; no pass does.
// 2. No image is adopted before the authored sleep C8 has started: the adoption fills the wait, it does not lengthen it.
// 3. A worker decodes an image without a second copy of its pixels.
// 4. All admitted images are still prepared.
// Prints numeric IDs, sizes, counts and times only.
internal static class MenuImagePasses962Tests
{
    internal static void Run(string root,string output,string slots)
    {
        var failures=new List<string>();
        foreach(int slot in slots.Split(',').Select(int.Parse))
        {
            bool ready=false;int adopted=-1;
            MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot.ToString("000")),slot,(client,mode)=>
            {
                if(!ready)failures.Add("save "+slot+": the first instruction finds its menu sheets missing (adopted by then: "+adopted+")");Check(client,slot,mode,failures);
            },s=>{var menu=s.MenuImages957!;adopted=menu.Adopted;ready=Sheets(menu).All(id=>s.Cold.Loader!.HasVariant(id,0,false));});
        }
        Console.WriteLine((failures.Count==0?"PASS":"FAIL")+"962_MENU_IMAGE_PASSES saves="+slots+" failures="+failures.Count);
        if(failures.Count!=0)throw new InvalidDataException("Menu image passes 962:\n"+string.Join("\n",failures));
    }
    private static int[] Sheets(Sys4CanonicalMenuImages957 menu)=>menu.Classified.Order.Take(menu.Classified.PerPlan["sheets"]).ToArray();
    private static void Check(Sys4CanonicalRestoreClient832 client,int slot,int mode,List<string> failures)
    {
        void Expect(bool ok,string why){if(!ok)failures.Add("save "+slot+": "+why);}
        var s=client.Session;var vm=s.Core.Vm;var menu=s.MenuImages957??throw new InvalidDataException("menu image owner");var loader=s.Cold.Loader!;
        var sheets=Sheets(menu);Expect(sheets.Length==2&&sheets.All(menu.Admits),"two admitted menu sheets");
        var arrays971=MenuImageArrays971Tests.Begin(menu);int before=0,atSleep=0,sleeps=0,adopting=0,early=0,unslept=0,passes=0;
        void Observe(Sys4Script _,Sys4Instruction i){if(i.Opcode==0xC8)atSleep=menu.Adopted-before;}
        vm.ManagedInstruction+=Observe;var player=new MenuEntries957Tests.Player(client);var clock=System.Diagnostics.Stopwatch.StartNew();double worst=0;
        while(!menu.AheadComplete)
        {
            if(clock.Elapsed.TotalSeconds>120)throw new TimeoutException("the worker comes to an end");
            before=menu.Adopted;atSleep=0;double ms=menu.AdoptedMilliseconds;int requested=vm.TimerState.SleepRequestCount;var t=player.Step();passes++;int adopted=menu.Adopted-before;
            if(t.StopOpcode==0xC8&&t.FrameExecutedInstructionCount>0)sleeps++;
            if(adopted==0)continue;
            adopting++;worst=Math.Max(worst,menu.AdoptedMilliseconds-ms);if(atSleep!=0)early++;if(vm.TimerState.SleepRequestCount==requested)unslept++;
        }
        player.Detach();vm.ManagedInstruction-=Observe;
        Expect(adopting>0,"no pass adopted an image");Expect(early==0,early+" of "+adopting+" adopting passes did it before their authored sleep started");Expect(unslept==0,unslept+" passes adopted without an authored sleep");
        var open=menu.Classified.Resources.Where(id=>menu.Admits(id)&&!loader.HasVariant(id,0,false)).ToArray();Expect(open.Length==0,"not prepared: "+string.Join(",",open.Take(20)));
        MenuImageArrays971Tests.End(s,menu,arrays971,Expect);
        // The decoder itself needs its planes and one picture; a second picture would be garbage for the collector during play.
        var data=s.Vfs.ResolveNumeric(sheets[1]).ReadAllBytes();Sys4NativeImageRgba.Decode(data,32);s.Cold.Images!.Decode957(sheets[1],0,data);
        long a=GC.GetAllocatedBytesForCurrentThread();var plain=Sys4NativeImageRgba.Decode(data,32);long b=GC.GetAllocatedBytesForCurrentThread();var ahead=s.Cold.Images.Decode957(sheets[1],0,data);long c=GC.GetAllocatedBytesForCurrentThread();
        Expect(ahead.Pixels.AsSpan().SequenceEqual(plain.WithColorKey(0)),"the picture of the worker differs");Expect(c-b<b-a+plain.Pixels.Length/2,"decoding ahead copies the picture: "+(c-b)+" against "+(b-a)+" bytes");
        Console.WriteLine("PASSES962 save="+slot+" mode="+mode+" sheets="+string.Join(",",sheets)+" passes="+passes+" sleeps="+sleeps+" adopting="+adopting+" beforeSleep="+early+" adopted="+menu.Adopted+" adoptedMs="+menu.AdoptedMilliseconds.ToString("F0")
            +" longestPassAdoption="+worst.ToString("F1")+" longestImage="+menu.AdoptedWorstMilliseconds.ToString("F1")+" decodeBytes="+(b-a)+"/"+(c-b));
    }
}
