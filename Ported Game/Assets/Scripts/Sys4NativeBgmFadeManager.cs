using System;

namespace Kamidori.Scripting
{
// Native200 periodic fade and4000 voice restoration branch. Actual clock and
// voice completion queries are supplied; no invented ticks or clip-ready proxy.
internal sealed class Sys4NativeBgmFadeManager
{
    private readonly Sys4NativeBgmFade fade;
    private readonly Sys4TransitionState flags;
    private readonly Sys4NativeDeadlineTimer timer=new Sys4NativeDeadlineTimer();
    internal uint Origin=>timer.Origin;
    internal int Duration=>timer.Duration;
    internal Sys4NativeBgmFadeManager(Sys4NativeBgmFade fade,Sys4TransitionState flags)
    {this.fade=fade??throw new ArgumentNullException(nameof(fade));this.flags=flags??throw new ArgumentNullException(nameof(flags));}
    internal void StartAuthored(int target,int rawDuration,Func<uint> clock)
    {
        if((flags.NativeControlFlags&0x08000000u)!=0)
        {fade.Start(target,rawDuration);fade.Advance(100);return;}
        flags.SetNativeControlFlag(0x200);
        timer.Start(clock(),rawDuration<1000?rawDuration/10:rawDuration/100);
        fade.Start(target,rawDuration<1000?10:1);
    }
    internal bool TryBeginVoiceRestoration(Func<bool> actualVoiceEnded,int field72094,int field72098,Func<uint> clock)
    {
        if((flags.NativeControlFlags&0x4000u)==0)return false;
        // Native queries playback BEFORE the remaining field/flag guards.
        if(!actualVoiceEnded()||field72094==0||(flags.NativeControlFlags&0x200u)!=0||(field72098&1)!=0)
            return false;
        flags.ClearNativeControlFlag(0x4000);flags.SetNativeControlFlag(0x200);
        timer.Start(clock(),10);fade.Start(10000,1);return true;
    }
    internal bool Advance(Func<uint> clock)
    {
        if((flags.NativeControlFlags&0x200u)==0)return false;
        var elapsed=timer.PollPeriodic(clock());
        if(elapsed<0)return false;
        if(!fade.Advance(elapsed))flags.ClearNativeControlFlag(0x200);
        return true;
    }
}
}
