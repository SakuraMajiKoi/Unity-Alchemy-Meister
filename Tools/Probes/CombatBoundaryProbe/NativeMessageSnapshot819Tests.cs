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
        File.WriteAllText(Path.Combine(output,"message-snapshot819.json"),JsonSerializer.Serialize(new{checks,status="PASS_SCALAR_SNAPSHOT",scope="Synthetic message-speed probes and exact observed scalar clone only;not native/persisted configuration precedence,ADV attachment,ordinary text or gameplay."}));
    }
}
