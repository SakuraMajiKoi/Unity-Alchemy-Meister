#nullable enable
using System;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeMessageConfig
{
    // Scalar values only: no live owner/delegate/native/font/text reference.
    internal sealed class Snapshot819
    {
        private readonly int speed,writes,redraw,linefeed,wheelAdvance,wheelUp,wheelDown,rubyShift,cancel,cursor;
        private readonly int? authoredLinefeed;
        internal Snapshot819(Sys4NativeMessageConfig source)
        {
            speed=source.MessageSpeed;writes=source.MessageSpeedWriteCount;redraw=source.ReDrawTextOnKey;
            linefeed=source.AutoLineFeed;authoredLinefeed=source.AuthoredAutoLineFeed;wheelAdvance=source.AdvanceMesOnWheel;
            wheelUp=source.WheelKeyUp;wheelDown=source.WheelKeyDown;rubyShift=source.RubyShiftMode;cancel=source.CancelMesSkipOnClick;cursor=source.ControlDisibleCursor;
        }
        internal bool Matches819(Sys4NativeMessageConfig source)=>source!=null&&source.MessageSpeed==speed&&source.MessageSpeedWriteCount==writes&&
            source.ReDrawTextOnKey==redraw&&source.AutoLineFeed==linefeed&&source.AuthoredAutoLineFeed==authoredLinefeed&&
            source.AdvanceMesOnWheel==wheelAdvance&&source.WheelKeyUp==wheelUp&&source.WheelKeyDown==wheelDown&&source.RubyShiftMode==rubyShift&&source.CancelMesSkipOnClick==cancel&&source.ControlDisibleCursor==cursor;
        internal Sys4NativeMessageConfig Create819()
        {
            var copy=new Sys4NativeMessageConfig(authoredLinefeed,cancel,cursor,redraw,wheelUp,wheelDown,rubyShift){MessageSpeed=speed,MessageSpeedWriteCount=writes};
            // Any future constructor/profile incompatibility remains a refusal,
            // never a silent replacement of an observed value by a default.
            if(!Matches819(copy))throw new InvalidOperationException("Observed message configuration cannot be independently reconstructed.");
            return copy;
        }
    }
    internal Snapshot819 Capture819()=>new Snapshot819(this);
}
}
