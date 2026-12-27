#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;

namespace Kamidori.Scripting
{
// 953: results of pure GDI font queries, keyed by their complete input. Font
// preparation repeats a small set of (LOGFONTA, character, format) queries very
// often; each answer depends on nothing else, because every query runs on a
// fresh DISPLAY information DC in the DPI-unaware context. Inside one
// synchronous preparation scope the providers read the answer here and only
// new inputs reach GDI. Without a scope they run their original call sequence.
//  - Failed queries are never kept, so each provider still reports its own error.
//  - Facts outlive a scope within this process only. The first use of a font in
//    a later scope queries its TEXTMETRICA, 'head' table (the checksum of the
//    whole font file) and two sample glyphs again; any difference discards that
//    font's facts. The samples are also asked on every new selection and after the scope: a font
//    whose Windows realization changed meanwhile is not kept. Text metrics alone
//    do not show such a change (see Sys4GdiFontRequest953). Fonts
//    without a 'head' table are not kept. Nothing is written to disk.
//  - Glyph shapes and numbers only; no text, script or save identity.
// 963: a scope that will use most fonts (a load) checks them all at its start, and every
// larger scope is followed by its sample check, both on helper threads. Ownership: helpers read
// only Font.Raw (immutable) and return new arrays; each has its own information DC, font handles
// and DPI context. The thread that owns the scope joins them before it looks at a font, and
// alone changes facts. The store is not offered to another scope's reads before that join.
internal sealed class Sys4GdiFontFacts953
{
    internal readonly struct Record:IEquatable<Record>
    {
        private readonly ulong a,b,c,d,e,f,g;private readonly uint h;
        internal Record(ReadOnlySpan<byte> raw)
        {
            if(raw.Length!=60)throw new ArgumentException("Native LOGFONTA requires 60 bytes.");
            a=MemoryMarshal.Read<ulong>(raw);b=MemoryMarshal.Read<ulong>(raw.Slice(8));c=MemoryMarshal.Read<ulong>(raw.Slice(16));d=MemoryMarshal.Read<ulong>(raw.Slice(24));
            e=MemoryMarshal.Read<ulong>(raw.Slice(32));f=MemoryMarshal.Read<ulong>(raw.Slice(40));g=MemoryMarshal.Read<ulong>(raw.Slice(48));h=MemoryMarshal.Read<uint>(raw.Slice(56));
        }
        public bool Equals(Record o)=>a==o.a&&b==o.b&&c==o.c&&d==o.d&&e==o.e&&f==o.f&&g==o.g&&h==o.h;
        public override bool Equals(object? o)=>o is Record r&&Equals(r);
        public override int GetHashCode()
        {
            unchecked{ulong v=a;v=(v^b)*0x9E3779B97F4A7C15UL;v^=v>>29;v=(v^c)*0x9E3779B97F4A7C15UL;v^=v>>29;v=(v^d)*0x9E3779B97F4A7C15UL;v^=v>>29;
                v=(v^e)*0x9E3779B97F4A7C15UL;v^=v>>29;v=(v^f)*0x9E3779B97F4A7C15UL;v^=v>>29;v=(v^g^h)*0x9E3779B97F4A7C15UL;return (int)(v^(v>>32));}
        }
    }
    // One GetGlyphOutlineA answer. Gm and Bitmap are never handed out for writing.
    internal sealed class Outline
    {
        internal readonly uint Length;internal readonly byte[] Gm,Bitmap;internal readonly int ExtentX,ExtentY;
        internal Sys4PreparedNativeFont.Glyph? Glyph;
        internal Outline(uint length,byte[] gm,byte[] bitmap,int extentX,int extentY){Length=length;Gm=gm;Bitmap=bitmap;ExtentX=extentX;ExtentY=extentY;}
    }
    internal sealed class Font
    {
        internal readonly byte[] Raw;
        internal byte[] Metrics=Array.Empty<byte>();
        internal byte[] Head=Array.Empty<byte>();
        internal byte[] Sample=Array.Empty<byte>();
        internal readonly Dictionary<long,Outline> Outlines=new Dictionary<long,Outline>();
        internal long Checked,Added964;internal IntPtr Dc,Stock,Handle;internal bool Changed; // its realization changed during a scope
        internal Font(byte[] raw){Raw=raw;}
    }
    // The complete rebuild's handle observations, taken from this process's own
    // native run. Only the ordinary four-owner pattern is ever composed.
    internal sealed class RebuildPattern{internal readonly byte[] Observations,Stock;internal readonly int Calls;
        internal RebuildPattern(byte[] observations,byte[] stock,int calls){Observations=observations;Stock=stock;Calls=calls;}}

    private const int OpenFonts=1024,SmallScope=16,Lanes=4; // host bounds, not native constants
    private const uint HeadTag=0x64616568,Failed=uint.MaxValue;
    [ThreadStatic] private static Sys4GdiFontFacts953? current;
    private static Sys4GdiFontFacts953? idle;
    // Test oracles: run the original call sequences; or forget between scopes.
    internal static bool DiagnosticOriginal953,DiagnosticScopeOnly953;
    internal static Sys4GdiFontFacts953? Current=>current;

    private readonly Dictionary<Record,Font> fonts=new Dictionary<Record,Font>();
    private readonly Queue<Font> open=new Queue<Font>();
    private long scope;private Answer[]? answers;private Font[]? asked;private Task[]? helpers;private bool finishing,dropped964;
    internal RebuildPattern? Rebuild;
    internal long GdiCalls{get;private set;}
    internal long Scopes=>scope;
    internal long OutlineQueries{get;private set;}
    internal long FontChecks{get;private set;}
    internal long FontsDiscarded{get;private set;}
    internal int FontCount=>fonts.Count;
    // 963: changes whenever an answer given earlier may no longer be valid. A result built from facts can be kept
    // for a later scope together with this number: it holds there if Settled() returns the same number again.
    internal long Generation{get;private set;}
    private bool allChecked;
    // The generation once every font of earlier scopes was checked in this scope; -1 if this scope does not check them all.
    internal long Settled(){Join();return allChecked?Generation:-1;}
    internal static long LateFailures963;

    internal readonly struct Scope:IDisposable
    {
        private readonly Sys4GdiFontFacts953? owner;
        internal Scope(Sys4GdiFontFacts953? owner){this.owner=owner;}
        public void Dispose(){if(owner==null)return;if(owner.drawing964)owner.EndDraw964();else owner.End();}
    }
    // 964: glyphs asked by a draw. The native engine keeps its fonts selected between draws; so does this store of the drawing
    // thread, for the DrawFonts fonts opened last. A selected font keeps its realization, so its answers need no new check while
    // it stays open; a font that was closed is forgotten completely. Nothing from here enters the store of the preparations,
    // and a draw never waits for their helper checks.
    private const int DrawFonts=64; // host bound, not a native constant
    [ThreadStatic] private static Sys4GdiFontFacts953? draws964;
    private bool drawing964;
    internal static Scope BeginDraw964()
    {
        if(current!=null||DiagnosticOriginal953)return default;
        var facts=draws964??=new Sys4GdiFontFacts953{drawing964=true,scope=1};
        Interlocked.Increment(ref asking964);current=facts;return new Scope(facts);
    }
    private static int asking964; // draws asking right now, on any thread: the late check of a load waits for them, never the reverse
    private void EndDraw964()
    {
        if(!ReferenceEquals(current,this))throw new InvalidOperationException("Font facts scope belongs to its preparation thread.");
        current=null;Interlocked.Decrement(ref asking964);
    }
    // The draw store of this thread, for tests and at the end of its use.
    internal static Sys4GdiFontFacts953? Draws964=>draws964;
    internal static void CloseDraws964(){var facts=draws964;if(facts==null)return;if(ReferenceEquals(current,facts))throw new InvalidOperationException("A draw is still asking for glyphs.");draws964=null;facts.Close();}
    // 972: the check of all fonts may begin when the load command begins, while the save file is still being prepared; the load's scope then
    // takes the running check instead of a new one. Only the thread that began it takes it, and only within FreshMilliseconds (a refused save
    // leaves it behind): later, or by another kind of scope, the store is used like one of an earlier scope and every font is checked again.
    private const int FreshMilliseconds=2000; // host bound, not a native constant
    private sealed class Early{internal readonly Sys4GdiFontFacts953 Facts;internal readonly Thread By=Thread.CurrentThread;internal readonly System.Diagnostics.Stopwatch Age=System.Diagnostics.Stopwatch.StartNew();
        internal Early(Sys4GdiFontFacts953 facts){Facts=facts;}internal bool Fresh=>Age.ElapsedMilliseconds<FreshMilliseconds;}
    private static Early? early972;internal static int EarlyUsed972;internal static bool DiagnosticNoEarly972; // tests and measurements
    internal static void CheckAhead972()
    {
        if(current!=null||DiagnosticOriginal953||DiagnosticNoEarly972||early972!=null||Sys4CanonicalLoadAhead965.FontsBusy972)return;
        var facts=Interlocked.Exchange(ref idle,null);if(facts==null)return;
        try{facts.Join();}catch(Exception){return;} // as in Begin: nothing of that store is used again
        if(facts.fonts.Count==0){Interlocked.CompareExchange(ref idle,facts,null);return;}
        facts.scope++;facts.Start(new List<Font>(facts.fonts.Values),false);early972=new Early(facts);
    }
    private static Sys4GdiFontFacts953? TakeEarly972(bool all,out bool running)
    {
        running=false;var early=early972;if(early==null||early.Fresh&&!ReferenceEquals(early.By,Thread.CurrentThread))return null;
        if(!ReferenceEquals(Interlocked.CompareExchange(ref early972,null,early),early))return null;
        running=all&&early.Fresh;if(running)EarlyUsed972++;return early.Facts;
    }
    // Nested scopes join the outer one. A second thread gets its own fresh facts.
    internal static Scope Begin(bool all=false)
    {
        if(current!=null||DiagnosticOriginal953)return default;
        if(all)Sys4CanonicalLoadAhead965.JoinFonts(); // 965: a helper that prepares this load's fonts has the store
        var facts=TakeEarly972(all,out bool running);
        if(running){facts!.allChecked=true;current=facts;return new Scope(facts);}
        facts??=Interlocked.Exchange(ref idle,null);
        // The previous scope's sample check. If it could not run, nothing of that store is used again.
        if(facts!=null)try{facts.Join();}catch(Exception){facts=null;}
        facts??=new Sys4GdiFontFacts953();
        facts.scope++;facts.allChecked=all;
        if(all&&facts.fonts.Count>0)facts.Start(new List<Font>(facts.fonts.Values),false);
        current=facts;return new Scope(facts);
    }
    private void End()
    {
        if(!ReferenceEquals(current,this))throw new InvalidOperationException("Font facts scope belongs to its preparation thread.");
        bool load=allChecked;current=null;allChecked=false;try{Join();}finally{Close();}
        if(dropped964)return; // 964: a check of this scope failed; its reader was told, and no later scope sees this store
        List<Record>? transient=null;var used=new List<Font>();
        foreach(var f in fonts)
        {
            if(f.Value.Head.Length==0||f.Value.Changed)(transient??=new List<Record>()).Add(f.Key);
            else if(f.Value.Added964==scope)used.Add(f.Value); // 964: a font without a new outline has nothing new to check; its metrics and samples were read together
        }
        if(transient!=null)foreach(var key in transient){if(fonts[key].Head.Length!=0)FontsDiscarded++;fonts.Remove(key);Generation++;}
        // Helper tasks at the end of a load, and (964) one for a small scope: a missing font during play needs up to 16 fonts, whose
        // check took 3 to 5 ms of its frame. Startup prepares music on its own workers at this point; there the owner checks.
        bool owner=!load&&used.Count>SmallScope;
        if(used.Count>0){Start(used,true,owner);if(owner)try{Join();}catch(InvalidOperationException){return;}} // logged and dropped by Join
        if(DiagnosticScopeOnly953)return;
        if(load)Interlocked.Exchange(ref idle,this);else Interlocked.CompareExchange(ref idle,this,null); // 972: the store of a load has the most fonts; one that another thread left meanwhile gives way
    }
    internal static void Forget(){Interlocked.Exchange(ref idle,null);Interlocked.Exchange(ref early972,null);}
    // Helper answers for one font; Sample alone after a scope.
    private struct Answer{internal byte[] Metrics,Head,Sample;}
    private void Start(List<Font> which,bool after,bool inline=false)
    {
        var list=asked=which.ToArray();var results=answers=new Answer[list.Length];finishing=after;
        if(inline||!after&&list.Length<=SmallScope){try{Ask(list,results,0,1,after);helpers=Array.Empty<Task>();}catch(Exception e){helpers=new[]{Task.FromException(e)};}return;} // 964: a failure is reported by Join, as from a helper
        // 964: one helper after a scope. Nobody waits for it, and four at once slow down a draw that asks for glyphs at the same time.
        int lanes=after||list.Length<=SmallScope?1:Math.Max(1,Math.Min(Lanes,Environment.ProcessorCount-1));helpers=new Task[lanes];
        for(int n=0;n<lanes;n++){int lane=n;helpers[n]=Task.Run(()=>Ask(list,results,lane,lanes,after));}
    }
    private static void Ask(Font[] list,Answer[] results,int first,int step,bool sampleOnly)
    {
        var dpi=SetThreadDpiAwarenessContext(new IntPtr(-1));
        if(dpi==IntPtr.Zero)throw new InvalidOperationException("Native DPI-unaware GDI preparation context unavailable.");
        try
        {
            for(int n=first;n<list.Length;n+=step)
            {
                if(sampleOnly)while(Volatile.Read(ref asking964)!=0)Thread.Sleep(1);
                IntPtr dc=IntPtr.Zero,stock=IntPtr.Zero,handle=IntPtr.Zero;long calls=0;
                try
                {
                    Open(list[n].Raw,ref dc,ref stock,ref handle,ref calls);
                    if(!sampleOnly){results[n].Metrics=ReadMetrics(dc,ref calls);results[n].Head=ReadHead(dc,ref calls);}
                    results[n].Sample=ReadSample(dc,ref calls);
                }
                finally{if(!Release(ref dc,stock,ref handle,ref calls))throw new InvalidOperationException("Native font facts cleanup failed.");}
            }
        }
        finally{if(SetThreadDpiAwarenessContext(dpi)==IntPtr.Zero)throw new InvalidOperationException("Native GDI preparation could not restore caller DPI context.");}
    }
    // Owner only: waits for the helpers and takes their answers.
    private void Join()
    {
        var waiting=helpers;if(waiting==null)return;
        try{Task.WaitAll(waiting);}
        catch(AggregateException e)
        {
            // 964: whichever check failed, the start check of a load or the sample check after a scope, this store is not used again.
            helpers=null;asked=null;answers=null;dropped964=true;var why=e.GetBaseException();
            Sys4HostNotice964.Write("FONT964_CHECK_FAILED failures="+Interlocked.Increment(ref LateFailures963)+" afterScope="+finishing+" fonts="+fonts.Count+" storeDropped=True reason="+why.Message);
            throw new InvalidOperationException("Native font facts check failed.",why);
        }
        var list=asked!;var results=answers!;helpers=null;asked=null;answers=null;
        if(finishing)
        {
            HashSet<Font>? changed=null;
            for(int n=0;n<list.Length;n++)if(!results[n].Sample.AsSpan().SequenceEqual(list[n].Sample))(changed??=new HashSet<Font>()).Add(list[n]);
            if(changed==null)return;
            var keys=new List<Record>();foreach(var f in fonts)if(changed.Contains(f.Value))keys.Add(f.Key);
            foreach(var key in keys){fonts.Remove(key);FontsDiscarded++;Generation++;}
            return;
        }
        for(int n=0;n<list.Length;n++)Accept(list[n],results[n].Metrics,results[n].Head,results[n].Sample);
    }
    private void Close()
    {
        bool failed=false;
        while(open.Count>0)failed|=!Retire(open.Dequeue());
        if(failed)throw new InvalidOperationException("Native font facts cleanup failed.");
    }
    private bool Retire(Font f){long calls=0;var ok=Release(ref f.Dc,f.Stock,ref f.Handle,ref calls);GdiCalls+=calls;return ok;}
    private T Native<T>(Func<T> query)
    {
        GdiCalls+=2;var dpi=SetThreadDpiAwarenessContext(new IntPtr(-1));
        if(dpi==IntPtr.Zero)throw new InvalidOperationException("Native DPI-unaware GDI preparation context unavailable.");
        try{return query();}
        finally{if(SetThreadDpiAwarenessContext(dpi)==IntPtr.Zero)throw new InvalidOperationException("Native GDI preparation could not restore caller DPI context.");}
    }
    private static void Open(byte[] raw,ref IntPtr dc,ref IntPtr stock,ref IntPtr handle,ref long calls)
    {
        calls+=4;dc=CreateICA("DISPLAY",IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);
        if(dc==IntPtr.Zero)throw new InvalidOperationException("Native DISPLAY information DC creation failed.");
        stock=GetCurrentObject(dc,6);if(stock==IntPtr.Zero)throw new InvalidOperationException("Native stock font unavailable.");
        handle=CreateFontIndirectA(Sys4GdiFontRequest953.Separate(raw));
        if(handle==IntPtr.Zero)throw new InvalidOperationException("Native selected ANSI font creation failed.");
        var previous=SelectObject(dc,handle);
        if(previous==IntPtr.Zero||previous==new IntPtr(-1))throw new InvalidOperationException("Native selected ANSI font binding failed.");
    }
    private static bool Release(ref IntPtr dc,IntPtr stock,ref IntPtr handle,ref long calls)
    {
        bool ok=true;
        if(dc!=IntPtr.Zero){calls+=2;if(stock!=IntPtr.Zero)ok&=SelectObject(dc,stock)!=IntPtr.Zero;ok&=DeleteDC(dc);dc=IntPtr.Zero;}
        if(handle!=IntPtr.Zero){calls++;ok&=DeleteObject(handle);handle=IntPtr.Zero;}
        return ok;
    }
    // 963: one DC per open font. A selected font keeps its realization, so asking fonts in turn needs no
    // new selection; the former single DC selected again, and sampled again, at each change of font.
    private void Select(Font font)
    {
        if(font.Dc!=IntPtr.Zero)return;
        if(open.Count>=(drawing964?DrawFonts:OpenFonts))
        {
            var oldest=open.Dequeue();if(drawing964)fonts.Remove(new Record(oldest.Raw));
            if(!Retire(oldest))throw new InvalidOperationException("Native font facts retirement failed.");
        }
        long calls=0;
        try{Open(font.Raw,ref font.Dc,ref font.Stock,ref font.Handle,ref calls);}
        catch{Release(ref font.Dc,font.Stock,ref font.Handle,ref calls);throw;}
        open.Enqueue(font);
        // One selected again, or checked by a helper, can have another realization.
        if(font.Checked==scope&&!font.Changed&&!ReadSample(font.Dc,ref calls).AsSpan().SequenceEqual(font.Sample))font.Changed=true;
        GdiCalls+=calls;
    }
    private static byte[] ReadMetrics(IntPtr dc,ref long calls){var bytes=new byte[56];calls++;if(!GetTextMetricsA(dc,bytes))throw new InvalidOperationException("Native ANSI font metrics failed.");return bytes;}
    private static byte[] ReadHead(IntPtr dc,ref long calls)
    {
        var bytes=new byte[54];calls++;uint length=GetFontData(dc,HeadTag,0,bytes,(uint)bytes.Length);
        return length==(uint)bytes.Length?bytes:Array.Empty<byte>();
    }
    // Two kanji (CP932 93FA, 96BC): both change at every size where a foreign
    // ClearType realization changes any gray bitmap; checked by --glyph-facts953.
    internal static readonly uint[] SampleCodes={0x93fa,0x96bc};
    private static byte[] ReadSample(IntPtr dc,ref long calls)
    {
        var all=new List<byte>();var matrix=new Matrix{M11=0x10000,M22=0x10000};
        foreach(var code in SampleCodes)
        {
            var gm=new byte[20];calls++;var length=GetGlyphOutlineA(dc,code,6,gm,0,null!,ref matrix);all.AddRange(BitConverter.GetBytes(length));
            if(length==Failed||length>16*1024*1024)continue;all.AddRange(gm);if(length==0)continue;
            var bitmap=new byte[length];calls++;if(GetGlyphOutlineA(dc,code,6,gm,length,bitmap,ref matrix)!=length)throw new InvalidOperationException("Native ANSI glyph bitmap query changed size.");
            all.AddRange(bitmap);
        }
        return all.ToArray();
    }
    internal Font Get(byte[] raw)
    {
        Join();var key=new Record(raw);
        if(!fonts.TryGetValue(key,out var font)){font=new Font((byte[])raw.Clone());Check(font);fonts.Add(key,font);}
        else if(font.Checked!=scope)Check(font);
        return font;
    }
    private void Check(Font font)
    {
        long calls=0;
        var (metrics,head,sample)=Native(()=>{Select(font);return (ReadMetrics(font.Dc,ref calls),ReadHead(font.Dc,ref calls),ReadSample(font.Dc,ref calls));});
        GdiCalls+=calls;Accept(font,metrics,head,sample);
    }
    private void Accept(Font font,byte[] metrics,byte[] head,byte[] sample)
    {
        FontChecks++;
        if(font.Checked!=0&&!(font.Metrics.AsSpan().SequenceEqual(metrics)&&font.Head.AsSpan().SequenceEqual(head)&&font.Sample.AsSpan().SequenceEqual(sample)))
        {font.Outlines.Clear();FontsDiscarded++;Generation++;}
        font.Metrics=metrics;font.Head=head;font.Sample=sample;font.Checked=scope;font.Changed=false;
    }
    // GGO0 is metrics only; Extent asks the Native404DA0 strlen extent with it.
    internal Outline Query(Font font,uint character,int format,bool extent)
    {
        long key=OutlineKey(character,format,extent);
        if(font.Outlines.TryGetValue(key,out var known))return known;
        var made=Native(()=>
        {
            Select(font);OutlineQueries++;long calls=0;var answer=AskOutline(font.Dc,character,format,extent,ref calls);GdiCalls+=calls;return answer;
        });
        if(made==null)return new Outline(Failed,Array.Empty<byte>(),Array.Empty<byte>(),0,0); // not kept
        font.Outlines.Add(key,made);font.Added964=scope;return made;
    }

    private static Outline? AskOutline(IntPtr dc,uint character,int format,bool extent,ref long calls)
    {
        var matrix=new Matrix{M11=0x10000,M22=0x10000};var gm=new byte[20];
        calls++;var length=GetGlyphOutlineA(dc,character,(uint)format,gm,0,null!,ref matrix);
        if(length==Failed||format!=0&&length>16*1024*1024)return null;
        var bitmap=Array.Empty<byte>();
        if(format!=0&&length!=0)
        {
            bitmap=new byte[length];calls++;
            if(GetGlyphOutlineA(dc,character,(uint)format,gm,length,bitmap,ref matrix)!=length)
                throw new InvalidOperationException("Native ANSI glyph bitmap query changed size.");
        }
        int x=0,y=0;
        if(extent)
        {
            var ansi=new byte[3];ansi[0]=(byte)(character<256?character:character>>8);if(character>=256)ansi[1]=(byte)character;
            var size=new byte[8];calls++;
            if(!GetTextExtentPoint32A(dc,ansi,ansi[1]==0?1:2,size))throw new InvalidOperationException("Native ANSI text extent query failed.");
            x=BitConverter.ToInt32(size,0);y=BitConverter.ToInt32(size,4);
        }
        return new Outline(length,gm,bitmap,x,y);
    }
    private static long OutlineKey(uint character,int format,bool extent)=>((long)character<<32)|(uint)(format<<1)|(extent?1u:0u);

    [StructLayout(LayoutKind.Sequential)] private struct Matrix{public int M11,M12,M21,M22;}
    [DllImport("user32.dll",ExactSpelling=true)] private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
    [DllImport("gdi32.dll",ExactSpelling=true,CharSet=CharSet.Ansi)] private static extern IntPtr CreateICA(string driver,IntPtr device,IntPtr output,IntPtr initData);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr CreateFontIndirectA(byte[] logFont);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr GetCurrentObject(IntPtr dc,uint type);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr SelectObject(IntPtr dc,IntPtr value);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool DeleteObject(IntPtr value);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool GetTextMetricsA(IntPtr dc,[Out] byte[] metric);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool GetTextExtentPoint32A(IntPtr dc,byte[] text,int length,[Out] byte[] size);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern uint GetFontData(IntPtr dc,uint table,uint offset,[Out] byte[] buffer,uint length);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern uint GetGlyphOutlineA(IntPtr dc,uint character,uint format,[Out] byte[] metric,uint size,[Out] byte[] bitmap,ref Matrix matrix);
}
}
