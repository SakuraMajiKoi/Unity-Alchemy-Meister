using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;

// 972: the first message behind a load against the same message in an uninterrupted game: text state, glyph and name records, pixels.
// Numbers and hashes only; the picture of the text box goes to the output folder, never into a tracked one.
internal static partial class NativeSaveReload954Tests
{
    private const int BoxTop972=380;
    private static string TextState972(Play956 p)
    {
        var t=p.Vm.TextState;var fonts=p.Live.Fonts!.Session;
        return "size="+t.FontSize+" weight="+t.FontWeight+" face="+Text972Tests.Face(t.FontFace)+" aspect="+t.NativeField313D0+" effect="+t.NativeField55C+" fill="+t.PrimaryColorBgr.ToString("X6")+" edge="+t.SecondaryColorBgr.ToString("X6")+
            " spacing="+t.NativeField564+" secondary="+t.SecondaryFontSize+" radius="+t.LayoutFirst+","+t.LayoutSecond+" gdi="+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Enumerable.Range(0,356).Select(n=>fonts.Current.Layout.ReadByte(n)).ToArray()),0,4)+" speed="+p.Vm.NativeAdvText!.MessageSpeed14E98;
    }
    // The records of text (55000..) and name (59000..): their number and words.
    private static string Records972(Play956 p,int first)
    {
        var words=new uint[185];var all=new List<uint>();int count=0;var registry=p.Live.Core.Registry;
        for(int id=first;id<first+1000;id++){if(!registry.TryGetExisting(id,out var r))continue;r!.CopyWordsTo(words);count++;all.Add((uint)id);all.AddRange(words);}
        return count+"/"+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Runtime.InteropServices.MemoryMarshal.AsBytes<uint>(all.ToArray())),0,6);
    }
    private sealed record Shown972(Look971 Look,string State,string Text,string Name,string Layouts);
    private static Shown972 See972(Play956 p,string name,Sys4VmTrace at,string output)
    {
        var look=See971(p,name,at);var pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];p.Live.CaptureNativeRestorePresentation897(pixels);
        Text972Tests.Png(Path.Combine(output,name.Replace(' ','-')+".png"),pixels,Sys4CanonicalDeviceStack.Width,BoxTop972,Sys4CanonicalDeviceStack.Height);
        // Layout words of text (1) and name (9): size, weight, effect, colours, line height, wrap width.
        string Layout(int slot){var l=p.Live.Cold.AdvLayouts.Require(slot);return slot+":"+string.Join(",",new[]{0x0c,0x10,0x14,0x18,0x1c,0x20,0x24,0x28,0xa8,0xac,0xb0,0xb4,0xb8,0xbc,0xc0,0xc4}.Select(o=>{try{return l.Word(o).ToString("X");}catch(NotSupportedException){return "-";}}))+" retained="+string.Join(";",Enumerable.Range(0,l.RetainedCount).Select(l.Retained).Select(r=>r.Left+","+r.Top+","+r.Right+","+r.Bottom));}
        var made=new Shown972(look,TextState972(p),Records972(p,55000),Records972(p,59000),Layout(1)+" "+Layout(9));
        Console.WriteLine("SHOWN972 "+name+" | "+made.State+" | text="+made.Text+" name="+made.Name+" | "+made.Layouts);return made;
    }
    private static void Same972(S.Checks c,Shown972 a,Shown972 b)
    {
        string where=b.Look.Name+": ";
        c.Check((a.Look.Script,a.Look.Block,a.Look.Stop,a.Look.Text)==(b.Look.Script,b.Look.Block,b.Look.Stop,b.Look.Text),where+"the same message");
        c.Check(a.State==b.State,where+"text state "+b.State+" expected "+a.State);
        c.Check(a.Text==b.Text&&a.Look.Records==b.Look.Records,where+"glyph records "+b.Text+" expected "+a.Text);
        c.Check(a.Name==b.Name,where+"name records "+b.Name+" expected "+a.Name);
        c.Check(a.Layouts==b.Layouts,where+"layouts "+b.Layouts+" expected "+a.Layouts);
        c.Check(a.Look.Pictures.Intersect(b.Look.Pictures).Any(),where+"the picture "+string.Join(",",b.Look.Pictures)+" expected "+string.Join(",",a.Look.Pictures));
    }
    // The first pass that waits at a message; what the host saw when it never comes.
    private static Sys4VmTrace First972(Play956 p)
    {
        Sys4VmTrace last=default!;bool done=false;var seen=new Dictionary<string,int>();
        try{p.Drive(()=>done,t=>{last=t;string at=t.ActiveScriptName+"@"+t.StopByteOffset.ToString("X")+"/"+t.StopOpcode.ToString("X")+"/"+t.StopLabel;seen[at]=seen.GetValueOrDefault(at)+1;done=Waits971(t);},"first message");}
        catch(TimeoutException e){throw new TimeoutException(e.Message+" "+string.Join(" ",seen.OrderByDescending(x=>x.Value).Take(12).Select(x=>x.Key+"x"+x.Value))+" G0="+p.Session.G(0));}
        return last;
    }
    // A page of the backlog breaks its lines where the message broke them (00456490 reads flag 8 only), and the original splits words there too (--text972 breaks).
    // So a split word is no fault by itself; a line that was wrapped at another size than SAVE.BIN@26D0 leaves (22) is one.
    private static void Wrapped972(S.Checks c,Play956 p,int known,string what)
    {
        var log=p.Vm.CaptureNativeHistory950().Records.ToArray();var made=log.Skip(known).Where(r=>(r.Flags&0x60000004u)==0&&r.Text.ToArray() is{Length:>0} b&&b[0]!=0).ToArray();
        c.Check(made.Length>0&&made.All(r=>r.Size==22),"the message log is written at size 22, "+what+": sizes="+string.Join(",",made.Select(r=>r.Size).Distinct())+" records="+made.Length+" splitWords="+Text972Tests.Splits(log).Count);
    }
    // source: an original slot, or userN for slot N of the user's development profile (read only).
    internal static void Text972(string root,string output,string source)
    {
        var c=new S.Checks();checks.Clear();failures.Clear();string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA"),folder=Path.Combine(output,"Tools","Artifacts","text");Directory.CreateDirectory(output);
        byte[] file=source.StartsWith("user",StringComparison.Ordinal)?S.Read(Path.Combine(root,"Ported Game/Saves/DevelopmentSlots949/profile-manual956",Sys4NativeSaveListing.SlotFileName(int.Parse(source[4..])))):S.Read(Path.Combine(inputs,"SAVE",Sys4NativeSaveListing.SlotFileName(int.Parse(source))));
        var slot=Read(file);Console.WriteLine("SOURCE972 "+source+" sha256="+S.Sha(file)+" mode="+slot.Integer(0)+" day="+slot.Integer(Sys4CanonicalRestoreAction829.ElapsedDays)+" frames="+string.Join(" ",slot.Frames.Select(f=>f.ScriptId+"@"+f.BlockIndex))+" log="+Sys4NativeHistory950.Read(slot.Container.Trailer.Span,Budget).Records.Length);var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();var log=new List<string>();
        Saves Open(Saves.Test test)=>new(new Saves.Request(folder,test,7),vfs,index,inputs,output,line=>{lock(log)log.Add(line);});
        void One(Play956 p,Saves saves,Action<Play956> use){try{use(p);}finally{saves.Close();p.Dispose();}}
        Shown972 expected=null!,first=null!;
        var saves1=Open(Saves.Test.Save);One(new Play956(root,output,"text",file,saves1,index,true),saves1,p=>
        {
            // The loaded message, then one that the running story shows: saved, and seen again after the menu.
            first=See972(p,"0 loaded "+source,First972(p),output);
            // What SAVE.BIN@26D0..277C leaves (listing) and the logs of 54 loads of the original show (size, fill, effect): --text972 logs.
            foreach(string part in new[]{"size=22 "," weight=700 "," effect=3 "," fill=FFFFFF "," spacing=10 "," secondary=8 "})c.Check(first.State.Contains(part,StringComparison.Ordinal),"0 loaded:"+" native text state"+part+"in "+first.State);
            var at=On971(p);if(Chooses971(at))at=On971(p);
            expected=See972(p,"1 in play "+source,at,output);var a=p.Save(7);c.Check(a is{Result:0},"the message is saved: "+a?.Refusal);p.Leave();
        });
        c.Check(first.State==expected.State.Replace(Edge(expected.State),Edge(first.State)),"the loaded message has the text state of the story: "+first.State+" expected "+expected.State);
        var saves2=Open(Saves.Test.Load);One(new Play956(root,output,"text",saves2.ReadSlot(7)!,saves2,index,true),saves2,p=>Same972(c,expected,See972(p,"2 loaded with a caller of the test "+source,First972(p),output)));
        // The production way: the System menu of a running Town game, with the real caller.
        byte[] town=S.Read(Path.Combine(inputs,"SAVE","SAVE05.DAT"));var saves3=Open(Saves.Test.Save);One(new Play956(root,output,"text",town,saves3,index,true,menuLoad970:true),saves3,p=>
        {
            p.Drive(new Func<Func<bool>>(()=>{int ready=0;return ()=>ready++>400;})(),_=>{},"town");Console.WriteLine("CALLER972 "+TextState972(p));
            // The preparation ahead of a load (965) has to leave the font stages that this load asks for: the load itself builds none.
            var fonts=p.Live.Fonts!;Sys4PreparedNativeFontGraph.ForgetKept963();var system4=Sys4ScriptParser.Parse(vfs.ReadAllBytes("SYSTEM4.BIN"));
            fonts.PrepareLoadAhead965(fonts.Catalog.Capture794(Budget),p.Live.Closure.Values.Append(new Sys4ResolvedScript(0,"SYSTEM4.BIN",system4)).ToArray(),Sys4CanonicalFontSelection.Configured965(p.Vm));
            long built=Sys4PreparedNativeFontGraph.KeptBuilds963,hits=Sys4PreparedNativeFontGraph.KeptHits963;
            c.Check(p.LoadSlot970(7),"the row of slot 7 reaches the verified handoff");string caller=TextState972(p);Console.WriteLine("CALLER972 "+caller);
            built=Sys4PreparedNativeFontGraph.KeptBuilds963-built;hits=Sys4PreparedNativeFontGraph.KeptHits963-hits;c.Check(built==0&&hits>=2,"the load takes the font stages prepared ahead: builds="+built+" hits="+hits);p.Commit970();p.Input(Sys4InputSnapshot.AvailableIdle);
            Same972(c,expected,See972(p,"3 loaded from the Town "+source,First972(p),output));
            // The story goes on with this state (SC1150 sets size and face only at its start).
            int known=p.Vm.CaptureNativeHistory950().Records.Length;var next=On971(p);if(!Chooses971(next))See972(p,"4 next message "+source,next,output);int messages=1;
            while(messages<9&&!Chooses971(next)&&p.Live.RestoredStory964 is not{Running:false}){next=Next971(p);messages++;}
            if(messages==1&&Chooses971(next))Console.WriteLine("NOTE972 a choice follows the loaded message, no further message was written");else Wrapped972(c,p,known,messages+" messages behind the load");
        });
        c.Count+=checks.Count;c.Failures.AddRange(failures);foreach(string f in c.Failures)Console.WriteLine("FAIL972 "+f);
        Console.WriteLine((c.Failures.Count==0?"PASS":"FAIL")+"972 text "+source+" checks="+c.Count+" failures="+c.Failures.Count);if(c.Failures.Count!=0)Environment.ExitCode=1;
        static string Edge(string state)=>state.Split(' ').Single(x=>x.StartsWith("edge=",StringComparison.Ordinal)); // the colour of the speaker, set for every message
    }
}
