#nullable enable
using System;
using System.Runtime.CompilerServices;

namespace Kamidori.Scripting
{
// Opcode 0x24F: a wipe between two record ranges through strips of the two scratch targets 36 and 37.
// Native evidence (age.exe 977923a7): handler 00422ED0 reads its ten integers from operand 10 to 1 and calls the
// producer 00486800 (Audit1/fresh-export/opcode-24F.txt); the manager branch is 004872A1..004890E2 with the mode
// table 00489BE4 (numeric export ToolingIsolation/Attempts/a816701066e14bda898d64707f45ab0b).
// Operands: 1 command key and also the record whose place the wipe has, 2 destination surface, 3/4 first range
// (shown before), 5/6 second range (shown after), 7 mode 0..11, 8 strip thickness, 9 delay, 10 duration.
internal static class Sys4NativeQueueType2
{
    internal const int Operands=10,Modes=12;
    internal sealed class Payload
    {
        internal readonly int Mode34,Thickness38,Record3C;
        internal Payload(int mode,int thickness,int record){Mode34=mode;Thickness38=thickness;Record3C=record;}
    }
    // Rectangle 48731B..4873xx: position +24/+28 of the live record, truncated by 557C30, and the size of its
    // source rectangle +8..+14. The window offsets of 477310 are zero in the only owned window form (flag 488 set).
    internal readonly struct Place
    {
        internal readonly int Left,Top,Width,Height;internal int Right=>unchecked(Left+Width);internal int Bottom=>unchecked(Top+Height);
        internal Place(int left,int top,int width,int height){Left=left;Top=top;Width=width;Height=height;}
    }
    internal static Place ReadPlace(Func<int,uint> word)
    {
        int I(int at)=>unchecked((int)word(at));int F(int at)=>Truncate(BitConverter.Int32BitsToSingle(I(at)));
        return new Place(F(0x24),F(0x28),unchecked(I(0x10)-I(0x8)),unchecked(I(0x14)-I(0xC)));
    }
    // One part of scratch target 36 or 37, drawn at the same place of the destination.
    internal interface IStrips{void Draw(int source,int left,int top,int right,int bottom);}

    // 486800 checks. Both refusals call the error report 4034E0, whose effect is not recovered: no default.
    internal static void Validate(int[] n)
    {
        if(n==null||n.Length!=Operands)throw new ArgumentException("0x24F requires ten operands.");
        if(n[7]<1)throw new NotSupportedException("Native 00486800 reports strip thickness "+n[7]+" as an error; its report 004034E0 is not modelled.");
        if(n[6]<0||n[6]>=Modes)throw new NotSupportedException("Native 00486800 reports wipe mode "+n[6]+" as an error; its report 004034E0 is not modelled.");
    }

    // The twelve branches at 48779A, 48798C, 487B69, 487D1A, 487EFA, 48813B, 488363, 48859F, 4887DA, 488A15,
    // 488C55 and 488E95, in native draw order. Even modes run right or down, odd modes left or up; 0..3 are one
    // edge that moves by whole strips, 4..7 open every strip at once, 8..11 open them one after the other.
    internal static void Draw(int mode,int thickness,int start,int delay,int duration,uint clock,Place p,IStrips strips)
    {
        if((uint)mode>=Modes||thickness<1)throw new ArgumentOutOfRangeException(nameof(mode));
        if(p.Width<0||p.Height<0)throw new NotSupportedException("Native type2 record rectangle with a negative size is not modelled.");
        int left=p.Left,top=p.Top,right=p.Right,bottom=p.Bottom,th=thickness;bool horizontal=(mode&2)==0;
        int size=horizontal?p.Width:p.Height,whole=size/th,rest=size%th;
        void Part(int source,int from,int to){if(horizontal)strips.Draw(source,from,top,to,bottom);else strips.Draw(source,left,from,right,to);}
        int begin=horizontal?left:top,end=horizontal?right:bottom;
        if(mode<4)
        {
            float step=StepLength(duration,whole+2);
            if((mode&1)==0)
            {
                int edge=unchecked(begin+th*Steps(clock,start,delay,step,false));
                Part(36,edge,end);Part(37,begin,edge);
            }
            else
            {
                int edge=unchecked(end-th*Steps(clock,start,delay,step,true));
                Part(36,begin,edge);Part(37,edge,end);
            }
            return;
        }
        int count=whole+1;
        if(mode<8)
        {
            int n=Steps(clock,start,delay,StepLength(duration,th+1),false);
            if((mode&1)==0)
                for(int i=0,at=unchecked(begin-(th-rest));i<count;i++,at=unchecked(at+th))
                {int edge=unchecked(at+n);Part(36,edge,at+th);Part(37,at,Math.Min(edge,at+th));}
            else
                for(int i=0,at=unchecked(end-rest);i<count;i++,at=unchecked(at-th))
                {int edge=unchecked(at+th-n);Part(36,at,edge);Part(37,Math.Max(edge,at),at+th);}
            return;
        }
        float each=StepLength(duration,th+count);
        if((mode&1)==0)
            for(int i=0,at=unchecked(begin-(th-rest));i<count;i++,at=unchecked(at+th))
            {int edge=unchecked(at+Steps(clock,start,delay,each,false)-i);Part(36,edge,at+th);Part(37,at,Math.Min(edge,at+th));}
        else
            for(int i=0,at=unchecked(end-rest);i<count;i++,at=unchecked(at-th))
            {int edge=unchecked(at+th-(Steps(clock,start,delay,each,false)-i));Part(36,at,edge);Part(37,Math.Max(edge,at),at+th);}
    }
    // FILD duration, FIDIV strips, FSTP single.
    private static float StepLength(int duration,int strips)
    {
        if(Math.Abs((long)duration)>1<<24||strips<=0||strips>1<<24)throw new NotSupportedException("Type2 duration outside the proved 24-bit domain.");
        return Sys4NativeQueueProgress.Divide24(duration,strips);
    }
    // FILD clock (plus 2^32 for a negative word), minus the sum of delay and start, divided by the strip time;
    // modes 1 and 3 add the double 1.0 of 574688; 557C30 truncates.
    private static int Steps(uint clock,int start,int delay,float step,bool plusOne)
    {
        int signed=unchecked((int)clock);double now=signed;if(signed<0)now=Single(now+4294967296.0);
        float quotient=Single((double)Single(now-Single((double)delay+start))/step);
        return Truncate(plusOne?Single((double)quotient+1.0):quotient);
    }
    // 557C30 truncates ordinary finite signed32 values on either of its paths; nothing else is proved.
    private static int Truncate(float value)
    {
        if(float.IsNaN(value)||(double)value<=int.MinValue||(double)value>=int.MaxValue)throw new NotSupportedException("Type2 conversion outside the finite signed32 domain.");
        return (int)value;
    }
    // D3D first-run single-precision profile, as for the other queue types.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static float Single(double value)=>BitConverter.Int32BitsToSingle(BitConverter.SingleToInt32Bits((float)value));
}
}
