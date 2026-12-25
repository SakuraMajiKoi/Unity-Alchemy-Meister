#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{
// Native graphics queue type3 commands (manager M=VM+4A884, tree M+418), from the research workstream's notes
// QueueWorkerConsumerR2/Shader203QueueR5 (codex-response-09296c1b, -a5446bbd): producers 00486B90 (0x251, mode1)
// and 004869E0 (0x250, mode0); consumer type3 branch at 004890E7. Only the reviewed payload words are modelled:
// +0 type, +4 lazy start, +8 delay, +C duration, +10 target N2, +14 range start N3, +1C count N4, +34 mode,
// +40..+4C start vector and +50..+5C end vector (components 0 Length, 1 CenterX, 2 CenterY, 3 Angle).
// Drawing (ZoomBlur/SlideBlur or the 00481200 fallback) and queue retirement are separate owners.
internal sealed class Sys4NativeQueueType3
{
    internal sealed class Command
    {
        internal readonly int Key;
        internal int Start4, Delay8, DurationC, Target10, RangeStart14, Count1C, Mode34;
        internal readonly int[] Start40 = new int[4], End50 = new int[4];
        internal Command(int key) => Key = key;
    }
    internal readonly struct Sample
    {
        internal readonly int Length, CenterX, CenterY, Angle; internal readonly bool Complete;
        internal Sample(int[] v, bool complete) { Length = v[0]; CenterX = v[1]; CenterY = v[2]; Angle = v[3]; Complete = complete; }
    }
    // 00557C30 conversion of an x87 value to int32. Its general rounding/precision/range contract is unrecovered
    // (claude-request-c06bce5d), so the default seam accepts only exactly representable integral inputs.
    internal delegate int Convert557C30(long numerator, long denominator);
    private readonly SortedDictionary<int, Command> commands = new SortedDictionary<int, Command>();
    private readonly Convert557C30 convert;
    internal Sys4NativeQueueType3(Convert557C30? conversion = null) => convert = conversion ?? ExactOnly;
    internal IReadOnlyCollection<Command> Commands => commands.Values;
    internal bool TryGet(int key, out Command command) => commands.TryGetValue(key, out command!);

    // 486B90 (0x251 operands N1..N12): ensure absent key only; existing nodes are edited in place (unlisted words kept).
    internal Command Produce251(int[] n)
    {
        if (n == null || n.Length != 12) throw new ArgumentException("0x251 requires twelve operands.");
        var c = Ensure(n[0]);
        Write251(c,n);
        return c;
    }
    internal static void Write251(Command c,int[] n)
    {
        if(n==null||n.Length!=12||c.Key!=n[0])throw new ArgumentException("251 payload/key mismatch.");
        c.Start4 = 0; c.Delay8 = n[10]; c.DurationC = n[11]; c.Target10 = n[1]; c.RangeStart14 = n[2]; c.Count1C = n[3]; c.Mode34 = 1;
        c.Start40[0] = n[4]; c.Start40[1] = n[5]; c.Start40[2] = n[6]; c.Start40[3] = 0;
        c.End50[0] = n[7]; c.End50[1] = n[8]; c.End50[2] = n[9]; c.End50[3] = 0;
    }
    // 4869E0 (0x250 operands N1..N10): mode0; +44/+48/+54/+58 written zero.
    internal Command Produce250(int[] n)
    {
        if (n == null || n.Length != 10) throw new ArgumentException("0x250 requires ten operands.");
        var c = Ensure(n[0]);
        Write250(c, n);
        return c;
    }
    internal static void Write250(Command c, int[] n)
    {
        if (n == null || n.Length != 10 || c.Key != n[0]) throw new ArgumentException("250 payload/key mismatch.");
        c.Start4 = 0; c.Delay8 = n[8]; c.DurationC = n[9]; c.Target10 = n[1]; c.RangeStart14 = n[2]; c.Count1C = n[3]; c.Mode34 = 0;
        c.Start40[0] = n[4]; c.Start40[1] = 0; c.Start40[2] = 0; c.Start40[3] = n[5];
        c.End50[0] = n[6]; c.End50[1] = 0; c.End50[2] = 0; c.End50[3] = n[7];
    }
    private Command Ensure(int key)
    {
        if (!commands.TryGetValue(key, out var c)) { c = new Command(key); commands.Add(key, c); }
        return c;
    }
    // 004890E7 type3 timing: lazy start from the manager clock B56C when zero; signed32 end = wrap(start+delay+duration);
    // complete (signed now >= signed end, or force B578==1) selects the exact end words and clears duration; otherwise the
    // signed wrapped elapsed ratio interpolates components in native order 3,0,1,2 through 557C30 and the caller sets B57C.
    internal Sample Tick(Command c, uint clockB56C, bool forceB578)
    {
        if (c.Start4 == 0) c.Start4 = unchecked((int)clockB56C);
        var now = unchecked((int)clockB56C);
        var end = unchecked(c.Start4 + c.Delay8 + c.DurationC);
        if (now >= end || forceB578) { c.DurationC = 0; return new Sample((int[])c.End50.Clone(), true); }
        if (c.DurationC == 0) throw new NotSupportedException("Native type3 zero duration division remains unrecovered.");
        // FILD elapsed; FIDIV duration (x87 ratio retained);per component FILD delta,FMUL,FIADD start,557C30. Each intermediate must be
        // exactly representable (dyadic,|numerator|<2^24) because the native precision/rounding control is not established.
        var ratio = Exact(unchecked(now - c.Delay8 - c.Start4), c.DurationC);
        var v = new int[4];
        foreach (var i in Order)
        {
            long delta = unchecked(c.End50[i] - c.Start40[i]);
            var product = Exact(ratio.Num * delta, ratio.Den);
            var sum = Exact(product.Num + (long)c.Start40[i] * product.Den, product.Den);
            v[i] = convert(sum.Num, sum.Den);
        }
        return new Sample(v, false);
    }
    internal static readonly int[] Order = { 3, 0, 1, 2 };
    // Conditional first-run D3D PC24/nearest profile (476E80, no FPU_PRESERVE).
    // 557C30 truncates ordinary finite signed32 results on either recovered gate path.
    // Bound FILD inputs to24 bits: division rounding and the separately rounded FMUL/FIADD
    // can then be materialized through binary64 without losing a binary32 rounding decision.
    // This is not the generic PC53/64, exceptional or overflow conversion seam above.
    internal static Sample TickSingle24(Command c,uint clock,bool force)
    {
        if(c.Start4==0)c.Start4=unchecked((int)clock);
        var now=unchecked((int)clock);
        if(now>=unchecked(c.Start4+c.Delay8+c.DurationC)||force)
        {c.DurationC=0;return new Sample((int[])c.End50.Clone(),true);}
        var elapsed=unchecked(now-c.Delay8-c.Start4);
        void Bound(int n){if(Math.Abs((long)n)>(1L<<24))throw new NotSupportedException("Type3 PC24 input outside proved24-bit domain.");}
        Bound(elapsed);Bound(c.DurationC);
        if(c.DurationC==0)throw new NotSupportedException("Native type3 zero-duration division.");
        var ratio=Sys4NativeQueueProgress.Divide24((float)elapsed,c.DurationC);var result=new int[4];
        foreach(var i in Order)
        {
            var delta=unchecked(c.End50[i]-c.Start40[i]);Bound(delta);Bound(c.Start40[i]);
            var product=Single24((double)ratio*delta);
            var sum=Single24((double)product+c.Start40[i]);
            if(float.IsNaN(sum)||float.IsInfinity(sum)||(double)sum<int.MinValue||(double)sum>int.MaxValue)
                throw new NotSupportedException("Type3 PC24 conversion outside finite signed32 domain.");
            result[i]=(int)sum;
        }
        return new Sample(result,false);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float Single24(double value)=>BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits((float)value));
    // Exact-domain seam: the x87 ratio must be a dyadic value representable at PC24 and the result integral; otherwise the
    // native rounding is not established and the conversion fails closed.
    internal static int ExactOnly(long numerator, long denominator)
    {
        if (denominator == 0) throw new NotSupportedException("Native type3 zero duration division remains unrecovered.");
        if (denominator < 0) { numerator = -numerator; denominator = -denominator; }
        var g = Gcd(Math.Abs(numerator), denominator); if (g > 1) { numerator /= g; denominator /= g; }
        if (denominator != 1) throw new NotSupportedException("Native 557C30 conversion of a non-integral x87 value remains unrecovered.");
        if (numerator < int.MinValue || numerator > int.MaxValue) throw new NotSupportedException("Native 557C30 out-of-range conversion remains unrecovered.");
        return (int)numerator;
    }
    private readonly struct Fraction { internal readonly long Num, Den; internal Fraction(long n, long d) { Num = n; Den = d; } }
    private static Fraction Exact(long numerator, long denominator)
    {
        if (denominator < 0) { numerator = -numerator; denominator = -denominator; }
        var g = Gcd(Math.Abs(numerator), denominator); if (g > 1) { numerator /= g; denominator /= g; }
        if ((denominator & (denominator - 1)) != 0 || Math.Abs(numerator) >= (1L << 24))
            throw new NotSupportedException("Native type3 x87 intermediate outside the exactly representable domain (precision/rounding unrecovered).");
        return new Fraction(numerator, denominator);
    }
    private static long Gcd(long a, long b) { while (b != 0) { var t = a % b; a = b; b = t; } return a == 0 ? 1 : a; }
}
}
