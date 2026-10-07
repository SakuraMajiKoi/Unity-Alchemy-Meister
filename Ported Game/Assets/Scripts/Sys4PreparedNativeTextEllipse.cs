using System;
using System.Collections.Generic;
using System.Numerics;
namespace Kamidori.Scripting
{
//460A8C/45DEC0 under explicit single/nearest policy. Prepared outside active drawing.
internal sealed class Sys4PreparedNativeTextEllipse
{
    internal readonly struct Offset
    {
        internal readonly float Angle,Argument;
        internal readonly double Sine,Cosine;
        internal readonly int X,Y;
        internal Offset(float angle,float argument,double sine,double cosine,int x,int y)
        {Angle=angle;Argument=argument;Sine=sine;Cosine=cosine;X=x;Y=y;}
    }
    private readonly Offset[] offsets;
    internal readonly int RadiusX,RadiusY;
    internal readonly float Sum,Root,Denominator,Step;
    internal int Count=>offsets.Length;
    internal Offset Get(int index)=>offsets[index];
    private Sys4PreparedNativeTextEllipse(int x,int y,float sum,float root,float denominator,float step,Offset[] values)
    {RadiusX=x;RadiusY=y;Sum=sum;Root=root;Denominator=denominator;Step=step;offsets=values;}

    internal static Sys4PreparedNativeTextEllipse Prepare(int radiusX,int radiusY,Sys4NativeWindowPrecision precision)
    {
        if(precision!=Sys4NativeWindowPrecision.Single24||Math.Abs((long)radiusX)>4096||Math.Abs((long)radiusY)>4096||radiusX+radiusY<0)
            throw new NotSupportedException("Native ellipse requires recovered finite radii/single24 policy.");
        var sum=(float)(radiusX+radiusY);var root=(float)Math.Sqrt(sum);var denominator=(float)((double)root*8.0);
        var step=denominator==0?float.PositiveInfinity:RoundRatio(360,BigInteger.One,FloatDenominator(denominator),FloatExponent(denominator));
        var values=new List<Offset>();var angle=0f;
        do
        {
            var product=(float)((double)angle*180.0);
            var argument=product==0?0:RoundRatio(FloatMantissa(product),BigInteger.One,new BigInteger(0x1921fb54442d18UL),-51-FloatExponent(product));
            var sine=Sys4NativeTextTrig.Sine(argument);var cosine=Sys4NativeTextTrig.Cosine(argument);
            values.Add(new Offset(angle,argument,sine,cosine,HalfAway(Multiply24(sine,radiusX)),HalfAway(Multiply24(cosine,radiusY))));
            if(values.Count>4096)throw new NotSupportedException("Native ellipse preparation bound exceeded.");
            angle=(float)((double)angle+step);
        }while(angle<360f);
        return new Sys4PreparedNativeTextEllipse(radiusX,radiusY,sum,root,denominator,step,values.ToArray());
    }
    private static int HalfAway(float value)=>(int)(value>0?(float)((double)value+0.5):value<0?(float)((double)value-0.5):value);
    private static uint FloatMantissa(float value)=>(unchecked((uint)BitConverter.SingleToInt32Bits(value))&0x7fffff)|0x800000;
    private static BigInteger FloatDenominator(float value)=>new BigInteger(FloatMantissa(value));
    private static int FloatExponent(float value)=>(int)((unchecked((uint)BitConverter.SingleToInt32Bits(value))>>23)&255)-150;
    private static float Multiply24(double value,int factor)
    {
        if(value==0||factor==0)return 0;
        var bits=unchecked((ulong)BitConverter.DoubleToInt64Bits(value));var negative=((bits>>63)!=0)^(factor<0);
        var mantissa=(bits&0xfffffffffffffUL)|0x10000000000000UL;
        var exponent=(int)((bits>>52)&2047)-1075;
        var result=RoundRatio(new BigInteger(mantissa)*Math.Abs(factor),BigInteger.One,BigInteger.One,-exponent);
        return negative?-result:result;
    }
    // Exact rational→nearest-even binary32 prevents binary64 double rounding of native F(D)IV/FIMUL.
    // Inputs encode numerator * multiplier / denominator / 2^denominatorExponent.
    private static float RoundRatio(BigInteger numerator,BigInteger multiplier,BigInteger denominator,int denominatorExponent)
    {
        numerator*=multiplier;if(numerator.IsZero)return 0;
        if(denominatorExponent<0)numerator<<=-denominatorExponent;else denominator<<=denominatorExponent;
        var exponent=0;
        if(numerator>=denominator){while(numerator>=(denominator<<(exponent+1)))exponent++;}
        else{while((numerator<<-exponent)<denominator)exponent--;}
        var shift=23-exponent;
        if(shift>=0)numerator<<=shift;else denominator<<=-shift;
        var quotient=BigInteger.DivRem(numerator,denominator,out var remainder);
        if(remainder*2>denominator||(remainder*2==denominator&&!quotient.IsEven))quotient++;
        if(quotient==0x1000000){quotient>>=1;exponent++;}
        if(exponent<-126||exponent>127)throw new NotSupportedException("Native ellipse exceptional float domain requires recovery.");
        return BitConverter.Int32BitsToSingle(unchecked((int)(((uint)(exponent+127)<<23)|((uint)quotient&0x7fffff))));
    }
}
}
