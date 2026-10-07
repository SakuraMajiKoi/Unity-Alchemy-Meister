namespace Kamidori.Scripting
{
// 00411A40 instruction tail, AFTER reached managers and scheduled callbacks.
// This selector does not execute managers or stand in for their side effects.
internal enum Sys4NativeInstructionRoute { Direct, SkipInput, Blocked }
internal static class Sys4NativeInstructionRouting
{
    internal static Sys4NativeInstructionRoute Select(uint flags,int field635D8)
    {
        // Window/input/dialog, transition and movie/render paths precede skip.
        if((flags&0x045005D8u)!=0||field635D8==0&&(flags&0x2000)!=0)
            return Sys4NativeInstructionRoute.Blocked;
        if((flags&0x08000000u)!=0)return Sys4NativeInstructionRoute.SkipInput;
        // Without skip: text/ack, C8, effect/text/assets wait paths block.
        if((flags&0xB0800021u)!=0)return Sys4NativeInstructionRoute.Blocked;
        return Sys4NativeInstructionRoute.Direct;
    }
}
}
