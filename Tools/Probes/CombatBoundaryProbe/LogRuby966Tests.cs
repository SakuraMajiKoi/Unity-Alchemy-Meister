using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Scripting;

// The message log (HISTORY.BIN, opcode 0x1D1 -> 00456490) with lines that carry a reading (branch 004568D4..00456FDD).
// Script ids, offsets, sizes, counts and hashes only; no text of the game is printed.
// selection: facts                 readings behind the saved place of each story save
//            all                   every line with a text and a reading in the scene scripts (SC*, SP*) of the effective files
//            draw:<slot>           staged lines, and all lines of `all`, on the message box of a loaded story: log against the live line and the listing
//            play:<slot>[:<n>[:<row>]]  the real scene up to its n-th line with a reading, the log by the wheel, scrolling, closing, going on;
//                                  row: which row of a choice is taken (0: the first); n below 1: -n messages without waiting for a reading
internal static class LogRuby966Tests
{
    private const BindingFlags Any=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    internal static void Run(string root,string output,string selection)
    {
        var part=selection.Split(':');if(part[0]=="facts"){Facts(root,output);return;}
        if(part[0]=="all"){var clock=System.Diagnostics.Stopwatch.StartNew();var all=Authentic(root,output,null,out int scripts,out int empty);foreach(var x in all)Console.WriteLine("SITE "+x.At+"="+x.Text.Length+"/"+x.Reading.Length+(x.Reading.Trim().Length==0?"blank":"visible"));Console.WriteLine("PASS966_LOG_RUBY all scripts="+scripts+" lines="+all.Count+" visible="+all.Count(x=>x.Reading.Trim().Length!=0)+" withoutText="+empty+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1"));return;}
        int slot=int.Parse(part[1]),wanted=part.Length>2?int.Parse(part[2]):1,row=part.Length>3?int.Parse(part[3]):0;string result="";
        ThreadPool.GetMaxThreads(out int workers,out int io);ThreadPool.SetMinThreads(Math.Min(256,workers),Math.Min(256,io));
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,mode)=>
        {
            var p=new MenuEntries957Tests.Player(client);
            try{result=part[0]=="draw"?Draw(client,p,Authentic(root,output,Lines,out _,out _)):part[0]=="play"?Play(client,p,mode,wanted,row):throw new ArgumentException(selection);}
            finally{Console.WriteLine("AT "+p.last+" faulted="+client.Session.Core.Vm.NativeRestoreFaulted817);}
            p.Detach();
        });
        Console.WriteLine("PASS966_LOG_RUBY "+selection+" "+result);
    }
    private static void Check(bool ok,string why){if(!ok)throw new InvalidDataException("LogRuby966: "+why);}
    private static T Field<T>(object owner,string name)=>(T)owner.GetType().GetField(name,Any)!.GetValue(owner)!;
    private static int Readings(Sys4NativeAdvText text)=>text.GetType().GetProperty("HistoryReadings966",Any)?.GetValue(text) is int n?n:-1; // absent in a build without the repair
    private static bool Wide(string x)=>Sys4TextEncoding.ShiftJis.GetByteCount(x)!=x.Length;
    private static string Hash(byte[] b)=>LoadAdmission946Tests.Hash(b)[..16];

    // The scripts that `all` lists.
    private static readonly string[] Lines={"SC0000.BIN","SC0050.BIN","SC0150.BIN","SC0500.BIN","SC0910.BIN","SC1000.BIN","SC1250.BIN","SC1260.BIN","SC2000.BIN","SC5540.BIN","SC6990.BIN","SP0704.BIN"};
    private static List<(string At,string Text,string Reading)> Authentic(string root,string output,string[]? names,out int scripts,out int empty)
    {
        var vfs=LoadAdmission946Tests.Vfs(root,output);var found=new List<(string,string,string)>();scripts=empty=0;
        for(int id=0;id<60000;id++)
        {
            string name;try{name=vfs.GetNumericLogicalId(id);}catch(Exception e)when(e is KeyNotFoundException or FileNotFoundException or ArgumentException or InvalidDataException or InvalidOperationException){continue;}
            if(name==null||!name.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase)||!(name.StartsWith("SC")||name.StartsWith("SP"))||names!=null&&!names.Contains(name))continue;
            Sys4Script script;try{script=Sys4ScriptParser.Parse(vfs.ResolveNumeric(id).ReadAllBytes());}catch(InvalidDataException e){Console.WriteLine("NOTPARSED "+name+" "+e.Message);continue;}scripts++;
            foreach(var i in script.Instructions.Where(i=>i.Opcode==0x196))
                if(!script.TryGetDataString(i.Argument(1).RawValue,out var line)||!script.TryGetDataString(i.Argument(2).RawValue,out var reading))Console.WriteLine("NOTLITERAL "+name+"@"+i.ByteOffset.ToString("X"));
                else if(line!.Length==0)empty++;else
                {
                    // What follows in the script: the native reading loop needs a record behind the reading (0x6E, 0x6F or another line).
                    if(names==null)Console.WriteLine("BEHIND "+name+"@"+i.ByteOffset.ToString("X")+" "+string.Join(" ",script.Instructions.Where(x=>x.ByteOffset>i.ByteOffset).Take(4).Select(x=>x.Opcode.ToString("X"))));
                    found.Add((name+"@"+i.ByteOffset.ToString("X"),line,reading!));
                }
        }
        return found;
    }
    private static void Facts(string root,string output)
    {
        var vfs=LoadAdmission946Tests.Vfs(root,output);string folder=Path.Combine(root,LoadAdmission946Tests.Inputs);var enc=Sys4TextEncoding.ShiftJis;
        foreach(int slot in Enumerable.Range(0,210).Where(n=>File.Exists(Path.Combine(folder,"SAVE",Sys4NativeSaveListing.SlotFileName(n)))))
        {
            var saved=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(LoadAdmission946Tests.Dat(root,slot),64*1024*1024));if(saved.Integer(0)!=1||saved.Frames.Length!=2)continue;
            int id=unchecked((int)saved.Frames[1].ScriptId);var bytes=vfs.ResolveNumeric(id).ReadAllBytes();var script=Sys4ScriptParser.Parse(bytes);var place=Sys4NativeSaveFrame710.Resolve(saved.Frames[1],bytes);
            int from=place.BlockWord is uint block?60+(int)block*4:60;var sites=new List<string>();
            foreach(var i in script.Instructions.Where(i=>i.Opcode==0x196))
            {
                string size=script.TryGetDataString(i.Argument(1).RawValue,out var line)&&script.TryGetDataString(i.Argument(2).RawValue,out var reading)?enc.GetByteCount(line!)+"/"+enc.GetByteCount(reading!)+(reading!.Trim().Length==0?"blank":"visible"):"?";
                sites.Add((i.ByteOffset<from?"-":"+")+i.ByteOffset.ToString("X")+"="+size);
            }
            Console.WriteLine("SAVE "+slot+" "+vfs.GetNumericLogicalId(id)+"@"+from.ToString("X")+" readings "+(sites.Count==0?"none":string.Join(" ",sites)));
        }
        Console.WriteLine("PASS966_LOG_RUBY facts");
    }

    private sealed record Shot(int[][] Records,int[][] Retained,byte[] Pixels,int Width,int StartX,int StartY);
    private static string Draw(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,List<(string At,string Text,string Reading)> authentic)
    {
        var s=client.Session;var vm=s.Core.Vm;var text=vm.NativeAdvText!;var clock=System.Diagnostics.Stopwatch.StartNew();
        var layouts=Field<Sys4NativeAdvLayouts>(text,"layouts");var records=Field<Sys4NativeRecordRegistry>(text,"records");var font=Field<Sys4PreparedNativeFontSession>(text,"font");
        p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4));
        Sys4VmTrace t;do{t=p.Step();if(clock.Elapsed.TotalSeconds>40)throw new TimeoutException("first message");}while(t.StopLabel!="native-message-wait-pending");
        bool repaired=Readings(text)>=0;object? reached=typeof(Sys4PreparedNativeFontSession).GetField("native355D4",Any)!.GetValue(font);
        Console.WriteLine("LOADED 355D4="+(reached??"none")+" repaired="+repaired);
        // 58C10 @00458D9C, 00458E5F: every engine start writes 8/4 there, a load does not take it away.
        if(repaired)Check(reached is 8&&font.Native355D0==4&&font.Native355CC==-4,"355D4/355D0/355CC after the load");
        else if(reached==null)Check(font.RebuildSecondary(vm.TextState.SecondaryFontSize),"size of the reading's font");
        int box=layouts.CurrentSlot;var layout=layouts.RequireDirectSlot(box);int size=vm.TextState.SecondaryFontSize,shift=vm.TextState.LayoutSecond,bx=(int)layout.Word(0xc),by=(int)layout.Word(0x10),idBase=(int)layout.Word(0x68);
        Check(vm.TextState.NativeField55C==3&&shift>0&&text.Config.RubyShiftMode==1&&size==8,"outline effect and settings");
        var small=font.RequireSecondaryFont448();(int X,int Y) Extent(string reading){var e=Sys4PreparedNativeFont.MeasureAnsi(small,Sys4TextEncoding.ShiftJis.GetBytes(reading));return(e.Item1,e.Item2);}
        // A line is a list of (text, reading or null); "/" ends the line (0x6F).
        void Live((string Text,string? Reading)[] line,uint flags)
        {
            layouts.ResetPristineBlock(box,0,0x80000000u,records);
            text.ReopenAtLoadBoundary();foreach(var x in line)if(x.Text!="/"){text.PrepareText(font.CurrentNode,x.Text);if(x.Reading!=null)text.PrepareRuby(x.Reading);}text.Seal();
            foreach(var x in line)if(x.Text=="/")text.EndLine(box,flags);else text.ShowImmediate(box,x.Text,flags,x.Reading==null?null:Sys4TextEncoding.ShiftJis.GetBytes(x.Reading));
        }
        int[] Record(int n){var r=records.RequireExisting(idBase+n);return new[]{(int)r.Word(8),(int)r.Word(12),(int)r.Word(16),(int)r.Word(20),(int)BitConverter.Int32BitsToSingle((int)r.Word(0x24)),(int)BitConverter.Int32BitsToSingle((int)r.Word(0x28))};}
        // The part of the screen that the lines cover, without the waiting sign, which moves on the clock.
        text.DrawWaitIndicator(box,-2);layout.Set(0x58,0);
        int wide=0,high=0;
        byte[] Picture()
        {
            for(int n=0;n<24;n++)p.Step();const int w=Sys4CanonicalDeviceStack.Width;var px=new byte[w*Sys4CanonicalDeviceStack.Height*4];s.CaptureNativeRestorePresentation897(px);
            var part=new byte[wide*high*4];for(int row=0;row<high;row++)Array.Copy(px,((by+18+row)*w+bx+20)*4,part,row*wide*4,wide*4);return part;
        }
        Shot Log(int first,int count)
        {
            layouts.ResetPristineBlock(box,0,0x80000000u,records);int x0=layout.GlyphWord(0,1),y0=layout.GlyphWord(0,2);text.RenderHistory(box,first,0);
            return new Shot(Enumerable.Range(0,count).Select(Record).ToArray(),Enumerable.Range(0,layout.RetainedCount).Select(n=>layout.Retained(n)).Select(r=>new[]{(int)r.Flags,r.Left,r.Top,r.Right,r.Bottom}).ToArray(),Picture(),0,x0,y0);
        }
        string N(int[] v)=>string.Join(",",v);
        // Expected numbers straight from the listing 00456490, with extents asked from the system here.
        List<int[]> Expected((string Text,string? Reading)[] line,int x0,int y0,int mode)
        {
            var want=new List<int[]>();int x=x0,y=y0,advance=(short)font.Current.Layout.ReferenceAdvance/2,letters=vm.TextState.FontSize;
            foreach(var part in line)
            {
                if(part.Text=="/"){x=(int)layout.Word(0x1c);y+=letters+vm.TextState.NativeField564;want.Add(new[]{x,y,x,-1,bx+x,by+y});continue;}
                int start=x;foreach(char c in part.Text)x+=Wide(c.ToString())?(short)font.Current.Layout.ReferenceAdvance:advance;want.Add(new[]{start,y,x,y+letters+shift+2*shift,bx+start,by+y});
                if(string.IsNullOrEmpty(part.Reading))continue;
                int width=x-start,gap=width-Extent(part.Reading).X,b0=0;if(gap<1){b0=-(gap/2);gap=0;}else gap=(int)((uint)gap/(uint)((Sys4TextEncoding.ShiftJis.GetByteCount(part.Reading)+3)>>1));
                int rx=gap-width-b0+x,ry=y-size;
                foreach(char c in part.Reading)
                {
                    var e=Extent(c.ToString());int up=mode==0?2*shift-1:0;
                    bool two=Wide(c.ToString());want.Add(new[]{rx,ry-up,rx+(two?size:size/2),ry+e.Y-up,bx+rx,by+ry-(mode==0?shift:0)});rx+=e.X+(two?gap:gap/2);
                }
            }
            return want;
        }
        var cases=new (string Name,(string,string?)[] Line)[]
        {
            ("plain",new (string,string?)[]{("MMMM",null),("/",null)}),
            ("plain2",new (string,string?)[]{("MMMM",null),("/",null),("MiMi",null),("/",null)}),
            ("blank",new (string,string?)[]{("MMMM"," "),("/",null)}),
            ("visible",new (string,string?)[]{("MMMM","Hg"),("/",null)}),
            ("empty",new (string,string?)[]{("MMMM",""),("Mi",null),("/",null)}),
            ("double",new (string,string?)[]{("MMMMMM","\u3042\u3044"),("/",null)}),
            ("doubleblank",new (string,string?)[]{("MMMMMM","\u3042\u3000b"),("/",null)}),
            ("doublewide",new (string,string?)[]{("MMMM",null),("MM","\u3042\u3044\u3046\u3048"),("/",null)}),
            ("wide",new (string,string?)[]{("MMMM",null),("MM","HgHgHgHgHg"),("/",null)}),
            ("several",new (string,string?)[]{("MMMM","Hg"),("MM"," "),("MMMMMM","abc"),("Mi",null),("/",null),("MM","a b"),("MM",null),("/",null)}),
        };
        // A line that the message itself refuses never reaches the log: an empty or a double-byte reading. Older refusals, not part of this repair.
        int refusedLive=0,emptyLines=0;
        foreach(var x in authentic.Where(x=>x.Reading.Length==0).Append(("staged","MMMM","")))
        {
            var shots=new List<string>();foreach(var reading in new[]{"",null})
            {
                int wraps=text.WrapCount,empties=text.EmptyReadings966,at=layouts.TextHistoryCount;Live(new (string,string?)[]{(x.Item2,reading)},0);wide=600;high=90;
                shots.Add(Hash(Picture())+" glyphs="+string.Join(" ",Enumerable.Range(0,layout.GlyphCount).Select(n=>N(Enumerable.Range(0,5).Select(k=>(int)layout.GlyphWord(n,k)).ToArray())))+" history="+(layouts.TextHistoryCount-at)+" retained="+layout.RetainedCount);
                wraps=text.WrapCount-wraps;Check(text.EmptyReadings966-empties==(reading==null?0:wraps+1),x.Item1+": one empty reading for each closed line and one at the end");
                Console.WriteLine("EMPTY "+x.Item1+" reading="+(reading==null?"none":"empty")+" wraps="+wraps+" "+shots[^1].Substring(0,16));
            }
            Check(shots[0]==shots[1],x.Item1+": an empty reading changed the line\n"+shots[0]+"\n"+shots[1]);emptyLines++;
        }
        Console.WriteLine("EMPTY lines="+emptyLines);
        foreach(var x in authentic)
        {
            int at=layouts.TextHistoryCount;string why="";try{Live(new (string,string?)[]{(x.Text,x.Reading)},0);}catch(NotSupportedException e){why=e.Message;if(!Field<bool>(text,"sealedPreparation"))text.Seal();}
            if(why.Length!=0){refusedLive++;Check(layouts.TextHistoryCount==at,"a refused line leaves no record");Console.WriteLine("LIVE REFUSED "+x.At+"="+x.Text.Length+"/"+x.Reading.Length+": "+why);continue;}
            if(x.Reading.Length==0)continue; //Compared above.
            cases=cases.Append((x.At,new (string,string?)[]{(x.Text,x.Reading),("/",null)})).ToArray();
        }
        var set=typeof(Sys4NativeMessageConfig).GetField("<RubyShiftMode>k__BackingField",Any)!;var done=new List<string>();
        foreach(var (name,line) in cases)
        {
            bool hasReading=line.Any(x=>x.Item2!=null);if(hasReading&&!repaired){int at=layouts.TextHistoryCount;Live(line,0);string refused="";try{text.RenderHistory(box,at,0);}catch(NotSupportedException e){refused=e.Message;}Console.WriteLine("REFUSED "+name+": "+refused);continue;}
            int first=layouts.TextHistoryCount;Live(line,0);
            {var size0=Expected(line,(int)layout.Word(0x1c),(int)layout.Word(0x20),1).Where(v=>v[3]>=0).ToArray();wide=size0.Max(v=>v[2])+2-20;high=size0.Max(v=>v[3])-18;}
            var live=Picture();var liveRecords=text.InspectCurrentMessageRecords680();
            var want=Expected(line,0,0,1);var log=Log(first,want.Count);want=Expected(line,log.StartX,log.StartY,1);
            Console.WriteLine("LOG "+name+" records="+string.Join(" ",log.Records.Select(N))+" retained="+Hash(System.Text.Encoding.ASCII.GetBytes(string.Join(" ",log.Retained.Select(N))))+" picture="+Hash(log.Pixels)+" live="+Hash(live));
            Check(log.Retained.Length==want.Count,name+": "+log.Retained.Length+" retained entries, expected "+want.Count);
            for(int n=0;n<want.Count;n++)if(want[n][3]>=0)Check(log.Records[n].SequenceEqual(want[n]),name+" record "+n+": "+N(log.Records[n])+" expected "+N(want[n]));
            // The same line drawn by the message itself: every pixel of the picture that differs is counted.
            var other=Enumerable.Range(0,wide*high).Where(k=>!live.AsSpan(k*4,4).SequenceEqual(log.Pixels.AsSpan(k*4,4))).ToArray();
            Console.WriteLine("SAME "+name+" part="+wide+"x"+high+" differing pixels="+other.Length+(other.Length==0?"":" x="+(other.Min(k=>k%wide)+20)+".."+(other.Max(k=>k%wide)+20)+" y="+(other.Min(k=>k/wide)+18)+".."+(other.Max(k=>k/wide)+18)));
            var again=Log(first,want.Count);Check(again.Pixels.AsSpan().SequenceEqual(log.Pixels)&&again.Records.Zip(log.Records).All(z=>z.First.SequenceEqual(z.Second)),name+": drawn again the same");
            if(name=="visible")
            {
                set.SetValue(text.Config,0);var zero=Log(first,want.Count);set.SetValue(text.Config,1);var wantZero=Expected(line,log.StartX,log.StartY,0);
                for(int n=0;n<wantZero.Count;n++)if(wantZero[n][3]>=0)Check(zero.Records[n].SequenceEqual(wantZero[n]),"RubyShiftMode 0 record "+n+": "+N(zero.Records[n])+" expected "+N(wantZero[n]));
                Check(!zero.Pixels.AsSpan().SequenceEqual(log.Pixels),"RubyShiftMode 0 moves the reading");
            }
            done.Add(name);
        }
        if(repaired)
        {
            // Cases that stay refused, before anything on the box changes.
            int before=text.HistoryRenderCount,first=layouts.TextHistoryCount;Live(new (string,string?)[]{("MMMM","Hg")},0);string state=text.InspectCurrentMessageRecords680();
            string Refusal(int at){try{text.RenderHistory(box,at,0);}catch(NotSupportedException e){return e.Message;}return "drawn";}
            string end=Refusal(first);text.EndLine(box,0);string alone=Refusal(first+1);
            Console.WriteLine("REFUSED end: "+end+" | without text: "+alone);
            Check(end.Contains("end of the record vector")&&alone.Contains("without a text")&&text.HistoryRenderCount==before&&text.InspectCurrentMessageRecords680()==state,"refusals change nothing");
        }
        return "cases="+done.Count+" authentic="+done.Count(x=>x.Contains('@'))+" refusedByTheMessage="+refusedLive+" readings="+Readings(text)+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1");
    }

    private static string Play(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,int mode,int wanted,int row)
    {
        var s=client.Session;var vm=s.Core.Vm;var text=vm.NativeAdvText!;var layouts=Field<Sys4NativeAdvLayouts>(text,"layouts");var device=s.RestoreDeviceInput788!;var clock=System.Diagnostics.Stopwatch.StartNew();
        Check(mode==1,"no story save");var pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];string Picture(){s.CaptureNativeRestorePresentation897(pixels);return Hash(pixels);}
        int G(uint k)=>vm.TryGetGlobalInteger(k,out int n)?n:0;int seen=0;var sites=new List<string>();var draws=new List<(int Slot,int First)>();
        vm.ManagedInstruction+=(script,i)=>{if(i.Opcode==0x196&&script.TryGetDataString(i.Argument(1).RawValue,out var line)&&line!.Length>0&&script.TryGetDataString(i.Argument(2).RawValue,out var reading))
        {seen++;sites.Add(vm.NativeRestoreActiveSource857+"@"+i.ByteOffset.ToString("X")+"="+Sys4TextEncoding.ShiftJis.GetByteCount(line)+"/"+Sys4TextEncoding.ShiftJis.GetByteCount(reading!)+(reading!.Trim().Length==0?"blank":"visible"));}};
        Sys4VmTrace t=null!;void Until(Func<bool> done,string what,double seconds=40){var c=System.Diagnostics.Stopwatch.StartNew();do{t=p.Step();if(c.Elapsed.TotalSeconds>seconds)throw new TimeoutException(what+" at "+p.last+"@"+t.StopByteOffset.ToString("X")+" op="+t.StopOpcode.ToString("X")+" label="+t.StopLabel+" readings="+seen);}while(!done());}
        bool Pending()=>t.StopLabel=="native-message-wait-pending";
        void Mouse(int button){device.QueueMouseMessage(button,true);device.QueueMouseMessage(button,false);}
        // away: the story can be over; then another page waits for input.
        bool Next(bool away=false){int now=vm.NativeMessageWaitCompletions,still=0;Mouse(0);Until(()=>
        {
            if(away&&s.RestoredStory964?.Running!=true&&t.StopOpcode==0xC8&&p.last!="SYSTEM4.BIN"&&++still>200)return true;
            if(p.last=="BUNKI.BIN"&&t.StopByteOffset==0xCC8)
            {   // A choice: the first row, as SavedStory965Tests does it.
                p.Settle();int L(int k)=>p.L((uint)k);int rows=G(0x136F85);Check(rows>0,"choice rows");int take=Math.Min(row,rows-1),x=L(0x11+take)+(L(0x39+4*take)+L(0x3A+4*take))/2+L(0),y=L(0x25+take)+(L(0x3B+4*take)+L(0x3C+4*take))/2+L(1);
                Console.WriteLine("CHOICE rows="+rows+" row="+take+" messages="+vm.NativeMessageWaitCompletions);p.Hover(new[]{x,y});p.Press(false,new[]{x,y});
            }
            return Pending()&&vm.NativeMessageWaitCompletions!=now;
        },"next message");return still<=200;}
        void Wheel(int turn){p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4,wheelDelta:turn));p.Step();p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4));}
        p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4));Until(Pending,"first message");int clicks=0;
        while(seen<wanted||clicks<-wanted){Next();if(++clicks>400)throw new TimeoutException("no reading reached");}
        Console.WriteLine("REACHED readings="+string.Join(" ",sites)+" clicks="+clicks+" history="+layouts.TextHistoryCount+" flag4="+Enumerable.Range(0,layouts.TextHistoryCount).Count(n=>(layouts.TextHistoryAt(n).Flags&4)!=0)+" lastFlags="+layouts.TextHistoryAt(layouts.TextHistoryCount-1).Flags.ToString("X"));
        // The line itself first, then with messages behind it.
        int total=0;
        for(int round=0;round<3;round++)
        {
            string script=p.last,records=text.InspectCurrentMessageRecords680(),picture=Picture();int at=t.StopByteOffset,waits=vm.NativeMessageWaitCompletions,drawn=text.HistoryRenderCount,readings=Readings(text);uint flags=vm.NativeHostFlagsA5198;
            var pages=new List<string>();Wheel(120);Until(()=>p.last=="HISTORY.BIN"&&text.HistoryRenderCount>drawn,"message log");p.Settle();Check(p.last=="HISTORY.BIN","log stays open: "+p.last);pages.Add(Picture());Check(pages[0]!=picture,"the log is drawn");
            int opened=text.HistoryRenderCount-drawn;
            foreach(int turn in new[]{120,120,120,-120,-120,-120}){int c=text.HistoryRenderCount;Wheel(turn);for(int n=0;n<40;n++)p.Step();if(p.last!="HISTORY.BIN")break;p.Settle();pages.Add((turn>0?"up":"down")+(text.HistoryRenderCount-c)+":"+Picture());}
            total+=Readings(text)-readings;Console.WriteLine("LOG round="+round+" opened="+opened+" draws="+(text.HistoryRenderCount-drawn)+" readings="+(Readings(text)-readings)+" pages="+string.Join(" ",pages)+" at="+p.last);
            if(p.last=="HISTORY.BIN")p.Press(true);Until(()=>Pending()&&p.last==script,"back to the message");for(int n=0;n<60;n++)p.Step();t=p.Step();
            Check(t.StopByteOffset==at&&vm.NativeMessageWaitCompletions==waits&&vm.NativeHostFlagsA5198==flags,"the same message waits: "+at.ToString("X")+"/"+t.StopByteOffset.ToString("X"));
            Check(text.InspectCurrentMessageRecords680()==records,"message records unchanged");
            if(!Next(true)){Console.WriteLine("END of the story behind round "+round+" at "+p.last);break;}
        }
        for(int n=0;n<3&&s.RestoredStory964?.Running==true;n++)Next(true);
        Check(wanted<1||total>0,"the log drew a line with a reading");Check(!vm.NativeRestoreFaulted817,"the session is alive");
        return "script="+p.last+" readingsDrawn="+total+" messages="+vm.NativeMessageWaitCompletions+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1");
    }
}
