#nullable enable
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
namespace Kamidori.Scripting
{
//Explicit native SSE scalar/bulk coordinate array. No original dispatch adoption.
internal static class Sys4NativeSpriteTransformMath
{
    [DllImport("sys4_sprite_math",CallingConvention=CallingConvention.Cdecl)]private static extern int Sys4SpriteMathAbi();
    [DllImport("sys4_sprite_math",CallingConvention=CallingConvention.Cdecl)]private static extern int Sys4SpriteReciprocalEstimate(float value,out float output);
    [ThreadStatic]private static float[]? matrixScratch;
    // 540: rcpss is a pure function of its input bits on this CPU, so the last hardware result is reused for the same input bits (sprite W repeats per quad);
    // every distinct input still comes from the native instruction.
    [ThreadStatic]private static bool reciprocalCached;[ThreadStatic]private static int reciprocalInput;[ThreadStatic]private static float reciprocalOutput;
    internal static long ReciprocalCalls,ReciprocalReused;
    private static float ReciprocalEstimate(float w)
    {
        var bits=BitConverter.SingleToInt32Bits(w);
        if(reciprocalCached&&bits==reciprocalInput){ReciprocalReused++;return reciprocalOutput;}
        var status=Sys4SpriteReciprocalEstimate(w,out var estimate);
        if(status!=0)throw new InvalidOperationException("Native sprite reciprocal hardware failed: "+status);
        ReciprocalCalls++;reciprocalCached=true;reciprocalInput=bits;reciprocalOutput=estimate;return estimate;
    }
    internal static void Prepare()
    {
        if(Sys4SpriteMathAbi()!=1)throw new InvalidOperationException("Native sprite math ABI mismatch.");
        if(Sys4SpriteReciprocalEstimate(1f,out var estimate)!=0||estimate==0)
            throw new InvalidOperationException("Native sprite reciprocal preparation failed.");
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float Single(double value)
    {
        var result=BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits((float)value));
        var bits=unchecked((uint)BitConverter.SingleToInt32Bits(result))&0x7fffffff;
        if(bits>=0x7f800000||bits!=0&&bits<0x800000)
            throw new NotSupportedException("Native sprite transform nonfinite/subnormal arithmetic requires separate recovery.");
        return result;
    }
    private static float Read(uint[] words,int at)=>Single(BitConverter.Int32BitsToSingle(unchecked((int)words[at])));
    private static uint Raw(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
    private static float Add(float a,float b)=>Single((double)a+b);
    private static float Multiply(float a,float b)=>Single((double)a*b);
    // 540: the matrix words are read (and domain-checked) once per call into m; Single is idempotent on its own output, so every product/sum is unchanged.
    private static float Sum(float[] m,float x,float y,float z,int column,bool bulk)
    {
        var first=Add(Multiply(x,m[column]),Multiply(y,m[4+column]));
        var third=Multiply(z,m[8+column]);var last=m[12+column];
        return bulk?Add(Add(first,third),last):Add(first,Add(third,last));
    }
    internal static void TransformCoordinates(uint[] matrix,uint[] vertices,int count,int bulkThreshold,
        uint[]? denominators=null,uint[]? estimates=null)
        =>TransformCoordinatesRange(matrix,vertices,0,count,bulkThreshold,denominators,estimates);
    internal static void TransformCoordinatesRange(uint[] matrix,uint[] vertices,int vertexWordOffset,int count,int bulkThreshold,
        uint[]? denominators=null,uint[]? estimates=null)
    {
        if(matrix==null||matrix.Length!=16||vertices==null||vertexWordOffset<0||vertexWordOffset%6!=0||vertexWordOffset>vertices.Length||count<0||count>(vertices.Length-vertexWordOffset)/6||
            bulkThreshold!=10&&bulkThreshold!=12||ReferenceEquals(matrix,vertices)||
            denominators!=null&&(denominators.Length<count||ReferenceEquals(denominators,vertices)||ReferenceEquals(denominators,matrix))||
            estimates!=null&&(estimates.Length<count||ReferenceEquals(estimates,vertices)||ReferenceEquals(estimates,matrix)||ReferenceEquals(estimates,denominators)))
            throw new ArgumentException("Native sprite array requires16 matrix words, stride24 vertices and explicit10/12 bulk threshold.");
        var bulkCount=count>bulkThreshold?count&~3:0;
        if(count==0)return;
        var m=matrixScratch??=new float[16];for(var k=0;k<16;k++)m[k]=Read(matrix,k);
        for(var n=0;n<count;n++)
        {
            var at=vertexWordOffset+6*n;
            var x=Read(vertices,at);var y=Read(vertices,at+1);var z=Read(vertices,at+2);var bulk=n<bulkCount;
            var w=Sum(m,x,y,z,3,bulk);
            if(w==0)throw new NotSupportedException("Native sprite zero W requires separate recovery.");
            var estimate=ReciprocalEstimate(w);
            var product=Multiply(Multiply(estimate,w),estimate);
            var reciprocal=Single((double)Add(estimate,estimate)-product);
            if(denominators!=null)denominators[n]=Raw(w);if(estimates!=null)estimates[n]=Raw(estimate);
            for(var column=0;column<3;column++)vertices[at+column]=Raw(Multiply(Sum(m,x,y,z,column,bulk),reciprocal));
        }
    }
}
}
