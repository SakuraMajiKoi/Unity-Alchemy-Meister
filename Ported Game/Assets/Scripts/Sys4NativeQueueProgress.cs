#nullable enable
using System;
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{
// Type0 arithmetic under explicit native D3D single/nearest policy.
// Full host/reset/effect ownership remains separate from this unbound helper.
internal static class Sys4NativeQueueProgress
{
    internal static bool Pending(Sys4NativeSurfaceTransitionQueue.Command command,uint clock,int force)
        =>unchecked((int)clock)<unchecked(command.Start4+command.Delay8+command.DurationC)&&force!=1;

    internal static float Progress24(Sys4NativeSurfaceTransitionQueue.Command command,uint clock,bool pending)
    {
        if(!pending)return 1f;
        var signedClock=unchecked((int)clock);
        if(signedClock<=unchecked(command.Start4+command.Delay8))return 0f;
        // FILD keeps exact signed integer until the next arithmetic operation.
        double converted=signedClock;
        if(signedClock<0)converted=Single(converted+4294967296.0);
        var startAndDelay=Single((double)command.Start4+command.Delay8);
        var numerator=Single(converted-startAndDelay);
        return Divide24(numerator,command.DurationC);
    }

    internal static uint FallbackArgb24(float progress)
    {
        var product=Single((double)progress*255.0);
        // Masked FISTP indefinite has low32 zero; finite INT64_MIN also yields0.
        if(float.IsNaN(product)||product>=9223372036854775808.0||product<=-9223372036854775808.0)
            return 0x00ffffffu;
        var integral=unchecked((long)(double)product); // truncation, never nearest/clamp
        return unchecked(((uint)integral<<24)|0x00ffffffu);
    }

    // Force actual single storage even on hosts retaining extended temporaries.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float Single(double value)
        =>BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits((float)value));

    // A binary64 quotient followed by a float cast can double-round. FIDIV
    // instead rounds exact stored numerator / exact signed integer directly.
    internal static float Divide24(float numerator,int denominator)
    {
        var bits=unchecked((uint)BitConverter.SingleToInt32Bits(numerator));
        var sign=(bits&0x80000000u)^(denominator<0?0x80000000u:0u);
        if((bits&0x7fffffffu)==0)return BitConverter.Int32BitsToSingle(unchecked((int)sign));
        if(denominator==0)return numerator/0f; // unreachable for actual pending branch
        ulong mantissa=(bits&0x7fffffu)|0x800000u;
        ulong divisor=denominator<0?(ulong)-(long)denominator:(ulong)denominator;
        var exponent=0;
        if(mantissa>=divisor){while(mantissa>=(divisor<<(exponent+1)))exponent++;}
        else{while((mantissa<<-exponent)<divisor)exponent--;}
        var scaled=mantissa<<(23-exponent);
        var quotient=scaled/divisor;var remainder=scaled%divisor;
        if(remainder*2>divisor||(remainder*2==divisor&&(quotient&1)!=0))quotient++;
        if(quotient==0x1000000){quotient>>=1;exponent++;}
        // Actual numerator/duration domain is normal and fits this encoding:
        // numerator comes from at most unsignedClock - (signedStart+signedDelay).
        var storedExponent=exponent+(int)((bits>>23)&255)-23;
        return BitConverter.Int32BitsToSingle(unchecked((int)(sign|((uint)storedExponent<<23)|((uint)quotient&0x7fffffu))));
    }
}
}
