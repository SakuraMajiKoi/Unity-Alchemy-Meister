using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
namespace Kamidori.Scripting
{
// Setup-only51340/51910 snapshot. Captured catalog flags must come from native catalog owner.
internal sealed class Sys4PreparedNativeFontAspect
{
    private readonly byte[] packet;
    internal int NativeCallCount {get;}
    private Sys4PreparedNativeFontAspect(byte[] packet,int calls){this.packet=packet;NativeCallCount=calls;}
    internal byte ReadByte(int offset)=>packet[offset];
    internal byte[] CopyRecord(){var raw=new byte[60];Buffer.BlockCopy(packet,0,raw,0,60);return raw;}
    [MethodImpl(MethodImplOptions.NoInlining)] private static float Divide(float a,float b)=>a/b;
    [MethodImpl(MethodImplOptions.NoInlining)] private static float Multiply(float a,float b)=>a*b;
    private static int Ratio(float a,float b,int c)
    {
        if(b==0)throw new NotSupportedException("Native aspect zero-denominator/error policy remains unrecovered.");
        return checked((int)Multiply(Divide(a,b),c));
    }
    internal static Sys4PreparedNativeFontAspect Prepare(byte[] prior,int localSize,int requestedSize,int aspect,uint character,
        int weight,int catalogIndex,int catalogPitch,uint callerReferenceBox,bool outputGeometry,byte[] previousGeometry,byte[] previousReference)
    {
        if(!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))throw new PlatformNotSupportedException();
        if(prior==null||prior.Length!=60||previousGeometry==null||previousGeometry.Length!=20||previousReference==null||previousReference.Length!=20)throw new ArgumentException("Explicit native font/geometry records required.");
        var length=Array.IndexOf(prior,(byte)0,28,32)-28;
        if(length<=0||localSize<1||localSize>4096||requestedSize<1||requestedSize>4096||aspect<1||aspect>2||character==0||character>65535||callerReferenceBox>4096||catalogIndex < -1)
            throw new NotSupportedException("Native aspect preparation domain/error policy remains unrecovered.");
        if(aspect==1&&catalogIndex<0&&character<256)throw new NotSupportedException("Native mode1 absent ASCII family reaches fatal vector policy.");
        var raw=new byte[336];Buffer.BlockCopy(prior,0,raw,0,60);Buffer.BlockCopy(previousGeometry,0,raw,288,20);Buffer.BlockCopy(previousReference,0,raw,308,20);
        void Word(int at,int value){var v=unchecked((uint)value);for(var b=0;b<4;b++)raw[at+b]=(byte)(v>>(8*b));}
        //51910 absent/fixed family preserves height and both output geometry owners.
        if(aspect==2&&(catalogIndex<0||(catalogPitch&1)!=0)){Word(4,localSize/2);Word(328,0);Word(332,1);return new Sys4PreparedNativeFontAspect(raw,0);}
        var ipa1=new byte[]{0x49,0x50,0x41,0x20,0x50,0x96,0xbe,0x92,0xa9};
        var ipa2=new byte[]{0x49,0x50,0x41,0x20,0x50,0x83,0x53,0x83,0x56,0x83,0x62,0x83,0x4e};
        bool FaceEquals(byte[] face)=>prior.AsSpan(28,length).SequenceEqual(face);
        var special=FaceEquals(ipa1)||FaceEquals(ipa2);var calls=0;
        IntPtr dc=IntPtr.Zero,stock=IntPtr.Zero,current=IntPtr.Zero;
        // 953: inside a preparation scope the same sequence reads its pure GDI answers from the scope.
        // The calls counter keeps counting the native sequence, so the packet is identical either way.
        var facts=Sys4GdiFontFacts953.Current;Sys4GdiFontFacts953.Font chosen=null;
        var dpi=facts!=null?new IntPtr(-1):SetThreadDpiAwarenessContext(new IntPtr(-1));calls++;
        if(dpi==IntPtr.Zero)throw new InvalidOperationException("Native aspect DPI context unavailable.");
        byte[] Font(bool reference,int height,int width)
        {
            var lf=new byte[60];Put(lf,0,height);Put(lf,4,width);Put(lf,16,weight);lf[23]=1;
            var face=reference?new byte[]{0x82,0x6c,0x82,0x72,0x20,0x83,0x53,0x83,0x56,0x83,0x62,0x83,0x4e}:prior.AsSpan(28,length).ToArray();
            Buffer.BlockCopy(face,0,lf,28,face.Length);return lf;
        }
        void Select(byte[] font,bool twice=false)
        {
            if(facts!=null){chosen=facts.Get(font);calls+=twice?3:2;return;}
            calls++;current=CreateFontIndirectA(Sys4GdiFontRequest953.Separate(font));if(current==IntPtr.Zero)throw new InvalidOperationException("Native aspect font creation failed.");
            calls++;var old=SelectObject(dc,current);if(old==IntPtr.Zero||old==new IntPtr(-1))throw new InvalidOperationException("Native aspect font selection failed.");
            if(twice){calls++;SelectObject(dc,current);}
        }
        void Retire(){if(facts!=null){chosen=null;calls+=2;return;}calls++;SelectObject(dc,stock);calls++;if(!DeleteObject(current))throw new InvalidOperationException("Native aspect font retirement failed.");current=IntPtr.Zero;}
        void Metrics(int at){if(facts!=null){calls++;Buffer.BlockCopy(chosen.Metrics,0,raw,at,56);return;}var bytes=new byte[56];calls++;if(!GetTextMetricsA(dc,bytes))throw new InvalidOperationException("Native aspect metrics failed.");Buffer.BlockCopy(bytes,0,raw,at,56);}
        void Geometry(uint code,int at)
        {
            if(facts!=null){calls++;var known=facts.Query(chosen,code,0,false);if(known.Length==uint.MaxValue)throw new InvalidOperationException("Native aspect GGO failed.");Buffer.BlockCopy(known.Gm,0,raw,at,20);return;}
            var bytes=new byte[20];var matrix=new Matrix{M11=0x10000,M22=0x10000};calls++;if(GetGlyphOutlineA(dc,code,0,bytes,0,IntPtr.Zero,ref matrix)==uint.MaxValue)throw new InvalidOperationException("Native aspect GGO failed.");Buffer.BlockCopy(bytes,0,raw,at,20);}
        int I(int at)=>BitConverter.ToInt32(raw,at);
        short S(int at)=>BitConverter.ToInt16(raw,at);
        try
        {
            if(facts!=null)calls+=2;
            else
            {
            calls++;dc=CreateICA("DISPLAY",IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);if(dc==IntPtr.Zero)throw new InvalidOperationException("Native aspect DISPLAY DC unavailable.");
            calls++;stock=GetCurrentObject(dc,6);if(stock==IntPtr.Zero)throw new InvalidOperationException("Native aspect selected owner unavailable.");
            }
            if(aspect==1){Select(Font(true,-localSize,-(localSize/2)));Metrics(60);Geometry(0x8c83,116);Retire();}
            Select(Font(false,-localSize,0),aspect==1);Metrics(136);
            if(aspect==1)Geometry(character,192);
            Retire();
            if(aspect==2)
            {
                if(I(136)<=localSize){Word(0,-localSize);Word(4,-I(156));Word(328,2);}
                else
                {
                    var height=Ratio(requestedSize,I(136),-localSize);Select(Font(false,height,0));Geometry(character,308);Metrics(212);if(outputGeometry)Geometry(character,288);
                    Word(0,height);Word(4,-I(232));Retire();Word(328,3);
                }
            }
            else
            {
                Word(0,-localSize);Word(4,-I(156));
                var proportional=catalogIndex>=0&&((catalogPitch&1)==0||special);
                if(proportional)
                {
                    if(character<256)AdjustAscii();
                    else Word(4,callerReferenceBox<=(uint)I(192)?Ratio(callerReferenceBox,S(208),-I(156)):Ratio(unchecked((uint)I(192)),S(132),-I(156)));
                    if(outputGeometry){Select(CopyRaw());Geometry(character,288);Retire();}Word(328,4);
                }
                else
                {
                    Word(4,-(localSize/2));if(outputGeometry)Buffer.BlockCopy(raw,192,raw,288,20);
                    if(character<256&&((catalogPitch&1)==0||special))AdjustAscii();Word(328,5);
                }
                void AdjustAscii()
                {
                    var height=Ratio(localSize,I(60),-localSize);Select(Font(false,height,0));Metrics(212);Geometry(character,268);Word(4,-I(232));
                    if((callerReferenceBox>>1)<(uint)I(268))Word(4,Ratio(Multiply(unchecked((uint)I(116)),0.5f),unchecked((uint)I(268)),-I(232)));
                    Retire();
                }
                byte[] CopyRaw(){var lf=new byte[60];Buffer.BlockCopy(raw,0,lf,0,60);return lf;}
            }
            calls++;Word(332,facts!=null?chosen==null?1:0:GetCurrentObject(dc,6)==stock?1:0);
        }
        finally
        {
            if(facts!=null)calls+=3;
            else
            {
            if(dc!=IntPtr.Zero&&stock!=IntPtr.Zero){calls++;SelectObject(dc,stock);}
            if(current!=IntPtr.Zero){calls++;DeleteObject(current);}
            if(dc!=IntPtr.Zero){calls++;DeleteDC(dc);}
            calls++;if(SetThreadDpiAwarenessContext(dpi)==IntPtr.Zero)throw new InvalidOperationException("Native aspect caller DPI restore failed.");
            }
        }
        return new Sys4PreparedNativeFontAspect(raw,calls);
    }
    private static void Put(byte[] bytes,int at,int value){var v=unchecked((uint)value);for(var b=0;b<4;b++)bytes[at+b]=(byte)(v>>(8*b));}
    [StructLayout(LayoutKind.Sequential)] private struct Matrix {public int M11,M12,M21,M22;}
    [DllImport("user32.dll",ExactSpelling=true)] private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
    [DllImport("gdi32.dll",ExactSpelling=true,CharSet=CharSet.Ansi)] private static extern IntPtr CreateICA(string driver,IntPtr device,IntPtr output,IntPtr initData);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr CreateFontIndirectA(byte[] raw);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr GetCurrentObject(IntPtr dc,uint type);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern IntPtr SelectObject(IntPtr dc,IntPtr font);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool DeleteObject(IntPtr font);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern bool GetTextMetricsA(IntPtr dc,[Out] byte[] bytes);
    [DllImport("gdi32.dll",ExactSpelling=true)] private static extern uint GetGlyphOutlineA(IntPtr dc,uint character,uint format,[Out] byte[] gm,uint size,IntPtr data,ref Matrix matrix);
}
}
