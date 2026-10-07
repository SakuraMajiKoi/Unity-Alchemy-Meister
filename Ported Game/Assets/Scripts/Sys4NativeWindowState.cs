#nullable enable
using System;
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{
internal enum Sys4NativeWindowPrecision { Single24,Double53 }
// Numeric ownership of00476820 only. Sizes/settings come from the owning host;
// this class never queries desktop geometry, registry or installed preferences.
internal sealed class Sys4NativeWindowState
{
    //44C/450,470/474,478,47C/480,484,488,48C,490/494,498/49C,
    //4E0/4E4 followed by the sixteen raw4A0 matrix words.
    private readonly uint[] words;
    private readonly Sys4NativeWindowPrecision precision;
    internal Sys4NativeWindowState(uint[] retainedWords,Sys4NativeWindowPrecision precision=Sys4NativeWindowPrecision.Single24)
    {
        if(retainedWords==null||retainedWords.Length!=32)
            throw new ArgumentException("Native window requires all32 retained numeric words.");
        if(precision!=Sys4NativeWindowPrecision.Single24&&precision!=Sys4NativeWindowPrecision.Double53)
            throw new NotSupportedException("Native window requires a proved24-bit or53-bit arithmetic owner.");
        this.precision=precision;words=(uint[])retainedWords.Clone();
    }
    internal uint Word(int index)=>words[index];
    internal void SetInitializedScreenMode(int value)
    {
        if(value!=0&&value!=1)throw new ArgumentException("Initialized ScreenMode must be canonical.");
        words[8]=unchecked((uint)value);
    }
    private int I(int index)=>unchecked((int)words[index]);
    private static uint Raw(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
    private void Integer(int index,int value)=>words[index]=unchecked((uint)value);
    internal Sys4NativeWindowGeometry Snapshot()=>new Sys4NativeWindowGeometry(I(8),I(9),I(10),I(11),
        BitConverter.Int32BitsToSingle(I(14)),BitConverter.Int32BitsToSingle(I(15)));
    private static void Size(int value)
    {
        // FILD is exact. Restrict the proved arithmetic domain to integers that
        // also survive the later native stored-single conversions exactly.
        if(value<=0||value>16777216)
            throw new NotSupportedException("Native virtual window size outside proved positive exact-single domain.");
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float Single(double value)=>BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits((float)value));
    private static float Ratio(int numerator,int denominator)
        =>Sys4NativeQueueProgress.Divide24(numerator,denominator);
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static double Product53(double a,double b)=>BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(a*b));
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static double Divide53(double a,double b)=>BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(a/b));
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static double Subtract53(double a,double b)=>BitConverter.Int64BitsToDouble(BitConverter.DoubleToInt64Bits(a-b));
    private static int Truncate(double value)
    {
        if(double.IsNaN(value)||double.IsInfinity(value)||value<int.MinValue||value>=2147483648d)
            throw new NotSupportedException("Native window ftol result outside proved signed integer domain.");
        return (int)value;
    }
    private int Center(int physical,int logical,float factor)
    {
        if(precision==Sys4NativeWindowPrecision.Double53)
            return Truncate(Product53(Subtract53(physical,Product53(logical,factor)),.5d));
        // Native FMUL -> FSUB -> FMUL(double0.5), each arithmetic rounds24.
        var scaled=Single((double)logical*factor);
        var difference=Single((double)physical-scaled);
        return Truncate(Single((double)difference*.5d));
    }
    private void Matrix(float x,float y)
    {
        for(var n=0;n<16;n++)words[16+n]=n%5==0?0x3f800000u:0u;
        words[16]=Raw(x);words[21]=Raw(y);
    }
    internal void Update(int requestedWidth,int requestedHeight)
    {
        if(I(4)==0)
        {
            // Signed wrapped subtraction and truncation; supplied dimensions,
            // requested fields and retained matrix are not touched on this path.
            var ox=unchecked(I(2)-I(0))/2;var oy=unchecked(I(3)-I(1))/2;
            words[14]=words[15]=0x3f800000u;
            Integer(10,ox);Integer(11,oy);
            Integer(12,unchecked(I(2)-2*ox));Integer(13,unchecked(I(3)-2*oy));
            return;
        }
        var mode=I(9);
        if(mode<0||mode>2)
        {
            // Native unknown mode still resets4A0 and retains requested sizes.
            Matrix(1,1);Integer(5,requestedWidth);Integer(6,requestedHeight);return;
        }
        var lw=I(0);var lh=I(1);
        Size(lw);Size(lh);Size(requestedWidth);Size(requestedHeight);
        var pw=requestedWidth;var ph=requestedHeight;
        if(mode!=2)
        {
            pw=lw;ph=lh;
            if(I(7)==0)
            {
                var ratio=Ratio(requestedHeight,requestedWidth);
                ph=Truncate(precision==Sys4NativeWindowPrecision.Double53?Product53(lw,ratio):Single((double)lw*ratio));
                if(ph<lh)
                {
                    ph=lh;
                    pw=Truncate(precision==Sys4NativeWindowPrecision.Double53
                        ?Product53(Divide53(1,ratio),lh):Single((double)Sys4NativeWindowPivot.DivideInteger24(1,ratio)*lh));
                }
            }
            Size(pw);Size(ph);
        }
        var sx=Ratio(pw,lw);var sy=Ratio(ph,lh);
        var mx=1f;var my=1f;var ox2=0;var oy2=0;
        if(mode==1){mx=Ratio(requestedWidth,lw);my=Ratio(requestedHeight,lh);}
        else if(mode==2){mx=sx;my=sy;}
        if(I(7)==0)
        {
            // FCOM tests equality with the same branch as sy<=sx.
            if(sy>sx)
            {
                oy2=Center(ph,lh,sx);sy=sx;
                if(mode==1||mode==2)my=mx;
            }
            else
            {
                ox2=Center(pw,lw,sy);sx=sy;
                if(mode==1||mode==2)mx=my;
            }
        }
        // Commit only after all scoped arithmetic succeeds. Native device/size
        // validation is a separate host gate; no guessed invalid-size behavior.
        Matrix(mx,my);Integer(5,requestedWidth);Integer(6,requestedHeight);
        Integer(2,pw);Integer(3,ph);Integer(10,ox2);Integer(11,oy2);
        Integer(12,unchecked(pw-2*ox2));Integer(13,unchecked(ph-2*oy2));
        words[14]=Raw(sx);words[15]=Raw(sy);
    }
}
}
