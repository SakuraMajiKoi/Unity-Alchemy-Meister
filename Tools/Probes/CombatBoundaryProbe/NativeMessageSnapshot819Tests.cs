using System.Text.Json;
using Kamidori.Scripting;
internal static class NativeMessageSnapshot819Tests
{
    internal static void Run(byte[] index,string output)
    {
        int checks=0;void Check(bool value,string why){checks++;if(!value)throw new InvalidDataException("Message819: "+why);}
        var source=Sys4NativeMessageConfig.ResolveFirstRun(index);
        // Synthetic scalar probes only; no claim these are native settings.
        source.WriteMessageSpeed(17);var snapshot=source.Capture819();var copy=snapshot.Create819();
        Check(!ReferenceEquals(copy,source)&&snapshot.Matches819(source)&&snapshot.Matches819(copy),"exact independent scalar/config/knownness/counter reconstruction");
        source.WriteMessageSpeed(-11);
        Check(!snapshot.Matches819(source)&&snapshot.Matches819(copy),"later caller mutation cannot alter immutable captured values");
        int sourceSpeed=source.MessageSpeed,sourceWrites=source.MessageSpeedWriteCount;copy.WriteMessageSpeed(0);
        Check(source.MessageSpeed==sourceSpeed&&source.MessageSpeedWriteCount==sourceWrites&&!snapshot.Matches819(copy),"copy mutation cannot alter caller and is detected");
        var second=snapshot.Create819();Check(snapshot.Matches819(second)&&!ReferenceEquals(second,copy),"each reconstruction creates a separate owner");
        // 966: values that differ from the engine defaults (3, 1, 1, 0) survive the copy; SYS4INI of this game gives 8, 9, 0, 1.
        Check(copy.WheelKeyUp==8&&copy.WheelKeyDown==9&&copy.ReDrawTextOnKey==0&&copy.RubyShiftMode==1,"wheel, redraw and ruby settings of SYS4INI in the copy");
        File.WriteAllText(Path.Combine(output,"message-snapshot819.json"),JsonSerializer.Serialize(new{checks,status="PASS_SCALAR_SNAPSHOT",scope="Synthetic message-speed probes and exact observed scalar clone only;not native/persisted configuration precedence,ADV attachment,ordinary text or gameplay."}));
    }
}
