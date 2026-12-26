using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// The full-width blank 8140 of a message line: 00460250 @004603EF..00460469 draws nothing for it and asks for no glyph; 0045B710 and
// 00456490 advance by the whole (short)313E8 (0045BFBB, 004574BE). Script ids, offsets, sizes, counts and hashes only; no text is printed.
// selection: draw:<slot>                      staged lines at every size node, and every line of the effective scripts with this blank
//            play:<slot>:<row>:<script>[:sized] a real scene (FLAGS964=FEC10=<section>) past its first such line, with the message log;
//                                             sized: test input, the present font size is set again before a message, because a line that
//                                             wraps stops at a font node that a repeated size set would leave (older refusal, not the blank);
//                                             at=<offset>: past the line at this offset instead of the first one with the blank;
//                                             wraps: counts the lines of all scenes that are wider than the box at the live font
internal static class Blank970Tests
{
    private const char Blank='\u3000';private const BindingFlags Any=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;private static int checks;
    private static void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Blank970: "+why);}
    private static T Field<T>(object owner,string name)=>(T)owner.GetType().GetField(name,Any)!.GetValue(owner)!;
    private static string Hash(byte[] b)=>LoadAdmission946Tests.Hash(b)[..16];
    internal static void Run(string root,string output,string selection)
    {
        var part=selection.Split(':');int slot=int.Parse(part[1]);string result="";
        ThreadPool.GetMaxThreads(out int workers,out int io);ThreadPool.SetMinThreads(Math.Min(256,workers),Math.Min(256,io));
        var lines=part[0]=="draw"?Authentic(root,output):new();
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,_)=>
        {
            var p=new MenuEntries957Tests.Player(client);
            try{result=part[0]=="draw"?Draw(client,p,lines):Play(client,p,int.Parse(part[2]),part[3]+".BIN",part.Contains("sized"),part[0]=="play"&&part.Contains("wraps")?Wide(root,output):null,part.Where(x=>x.StartsWith("at=")).Select(x=>Convert.ToInt32(x[3..],16)).DefaultIfEmpty(-1).First());}
            finally{Console.WriteLine("AT "+p.last+" faulted="+client.Session.Core.Vm.NativeRestoreFaulted817);foreach(var x in p.Slow.OrderByDescending(x=>double.Parse(x[(x.IndexOf(" ms=")+4)..].Split(' ')[0],System.Globalization.CultureInfo.InvariantCulture)).Take(6))Console.WriteLine("SLOW "+x);}
            p.Detach();
        });
        Console.WriteLine("PASS970_BLANK "+selection+" checks="+checks+" "+result);
    }
    internal sealed record Line(string Script,int At,string Text,string? Reading);
    // Every literal line of every effective script that holds the blank, in its text or its reading.
    private static List<Line> Authentic(string root,string output)
    {
        var vfs=LoadAdmission946Tests.Vfs(root,output);var found=new List<Line>();int scripts=0,texts=0,open=0;
        for(int id=0;id<60000;id++)
        {
            string name;try{name=vfs.GetNumericLogicalId(id);}catch(Exception e)when(e is KeyNotFoundException or FileNotFoundException or ArgumentException or InvalidDataException or InvalidOperationException){continue;}
            if(name==null||!name.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase))continue;
            Sys4Script script;try{script=Sys4ScriptParser.Parse(vfs.ResolveNumeric(id).ReadAllBytes());}catch(Exception e)when(e is InvalidDataException or FileNotFoundException){Console.WriteLine("NOTPARSED "+name);continue;}scripts++;
            foreach(var i in script.Instructions.Where(i=>i.Opcode is 0x6E or 0x196))
            {
                texts++;if(!script.TryGetDataString(i.Argument(1).RawValue,out var text)||i.Argument(1).Type!=2){open++;continue;}string? reading=null;if(i.Opcode==0x196)script.TryGetDataString(i.Argument(2).RawValue,out reading);
                if(text!.Contains(Blank)||reading?.Contains(Blank)==true)found.Add(new Line(name,i.ByteOffset,text,reading));
            }
        }
        Console.WriteLine("LINES scripts="+scripts+" texts="+texts+" notLiteral="+open+" withBlank="+found.Count+" "+string.Join(" ",found.GroupBy(x=>x.Script).Select(g=>g.Key+":"+g.Count())));return found;
    }
    internal static List<Line> Wide(string root,string output)
    {
        var vfs=LoadAdmission946Tests.Vfs(root,output);var found=new List<Line>();
        for(int id=0;id<60000;id++)
        {
            string name;try{name=vfs.GetNumericLogicalId(id);}catch(Exception e)when(e is KeyNotFoundException or FileNotFoundException or ArgumentException or InvalidDataException or InvalidOperationException){continue;}
            if(name==null||!name.EndsWith(".BIN",StringComparison.OrdinalIgnoreCase)||!name.Contains("SC")&&!name.Contains("SP"))continue;
            Sys4Script script;try{script=Sys4ScriptParser.Parse(vfs.ResolveNumeric(id).ReadAllBytes());}catch(Exception e)when(e is InvalidDataException or FileNotFoundException){continue;}
            foreach(var i in script.Instructions.Where(i=>i.Opcode==0x6E&&i.Argument(1).Type==2))if(script.TryGetDataString(i.Argument(1).RawValue,out var text))found.Add(new Line(name,i.ByteOffset,text!,null));
        }
        return found;
    }
    private static string Draw(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,List<Line> authentic)
    {
        var s=client.Session;var vm=s.Core.Vm;var text=vm.NativeAdvText!;var clock=System.Diagnostics.Stopwatch.StartNew();
        var layouts=Field<Sys4NativeAdvLayouts>(text,"layouts");var records=Field<Sys4NativeRecordRegistry>(text,"records");var font=Field<Sys4PreparedNativeFontSession>(text,"font");var packets=Field<Sys4PreparedPacketIds953>(text,"packetIds");
        p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4));Sys4VmTrace t;do{t=p.Step();if(clock.Elapsed.TotalSeconds>40)throw new TimeoutException("first message");}while(t.StopLabel!="native-message-wait-pending");
        int box=layouts.CurrentSlot;var layout=layouts.RequireDirectSlot(box);int shift=vm.TextState.LayoutSecond,bx=(int)layout.Word(0xc),by=(int)layout.Word(0x10),idBase=(int)layout.Word(0x68);
        Check(vm.TextState.NativeField55C==3&&shift>0&&text.Config.AutoLineFeed==1,"outline effect and line feed");text.DrawWaitIndicator(box,-2);layout.Set(0x58,0);
        int Letters()=>vm.TextState.FontSize;int Whole()=>(short)font.Current.Layout.ReferenceAdvance;
        void Prepare(string line,string? reading){text.ReopenAtLoadBoundary();try{text.PrepareText(font.CurrentNode,line);if(reading!=null)text.PrepareRuby(reading);}finally{text.Seal();}}
        void Clear()=>layouts.ResetPristineBlock(box,0,0x80000000u,records);
        void Live(string line,string? reading=null){Clear();Prepare(line,reading);text.ShowImmediate(box,line,0,reading==null?null:Sys4TextEncoding.ShiftJis.GetBytes(reading));if(reading!=null)text.EndLine(box,0);} // the log needs a record behind a reading
        byte[] Picture(){for(int n=0;n<24;n++)p.Step();var px=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];s.CaptureNativeRestorePresentation897(px);return px;}
        string N(IEnumerable<int> v)=>string.Join(",",v);
        // The table of the contract: per unit {x, y, x+advance, y+size+outline}; a whole advance for two bytes, half of it for one.
        (List<int[]> Units,int Wraps,bool Cut) Table(string line)
        {
            int x0=(int)layout.Word(0x1c),x=x0,y=(int)layout.Word(0x20),right=(int)layout.Word(0x24),bottom=(int)layout.Word(0x28),wraps=0;var units=new List<int[]>();
            foreach(char c in line)
            {
                byte[] b=Sys4TextEncoding.ShiftJis.GetBytes(new[]{c});int step=b.Length==2?Whole():Whole()/2;
                if(right<x+step){if(!(b.Length==2&&b[0]==0x81&&b[1] is 0x41 or 0x42 or 0x76)){x=x0;y+=Letters()+vm.TextState.NativeField564;wraps++;}}
                else if(bottom<y+(short)font.Current.Layout.ReferenceCellIncY)return(units,wraps,true);
                units.Add(new[]{x,y,x+step,y+Letters()+shift});x+=step;
            }
            return(units,wraps,false);
        }
        void Same(string name,string line)
        {
            var (units,_,_)=Table(line);Check(layout.GlyphCount==units.Count+1,name+": "+(layout.GlyphCount-1)+" records for "+units.Count+" units");
            for(int n=0;n<units.Count;n++)Check(Enumerable.Range(1,4).Select(k=>layout.GlyphWord(n,k)).SequenceEqual(units[n]),name+" unit "+n+": "+N(layout.Glyph(n))+" expected "+N(units[n]));
        }
        int[] Record(int n){var r=records.RequireExisting(idBase+n);return new[]{(int)r.Word(8),(int)r.Word(12),(int)r.Word(16),(int)r.Word(20),(int)BitConverter.Int32BitsToSingle((int)r.Word(0x24)),(int)BitConverter.Int32BitsToSingle((int)r.Word(0x28))};}
        int logs=0;
        byte[] Log(string name,string line,int first,string? reading=null)
        {
            var (units,wraps,cut)=Table(line);Clear();int drawn=text.HistoryRenderCount;text.RenderHistory(box,first,0);logs++;Check(text.HistoryRenderCount==drawn+1,name+": the log is drawn");
            if(wraps==0&&!cut){var u=units;var want=new[]{u[0][0],u[0][1],u[^1][2],u[0][1]+Letters()+3*shift,bx+u[0][0],by+u[0][1]};Check(Record(0).SequenceEqual(want),name+" log record: "+N(Record(0))+" expected "+N(want));}
            return Picture();
        }
        // The same line with two single blanks for each full one: the same places, so the same picture, when the advance is even.
        string Two(string line)=>line.Replace(Blank.ToString(),"  ");
        int home=vm.TextState.FontSize,homeNode=font.CurrentNode;var done=new List<string>();
        var staged=new (string Name,string Line,string? Reading)[]{("inside","MM"+Blank+"MM",null),("first",Blank+"MMM",null),("last","MMM"+Blank,null),("only",Blank.ToString(),null),("double","M"+Blank+Blank+"M",null),("mixed","M "+Blank+" \u3042"+Blank+"\u3044",null),("reading","MM"+Blank+"MM","Hg")};
        // As the scripts do it: the size is set again until the node of that size stays the same.
        bool Size(int z){for(int n=0;n<6;n++){if(!font.Graph.TryNext(new Sys4NativeFontTransitionKey(font.CurrentNode,1,z,vm.TextState.FontWeight,vm.TextState.NativeField313D0,font.Current.Face),out _))return false;vm.TextState.SetFontSize(z);if(!font.SetSizeAndRebuild(z))return false;if(font.HasSelfSizeEdge(z))return true;}return false;}
        foreach(int size in Enumerable.Range(6,70).Where(z=>z==home||font.Graph.TryNext(new Sys4NativeFontTransitionKey(homeNode,1,z,vm.TextState.FontWeight,vm.TextState.NativeField313D0,font.Graph.Node(homeNode).Face),out _)).OrderBy(z=>z==home?0:1).ToArray())
        {
            if(size!=home)Size(size);
            int node=font.CurrentNode;bool self=font.HasSelfSizeEdge(size)&&font.Graph.TryNext(new Sys4NativeFontTransitionKey(node,0,size,vm.TextState.FontWeight,vm.TextState.NativeField313D0,font.Current.Face),out int again)&&again==node;
            if(self&&font.Current.Aspect==1)
            {
                bool even=Whole()%2==0;Clear();byte[] nothing=Picture();
                foreach(var (name,line,reading) in staged)
                {
                    string at=name+"@"+size;int first=layouts.TextHistoryCount,wide=text.DoubleByteGlyphs,rebuilt=text.SameNodeRebuilds,cached=font.Shared.Cache.HistoricalInsertCount;Live(line,reading);
                    Check(text.DoubleByteGlyphs-wide==line.Count(c=>c>255)&&text.SameNodeRebuilds-rebuilt==line.Count(c=>c<256),at+": a full blank skips the rebuild 52320, a single one has it");
                    Check(layouts.TextHistoryAt(first).Text==line,at+": the log keeps the blank");
                    if(reading==null)Same(at,line);var places=Enumerable.Range(0,layout.GlyphCount-1).Select(n=>layout.Glyph(n).ToArray()).ToArray();byte[] live=Picture(),log=Log(at,line,first,reading);
                    if(name=="only")Check(font.Shared.Cache.HistoricalInsertCount==cached&&live.AsSpan().SequenceEqual(nothing)&&log.AsSpan().SequenceEqual(nothing),at+": nothing is drawn");else Check(!live.AsSpan().SequenceEqual(nothing)&&!log.AsSpan().SequenceEqual(nothing),at+": the letters are drawn");
                    if(even)
                    {
                        int second=layouts.TextHistoryCount;Live(Two(line),reading);if(reading!=null)Check(layout.Glyph(layout.GlyphCount-2).Skip(1).SequenceEqual(places[^1].Skip(1)),at+": the reading stands over the same width");
                        Check(Picture().AsSpan().SequenceEqual(live),at+": the message equals two single blanks");Check(Log(at+" two",Two(line),second,reading).AsSpan().SequenceEqual(log),at+": the log equals two single blanks");
                    }
                }
                // The timed form shows one unit per step, the blank included.
                string timed="M"+Blank+"M";Clear();Prepare(timed,null);Check(text.ShowTimed(box,timed,0x80000000u)==1,"timed line");int steps=0;while(true){steps++;if(text.Reveal(box)!=0)break;}Check(steps==3&&(int)layout.Word(0x84)==3,"one step per unit at "+size+": "+steps);
                // At the right edge the blank itself starts the next line; a comma 8141 stays behind the edge.
                string fill="";while(Table(fill+"M").Wraps==0&&!Table(fill+"M").Cut)fill+="M";string full=fill;while(full.Length>0&&Table(full+Blank).Wraps==0)full+=" ";
                if(!Table(full+Blank+"M").Cut&&full.Length<200){int wraps=text.WrapCount;Live(full+Blank+"M");Same("edge@"+size,full+Blank+"M");Check(text.WrapCount==wraps+1&&layout.GlyphWord(layout.GlyphCount-3,1)==(int)layout.Word(0x1c)&&layout.GlyphWord(layout.GlyphCount-2,1)==(int)layout.Word(0x1c)+Whole(),"the blank starts the next line at "+size);Log("edge@"+size,full+Blank+"M",layouts.TextHistoryCount-2);
                    wraps=text.WrapCount;Live(full+"\u3001");Check(text.WrapCount==wraps,"the comma stays at "+size);}
                Check(!packets.ContainsKey((node,0x8140))&&!packets.ContainsKey((node,0x20)),"no glyph of a blank at node "+node);done.Add(size+":"+node+(even?"":"odd"));
            }
            else Console.WriteLine("NOTDRAWN size="+size+" node="+node+" self="+self+" aspect="+font.Current.Aspect);
            if(size!=home&&!Size(home))throw new InvalidDataException("no way back from size "+size);
        }
        Console.WriteLine("STAGED "+string.Join(" ",done));
        // Every authentic line: prepared at every node of the texts, in both ways, and drawn at the live node.
        var nodes=s.Adv!.PartyNodes.Append(font.CurrentNode).Distinct().ToArray();var refused=new List<string>();int asked=0,wrapped=0,cuts=0;
        foreach(bool batch in new[]{false,true})
        {
            text.ReopenAtLoadBoundary();
            try{using var open=batch?text.BeginGlyphBatch935():null;foreach(var x in authentic)foreach(int n in nodes){asked++;try{text.PrepareText(n,x.Text);}catch(NotSupportedException e){refused.Add(x.Script+"@"+x.At.ToString("X")+" node="+n+" batch="+batch+": "+e.Message);}}}
            finally{text.Seal();}
        }
        foreach(var x in refused.Take(20))Console.WriteLine("REFUSED "+x);Check(refused.Count==0,"every line with a blank is prepared: "+refused.Count+" refused");
        foreach(var x in authentic)
        {
            string at=x.Script+"@"+x.At.ToString("X");int first=layouts.TextHistoryCount;var (_,wraps,cut)=Table(x.Text);Live(x.Text,x.Reading);if(x.Reading==null)Same(at,x.Text);
            if(wraps>0)wrapped++;if(cut)cuts++;var log=Log(at,x.Text,first,x.Reading);
            Console.WriteLine("LINE "+at+" units="+x.Text.Length+" blanks="+x.Text.Count(c=>c==Blank)+" wraps="+wraps+" cut="+cut+" log="+Hash(log));
        }
        return "sizes="+done.Count+" lines="+authentic.Count+" scripts="+authentic.Select(x=>x.Script).Distinct().Count()+" nodes="+nodes.Length+" prepared="+asked+" wrapped="+wrapped+" cut="+cuts+" logs="+logs+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1");
    }

    // A scene from the town, up to where its first message comes.
    internal static void Enter(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,int row,string name)
    {
        var s=client.Session;var vm=s.Core.Vm;var names=(Kamidori.Vfs.IReadOnlyVfsResourceCatalog)s.Vfs;bool swapped=false;
        int scene=s.Adv!.EventScenarios946.Append(Sys4CanonicalColdResources.Sc0000Resource).Distinct().Single(id=>names.GetNumericLogicalId(id).EndsWith(name,StringComparison.OrdinalIgnoreCase));
        vm.ManagedInstruction+=(_,i)=>
        {
            if(swapped||i.ByteOffset!=0x13E0||i.Opcode!=3||vm.NativeRestoreActiveSource857!="SYSTEM4.BIN")return;swapped=true;vm.SetGlobalInteger(i.Argument(0).RawValue,scene);
            foreach(string f in(Environment.GetEnvironmentVariable("FLAGS964")??"").Split(',',StringSplitOptions.RemoveEmptyEntries)){var v=f.Split('=');vm.SetGlobalInteger(Convert.ToUInt32(v[0],16),int.Parse(v[1]));}
        };
        p.Settle();int[] point=CanonicalWorkshop674.Point(p.L,2+row,0xB,0xF,0x19F,0x203,0x267);p.Hover(point);p.Press(false,point);
    }
    private static string Play(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,int row,string name,bool sized,List<Line>? wide,int target)
    {
        var s=client.Session;var vm=s.Core.Vm;var text=vm.NativeAdvText!;var layouts=Field<Sys4NativeAdvLayouts>(text,"layouts");var device=s.RestoreDeviceInput788!;var names=(Kamidori.Vfs.IReadOnlyVfsResourceCatalog)s.Vfs;var clock=System.Diagnostics.Stopwatch.StartNew();
        double limit=double.TryParse(Environment.GetEnvironmentVariable("LIMIT964"),out var l)?l:150;int G(uint k)=>vm.TryGetGlobalInteger(k,out int n)?n:0;
        int scene=s.Adv!.EventScenarios946.Append(Sys4CanonicalColdResources.Sc0000Resource).Distinct().Single(id=>names.GetNumericLogicalId(id).EndsWith(name,StringComparison.OrdinalIgnoreCase));
        bool swapped=false;int blanks=0,lines=0,choices=0;string line=Blank.ToString();string site="";var pages=new List<int>();
        vm.ManagedInstruction+=(script,i)=>
        {
            string at=vm.NativeRestoreActiveSource857;
            if(!swapped&&i.ByteOffset==0x13E0&&i.Opcode==3&&at=="SYSTEM4.BIN"){swapped=true;vm.SetGlobalInteger(i.Argument(0).RawValue,scene);foreach(string f in(Environment.GetEnvironmentVariable("FLAGS964")??"").Split(',',StringSplitOptions.RemoveEmptyEntries)){var v=f.Split('=');vm.SetGlobalInteger(Convert.ToUInt32(v[0],16),int.Parse(v[1]));}}
            if(i.Opcode is 0x6E or 0x196&&at==name){lines++;if(target<0?vm.PeekText964(script,i.Argument(1))?.Contains(Blank)==true:i.ByteOffset==target){blanks++;if(target>=0)line=vm.PeekText964(script,i.Argument(1))![..12];if(site=="")site=i.ByteOffset.ToString("X");}}
            if(i.Opcode==0x1D1&&at=="HISTORY.BIN")pages.Add(vm.ReadReplayOperand698(i.Argument(1)));
        };
        p.Settle();int[] point=CanonicalWorkshop674.Point(p.L,2+row,0xB,0xF,0x19F,0x203,0x267);p.Hover(point);p.Press(false,point);p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4));
        Sys4VmTrace t=null!;bool Pending()=>t.StopLabel=="native-message-wait-pending";
        void Until(Func<bool> done,string what){do{t=p.Step();if(clock.Elapsed.TotalSeconds>limit)throw new TimeoutException(what+" at "+p.last+"@"+t.StopByteOffset.ToString("X")+" op="+t.StopOpcode.ToString("X")+" label="+t.StopLabel+" lines="+lines+" blanks="+blanks+" waits="+vm.NativeMessageWaitCompletions+" event="+G(0xFEC10));}while(!done());}
        void Next()
        {
            int now=vm.NativeMessageWaitCompletions;device.QueueMouseMessage(0,true);device.QueueMouseMessage(0,false);
            Until(()=>
            {
                if(p.last=="BUNKI.BIN"&&t.StopByteOffset==0xCC8)
                {p.Settle();int L(int k)=>p.L((uint)k);int rows=G(0x136F85),take=choices++%Math.Max(1,rows),x=L(0x11+take)+(L(0x39+4*take)+L(0x3A+4*take))/2+L(0),y=L(0x25+take)+(L(0x3B+4*take)+L(0x3C+4*take))/2+L(1);p.Hover(new[]{x,y});p.Press(false,new[]{x,y});p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4));}
                return Pending()&&vm.NativeMessageWaitCompletions!=now;
            },"next message");
        }
        // The log by the wheel and back with the right button: the same message waits.
        (int Drawn,int[] First) Log()
        {
            string script=p.last,before=text.InspectCurrentMessageRecords680();int stop=t.StopByteOffset,waits=vm.NativeMessageWaitCompletions,drawn=text.HistoryRenderCount;Check(script==name,"the message waits in the scene: "+script);
            pages.Clear();p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4,wheelDelta:120));p.Step();p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4));Until(()=>p.last=="HISTORY.BIN"&&text.HistoryRenderCount>drawn,"message log");p.Settle();Check(p.last=="HISTORY.BIN","the log stays open: "+p.last);
            var page=(text.HistoryRenderCount-drawn,pages.ToArray());p.Press(true);p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4));Until(()=>Pending()&&p.last==script,"back to the message");
            Check(t.StopByteOffset==stop&&vm.NativeMessageWaitCompletions==waits&&text.InspectCurrentMessageRecords680()==before,"the same message waits unchanged");return page;
        }
        // The font node of the message and where a size set again leads: a line can wrap only where it leads to itself.
        string Node(){var f=Field<Sys4PreparedNativeFontSession>(text,"font");int z=vm.TextState.FontSize,w=vm.TextState.FontWeight,a=vm.TextState.NativeField313D0;var path=new List<int>{f.CurrentNode};for(int n=0;n<4&&f.Graph.TryNext(new Sys4NativeFontTransitionKey(path[^1],1,z,w,a,f.Current.Face),out int to);n++)path.Add(to);return "size="+z+" weight="+w+" effect="+vm.TextState.NativeField55C+" path="+string.Join(">",path)+" sized="+string.Join(",",s.Fonts!.SizedNodes.Take(12));}
        int again=0,clicks=0;
        void Again(){if(!sized)return;var f=Field<Sys4PreparedNativeFontSession>(text,"font");int z=vm.TextState.FontSize;for(int n=0;n<4&&!f.HasSelfSizeEdge(z);n++){vm.TextState.SetFontSize(z);if(!f.SetSizeAndRebuild(z))throw new InvalidDataException("size again");again++;}}
        void Wraps(List<Line> all)
        {
            var box=layouts.RequireDirectSlot(layouts.CurrentSlot);int whole=(short)Field<Sys4PreparedNativeFontSession>(text,"font").Current.Layout.ReferenceAdvance,room=(int)box.Word(0x24)-(int)box.Word(0x1c);
            var over=all.Where(x=>x.Text.Sum(c=>c<128||c>=0xFF61&&c<=0xFF9F?whole/2:whole)>room).ToArray();Console.WriteLine("WRAPS lines="+all.Count+" wider="+over.Length+" scripts="+over.Select(x=>x.Script).Distinct().Count()+"/"+all.Select(x=>x.Script).Distinct().Count()+" room="+room+" whole="+whole+" byScript="+string.Join(" ",over.GroupBy(x=>x.Script).Select(g=>g.Key+":"+g.Count()))+" withBlank="+string.Join(" ",over.Where(x=>x.Text.Contains(Blank)).Select(x=>x.Script+"@"+x.At.ToString("X"))));
        }
        try{Until(Pending,"first message");Console.WriteLine("FONT first "+Node());if(wide!=null)Wraps(wide);while(blanks==0){Again();Next();clicks++;}Console.WriteLine("FONT line "+Node());}
        catch(MenuEntries957Tests.Stopped){Console.WriteLine("FONT stop "+Node()+" lines="+lines+" clicks="+clicks);throw;}
        double reached=clock.Elapsed.TotalSeconds;
        bool Holds(int first){for(int n=first;n<layouts.TextHistoryCount;n++){var r=layouts.TextHistoryAt(n);if(n!=first&&(r.Flags&1)!=0||(r.Flags&2)!=0)return false;if(r.Text.Contains(line))return true;}return false;}
        var (opened,first)=Log();int with=first.Count(Holds);Check(with>0,"the log page draws the line with the blank: "+first.Length+" messages");
        int here=lines;for(int n=0;n<3&&s.RestoredStory964?.Running==true;n++){Again();Next();}Check(lines>here&&!vm.NativeRestoreFaulted817,"the story goes on");
        return "wraps="+text.WrapCount+" scene="+scene+" event="+G(0xFEC10)+" first="+site+" clicks="+clicks+" lines="+lines+" blanks="+blanks+" logDraws="+opened+" withBlank="+with+" choices="+choices+" sizeSetAgain="+again+" reachedSeconds="+reached.ToString("F1")+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1");
    }
}
