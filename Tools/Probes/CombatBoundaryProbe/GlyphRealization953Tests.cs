using System.Runtime.InteropServices;
using Kamidori.Scripting;
// 953: every font provider returns the original request's answer also after another
// program has drawn ClearType text in the same face and size. Synthetic requests; numbers only.
internal static class GlyphRealization953Tests
{
    private static long checks;private static int purge;
    private static readonly List<string> failures=new();
    private static void Check(bool ok,string why){checks++;if(!ok)failures.Add(why);}
    private static readonly byte[] Gothic={0x82,0x6c,0x82,0x72,0x20,0x83,0x53,0x83,0x56,0x83,0x62,0x83,0x4e},Mincho={0x82,0x6c,0x82,0x72,0x20,0x96,0xbe,0x92,0xa9};
    private static readonly uint[] Codes={0x30,0x41,0x57,0x67,0x69,0x82a0,0x82cc,0x8341,0x8393,0x8c83,0x93fa,0x96bc};
    private static readonly int[] Formats={0,1,5,6};
    private static byte[] Raw(byte[] face,int height,int width,int weight)
    {
        var b=new byte[60];BitConverter.GetBytes(height).CopyTo(b,0);BitConverter.GetBytes(width).CopyTo(b,4);BitConverter.GetBytes(weight).CopyTo(b,16);b[23]=1;face.CopyTo(b,28);return b;
    }
    // The original sequence itself: information DC, unchanged record.
    private static string[] Original(byte[] raw)
    {
        var dc=CreateICA("DISPLAY",0,0,0);var font=CreateFontIndirectA(raw);var old=SelectObject(dc,font);var result=new List<string>();var tm=new byte[56];GetTextMetricsA(dc,tm);result.Add(Convert.ToHexString(tm));
        var m=new Matrix{A=65536,D=65536};
        foreach(var c in Codes)foreach(var f in Formats)
        {
            var gm=new byte[20];var n=GetGlyphOutlineA(dc,c,(uint)f,gm,0,null,ref m);var bits=f==0?Array.Empty<byte>():new byte[n];if(bits.Length>0)GetGlyphOutlineA(dc,c,(uint)f,gm,n,bits,ref m);
            result.Add(Convert.ToHexString(gm)+Convert.ToHexString(bits));
        }
        SelectObject(dc,old);DeleteObject(font);DeleteDC(dc);return result.ToArray();
    }
    private static string[] Text(Sys4PreparedNativeFont font)
    {
        var r=new List<string>{Convert.ToHexString(font.CopyTextMetrics())};
        foreach(var c in Codes)foreach(var f in Formats){var g=font.GetGlyph(c,f);r.Add(Convert.ToHexString(g.CopyMetrics())+Convert.ToHexString(g.CopyBitmap()));}return r.ToArray();
    }
    // The original request on a computer where nobody else draws these fonts right now.
    private static string[][] Usual(byte[][] records)
    {
        string[][]? first=null;for(int n=0;n<3;n++){Purge();var now=records.Select(Original).ToArray();if(first!=null&&!first.Zip(now).All(p=>p.First.SequenceEqual(p.Second)))throw new InvalidOperationException("INCONCLUSIVE: another program is drawing text in these fonts now; the original request itself changes.");first=now;}
        Purge();return first!;
    }
    // What a foreign program does: draw one character with ClearType on a colour bitmap.
    private static void ForeignText(byte[] raw,int escapement=0)
    {
        raw=(byte[])raw.Clone();raw[26]=5;BitConverter.GetBytes(escapement).CopyTo(raw,8);var dc=CreateCompatibleDC(0);var info=new byte[40];info[0]=40;info[4]=64;info[8]=64;info[12]=1;info[14]=32;
        var bitmap=CreateDIBSection(dc,info,0,out _,0,0);var oldBitmap=SelectObject(dc,bitmap);var font=CreateFontIndirectA(raw);var old=SelectObject(dc,font);
        ExtTextOutA(dc,2,2,0,0,new byte[]{0x41},1,0);GdiFlush();SelectObject(dc,old);DeleteObject(font);SelectObject(dc,oldBitmap);DeleteObject(bitmap);DeleteDC(dc);
    }
    // Ask for fonts nobody uses until Windows has dropped the earlier unused realizations.
    private static void Purge()
    {
        for(int i=0;i<700;i++,purge++)
        {
            var raw=Raw("Arial"u8.ToArray(),-(60+purge%400),20+purge/400%50,0);var dc=CreateICA("DISPLAY",0,0,0);var font=CreateFontIndirectA(raw);var old=SelectObject(dc,font);var m=new Matrix{A=65536,D=65536};GetTextMetricsA(dc,new byte[56]);GetGlyphOutlineA(dc,65,0,new byte[20],0,null,ref m);SelectObject(dc,old);DeleteObject(font);DeleteDC(dc);
        }
    }
    private static string Aspect(byte[] raw,int size)
    {
        var all=new System.Text.StringBuilder();
        foreach(uint c in Codes.Concat(new uint[]{0x88a4,0x89b9,0x8ae0,0x8d91,0x8f97,0x9056,0x93b9,0x9543}).Where(c=>c>255))
        {var a=Sys4PreparedNativeFontAspect.Prepare(raw,size,size,1,c,0,0,0,(uint)size,true,new byte[20],new byte[20]);for(int i=0;i<336;i++)all.Append(a.ReadByte(i).ToString("X2"));}
        return all.ToString();
    }
    private sealed class Layout:ISys4PreparedNativeFontLayout{internal byte[] Record=null!;public byte[] CopyRecord(int record)=>(byte[])Record.Clone();}
    private static string Rebuild(byte[] raw)
    {
        var r=Sys4PreparedNativeFontRebuild.Prepare(0,new[]{raw,raw,raw,raw},new Layout{Record=raw});var b=new byte[412];for(int i=0;i<b.Length;i++)b[i]=r.ReadByte(i);return Convert.ToHexString(b);
    }
    internal static void Run(string request)
    {
        int repeats=int.Parse(request);var dpi=SetThreadDpiAwarenessContext(-1);if(dpi==0)throw new InvalidOperationException("DPI-unaware context unavailable.");
        try
        {
            var cases=(from face in new[]{Gothic,Mincho} from h in new[]{7,8,9,16,21,22,24} from w in new[]{0,-(h/2)} from b in new[]{0,700} select (Face:face,Size:h,Raw:Raw(face,-h,w,b))).ToArray();
            string Name(int i)=>$"face={(cases[i].Face==Gothic?0:1)} height={-cases[i].Size} width={BitConverter.ToInt32(cases[i].Raw,4)} weight={BitConverter.ToInt32(cases[i].Raw,16)}";
            void Same(string[] a,string[] b,string what,int i){int d=a.Zip(b).Count(p=>p.First!=p.Second);Check(a.Length==b.Length&&d==0,$"{what}: {d} of {a.Length} answers differ, {Name(i)}");}
            var usual=Usual(cases.Select(c=>c.Raw).ToArray());
            var single=cases.Select(c=>Text(Sys4PreparedNativeFont.Prepare(c.Raw,Codes,Formats))).ToArray();
            var aspect=cases.Select(c=>Aspect(c.Raw,c.Size)).ToArray();var rebuild=cases.Select(c=>Rebuild(c.Raw)).ToArray();
            for(int i=0;i<cases.Length;i++)Same(usual[i],single[i],"provider before foreign text",i);
            long exposed=0,exposedCases=0;
            for(int repeat=0;repeat<repeats;repeat++)for(int i=0;i<cases.Length;i++)
            {
                var c=cases[i];ForeignText(c.Raw);int d=Original(c.Raw).Zip(usual[i]).Count(p=>p.First!=p.Second);exposed+=d;if(d>0)exposedCases++;
                ForeignText(c.Raw);Same(usual[i],Text(Sys4PreparedNativeFont.Prepare(c.Raw,Codes,Formats)),"single query after foreign text",i);
                ForeignText(c.Raw);using(var batch=new Sys4PreparedNativeFont.QueryBatch936())Same(usual[i],Text(batch.Prepare(c.Raw,Codes,Formats)),"query batch after foreign text",i);
                ForeignText(c.Raw);Check(aspect[i]==Aspect(c.Raw,c.Size),"aspect after foreign text, "+Name(i));
                ForeignText(c.Raw);Check(rebuild[i]==Rebuild(c.Raw),"rebuild after foreign text, "+Name(i));
            }
            Check(exposed>0,"foreign text did not change the original request here; the test proves nothing on this computer");
            foreach(var g in failures.GroupBy(f=>f.Split(new[]{':',','})[0]))Console.WriteLine($"FAILED953 {g.Key}: {g.Count()} checks, first: {g.First()}");
            Console.WriteLine($"REALIZATION953 cases={cases.Length} repeats={repeats} checks={checks} failed={failures.Count} originalRequestChanged={exposed} answers in {exposedCases} of {(long)cases.Length*repeats} cases");
        }
        finally{SetThreadDpiAwarenessContext(dpi);}
        if(failures.Count>0)throw new InvalidDataException($"glyph realization: {failures.Count} of {checks} checks failed");
        Console.WriteLine("PASS glyph-realization953");
    }
    // Kept answers: a deviating realization must not outlive the load that met it.
    internal static void Facts()
    {
        var dpi=SetThreadDpiAwarenessContext(-1);int spoiled=0,late=0;Sys4GdiFontFacts953.Forget();
        try
        {
            var cases=(from face in new[]{Gothic,Mincho} from h in Enumerable.Range(6,20) from w in new[]{0,-(h/2)} from b in new[]{0,700} select Raw(face,-h,w,b)).ToArray();
            string[] Ask(byte[] raw)=>Text(Sys4PreparedNativeFont.Prepare(raw,Codes,Formats));
            string[][] Load(Action<byte[]>? before=null,Action<byte[]>? after=null){using(Sys4GdiFontFacts953.Begin())return cases.Select(c=>{before?.Invoke(c);var r=Ask(c);after?.Invoke(c);return r;}).ToArray();}
            int Different(string[][] a,string[][] b)=>a.Zip(b).Count(p=>!p.First.SequenceEqual(p.Second));
            var usual=Usual(cases);
            Check(Different(usual,Load())==0,"first load");Check(Different(usual,Load())==0,"second load from kept answers");
            Check(Different(usual,Load(c=>ForeignText(c)))==0,"ordinary foreign text during a load");
            Sys4GdiFontFacts953.Forget();Purge();
            var bad=Load(c=>ForeignText(c,3600));spoiled=Different(usual,bad);Check(spoiled>0,"worst case not reproduced");
            for(int i=0;i<cases.Length;i++)if(!usual[i].SequenceEqual(bad[i])){var gray=Enumerable.Range(0,Codes.Length).Where(n=>Sys4GdiFontFacts953.SampleCodes.Contains(Codes[n])).Count(n=>usual[i][1+n*4+3]!=bad[i][1+n*4+3]);Check(gray==2,"both sample glyphs change with the realization");}
            Purge();Check(Different(usual,Load())==0,"load after a spoiled load");
            // realization changes between the answers and the end of the same load
            Sys4GdiFontFacts953.Forget();Purge();bad=Load(c=>ForeignText(c,3600),c=>{});Purge();using(Sys4GdiFontFacts953.Begin())Check(Different(usual,cases.Select(Ask).ToArray())==0,"kept answers after a change");late=Different(usual,bad);
        }
        finally{SetThreadDpiAwarenessContext(dpi);Sys4GdiFontFacts953.Forget();}
        foreach(var f in failures.Take(20))Console.WriteLine("FAILED953 "+f);
        Console.WriteLine($"FACTS953 cases=160 spoiledInWorstCase={spoiled}/{late} checks={checks} failed={failures.Count}");
        if(failures.Count>0)throw new InvalidDataException($"glyph facts: {failures.Count} of {checks} checks failed");Console.WriteLine("PASS glyph-facts953");
    }
    [StructLayout(LayoutKind.Sequential)] private struct Matrix{public int A,B,C,D;}
    [DllImport("user32.dll")] private static extern nint SetThreadDpiAwarenessContext(nint context);
    [DllImport("gdi32.dll",CharSet=CharSet.Ansi)] private static extern nint CreateICA(string driver,nint device,nint output,nint data);
    [DllImport("gdi32.dll")] private static extern nint CreateCompatibleDC(nint dc);
    [DllImport("gdi32.dll")] private static extern nint CreateDIBSection(nint dc,byte[] info,uint usage,out nint bits,nint section,uint offset);
    [DllImport("gdi32.dll")] private static extern nint CreateFontIndirectA(byte[] raw);
    [DllImport("gdi32.dll")] private static extern nint SelectObject(nint dc,nint value);
    [DllImport("gdi32.dll")] private static extern bool DeleteObject(nint value);
    [DllImport("gdi32.dll")] private static extern bool DeleteDC(nint dc);
    [DllImport("gdi32.dll")] private static extern bool GdiFlush();
    [DllImport("gdi32.dll")] private static extern bool ExtTextOutA(nint dc,int x,int y,uint options,nint rect,byte[] text,uint length,nint dx);
    [DllImport("gdi32.dll")] private static extern bool GetTextMetricsA(nint dc,[Out] byte[] metric);
    [DllImport("gdi32.dll")] private static extern uint GetGlyphOutlineA(nint dc,uint character,uint format,[Out] byte[] metric,uint size,[Out] byte[]? bitmap,ref Matrix matrix);
}
