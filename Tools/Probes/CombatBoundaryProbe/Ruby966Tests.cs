using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Scripting;

// One staged line with a visible two-letter reading on the message box of a loaded story, with RubyShiftMode 0 and 1.
// Native, outline effect 3: with 0 the reading, its record and its place on the screen are 56C higher (4593F5, 450CBF);
// with 1 none of the three moves. 0x20A (450480) rebuilds the records without any shift. Numbers and hashes only.
internal static class Ruby966Tests
{
    private const BindingFlags Any=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    private sealed record Shot(int[] Reading,int[] Base,byte[] Pixels);
    internal static void Run(string root,string output,int slot)
    {
        ThreadPool.GetMaxThreads(out int workers,out int io);ThreadPool.SetMinThreads(Math.Min(256,workers),Math.Min(256,io));string result="";
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,mode)=>
        {
            if(mode!=1)throw new InvalidDataException("Save "+slot+" is no story save.");
            var p=new MenuEntries957Tests.Player(client);result=Play(client,p);p.Detach();
        });
        Console.WriteLine("PASS966_RUBY save="+slot+" "+result);
    }
    // A numbered save that an earlier build of the port wrote (folder with SAVE00.DAT, SAVE.DAT, SAVE.BAK), read only:
    // the settings are no part of a save, so it must load and get the values of SYS4INI.
    internal static void EarlierSave(string root,string output,string folder)
    {
        folder=Path.Combine(root,folder);byte[] Read(string name)=>File.ReadAllBytes(Path.Combine(folder,name));
        byte[] file=Read("SAVE00.DAT"),shared=Read("SAVE.DAT"),backup=Read("SAVE.BAK"),ini=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI"));
        int mode=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(file,1<<27)).Integer(0);Directory.CreateDirectory(output);
        var type=typeof(NativeSaveReload954Tests).GetNestedType("Session",Any)!;object session;
        try{session=type.GetConstructors(Any)[0].Invoke(new object?[]{root,output,"Earlier966",file,ini,shared,backup,null,null,null,mode==3,null,null,false});}
        catch(TargetInvocationException e){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException!).Throw();throw;}
        using((IDisposable)session)
        {
            var c=((Sys4CanonicalRestoreClient832)type.GetField("Client",Any)!.GetValue(session)!).Session.Core.Vm.NativeAdvText!.Config;
            string result="wheel="+c.WheelKeyUp+","+c.WheelKeyDown+" redraw="+c.ReDrawTextOnKey+" ruby="+c.RubyShiftMode;
            if((c.WheelKeyUp,c.WheelKeyDown,c.ReDrawTextOnKey,c.RubyShiftMode)!=(8,9,0,1))throw new InvalidDataException("settings after the load: "+result);
            Console.WriteLine("PASS966_EARLIER_SAVE mode="+mode+" sha="+LoadAdmission946Tests.Hash(file)[..16]+" "+result);
        }
    }
    private static string Play(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p)
    {
        void Check(bool ok,string why){if(!ok)throw new InvalidDataException("Ruby966: "+why);}
        var s=client.Session;var vm=s.Core.Vm;var text=vm.NativeAdvText!;var clock=System.Diagnostics.Stopwatch.StartNew();
        T Private<T>(object owner,string name)=>(T)owner.GetType().GetField(name,Any)!.GetValue(owner)!;
        var layouts=Private<Sys4NativeAdvLayouts>(text,"layouts");var records=Private<Sys4NativeRecordRegistry>(text,"records");var font=Private<Sys4PreparedNativeFontSession>(text,"font");
        p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4));
        Sys4VmTrace t;do{t=p.Step();if(clock.Elapsed.TotalSeconds>40)throw new TimeoutException("first message");}while(t.StopLabel!="native-message-wait-pending");
        Check(text.Config.RubyShiftMode==1,"RUBYSHIFTMODE of SYS4INI");
        int effect=vm.TextState.NativeField55C,shift=vm.TextState.LayoutSecond,height=vm.TextState.SecondaryFontHeight;Check(effect==3&&shift>0,"outline effect "+effect+" size "+shift);
        // A loaded session has not run 0x197 (0041D500 -> 44EFE0) yet, so the font of the reading has no size; the staged line asks for it.
        object? reached=typeof(Sys4PreparedNativeFontSession).GetField("native355D4",Any)!.GetValue(font);
        if(reached==null)Check(font.RebuildSecondary(vm.TextState.SecondaryFontSize),"size of the reading's font");
        Console.WriteLine("READING FONT size after the load="+(reached??"none")+" staged="+font.Native355D4);
        text.ReopenAtLoadBoundary();text.PrepareText(font.CurrentNode,"MMMM");text.PrepareRuby("Hg");text.Seal();
        int box=layouts.CurrentSlot;var layout=layouts.RequireDirectSlot(box);var set=typeof(Sys4NativeMessageConfig).GetField("<RubyShiftMode>k__BackingField",Any)!;
        int[] Record(int n){var r=records.RequireExisting(unchecked((int)layout.Word(0x68)+n));return new[]{(int)r.Word(8),(int)r.Word(12),(int)r.Word(16),(int)r.Word(20),(int)BitConverter.Int32BitsToSingle((int)r.Word(0x24)),(int)BitConverter.Int32BitsToSingle((int)r.Word(0x28))};}
        Shot Show(int value)
        {
            set.SetValue(text.Config,value);layouts.ResetPristineBlock(box,0,0x80000000u,records);
            int start=layout.GlyphCount-1;text.ShowImmediate(box,"MMMM",0x80000000u,new byte[]{0x48,0x67});int count=layout.GlyphCount-1-start;Check(count==6,"four letters and two readings, "+count);
            var before=Enumerable.Range(start,6).SelectMany(Record).ToArray();
            for(int n=0;n<24;n++)p.Step();
            var pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];s.CaptureNativeRestorePresentation897(pixels);
            // 00450659..00450669 reads the flag of the entry at the reveal cursor, not of the entry it rebuilds. After a complete
            // line that is the pen entry (0), so every record gets bottom+2*56C and none is shifted, whatever 355E8 is.
            text.Redraw680(box);
            for(int n=start;n<start+6;n++){var g=layout.Glyph(n);var want=new[]{g[1],g[2],g[3],g[4]+2*shift,(int)layout.Word(0xc)+g[1],(int)layout.Word(0x10)+g[2]};Check(Record(n).SequenceEqual(want),"0x20A record "+(n-start)+": "+string.Join(",",Record(n))+" expected "+string.Join(",",want));}
            return new Shot(before.Skip(24).ToArray(),before.Take(24).ToArray(),pixels);
        }
        var one=Show(1);var zero=Show(0);var again=Show(1);
        string N(int[] x)=>string.Join(",",x);
        Console.WriteLine("RUBY effect="+effect+" size="+shift+" smallFont="+height+" record(left,top,right,bottom,x,y) shift1="+N(one.Reading)+" shift0="+N(zero.Reading));
        Check(one.Base.SequenceEqual(zero.Base),"the letters below do not move");
        Check(one.Reading.Select((v,n)=>v-zero.Reading[n]).SequenceEqual(new[]{0,shift,0,shift,0,shift,0,shift,0,shift,0,shift}),"source rows and screen row of both letters differ by "+shift);
        // Screen: rows of the reading, above the letters.
        const int w=Sys4CanonicalDeviceStack.Width;int x0=one.Reading[4],x1=one.Reading[10]+one.Reading[8]-one.Reading[6],y0=zero.Reading[5]-1,y1=one.Base[5];
        byte[] Rows(byte[] px,int from,int count){var b=new byte[(x1-x0)*4*count];for(int r=0;r<count;r++)Array.Copy(px,((from+r)*w+x0)*4,b,r*(x1-x0)*4,(x1-x0)*4);return b;}
        bool Differ(byte[] a,byte[] b,int row){int at=(row*w+x0)*4;return !a.AsSpan(at,(x1-x0)*4).SequenceEqual(b.AsSpan(at,(x1-x0)*4));}
        var changed=Enumerable.Range(0,Sys4CanonicalDeviceStack.Height).Where(r=>Differ(one.Pixels,zero.Pixels,r)).ToArray();
        Console.WriteLine("ROWS reading x="+x0+".."+x1+" y="+y0+".."+y1+" changed="+(changed.Length==0?"none":changed[0]+".."+changed[^1])+" repeat="+one.Pixels.AsSpan().SequenceEqual(again.Pixels)+" lineOnly="+Rows(one.Pixels,y0,y1-y0).AsSpan().SequenceEqual(Rows(again.Pixels,y0,y1-y0)));
        Check(changed.Length>0&&changed[0]>=y0&&changed[^1]<y1+4,"only the rows of the reading change on the screen");
        Check(Rows(one.Pixels,y0,y1-y0).AsSpan().SequenceEqual(Rows(again.Pixels,y0,y1-y0)),"the same value gives the same rows again");
        // Observation, no expectation: the message log on a logged line with a blank reading, as nearly all scenes have it (native 4568D4).
        layouts.ResetPristineBlock(box,0,0x80000000u,records);int logged=layouts.TextHistoryCount;text.ShowImmediate(box,"MMMM",0,new byte[]{0x20});string log="drawn";
        try{text.RenderHistory(box,logged,0);}catch(NotSupportedException e){log="refused: "+e.Message;}
        Console.WriteLine("LOG with a blank reading: records="+(layouts.TextHistoryCount-logged)+" "+log);
        return "effect="+effect+" shift="+shift+" rows="+changed[0]+".."+changed[^1]+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1");
    }
}
