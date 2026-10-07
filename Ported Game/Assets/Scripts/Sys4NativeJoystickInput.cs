#nullable enable
using System;

namespace Kamidori.Scripting
{
// One native device slot, with separate static-family level/edge snapshots.
// Platform calls and device initialization are supplied by the session owner.
internal sealed class Sys4NativeJoystickInput
{
    internal readonly struct Position
    {
        internal readonly uint X,Y,Buttons;
        internal Position(uint x,uint y,uint buttons){X=x;Y=y;Buttons=buttons;}
    }
    private readonly Func<uint> time;
    private readonly Func<Position,Position> readPosition;
    private readonly int hardwareButtons;
    private readonly int[] bindings;
    private readonly Func<int,int>? liveBinding;
    private readonly uint xLow,xHigh,yLow,yHigh;
    private Position heldPosition,edgePosition;
    private uint heldTime,edgeTime,latch;
    internal uint Latch=>latch;
    internal int HeldRefreshCount {get;private set;}
    internal int EdgeRefreshCount {get;private set;}

    internal Sys4NativeJoystickInput(int hardwareButtons,int[] bindings,
        uint xLow,uint xHigh,uint yLow,uint yHigh,Func<uint> time,
        Func<Position,Position> readPosition,Func<int,int>? liveBinding=null)
    {
        if(bindings==null||bindings.Length>32)throw new ArgumentOutOfRangeException(nameof(bindings));
        this.hardwareButtons=hardwareButtons;this.bindings=(int[])bindings.Clone();
        this.xLow=xLow;this.xHigh=xHigh;this.yLow=yLow;this.yHigh=yHigh;
        this.time=time??throw new ArgumentNullException(nameof(time));
        this.readPosition=readPosition??throw new ArgumentNullException(nameof(readPosition));
        this.liveBinding=liveBinding;
        // Native globals are zero-initialized; initialization's JOYINFOEX is
        // separate and does not seed these two later polling caches.
    }
    internal static uint CalibrationMidpoint(uint bound,uint initialPosition)=>
        unchecked((uint)(unchecked((int)(bound+initialPosition))/2));
    internal uint ReadHeldActionMask()
    {
        if(hardwareButtons<=0)return 0;
        var now=time();
        if(unchecked(now-heldTime)>20)
        {heldPosition=readPosition(heldPosition);heldTime=now;HeldRefreshCount++;}
        var mask=Directions(heldPosition);
        for(var index=0;index<bindings.Length;index++)
            if((heldPosition.Buttons&(1u<<((liveBinding?.Invoke(index)??bindings[index])&31)))!=0)mask|=1u<<((index+4)&31);
        return mask;
    }
    internal uint ReadEdgeActionMask()
    {
        if(hardwareButtons<=0)return 0;
        var now=time();
        if(unchecked(now-edgeTime)>20)
        {edgePosition=readPosition(edgePosition);edgeTime=now;EdgeRefreshCount++;}
        var directions=Directions(edgePosition);var mask=0u;
        if((directions&10)==0)latch&=~10u;
        else mask|=LatchDirection(directions&10);
        if((directions&5)==0)latch&=~5u;
        else mask|=LatchDirection(directions&5);
        for(var index=0;index<bindings.Length;index++)
        {
            var action=1u<<((index+4)&31);
            if((edgePosition.Buttons&(1u<<((liveBinding?.Invoke(index)??bindings[index])&31)))==0)latch&=~action;
            else {if((latch&action)==0)mask|=action;latch|=action;}
        }
        return mask;
    }
    private uint LatchDirection(uint direction)
    {var result=direction&~latch;latch|=direction;return result;}
    private uint Directions(Position position)
    {
        var result=position.X<xLow?8u:position.X>xHigh?2u:0;
        result|=position.Y<yLow?1u:position.Y>yHigh?4u:0;
        return result;
    }
}
}
