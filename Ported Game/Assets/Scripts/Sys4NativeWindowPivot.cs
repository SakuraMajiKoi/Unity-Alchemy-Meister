#nullable enable
using System;
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{
// Captured numeric window state only. No invented window/default/OS producer.
internal readonly struct Sys4NativeWindowGeometry
{
    internal readonly int Flag488,Mode48C,Offset490,Offset494;
    internal readonly float Factor4E0,Factor4E4;
    internal Sys4NativeWindowGeometry(int flag,int mode,int x,int y,float sx,float sy)
    {Flag488=flag;Mode48C=mode;Offset490=x;Offset494=y;Factor4E0=sx;Factor4E4=sy;}
}
internal static class Sys4NativeWindowPivot
{
    private static uint Bits(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
    private static float Float(uint bits)=>BitConverter.Int32BitsToSingle(unchecked((int)bits));
    private static void Require(float value)
    {
        var bits=Bits(value)&0x7fffffff;
        if(bits>=0x7f800000||bits!=0&&bits<0x800000)
            throw new NotSupportedException("Native window pivot nonfinite/subnormal domain requires separate recovery.");
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float Single(double value){var result=Float(Bits((float)value));Require(result);return result;}
    private static int Top(ulong value){var top=0;while((value>>1)!=0){value>>=1;top++;}return top;}
    private static ulong Jam(ulong value,int distance)
    {if(distance<=0)return value;if(distance>=64)return value==0?0u:1u;return (value>>distance)|((value<<(64-distance))!=0?1u:0u);}
    // Exact FIADD/FILD+FADD integer operand: FILD itself retains all integer bits.
    internal static float AddInteger24(float value,int integer)
    {
        Require(value);if(integer==0)return value==0?0f:value;
        if(value==0)return Single(integer);
        var bits=Bits(value);var floatSign=(bits&0x80000000)!=0;var integerSign=integer<0;
        ulong a=(bits&0x7fffff)|0x800000u,b=integerSign?(ulong)-(long)integer:(ulong)integer;
        var ae=(int)((bits>>23)&255)-127;var bt=Top(b);var be=bt;
        a<<=37;b<<=60-bt;
        var exponent=Math.Max(ae,be);a=Jam(a,exponent-ae);b=Jam(b,exponent-be);
        bool negative;ulong magnitude;
        if(floatSign==integerSign){magnitude=a+b;negative=floatSign;}
        else if(a>=b){magnitude=a-b;negative=floatSign;}else{magnitude=b-a;negative=integerSign;}
        if(magnitude==0)return 0f;
        var top=Top(magnitude);var shift=top-23;
        var quotient=magnitude>>shift;var remainder=magnitude&((1ul<<shift)-1);
        var half=1ul<<(shift-1);
        if(remainder>half||remainder==half&&(quotient&1)!=0)quotient++;
        var resultExponent=exponent+top-60;
        if(quotient==0x1000000){quotient>>=1;resultExponent++;}
        if(resultExponent<-126||resultExponent>127)throw new NotSupportedException("Native window pivot result outside normal domain.");
        return Float((negative?0x80000000u:0u)|((uint)(resultExponent+127)<<23)|((uint)quotient&0x7fffff));
    }
    // FDIV rounds exact signed FILD integer / stored float directly, never via double quotient.
    internal static float DivideInteger24(int numerator,float denominator)
    {
        Require(denominator);if(denominator==0)throw new NotSupportedException("Native window pivot zero factor requires separate recovery.");
        var bits=Bits(denominator);var sign=(bits&0x80000000)^(numerator<0?0x80000000u:0u);
        if(numerator==0)return Float(sign);
        ulong n=numerator<0?(ulong)-(long)numerator:(ulong)numerator,d=(bits&0x7fffff)|0x800000u;
        var exponent=Top(n)-Top(d);
        if(exponent>=0){if(n<(d<<exponent))exponent--;}
        else if((n<<-exponent)<d)exponent--;
        var scaled=n<<(23-exponent);var quotient=scaled/d;var remainder=scaled%d;
        if(remainder*2>d||remainder*2==d&&(quotient&1)!=0)quotient++;
        if(quotient==0x1000000){quotient>>=1;exponent++;}
        var encoded=exponent+277-(int)((bits>>23)&255);
        if(encoded<1||encoded>254)throw new NotSupportedException("Native window pivot quotient outside normal domain.");
        return Float(sign|((uint)encoded<<23)|((uint)quotient&0x7fffff));
    }
    //A400 obtains offsets before selected-target branching; selected38 only
    //adds them in mode1. Ordinary79170 has a different bypass/mode2 contract.
    internal static Sys4NativeAdjustedPivot AdjustAmbient(float x,float y,float z,int sourceId,int outerComposite,
        int selectedTarget,Sys4NativeWindowGeometry window)
    {
        if(outerComposite!=0||selectedTarget>=0&&(window.Mode48C!=1||selectedTarget!=38))
            return new Sys4NativeAdjustedPivot(x,y,z);
        return Adjust(x,y,z,sourceId,0,-1,window);
    }
    internal static Sys4NativeAdjustedPivot Adjust(float x,float y,float z,int kind,int outerComposite,int selectedTarget,
        Sys4NativeWindowGeometry window)
    {
        //791C9: bypass before querying/validating irrelevant window factors.
        if(outerComposite!=0||selectedTarget>=0&&selectedTarget!=38)return new Sys4NativeAdjustedPivot(x,y,z);
        Require(x);Require(y);Require(z);
        var ox=window.Flag488!=0?0:window.Offset490;var oy=window.Flag488!=0?0:window.Offset494;
        if(window.Mode48C==2)
        {
            var sx=window.Flag488!=0?1f:window.Factor4E0;var sy=window.Flag488!=0?1f:window.Factor4E4;
            Require(sx);Require(sy);
            if(kind>=20&&kind<30){x=AddInteger24(Single((double)x*sx),ox);y=AddInteger24(Single((double)y*sy),oy);}
            else{x=Single((double)DivideInteger24(ox,sx)+x);y=Single((double)DivideInteger24(oy,sy)+y);}
        }
        else{x=AddInteger24(x,ox);y=AddInteger24(y,oy);}
        return new Sys4NativeAdjustedPivot(x,y,z);
    }
}
}
