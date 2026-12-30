using System.Reflection;
using System.Runtime.InteropServices;
using Kamidori.Runtime;
using Kamidori.Scripting;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;

// 974: an opening bracket of a proportional face (00460250 @004609AB..004609EA with 313D8 of 0044FE00). A story save is loaded by a caller that has
// chosen such a face; then every opening bracket is drawn alone and its place is compared with GDI, asked here a second time.
// Ids, places and hashes only. selection: <original slot>[:<messages>]
internal static partial class NativeSaveReload954Tests
{
    [StructLayout(LayoutKind.Sequential)] private struct Mat974{public int A,B,C,D;}
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr CreateCompatibleDC(IntPtr dc);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr CreateFontIndirectA(byte[] font);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr SelectObject(IntPtr dc,IntPtr what);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool DeleteObject(IntPtr what);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern uint GetGlyphOutlineA(IntPtr dc,uint code,uint format,[Out] byte[] gm,uint size,[Out] byte[]? data,ref Mat974 m);
    // Width of the ink box, first and last column with ink.
    private static (int Width,int First,int Last) Ink974(byte[] logfont,uint code)
    {
        IntPtr dc=CreateCompatibleDC(IntPtr.Zero),font=CreateFontIndirectA(logfont),old=SelectObject(dc,font);
        try
        {
            var gm=new byte[20];var m=new Mat974{A=0x10000,D=0x10000};uint size=GetGlyphOutlineA(dc,code,5,gm,0,null,ref m);if(size is 0 or uint.MaxValue)throw new InvalidDataException("GDI has no bitmap of "+code.ToString("X"));
            var data=new byte[size];GetGlyphOutlineA(dc,code,5,gm,size,data,ref m);int width=BitConverter.ToInt32(gm,0),height=BitConverter.ToInt32(gm,4),stride=(width+3)&~3;
            var ink=Enumerable.Range(0,width).Where(x=>Enumerable.Range(0,height).Any(y=>data[y*stride+x]!=0)).ToArray();return(width,ink[0],ink[^1]);
        }
        finally{SelectObject(dc,old);DeleteObject(font);DeleteDC(dc);}
    }
    // gmBlackBoxX for the plain metrics, which 0044FE00 @0044FF24..0044FF2E asks for (format 0); the box of a grey bitmap can be wider.
    private static int Metrics974(byte[] logfont,uint code)
    {
        IntPtr dc=CreateCompatibleDC(IntPtr.Zero),font=CreateFontIndirectA(logfont),old=SelectObject(dc,font);var gm=new byte[20];var m=new Mat974{A=0x10000,D=0x10000};
        try{if(GetGlyphOutlineA(dc,code,0,gm,0,null,ref m)==uint.MaxValue)throw new InvalidDataException("GDI has no metrics of "+code.ToString("X"));return BitConverter.ToInt32(gm,0);}
        finally{SelectObject(dc,old);DeleteObject(font);DeleteDC(dc);}
    }
    internal static void Opener974(string root,string output,string selection)
    {
        var c=new S.Checks();checks.Clear();failures.Clear();var part=selection.Split(':');int more=part.Length>1?int.Parse(part[1]):6;Directory.CreateDirectory(output);
        string inputs=Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA");var vfs=Vfs952(root,output);byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();
        foreach(string face in new[]{"\uFF2D\uFF33 \uFF30\u30B4\u30B7\u30C3\u30AF","\u30E1\u30A4\u30EA\u30AA"})
        {
            string name="974 "+Text972Tests.Face(face);Text972Tests.OtherFace=face;var saves=new Saves(new Saves.Request(Path.Combine(output,"Tools","Artifacts","opener"),Saves.Test.Load,7),vfs,index,inputs,output,_=>{});
            try
            {
                using var p=new Play956(root,output,"opener",S.Read(Path.Combine(inputs,"SAVE",Sys4NativeSaveListing.SlotFileName(int.Parse(part[0])))),saves,index,true);
                var at=First972(p);var state=TextState972(p);var fonts=p.Live.Fonts!.Session;
                c.Check(state.Contains("size=22 weight=700 face="+Text972Tests.Face(face)+" ",StringComparison.Ordinal),name+": the loaded message has the font of the caller: "+state);
                c.Check(fonts.Current.CatalogIndex>=0&&(fonts.Current.CatalogPitch&1)==0,name+": a proportional face");Console.WriteLine("LOADED974 "+at.ActiveScriptName+"@"+at.StopByteOffset.ToString("X")+" "+state+" text="+Records972(p,55000));
                int shown=0;while(shown<more&&!Chooses971(at)&&p.Live.RestoredStory964 is not{Running:false}){at=Next971(p);shown++;}
                Console.WriteLine("PLAYED974 messages="+shown+" at "+at.ActiveScriptName+"@"+at.StopByteOffset.ToString("X"));if(!Chooses971(at))Brackets974(c,p,name);
            }
            catch(Exception e)when(e is InvalidOperationException or NotSupportedException){c.Check(false,name+": "+e.Message);}
            finally{saves.Close();Text972Tests.OtherFace="";}
        }
        c.Count+=checks.Count;c.Failures.AddRange(failures);foreach(string f in c.Failures)Console.WriteLine("FAIL974 "+f);
        Console.WriteLine((c.Failures.Count==0?"PASS":"FAIL")+"974 opener "+selection+" checks="+c.Count+" failures="+c.Failures.Count);if(c.Failures.Count!=0)Environment.ExitCode=1;
    }
    private static void Brackets974(S.Checks c,Play956 p,string name)
    {
        const BindingFlags any=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;var text=p.Vm.NativeAdvText!;object Of(string field)=>typeof(Sys4NativeAdvText).GetField(field,any)!.GetValue(text)!;
        var layouts=(Sys4NativeAdvLayouts)Of("layouts");var records=(Sys4NativeRecordRegistry)Of("records");var font=p.Live.Fonts!.Session;int box=layouts.CurrentSlot;var layout=layouts.RequireDirectSlot(box);
        int left=(int)layout.Word(0xc)+(int)layout.Word(0x1c),top=(int)layout.Word(0x10)+(int)layout.Word(0x20),size=p.Vm.TextState.FontSize,edge=p.Vm.TextState.LayoutFirst,w=Sys4CanonicalDeviceStack.Width;text.DrawWaitIndicator(box,-2);layout.Set(0x58,0);
        // 0044FE00 @0044FE5B..0044FEB2: size and half of it, the weight of the present font, MS Gothic (57D0D4).
        var reference=new byte[60];BitConverter.GetBytes(-size).CopyTo(reference,0);BitConverter.GetBytes(-(size/2)).CopyTo(reference,4);BitConverter.GetBytes(p.Vm.TextState.FontWeight).CopyTo(reference,16);reference[23]=1;
        new byte[]{0x82,0x6c,0x82,0x72,0x20,0x83,0x53,0x83,0x56,0x83,0x62,0x83,0x4e}.CopyTo(reference,28);int cell=Metrics974(reference,0x8C83);
        byte[] Picture(){for(int n=0;n<24;n++)p.Pass();var px=new byte[w*Sys4CanonicalDeviceStack.Height*4];p.Live.CaptureNativeRestorePresentation897(px);return px;}
        void Clear()=>layouts.ResetPristineBlock(box,0,0x80000000u,records);Clear();var empty=Picture();
        (int First,int Last) Columns(byte[] px)
        {var hit=Enumerable.Range(left-8,size+24).Where(x=>Enumerable.Range(top-4,size+12).Any(y=>!px.AsSpan((y*w+x)*4,4).SequenceEqual(empty.AsSpan((y*w+x)*4,4)))).ToArray();return hit.Length==0?(-1,-1):(hit[0]-left,hit[^1]-left);}
        foreach(uint code in new uint[]{0x8175,0x8177,0x8169,0x816D,0x816B,0x8171,0x8173,0x8179,0x816F})
        {
            string unit=Sys4TextEncoding.ShiftJis.GetString(new[]{(byte)(code>>8),(byte)code});int node=font.CurrentNode;Clear();text.ReopenAtLoadBoundary();try{text.PrepareText(node,unit);}finally{text.Seal();}
            text.ShowImmediate(box,unit,0x80000000u);var ink=Ink974(font.Current.Layout.CopyRecord(3),code);int start=cell-ink.Width;var seen=Columns(Picture());
            // The outline (effect 3) widens the ink by its radius on both sides.
            int first=start+ink.First-edge,last=start+ink.Last+edge,centred=size/2-(ink.Width+1)/2;
            c.Check(seen==(first,last)&&font.IsCurrentNode(node)&&layout.GlyphWord(0,3)-layout.GlyphWord(0,1)==(short)font.Current.Layout.ReferenceAdvance,name+" "+code.ToString("X")+": columns "+seen+" expected "+(first,last));
            Console.WriteLine("BRACKET974 "+name+" "+code.ToString("X")+" ink="+ink.Width+" cell="+cell+" columns="+seen+" expected="+(first,last)+" centred would start at "+(centred+ink.First-edge));
        }
        Clear();
    }
}
