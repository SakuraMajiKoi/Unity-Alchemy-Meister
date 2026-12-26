using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// A message line that wraps where one more size step leads to another font state: 0045B710 closes the line, calls 004163D0(313D4) @0045BC40,
// then 0045B0A0 @0045BC4C, and reads 313E8/313EA again for every unit (0045B9AD, 0045BD0D, 0045BFBB). Behind each half-width unit the rebuild
// 00452320 @0045BF6A (message log: @0045749F) may lead to another state too. Nothing sets the state back.
// Script ids, offsets, sizes, counts and hashes only; no text is printed.
// selection: draw:<story save>                 staged lines and the lines of the scenes that are wider than the box, from every such state of the
//                                              message size; of more than 150 lines an even selection, the number is in the result
//            draw:<town save>:<row>:<script>   the same in a scene that the town save begins (FLAGS964=FEC10=<section>)
internal static class Wrap971Tests
{
    private const BindingFlags Any=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;private static int checks;
    private static void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Wrap971: "+why);}
    private static T Field<T>(object owner,string name)=>(T)owner.GetType().GetField(name,Any)!.GetValue(owner)!;
    internal static void Run(string root,string output,string selection)
    {
        var part=selection.Split(':');int slot=int.Parse(part[1]);string result="";if(part[0]!="draw")throw new ArgumentException(selection);
        ThreadPool.GetMaxThreads(out int workers,out int io);ThreadPool.SetMinThreads(Math.Min(256,workers),Math.Min(256,io));
        var all=Blank970Tests.Wide(root,output).Where(x=>x.Text.Length>0).ToList();
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,_)=>{var p=new MenuEntries957Tests.Player(client);if(part.Length>2)Blank970Tests.Enter(client,p,int.Parse(part[2]),part[3]+".BIN");result=Draw(client,p,all);p.Detach();});
        Console.WriteLine("PASS971_WRAP "+selection+" checks="+checks+" "+result);
    }
    private sealed record Segment(string Text,int State,int Left,int Top,int Right,int Bottom);
    private sealed record Model(List<int[]> Units,List<Segment> Lines,int State,int Half,int Moves,bool Cut){internal int Wraps=>Lines.Count-1;}
    private static string Draw(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,List<Blank970Tests.Line> all)
    {
        var s=client.Session;var vm=s.Core.Vm;var text=vm.NativeAdvText!;var clock=System.Diagnostics.Stopwatch.StartNew();
        var layouts=Field<Sys4NativeAdvLayouts>(text,"layouts");var records=Field<Sys4NativeRecordRegistry>(text,"records");var font=Field<Sys4PreparedNativeFontSession>(text,"font");var packets=Field<Sys4PreparedPacketIds953>(text,"packetIds");
        var edges=(Dictionary<Sys4NativeFontTransitionKey,int>)typeof(Sys4PreparedNativeFontGraph).GetProperty("edges",Any)!.GetValue(font.Graph)!;
        p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4));Sys4VmTrace t;do{t=p.Step();if(clock.Elapsed.TotalSeconds>40)throw new TimeoutException("first message");}while(t.StopLabel!="native-message-wait-pending");
        int box=layouts.CurrentSlot;var layout=layouts.RequireDirectSlot(box);int shift=vm.TextState.LayoutSecond,bx=(int)layout.Word(0xc),by=(int)layout.Word(0x10),idBase=(int)layout.Word(0x68),home=vm.TextState.FontSize;
        Check(vm.TextState.NativeField55C==3&&shift>0&&text.Config.AutoLineFeed==1,"outline effect and line feed");text.DrawWaitIndicator(box,-2);layout.Set(0x58,0);
        Sys4NativeFontTransitionKey Key(int from,int kind,int size)=>new(from,kind,size,vm.TextState.FontWeight,vm.TextState.NativeField313D0,vm.TextState.FontFace);
        int Whole(int node)=>(short)font.Graph.Node(node).Layout.ReferenceAdvance;string N(IEnumerable<int> v)=>string.Join(",",v);
        bool Step(int size){if(!font.Graph.TryNext(Key(font.CurrentNode,1,size),out _))return false;vm.TextState.SetFontSize(size);if(!font.SetSizeAndRebuild(size))throw new InvalidDataException("size step");return true;}
        void Settle(int size){for(int n=0;n<6&&!font.HasSelfSizeEdge(size);n++)Check(Step(size),"size "+size);Check(font.HasSelfSizeEdge(size),"size "+size+" settles");}
        // What the scripts do as well: another size, then the message size once.
        Settle(home);int settled=font.CurrentNode;var starts=new Dictionary<int,int>();
        foreach(int size in Enumerable.Range(6,90).Where(z=>z!=home&&font.Graph.TryNext(Key(settled,1,z),out _)))
        {
            Step(size);if(!Step(home)){Console.WriteLine("NOWAY "+size);break;}
            int node=font.CurrentNode;if(!font.HasSelfSizeEdge(home)||edges.TryGetValue(Key(node,0,home),out int rebuilt)&&rebuilt!=node)starts.TryAdd(node,size);Settle(home);
        }
        Check(starts.Count>0,"a state of the message size without an edge to itself");
        void At(int start){if(start==font.CurrentNode)return;Settle(home);if(start==font.CurrentNode)return;Step(starts[start]);Step(home);Check(font.CurrentNode==start,"back at state "+start+": "+font.CurrentNode);}
        string Facts(int node){var l=font.Graph.Node(node).Layout;return node+"(advance="+l.ReferenceAdvance+" cell="+l.ReferenceCellIncY+" ascent="+l.ReferenceAscent+" size step "+(font.Graph.TryNext(Key(node,1,home),out int a)?a:-1)+" rebuild "+(font.Graph.TryNext(Key(node,0,home),out int b)?b:-1)+")";}
        // Which facts of the state differ: font records 0..3, the fields behind them, the family history.
        string Apart(int a,int b){var x=font.Graph.Node(a);var y=font.Graph.Node(b);return a+">"+b+" bytes="+N(Enumerable.Range(0,356).Where(n=>x.Layout.ReadByte(n)!=y.Layout.ReadByte(n)))+" history="+!ReferenceEquals(x.History,y.History)+" primary="+!ReferenceEquals(x.PrimaryHistory,y.PrimaryHistory)+" known="+!x.CopyRecordKnownness().SequenceEqual(y.CopyRecordKnownness());}
        foreach(int a in starts.Keys)Console.WriteLine("APART "+Apart(a,edges[Key(a,1,home)])+" | rebuild "+Apart(a,edges[Key(a,0,home)]));
        Console.WriteLine("STATES size="+home+" "+string.Join(" ",starts.Keys.Append(settled).Select(Facts))+" rebuild edges="+edges.Count(e=>e.Key.Kind==0)+" to another state="+edges.Count(e=>e.Key.Kind==0&&e.Value!=e.Key.From&&font.Graph.Node(e.Key.From) is var f&&f.Size==e.Key.Size&&f.Weight==e.Key.Weight&&f.Aspect==e.Key.Aspect&&f.Face==e.Key.Face));
        // The listing once more, on the states of the graph.
        Model Table(string line,int node)
        {
            int x0=(int)layout.Word(0x1c),x=x0,y=(int)layout.Word(0x20),right=(int)layout.Word(0x24),bottom=(int)layout.Word(0x28),half=0,moves=0,left=x,top=y,from=0,state=node;var units=new List<int[]>();var closed=new List<Segment>();
            Segment Close(int to)=>new(line[from..to],state,left,top,units[^1][2],units[^1][3]);
            int Edge(int kind){if(!edges.TryGetValue(Key(node,kind,home),out int next))throw new InvalidDataException("no step "+kind+" at "+node);return next;}
            for(int n=0;n<line.Length;n++)
            {
                byte[] b=Sys4TextEncoding.ShiftJis.GetBytes(line.Substring(n,1));int Step()=>Whole(node)/(3-b.Length);
                if(right<x+Step())
                {
                    if(!(b.Length==2&&b[0]==0x81&&b[1] is 0x41 or 0x42 or 0x76)){closed.Add(Close(n));node=Edge(1);x=x0;y+=home+vm.TextState.NativeField564;left=x;top=y;from=n;state=node;}
                }
                else if(bottom<y+(short)font.Graph.Node(node).Layout.ReferenceCellIncY){closed.Add(Close(line.Length));return new(units,closed,node,half,moves,true);}
                units.Add(new[]{x,y,x+Step(),y+home+shift});if(b.Length==1){half++;int next=Edge(0);if(next!=node)moves++;node=next;}x+=Step();
            }
            closed.Add(Close(line.Length));return new(units,closed,node,half,moves,false);
        }
        void Clear()=>layouts.ResetPristineBlock(box,0,0x80000000u,records);
        void Prepare(string line){text.ReopenAtLoadBoundary();try{try{text.PrepareText(font.CurrentNode,line);}catch(NotSupportedException){}}finally{text.Seal();}} // as PrepareShown964: only the state at the command
        byte[] Picture(){for(int n=0;n<24;n++)p.Step();var px=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];s.CaptureNativeRestorePresentation897(px);return px;}
        int[] Place(int n){var r=records.RequireExisting(idBase+n);return new[]{(int)BitConverter.Int32BitsToSingle((int)r.Word(0x24))-bx,(int)BitConverter.Int32BitsToSingle((int)r.Word(0x28))-by};}
        int wrapped=0,shown=0,refusals=0,pictures=0,opened=0,moved=0,logs=0;
        Clear();byte[] nothing=Picture();
        void Show(string name,string line,int start,bool timed,bool picture)
        {
            At(start);var m=Table(line,start);name+="@"+start;Clear();Prepare(line);int first=layouts.TextHistoryCount,wraps=text.WrapCount,half=text.SameNodeRebuilds,moves=text.FontStepsBehindUnits971,reopened=text.LoadBoundaryReopenCount;
            if(timed)
            {
                Check(text.ShowTimed(box,line,0)==1,name+": timed");
                for(int n=0;n<m.Units.Count;n++){Check((int)layout.Word(0x84)==n,name+": reveal "+n);bool done=text.Reveal(box)!=0;Check(done==(n==m.Units.Count-1),name+": reveal end "+n);Check(Place(n).SequenceEqual(m.Units[n].Take(2)),name+": reveal place "+n);}
            }
            else text.ShowImmediate(box,line,0);
            shown++;wrapped+=m.Wraps;moved+=m.Moves;opened+=text.LoadBoundaryReopenCount-reopened;
            Check(text.WrapCount-wraps==m.Wraps&&text.SameNodeRebuilds-half==m.Half-m.Moves&&text.FontStepsBehindUnits971-moves==m.Moves,name+": wraps and half units");
            Check(font.IsCurrentNode(m.State)&&vm.TextState.FontSize==home,name+": the state behind the last step stays: "+font.CurrentNode+" for "+m.State);
            Check(layout.GlyphCount==m.Units.Count+1,name+": units "+(layout.GlyphCount-1)+" for "+m.Units.Count);
            for(int n=0;n<m.Units.Count;n++)Check(Enumerable.Range(1,4).Select(k=>layout.GlyphWord(n,k)).SequenceEqual(m.Units[n]),name+" unit "+n+": "+N(layout.Glyph(n))+" for "+N(m.Units[n]));
            // The log: every closed line, a line end 8 behind each wrap.
            Check(layouts.TextHistoryCount-first==2*m.Lines.Count-1,name+": log records "+(layouts.TextHistoryCount-first));
            for(int n=0;n<m.Lines.Count;n++)
            {
                var r=layouts.TextHistoryAt(first+2*n);var want=m.Lines[n];Check(r.Text==want.Text&&r.Size313D4==home&&new[]{r.Left,r.Top,r.Right,r.Bottom}.SequenceEqual(new[]{want.Left,want.Top,want.Right,want.Bottom}),name+" log line "+n+": "+N(new[]{r.Left,r.Top,r.Right,r.Bottom})+" for "+N(new[]{want.Left,want.Top,want.Right,want.Bottom}));
                if(n>0)Check((layouts.TextHistoryAt(first+2*n-1).Flags&8)!=0&&layouts.TextHistoryAt(first+2*n-1).Size313D4==0,name+": line end "+n);
            }
            if(!picture||m.Cut)return;
            // The same lines written one by one, each with the size step and the line end that the wrap makes.
            byte[] own=Picture();Check(!own.AsSpan().SequenceEqual(nothing),name+": letters are drawn");At(start);Clear();
            for(int n=0;n<m.Lines.Count;n++){if(n>0){Check(Step(home),"step");text.EndLine(box,0);}Check(font.CurrentNode==m.Lines[n].State,name+": state of line "+n);Prepare(m.Lines[n].Text);text.ShowImmediate(box,m.Lines[n].Text,0);}
            Check(Picture().AsSpan().SequenceEqual(own),name+": the picture equals the lines written one by one");pictures++;
            // The message log from the same state: no size step, the rebuilds behind the half-width units lead on.
            At(start);int second=layouts.TextHistoryCount;Clear();Prepare(line);text.ShowImmediate(box,line,0);At(start);Clear();int page=text.HistoryRenderCount;text.RenderHistory(box,second,0);
            int state=start;for(int n=0;n<m.Half;n++)state=edges[Key(state,0,home)];Check(text.HistoryRenderCount==page+1&&font.IsCurrentNode(state),name+": the log and its state: "+font.CurrentNode+" for "+state);
            for(int n=0;n<m.Lines.Count;n++)Check(Place(2*n).SequenceEqual(new[]{m.Lines[n].Left,m.Lines[n].Top}),name+": log place "+n);logs++; // the line end has a record of its own
        }
        string Fill(int start,string unit){string f="";while(Table(f+unit,start).Wraps==0&&!Table(f+unit,start).Cut)f+=unit;return f;}
        void Refused(string name,string line,int start,string why)
        {
            At(start);Clear();Prepare(line);string State()=>string.Join("/",layout.GlyphCount,layouts.TextHistoryCount,font.CurrentNode,font.RebuildGeneration,text.WrapCount,vm.TextState.StyleChangeCount,font.Shared.Cache.HistoricalInsertCount,font.Shared.Native35598,layout.Word(0x84));
            string before=State(),message="";try{text.ShowTimed(box,line,0);}catch(NotSupportedException e){message=e.Message;}Check(message.Contains(why),name+": "+message);Check(State()==before,name+": nothing changed, "+before+" to "+State());refusals++;
        }
        var states=starts.Keys.GroupBy(k=>N(new[]{edges[Key(k,1,home)],edges[Key(k,0,home)],Whole(k)})).Select(g=>g.First()).Append(settled).ToArray(); // one of each kind
        foreach(int start in states)
        {
            string wide=Fill(start,"\u3042"),narrow=Fill(start,"M");
            foreach(var (name,line) in new[]{("wide",wide+"\u3044\u3046"),("half",narrow+"MNO"),("mixed",wide+"M \u3044N"),("blank",wide+"\u3000\u3044"),("comma",wide+"\u3001\u3044"),("twice",wide+wide+"\u3044\u3046M")}){Show(name,line,start,false,true);Show(name,line,start,true,false);}
            if(start==settled)continue;
            int next=edges[Key(start,1,home)];var missing=font.MissingTransition;
            Refused("a unit without a glyph behind the wrap",wide+"\u3044\u007f",start,"packet unprepared");
            font.MissingTransition=null;
            try
            {
                edges.Remove(Key(start,1,home));try{Refused("no size step",wide+"\u3044",start,"unprepared font state");}finally{edges[Key(start,1,home)]=next;}
                int self=edges[Key(next,0,home)];edges.Remove(Key(next,0,home));try{Refused("no rebuild step",wide+"\u3044M",start,"unprepared font state");}finally{edges[Key(next,0,home)]=self;}
            }
            finally{font.MissingTransition=missing;}
            Show("behind the refusals",wide+"\u3044M",start,false,true);
        }
        Console.WriteLine("STAGED states="+N(states)+" lines="+shown+" wraps="+wrapped+" stepsBehindUnits="+moved+" pictures="+pictures+" logs="+logs+" refusals="+refusals+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1"));
        int staged=shown;var found=new Dictionary<int,int>();var scripts=new HashSet<string>();int cut=0;var drawn=new List<int>();var hangs=new List<int>();
        foreach(int start in states)
        {
            int count=0;int room=(int)layout.Word(0x24)-(int)layout.Word(0x1c);var wide=all.Where(x=>x.Text.Sum(c=>Whole(start)/(3-Sys4TextEncoding.ShiftJis.GetByteCount(c.ToString())))>room).ToArray();
            Check(all.Count(x=>Table(x.Text,start).Wraps>0)==wide.Count(x=>Table(x.Text,start).Wraps>0),"only a line wider than the box wraps");hangs.Add(wide.Count(x=>Table(x.Text,start).Wraps==0)); // 8141, 8142 and 8176 stay behind the edge
            int every=(wide.Length+149)/150;if(every==0)every=1;
            foreach(var x in wide.Where((_,n)=>n%every==0)){var m=Table(x.Text,start);count++;scripts.Add(x.Script);if(m.Cut)cut++;Show(x.Script+"@"+x.At.ToString("X"),x.Text,start,count%2==0,count%4==0);}
            found[start]=wide.Length;drawn.Add(count);
        }
        return "states="+N(states)+" staged="+staged+" lines="+string.Join(",",found.Select(f=>f.Key+":"+f.Value))+" withoutWrap="+N(hangs)+" drawn="+N(drawn)+" of "+all.Count+" scripts="+scripts.Count+" cut="+cut+" wraps="+wrapped+" stepsBehindUnits="+moved+" pictures="+pictures+" logs="+logs+" preparedAhead="+opened+" refusals="+refusals+" seconds="+clock.Elapsed.TotalSeconds.ToString("F1");
    }
}
