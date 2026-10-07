#nullable enable
using System;

namespace Kamidori.Scripting
{
// Cold/raw mirror of reached legacy-prefix view commands. Never updates or
// ages native channels on a legacy frame clock. A later229 proves a new base.
internal sealed class Sys4NativeConfiguredViewPrefix
{
    private readonly Sys4NativeConfiguredViewState state=new Sys4NativeConfiguredViewState(new Sys4NativeGraphicsWaitState());
    private bool authoritative;
    private bool scaleSeen;
    internal void BeginSetup(){authoritative=false;scaleSeen=false;state.Reset();}
    internal void SetRange(int first,int count)=>state.SetRange(first,count);
    internal void CompletePivot(float x,float y,float z,bool supported)
    {if(!supported)return;state.SetPivot(x,y,z);authoritative=true;}
    internal void Invalidate()=>authoritative=false;
    internal void SetScale(float x,float y,float z){if(authoritative){state.SetScale(x,y,z);scaleSeen=true;}}
    internal void SetTranslation(float x,float y,float z){if(authoritative)state.SetTranslation(x,y,z);}
    internal void SetTimedScale(int delay,int duration,float x,float y,float z)
    {if(authoritative)state.SetTimedScale(delay,duration,x,y,z);}
    internal void SetTimedTranslation(int delay,int duration,float x,float y,float z)
    {if(authoritative)state.SetTimedTranslation(delay,duration,x,y,z);}
    internal Sys4NativeConfiguredViewState RecoverStatic(Sys4NativeGraphicsWaitState manager,Sys4FieldRenderState legacy)
    {
        if(!authoritative||(state.RecordWord(0)&2)!=0)
            throw new InvalidOperationException("Native configured view requires authoritative static prefix; timed/unknown prefix recovery remains open.");
        // Legacy reset represents absent scale with zero bits; native constructor
        // retains identity. Compare reached setters, never infer one from zero.
        if(legacy.ViewFirst!=state.First428||legacy.ViewSecond!=state.Count42C||
            unchecked((uint)legacy.ViewXRaw)!=state.RecordWord(0x18)||unchecked((uint)legacy.ViewYRaw)!=state.RecordWord(0x1c)||
            unchecked((uint)legacy.ViewZRaw)!=state.RecordWord(0x20)||
            unchecked((uint)legacy.NormalizedXRaw)!=(scaleSeen?state.RecordWord(0x6c):0)||
            unchecked((uint)legacy.NormalizedYRaw)!=(scaleSeen?state.RecordWord(0x80):0)||
            unchecked((uint)legacy.NormalizedZRaw)!=(scaleSeen?state.RecordWord(0x94):0)||
            unchecked((uint)legacy.DirectXRaw)!=state.RecordWord(0x19c)||unchecked((uint)legacy.DirectYRaw)!=state.RecordWord(0x1a0)||
            unchecked((uint)legacy.DirectZRaw)!=state.RecordWord(0x1a4))
            throw new InvalidOperationException("Native view prefix differs from current legacy view; unobserved mutation requires recovery.");
        var result=new Sys4NativeConfiguredViewState(manager);
        result.SetRange(state.First428,state.Count42C);
        for(var n=0;n<185;n++)result.RestoreRecordWord(4*n,state.RecordWord(4*n));
        return result;
    }
}
}
