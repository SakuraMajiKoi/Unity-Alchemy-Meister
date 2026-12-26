using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;

// 0x83 and 0x82 (00450410, 004553C0): one message of the history drawn again. Ids, sizes, counts, colours and hashes only.
// selection: table:<story save>   staged records on the message box of a loaded story against the contract, written down here a second time
//            config:<town save>[:<messages>[:<entry>]]   a real story: right click, CONFIG, entry 5 (both opcodes without another font; 0: none), back, next message
internal static class Redraw970Tests
{
    private const BindingFlags Any=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    internal static void Run(string root,string output,string selection)
    {
        var part=selection.Split(':');int slot=int.Parse(part[1]);string result="";
        ThreadPool.GetMaxThreads(out int workers,out int io);ThreadPool.SetMinThreads(Math.Min(256,workers),Math.Min(256,io));
        MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot),slot,(client,mode)=>
        {
            var p=new MenuEntries957Tests.Player(client);
            try{result=part[0] switch{"table"=>new Table(client,p).Play(),"config"=>Config(client,p,part.Length>2?int.Parse(part[2]):3,part.Length>3?int.Parse(part[3]):5),_=>throw new ArgumentException(selection)};}
            finally{Console.WriteLine("AT "+p.last+" faulted="+client.Session.Core.Vm.NativeRestoreFaulted817);}
            p.Detach();
        });
        Console.WriteLine("PASS970_REDRAW "+selection+" "+result);
    }
    private static void Check(bool ok,string why){if(!ok)throw new InvalidDataException("Redraw970: "+why);}
    private static T Field<T>(object owner,string name)=>(T)owner.GetType().GetField(name,Any)!.GetValue(owner)!;
    private static string Hash(byte[] b)=>LoadAdmission946Tests.Hash(b)[..16];
    private static string N(IEnumerable<int> v)=>string.Join(",",v);

    // One history record as the contract reads it.
    private sealed record Rec(uint Flags,int L,int T,int R,int B,uint C550,uint C554,uint C558,int Effect,int Size,string Text);
    private sealed class Table
    {
        private readonly MenuEntries957Tests.Player p;private readonly Sys4CanonicalSession s;private readonly Sys4Vm vm;private readonly Sys4NativeAdvText text;private readonly Sys4NativeAdvLayouts layouts;
        private readonly Sys4NativeRecordRegistry records;private readonly Sys4PreparedNativeFontSession font;private readonly Sys4PreparedNativeDirectTextState shared;private readonly int box;private readonly Sys4NativeAdvLayouts.Layout layout;
        private readonly int first68,count6C,bx,by,shift;private readonly uint ink,edge;private int checks;
        private readonly Dictionary<int,int> advances=new();
        internal Table(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player player)
        {
            p=player;s=client.Session;vm=s.Core.Vm;text=vm.NativeAdvText!;layouts=Field<Sys4NativeAdvLayouts>(text,"layouts");records=Field<Sys4NativeRecordRegistry>(text,"records");font=Field<Sys4PreparedNativeFontSession>(text,"font");shared=Field<Sys4PreparedNativeDirectTextState>(text,"shared");
            var clock=System.Diagnostics.Stopwatch.StartNew();p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4));
            Sys4VmTrace t;do{t=p.Step();if(clock.Elapsed.TotalSeconds>40)throw new TimeoutException("first message");}while(t.StopLabel!="native-message-wait-pending");
            box=layouts.CurrentSlot;layout=layouts.RequireDirectSlot(box);first68=(int)layout.Word(0x68);count6C=(int)layout.Word(0x6c);bx=(int)layout.Word(0xc);by=(int)layout.Word(0x10);shift=vm.TextState.LayoutSecond;
            ink=vm.TextState.PrimaryColorBgr;edge=vm.TextState.SecondaryColorBgr;text.DrawWaitIndicator(box,-2);layout.Set(0x58,0);
            Ok(vm.TextState.NativeField55C==3&&shift>0,"outline effect "+vm.TextState.NativeField55C+" size "+shift);
        }
        private void Ok(bool ok,string why){checks++;Check(ok,why);}
        private void Colour(bool second,uint bgr){vm.TextState.SetColor(second,(int)Swap(bgr));Check(font.Rebuild(),"staged colour");}
        private void Size(int size){vm.TextState.SetFontSize(size);Check(font.SetSizeAndRebuild(size),"staged size "+size);}
        private void Effect(int value){vm.TextState.SetNativeField55C(value);Check(font.Rebuild(),"staged effect");}
        private static uint Swap(uint v)=>(v&0xff)<<16|v&0xff00|v>>16&0xff;
        private int Advance(int size)
        {if(advances.TryGetValue(size,out int a))return a;int now=vm.TextState.FontSize;Size(size);a=(short)font.Current.Layout.ReferenceAdvance;Size(now);advances.Add(size,a);return a;}
        private static bool Wide(char c)=>Sys4TextEncoding.ShiftJis.GetByteCount(c.ToString())==2;
        private List<Rec> History(int from)=>Enumerable.Range(from,layouts.TextHistoryCount-from).Select(n=>{var r=layouts.TextHistoryAt(n);return new Rec(r.Flags,r.Left,r.Top,r.Right,r.Bottom,r.Color550,r.Color554,r.Color558,r.Effect55C,r.Size313D4,Sys4TextEncoding.ShiftJis.GetString(layouts.MessageBytes970(n)));}).ToList();
        private void Add(Rec r)=>layouts.AddTextHistory(box,r.Flags,r.L,r.T,r.R,r.B,r.Size,r.Effect,r.C550,r.C554,r.C558,r.Text);
        // Draw records that exist in the range of the box, in id order.
        private List<int[]> Bound()
        {
            var ids=Enumerable.Range(0,records.Count).Select(n=>records.IdAt(n)).Where(id=>id>=first68&&id<first68+count6C).OrderBy(id=>id).ToList();
            return ids.Select(id=>{var r=records.RequireExisting(id);return new[]{id-first68,(int)r.Word(4),(int)r.Word(8),(int)r.Word(12),(int)r.Word(16),(int)r.Word(20),(int)BitConverter.Int32BitsToSingle((int)r.Word(0x24)),(int)BitConverter.Int32BitsToSingle((int)r.Word(0x28)),(int)BitConverter.Int32BitsToSingle((int)r.Word(0x2c))};}).ToList();
        }
        private byte[] Picture()
        {
            for(int n=0;n<24;n++)p.Step();const int w=Sys4CanonicalDeviceStack.Width;var px=new byte[w*Sys4CanonicalDeviceStack.Height*4];s.CaptureNativeRestorePresentation897(px);
            int wide=560,high=100;var part=new byte[wide*high*4];for(int row=0;row<high;row++)Array.Copy(px,((by+row)*w+bx)*4,part,row*wide*4,wide*4);return part;
        }
        private int[] Manager()=>new[]{(int)vm.TextState.PrimaryColorBgr,(int)vm.TextState.SecondaryColorBgr,vm.TextState.NativeField55C,vm.TextState.FontSize,vm.TextState.FontWeight,vm.TextState.NativeField313D0,vm.TextState.LayoutFirst,shift,vm.TextState.SecondaryFontSize,shared.Native35598,shared.Native3147C};
        private int[] Untouched()=>new[]{(int)layout.Word(0x84),(int)layout.Word(0x88),layout.GlyphCount,layout.RetainedCount,layouts.HistoryCount,layouts.TextHistoryCount,layouts.CurrentSlot,layouts.ReadHistoryCursor()}.Concat(Enumerable.Range(0,layout.GlyphCount).SelectMany(n=>layout.Glyph(n))).ToArray();

        private sealed record Want(List<int[]> Draws,List<(int R,int B)> Edges,int[] End,List<(int,int)> Voices);
        // The contract, step by step, with the native fields as plain variables.
        private Want Contract(List<Rec> all,int record,uint flags,uint a,uint b,int[] m)
        {
            int f550=m[0],f554=m[1],f55C=m[2],size=m[3],e550=f550,e554=f554,e55C=f55C,eSize=size;var draws=new List<int[]>();var edges=all.Select(r=>(r.R,r.B)).ToList();var voices=new List<(int,int)>();
            if((flags&2)!=0){f550=(int)Swap(a);f554=(int)Swap(b);}
            int s550=e550,s554=e554,s55C=e55C,sSize=eSize,id=0;
            for(int n=record;n<all.Count;)
            {
                var r=all[n];if((r.Flags&2)!=0&&(flags&1)==0)break;
                if((r.Flags&0x40000000)!=0){if((flags&8)!=0)voices.Add(((int)r.C550,(int)r.C554));}
                else if((r.Flags&0x20000000)==0)
                {
                    if(s554!=(int)r.C554&&(flags&2)==0)f554=(int)r.C554;size=r.Size;if(s550!=(int)r.C550&&(flags&2)==0)f550=(int)r.C550;
                    s550=(int)r.C550;s554=(int)r.C554;s55C=r.Effect;sSize=r.Size;
                    int l=r.L,bottom=r.B;bool reading=(r.Flags&4)!=0;
                    foreach(char c in r.Text)
                    {
                        bottom=r.T+size;if(f55C!=0)bottom+=shift;f55C=reading?0:e55C;
                        int cell=reading?vm.TextState.SecondaryFontSize:Advance(r.Size);l+=cell/(Wide(c)?1:2);
                    }
                    edges[n]=(l,bottom);
                    if((flags&4)==0)
                    {
                        int y0=r.T,y1=bottom,y=by+r.T;
                        if(!reading){if(f55C>0)y1+=shift;if(f55C==3)y1+=shift;}
                        else if(text.Config.RubyShiftMode==0&&f55C==3){y0-=shift;y1-=shift;y-=shift;}
                        draws.Add(new[]{id++,box+20,r.L,y0,l,y1,bx+r.L,y,0});
                    }
                }
                if(n<all.Count-1&&(all[n+1].Flags&1)!=0)break;n++;
            }
            if(s554!=e554||(flags&2)!=0)f554=e554;if(s55C!=e55C)f55C=e55C;if(sSize!=eSize)size=eSize;if(s550!=e550||(flags&2)!=0)f550=e550;
            var end=(int[])m.Clone();end[0]=f550;end[1]=f554;end[2]=f55C;end[3]=size;return new Want(draws,edges,end,voices);
        }
        private byte[] Redraw(string name,int first,uint flags,uint a=0,uint b=0,int skip=0)
        {
            var before=History(first);var manager=Manager();var other=Untouched();int node=font.CurrentNode;string face=vm.TextState.FontFace;var voices=new List<(int,int)>();
            var want=Contract(before,skip,flags,a,b,manager);var clock=System.Diagnostics.Stopwatch.StartNew();
            text.RedrawMessage970(box,first+skip,flags,a,b,(id,mode)=>voices.Add((id,mode)));double ms=clock.Elapsed.TotalMilliseconds;
            var got=Bound();var after=History(first);var end=Manager();
            Ok(got.Count==want.Draws.Count,name+": "+got.Count+" draw records, contract "+want.Draws.Count);
            for(int n=0;n<got.Count;n++)Ok(got[n].SequenceEqual(want.Draws[n]),name+" draw "+n+": "+N(got[n])+" contract "+N(want.Draws[n]));
            for(int n=0;n<after.Count;n++)Ok(after[n]==before[n] with{R=want.Edges[n].R,B=want.Edges[n].B},name+" history record "+n+": "+after[n].R+"/"+after[n].B+" contract "+want.Edges[n]);
            Ok(end.SequenceEqual(want.End),name+" manager "+N(end)+" contract "+N(want.End));
            Ok(voices.SequenceEqual(want.Voices),name+" voices "+voices.Count);Ok(Untouched().SequenceEqual(other),name+" changed another owner");
            // 0042C080 with the present face is a real step: it sets the width of the turned font from the size of now (0x82 does it at 004555E6).
            Check(font.Graph.TryNext(new Sys4NativeFontTransitionKey(node,2,manager[3],manager[4],manager[5],face),out int chosen),name+" face step");
            {string d=FontDifference(font.Graph.Node(chosen),font.Current);if(font.CurrentNode!=node)Console.WriteLine("FONT "+name+" state "+node+">"+font.CurrentNode+" difference="+(d.Length==0?"none":d));Ok(d.Length==0&&vm.TextState.FontFace==face,name+" font state "+node+">"+font.CurrentNode+": "+d);}
            var snap=new[]{0xa8,0xac,0xb0,0xb4,0xb8,0xbc,0xc0,0xc4}.Select(o=>(int)layout.Word(o));
            Ok(layout.Face==face&&snap.SequenceEqual(new[]{manager[0],manager[1],0,manager[2],manager[3],manager[4],manager[6],manager[7]}),name+" layout copy "+N(snap));
            var picture=Picture();Console.WriteLine("CASE "+name+" records="+before.Count+" draws="+string.Join(" ",got.Select(N))+" 55C="+end[2]+" picture="+Hash(picture)+" ms="+ms.ToString("F1"));return picture;
        }
        // Bytes 38..6F of the GDI part are the metrics of the font before this one (first entry of a rebuild), a note about the way here and no state.
        private static bool State(int k)=>k is <0x38 or >0x6F;
        private static string FontDifference(Sys4PreparedNativeFontNode a,Sys4PreparedNativeFontNode b)
        {
            var d=Enumerable.Range(0,356).Where(k=>a.Layout.ReadByte(k)!=b.Layout.ReadByte(k)).Select(k=>"L"+k.ToString("X")+":"+a.Layout.ReadByte(k)+">"+b.Layout.ReadByte(k)).Concat(Enumerable.Range(0,444).Where(State).Where(k=>a.Gdi.ReadByte(k)!=b.Gdi.ReadByte(k)).Select(k=>"G"+k.ToString("X")+":"+a.Gdi.ReadByte(k)+">"+b.Gdi.ReadByte(k))).ToList();
            if((a.Face,a.Size,a.Weight,a.Aspect)!=(b.Face,b.Size,b.Weight,b.Aspect))d.Add("selection");
            string Faces(Sys4PreparedNativeFontFamilyHistory h)=>string.Join("/",Enumerable.Range(0,h.PrimaryCount).Select(n=>Convert.ToHexString(h.CopyPrimary(n))))+"|"+string.Join("/",Enumerable.Range(0,h.RotatedCount).Select(n=>Convert.ToHexString(h.CopyRotated(n))));
            if(Faces(a.History)!=Faces(b.History))d.Add("history");if(Faces(a.PrimaryHistory)!=Faces(b.PrimaryHistory))d.Add("primary history");if(!a.CopyRecordKnownness().SequenceEqual(b.CopyRecordKnownness()))d.Add("known "+a.CopyRecordKnownness().Count(x=>x)+">"+b.CopyRecordKnownness().Count(x=>x));return string.Join(" ",d);
        }
        private void Refuse(string name,int first,uint flags,string reason)
        {
            string State()=>N(Manager())+"|"+N(Untouched())+"|"+string.Join(" ",Bound().Select(N))+"|"+font.CurrentNode+"|"+string.Join(" ",History(first))+"|"+Hash(Picture());
            string before=State(),said="";try{text.RedrawMessage970(box,first,flags,0,0,(_,_)=>said+="voice ");}catch(NotSupportedException e){said+=e.Message;}
            Console.WriteLine("REFUSED "+name+": "+said);Ok(said.Contains(reason)&&!said.StartsWith("voice"),name+" is not refused: "+said);Ok(State()==before,name+": the refusal changed something");
        }
        private int Live(params (string Text,string? Reading)[] line)
        {
            layouts.ResetPristineBlock(box,0,0x80000000u,records);int first=layouts.TextHistoryCount;typeof(Sys4NativeAdvLayouts).GetField("groupStart",Any)!.GetValue(layouts);
            text.ReopenAtLoadBoundary();foreach(var x in line)if(x.Text!="/"){text.PrepareText(font.CurrentNode,x.Text);if(x.Reading!=null)text.PrepareRuby(x.Reading);}text.Seal();
            foreach(var x in line)if(x.Text=="/")text.EndLine(box,0);else text.ShowImmediate(box,x.Text,0,x.Reading==null?null:Sys4TextEncoding.ShiftJis.GetBytes(x.Reading));
            return first;
        }
        private static int Different(byte[] a,byte[] b)=>Enumerable.Range(0,a.Length/4).Count(k=>!a.AsSpan(k*4,4).SequenceEqual(b.AsSpan(k*4,4)));
        internal string Play()
        {
            const string kana="\u3042\u3044";int size=vm.TextState.FontSize;
            // The message itself, then the same records drawn again: every pixel is compared.
            foreach(var (name,line) in new (string,(string,string?)[])[]
            {
                ("line",new (string,string?)[]{("MiMi",null)}),("mixed",new (string,string?)[]{(kana+"Mi "+kana,null)}),("two lines",new (string,string?)[]{("MMMM",null),("/",null),(kana,null),("/",null)}),
                ("reading last",new (string,string?)[]{("MMMM","Hg")}),("reading between",new (string,string?)[]{("MMMM","Hg"),("Mi",null),("/",null),("MM",null)}),("double reading",new (string,string?)[]{("MMMMMM",kana),("Mi",null)}),
            })
            {int at=Live(line);var live=Picture();var again=Redraw(name,at,0);int d=Different(live,again);Console.WriteLine("SAME "+name+" differing pixels="+d);Ok(d==0,name+": "+d+" pixels differ from the message itself");}

            // 004563D4..004563EA: 55C is given back by the last record alone. A line end behind a reading therefore leaves 0.
            {int at=Live(("MMMM","Hg"),("/",null));Redraw("reading, line end",at,0);Ok(vm.TextState.NativeField55C==0,"55C stays 0");Effect(3);}

            int Stage(params Rec[] rows){layouts.ResetPristineBlock(box,0,0x80000000u,records);int at=layouts.TextHistoryCount;var starts=Field<bool[]>(layouts,"groupStart");starts[box]=false;foreach(var r in rows)Add(r);return at;}
            Rec T(string t,int x=20,int y=20,uint flags=0,uint? c550=null,uint? c554=null,int effect=3,int? s=null)=>new Rec(flags,x,y,1,2,c550??ink,c554??edge,0,effect,s??size,t);
            Rec Voice(int id,int mode)=>new Rec(0x40000000,0,0,0,0,(uint)id,(uint)mode,0,0,0,"");
            const uint red=0x2040E0,blue=0xE04020,green=0x20C040;
            // Selection.
            Redraw("next message ends",Stage(T("MM",flags:1),T("Mi",y:46),T("MMM",flags:1),T("M",y:46)),0);
            Redraw("filtered ends",Stage(T("MM",flags:1),T("Mi",y:46,flags:2),T("M",y:72)),0);
            Redraw("filtered first",Stage(T("MM",flags:3),T("Mi",y:46)),0);
            Redraw("filtered with flag 1",Stage(T("MM",flags:3),T("Mi",y:46,flags:2),T("M",y:72)),1);
            Redraw("from the second record",Stage(T("MM",flags:1),T("Mi",y:46)),0,skip:1);
            Redraw("metadata",Stage(T("MM",flags:1),new Rec(0x20000000,0,0,0,0,7,8,0,0,0,""),T("Mi",y:46)),0);
            // Colours.
            var own=Redraw("own colours",Stage(T("MM",flags:1,c550:red,c554:blue),T("MM",y:46,c550:red,c554:blue)),0);
            var two=Redraw("changing colours",Stage(T("MM",flags:1,c550:red,c554:blue),T("MM",y:46,c550:green),T("Mi",y:72)),0);Ok(Different(own,two)>0,"colours show");
            var given=Redraw("given colours",Stage(T("MM",flags:1,c550:green,c554:green),T("MM",y:46)),2,Swap(red),Swap(blue)|0x55000000);Ok(Different(own,given)==0,"flag 2 draws all records in the given colours");
            Redraw("given colours, equal records",Stage(T("MM",flags:1)),2,0xFFFFFF,0x102030);
            // Sizes: other size than now, line ends (0), a small reading in between.
            int small=vm.TextState.SecondaryFontSize,other=size==22?18:22;
            Redraw("other size",Stage(T("MiM",flags:1,s:other),T("",0,0,flags:8,s:0),T("MM",y:50)),0);
            Redraw("other size last",Stage(T("MM",flags:1),T("MiM",y:50,s:other)),0);
            Size(other);Redraw("other size now",Stage(T("MM",flags:1),T("H",40,12,flags:4,effect:0,s:small)),0);Size(size);
            // Without drawing records: the same picture when the records are bound by hand.
            {
                var rows=new[]{T("MiMi",flags:1),T("MM",y:46)};var normal=Redraw("bound",Stage(rows),0);var draws=Bound();Redraw("flag 4",Stage(rows),4);Ok(Bound().Count==0,"flag 4 binds nothing");
                foreach(var d in draws)records.EnsureForCommand(first68+d[0]).SetDraw(d[1],d[2],d[3],d[4],d[5],d[6],d[7],0f);Ok(Different(normal,Picture())==0,"flag 4 draws the same pixels");
            }
            // Voices.
            Redraw("voice not asked",Stage(Voice(31,1),T("MM",flags:0)),0);Redraw("voice",Stage(Voice(31,1),T("MM",flags:0)),8);Redraw("all flags",Stage(T("MM",flags:3,c550:red),Voice(32,0),T("Mi",y:46,flags:2)),15,Swap(green),Swap(blue));
            // Effect 1 and 2 as the value on entry; the record's own effect is only given back.
            foreach(int e in new[]{1,2}){Effect(e);Redraw("effect "+e,Stage(T("MM",flags:1,effect:e),T("Mi",y:46,effect:3)),0);Effect(3);}
            // RubyShiftMode 0 moves the glyph of a reading, not its record.
            {
                var set=typeof(Sys4NativeMessageConfig).GetField("<RubyShiftMode>k__BackingField",Any)!;var rows=new[]{T("MMMM",flags:1),T("H",40,12,flags:4,effect:0,s:small)};var one=Redraw("shift mode 1",Stage(rows),0);
                set.SetValue(text.Config,0);var zero=Redraw("shift mode 0",Stage(rows),0);set.SetValue(text.Config,1);Ok(Different(one,zero)>0,"shift mode 0 moves the reading");
            }
            // The character behind a reading still finds 55C = 0, so a lone one ends 56C higher.
            Redraw("one letter behind a reading",Stage(T("MM",flags:1),T("H",30,12,flags:4,effect:0,s:small),T("M",44,20)),0);
            // The full-width blank, once the message itself can draw it (its own patch).
            if(typeof(Sys4NativeAdvText).GetMethod("DrawsNothing970",Any|BindingFlags.Static)==null)Console.WriteLine("BLANK 8140 not in this build");
            else{int at=Live(("MM\u3000"+kana+"\u3000",null));var live=Picture();int d=Different(live,Redraw("full-width blank",at,0));Ok(d==0,"full-width blank: "+d+" pixels differ from the message itself");}
            // Another font: the message appears in it, and comes back.
            {
                string face=vm.TextState.FontFace;int at=Live(("MiMi"+kana,null));var old=Redraw("this font",at,0);var catalog=font.Graph.Catalog;string? next=null;
                for(int n=0;n<catalog.Count&&next==null;n++){var raw=catalog.CopyFace(n);int end=Array.IndexOf(raw,(byte)0);string f=Sys4TextEncoding.ShiftJis.GetString(raw,0,end<0?raw.Length:end);if(f!=face&&(catalog.Pitch(n)&1)!=0&&raw[0]!='@'&&raw[0]>=0x80)next=f;}
                Check(next!=null&&font.SelectFaceAndRebuild(next),"another font");advances.Clear();var fresh=Redraw("other font",at,0);Ok(Different(old,fresh)>0,"the other font shows");Ok(layout.Face==next,"layout has the other face");
                Check(font.SelectFaceAndRebuild(face),"the first font");advances.Clear();var back=Redraw("first font",at,0);Ok(Different(old,back)==0,"the first font is back");
            }
            // Records from a save: the same drawing from the saved bytes; a later save has the new edges.
            {
                var rows=new[]{T("MiMi"+kana,flags:1),T("H",40,12,flags:4,effect:0,s:small),T("",0,0,flags:8,s:0),T(kana,y:46)};var live=Redraw("live records",Stage(rows),0);int at=Stage(rows);
                var list=Field<List<Sys4NativeAdvLayouts.TextHistoryRecord>>(layouts,"textHistory");for(int n=at;n<list.Count;n++){var r=list[n];list[n]=new Sys4NativeAdvLayouts.TextHistoryRecord(new Sys4NativeHistory950.Record(r.Slot,r.Left,r.Top,r.Right,r.Bottom,r.Color550,r.Color554,r.Color558,r.Effect55C,r.Size313D4,r.Flags,Sys4TextEncoding.ShiftJis.GetBytes(r.Text)));}
                var restored=Redraw("restored records",at,0);Ok(Different(live,restored)==0,"restored records draw the same");var saved=layouts.CaptureHistory950(false).Records.ToArray();
                for(int n=0;n<rows.Length;n++)Ok(saved[at+n].Right==list[at+n].Right&&saved[at+n].Bottom==list[at+n].Bottom&&saved[at+n].Text.SequenceEqual(Sys4TextEncoding.ShiftJis.GetBytes(rows[n].Text)),"saved record "+n);
                Ok(saved[at].Right!=1,"the save has the new edge");
            }
            // Nothing selected: nothing is touched.
            foreach(int at in new[]{-1,layouts.TextHistoryCount,layouts.TextHistoryCount+5}){Live(("MM",null));string a=N(Manager())+N(Untouched())+string.Join(" ",Bound().Select(N));int c=text.MessageRedraws970;text.RedrawMessage970(box,at<0?at:layouts.TextHistoryCount+at%5,0,0,0,null);Ok(text.MessageRedraws970==c&&a==N(Manager())+N(Untouched())+string.Join(" ",Bound().Select(N)),"record "+at);}
            // Refused before anything changes.
            Live(("MM",null));
            Refuse("558",Stage(T("MM",flags:1),T("MM",y:46) with{C558=5}),0,"558");
            Refuse("two voices",Stage(Voice(31,0),T("MM"),Voice(32,0)),8,"A51C8");
            Refuse("size 0 with letters",Stage(T("MM",flags:1,s:0)),0,"no recovered font");
            Refuse("colour with byte 3",Stage(T("MM",flags:1,c550:0x01FFFFFF)),0,"fourth byte");
            Effect(0);Refuse("effect 0",Stage(T("MM",flags:1)),0,"without a text effect");Effect(3);
            // 0x83.
            Ok(layouts.CurrentHistoryEntry970()==layouts.HistoryAt(layouts.HistoryCount-1),"0x83 gives the last entry");
            var known=typeof(Sys4NativeAdvLayouts).GetField("cursorKnown",Any)!;var cursor=typeof(Sys4NativeAdvLayouts).GetField("historyCursor",Any)!;int now=(int)cursor.GetValue(layouts)!;
            cursor.SetValue(layouts,layouts.HistoryCount);Ok(layouts.CurrentHistoryEntry970()==(-1,-1),"0x83 behind the list");cursor.SetValue(layouts,0);Ok(layouts.CurrentHistoryEntry970()==layouts.HistoryAt(0),"0x83 first entry, also from a save");cursor.SetValue(layouts,now);
            known.SetValue(layouts,false);string why="";try{layouts.CurrentHistoryEntry970();}catch(NotSupportedException e){why=e.Message;}known.SetValue(layouts,true);Ok(why.Contains("D70"),"0x83 without a cursor: "+why);
            SizeAlone();return "checks="+checks+" redraws="+text.MessageRedraws970;
        }
        // The plan leaves out a size step whose font draws nothing. The step behind it must then give the same font, from whatever state the
        // step before left: reference box and geometry of any size (0 is the default font of the system), any width of the first record.
        private void SizeAlone()
        {
            int faces=0,compared=0;var node=font.Current;
            foreach(var face in new[]{font.CurrentNode}.Concat(Enumerable.Range(0,font.Graph.Count).Where(n=>font.Graph.Node(n).Aspect==1&&font.Graph.Node(n).Size==vm.TextState.FontSize&&font.Graph.Node(n).CatalogIndex>=0)).GroupBy(n=>font.Graph.Node(n).Face+font.Graph.Node(n).Weight).Select(g=>g.First()).Take(12))
            {
                var from=font.Graph.Node(face);faces++;
                foreach(int size in new[]{from.Size,18,8})
                {
                    byte[]? want=null,wantGdi=null;
                    foreach(int box in new[]{from.Layout.ReadIntReferenceBox(),0,1,8,12,16,48})foreach(int width in new[]{int.MinValue,0,-5,-24})
                    {
                        var primary=from.Layout.CopyRecord(0);var rotated=from.Layout.CopyRecord(1);var current=new byte[20];for(int b=0;b<20;b++)current[b]=width==0?(byte)0:from.Layout.ReadByte(336+b);
                        if(width!=int.MinValue)BitConverter.GetBytes(width).CopyTo(primary,4);if(box==0)BitConverter.GetBytes(0).CopyTo(primary,0);
                        var made=Sys4PreparedNativeFontSizeTransition.Prepare(primary,rotated,size,0,1,1,0,1,from.Weight,from.CatalogIndex,from.CatalogPitch,(uint)box,current).Layout;
                        var bytes=Enumerable.Range(0,356).Select(made.ReadByte).ToArray();var before=new byte[4][];for(int k=0;k<4;k++){before[k]=from.Layout.CopyRecord(k);BitConverter.GetBytes(-box).CopyTo(before[k],0);}
                        var gdi=Sys4PreparedNativeFontRebuild.Prepare(15,before,made);var raw=Enumerable.Range(0,444).Where(State).Select(gdi.ReadByte).ToArray();want??=bytes;wantGdi??=raw;compared++;
                        Ok(bytes.SequenceEqual(want),"size "+size+" depends on box "+box+" width "+width+" face "+faces+" at "+Enumerable.Range(0,356).FirstOrDefault(k=>bytes[k]!=want[k]));
                        Ok(raw.SequenceEqual(wantGdi),"GDI state of size "+size+" depends on the font before, face "+faces);
                    }
                }
            }
            Console.WriteLine("SIZE faces="+faces+" compared="+compared+" all equal");
        }
    }

    // A story started in the town, its message kept, CONFIG and its entry 5, back to the same message, and the next one.
    private static string Config(Sys4CanonicalRestoreClient832 client,MenuEntries957Tests.Player p,int messages,int entry)
    {
        var s=client.Session;var vm=s.Core.Vm;var text=vm.NativeAdvText!;var layouts=Field<Sys4NativeAdvLayouts>(text,"layouts");string script="";int done=-1;var reached=new List<string>();
        int G(uint k)=>vm.TryGetGlobalInteger(k,out int n)?n:0;
        vm.ManagedInstruction+=(_,i)=>{if(i.Opcode is 0x82 or 0x83)reached.Add(i.Opcode.ToString("X")+"@"+vm.NativeRestoreActiveSource857+"/"+i.ByteOffset.ToString("X")+" pair="+G(0xFD412)+"/"+G(0xFD413)+" redraws="+text.MessageRedraws970);};
        void Mouse(int button){s.RestoreDeviceInput788!.QueueMouseMessage(button,true);s.RestoreDeviceInput788.QueueMouseMessage(button,false);}
        void Until(Func<Sys4VmTrace,bool> end,string what,double seconds=60){var clock=System.Diagnostics.Stopwatch.StartNew();while(!end(p.Step()))if(clock.Elapsed.TotalSeconds>seconds)throw new TimeoutException(what+" at "+p.last);}
        bool Pending(Sys4VmTrace t)=>t.StopLabel=="native-message-wait-pending"&&s.RestoredStory964?.Running==true;
        void Next(int count){for(int n=0;n<count;n++){done=vm.NativeMessageWaitCompletions;Mouse(0);Until(t=>Pending(t)&&vm.NativeMessageWaitCompletions!=done,"next message");}script=p.last;}
        var pixels=new byte[Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4];byte[] Picture(){for(int n=0;n<24;n++)p.Step();s.CaptureNativeRestorePresentation897(pixels);return (byte[])pixels.Clone();}
        string State()=>string.Join(",",vm.TextState.PrimaryColorBgr,vm.TextState.SecondaryColorBgr,vm.TextState.NativeField55C,vm.TextState.FontSize,vm.TextState.FontWeight,vm.TextState.NativeField313D0,vm.TextState.LayoutFirst,vm.TextState.LayoutSecond,vm.TextState.SecondaryFontSize,Hash(System.Text.Encoding.UTF8.GetBytes(vm.TextState.FontFace)))+" waits="+vm.NativeMessageWaitCompletions+" history="+layouts.HistoryCount+"/"+layouts.TextHistoryCount+" slot="+layouts.CurrentSlot;
        void Row(int entry){var q=CanonicalWorkshop674.Point(p.L,entry,1,5,0x195,0x1F9,0);p.Hover(q);p.Press(false,q);p.Settle();}
        p.Settle();var point=CanonicalWorkshop674.Point(p.L,2,0xB,0xF,0x19F,0x203,0x267);p.Hover(point);p.Press(false,point);Until(Pending,"first message");Next(messages);
        const int w=Sys4CanonicalDeviceStack.Width;List<int> Changed(byte[] a,byte[] b)=>Enumerable.Range(0,a.Length/4).Where(k=>!a.AsSpan(k*4,4).SequenceEqual(b.AsSpan(k*4,4))).ToList();
        string page="";int different=0;
        // Entry 5 also sets every setting to its default, the opacity of the message window among them. So the first round may change the
        // window; the second round begins with the next message, drawn by the story under the defaults, and must give it back pixel for pixel.
        for(int round=0;round<2;round++)
        {
            string state=State();var picture=Picture();int box=layouts.CurrentSlot,last=layouts.HistoryAt(layouts.HistoryCount-1).RecordIndex;
            string Kept()=>string.Join(" ",Enumerable.Range(last,layouts.TextHistoryCount-last).Select(n=>layouts.TextHistoryAt(n)).Select(r=>r.Flags.ToString("X")+":"+N(new[]{r.Left,r.Top,r.Right,r.Bottom,r.Effect55C,r.Size313D4})));
            string kept=Kept();Console.WriteLine("MESSAGE "+round+" "+script+" "+state+" G306E="+G(0x306E)+" records="+kept);
            Mouse(1);Until(t=>p.last=="FELLOW.BIN","menu");p.Settle();Row(4);Check(p.last=="CONFIG1.BIN","CONFIG: "+p.last);int before=text.MessageRedraws970;
            reached.Clear();if(entry!=0)Row(entry);page=p.last;Console.WriteLine("ENTRY"+entry+" page="+page+" reached="+string.Join(" ",reached)+" redraws="+(text.MessageRedraws970-before));
            if(entry==5)Check(reached.Any(x=>x.StartsWith("83@"))&&reached.Any(x=>x.StartsWith("82@"))&&text.MessageRedraws970>before,"both opcodes run at entry 5");
            for(int n=0;n<4&&p.last!=script;n++){p.Press(true);p.Settle();}
            Until(t=>Pending(t)&&p.last==script,"back to the story");string after=State();var again=Picture();
            // The waiting sign goes on with the clock; its 24x24 place behind the text is left out.
            var area=layouts.RequireDirectSlot(box);var pen=area.Glyph(area.GlyphCount-1);int sx=(int)area.Word(0xc)+pen[1]+(int)area.Word(0x50),sy=(int)area.Word(0x10)+pen[2]+(int)area.Word(0x54);
            var changed=Changed(picture,again).Where(k=>!(k%w>=sx&&k%w<sx+32&&k/w>=sy&&k/w<sy+32)).ToList();different=changed.Count;var xs=changed.Select(k=>k%w).DefaultIfEmpty();var ys=changed.Select(k=>k/w).DefaultIfEmpty();
            Console.WriteLine("BACK "+round+" "+after+" records="+Kept()+" sign="+sx+","+sy+" differing pixels="+different+" x="+xs.Min()+".."+xs.Max()+" y="+ys.Min()+".."+ys.Max());
            Check(after==state,"state behind CONFIG: "+after+" before "+state);if(round==1||entry!=5)Check(different==0,"the message came back with "+different+" other pixels");
            if(round==0){Next(1);continue;}
            // The message log closes with 0x20A, which binds the glyphs of the message one by one again; the picture stays.
            int logs=text.HistoryRenderCount;string lines=text.InspectCurrentMessageRecords680();p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4,wheelDelta:120));p.Step();p.Stage(new Sys4InputSnapshot(true,false,false,false,4,4));
            Until(_=>p.last=="HISTORY.BIN"&&text.HistoryRenderCount>logs,"message log");p.Settle();p.Press(true);Until(t=>Pending(t)&&p.last==script,"back from the log");var closed=Picture();
            int other=Changed(again,closed).Count(k=>!(k%w>=sx&&k%w<sx+32&&k/w>=sy&&k/w<sy+32));string glyphs=text.InspectCurrentMessageRecords680();
            Console.WriteLine("LOG drawn="+(text.HistoryRenderCount-logs)+" records "+lines.Split(',').Length+">"+glyphs.Split(',').Length+" differing pixels="+other);Check(other==0&&State()==state,"behind the message log: "+other+" other pixels, "+State());
        }
        // Flag 8 with the stored voice of a message, by the play function that 0xFA and 0x72 use.
        {
            int at=Enumerable.Range(0,layouts.TextHistoryCount).LastOrDefault(n=>(layouts.TextHistoryAt(n).Flags&0x40000000)!=0,-1);Check(at>=0,"a voiced message");var r=layouts.TextHistoryAt(at);var v=vm.VoiceTextPlaybackState;
            var opened=new List<int>();var former=v.Opened952;v.Opened952=id=>{opened.Add(id);former?.Invoke(id);};var play=typeof(Sys4Vm).GetMethod("ReplayVoice970",Any)!.CreateDelegate<Action<int,int>>(vm);
            var fades=v.VoiceFadeActivationCount;text.RedrawMessage970(layouts.CurrentSlot,at,8,0,0,play);v.Opened952=former;
            Console.WriteLine("VOICE opened="+opened.Count+" enabled="+v.NativeField14914+" stored="+((int)r.Color550==v.NativeField14930)+"/"+((int)r.Color554==v.NativeField14918)+" musicLowered="+(v.VoiceFadeActivationCount-fades));
            Check(opened.SequenceEqual(new[]{(int)r.Color550})&&v.NativeField14930==(int)r.Color550&&v.NativeField14918==(int)r.Color554,"the stored voice is played once");
        }
        Next(1);Console.WriteLine("NEXT "+script+" "+State());Check(!vm.NativeRestoreFaulted817,"session is alive");return "page="+page+" differing="+different;
    }
}
