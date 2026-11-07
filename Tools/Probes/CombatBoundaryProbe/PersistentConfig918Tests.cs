using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class PersistentConfig918Tests
{
    internal static void Run(string root,string output)
    {
        const int Budget=64*1024*1024;int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Config918: "+why);}
        byte[] ini=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI")),dat=File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE00.DAT"));
        var settings=Sys4NativeSettings710.Read(ini);var audio=Sys4NativeSoundInput724.Read(settings);
        Check(audio.TryRead("Volume0",out int old),"existing globalINI registered Volume0 known");int changed=old==0?1:0;
        //Normalize only an isolated IN-MEMORY INI and independently reparse
        //every other byte value. Never rewrite original/global settings files.
        byte[] changedIni;
        using(var bytes=new MemoryStream())
        {
            void Line(ReadOnlySpan<byte> value){bytes.Write(value);bytes.WriteByte(13);bytes.WriteByte(10);}
            foreach(var group in settings.Entries.GroupBy(e=>Encoding.ASCII.GetString(e.Section.Span)))
            {
                Line(Encoding.ASCII.GetBytes("["+group.Key+"]"));
                foreach(var e in group)
                {
                    bytes.Write(e.Key.Span);bytes.WriteByte((byte)'=');
                    if(group.Key=="sound"&&e.Key.Span.SequenceEqual(Encoding.ASCII.GetBytes("Volume0")))Line(Encoding.ASCII.GetBytes(changed.ToString(System.Globalization.CultureInfo.InvariantCulture)));
                    else Line(e.Value.Span);
                }
            }
            changedIni=bytes.ToArray();
        }
        var next=Sys4NativeSettings710.Read(changedIni);Check(next.Entries.Length==settings.Entries.Length,"no settings omitted");
        foreach(var e in settings.Entries)
        {
            Check(next.TryGet(e.Section.Span,e.Key.Span,out var value),"every raw section/key retained");
            bool target=e.Section.Span.SequenceEqual(Encoding.ASCII.GetBytes("sound"))&&e.Key.Span.SequenceEqual(Encoding.ASCII.GetBytes("Volume0"));
            if(!target)Check(value.Span.SequenceEqual(e.Value.Span),"all other global preferences exact");
        }
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        int? Arity(uint op)=>Sys4StartupOpcodeCatalog.TryGet(op,out var row)?row.ArgumentCount:null;
        var a=Sys4NativeLoadPreparation733.Prepare(vfs,dat,ini,Arity,Budget,Budget);
        var b=Sys4NativeLoadPreparation733.Prepare(vfs,dat,changedIni,Arity,Budget,Budget);
        Check(a.SoundInput.TryRead("Volume0",out int av)&&av==old,"older numberedDAT retains original supplied global sound input");
        Check(b.SoundInput.TryRead("Volume0",out int bv)&&bv==changed,"same older numberedDAT retains changed supplied global sound input");
        Check(a.Candidate.FrameCount==0&&b.Candidate.FrameCount==0&&a.Candidate.NativeInitializationInstructions718==0&&b.Candidate.NativeInitializationInstructions718==0,"structural test executes no script/frame/device");
        Check(File.ReadAllBytes(Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SYS4REG.INI")).AsSpan().SequenceEqual(ini),"originalINI unchanged");
        File.WriteAllText(Path.Combine(output,"config918.json"),JsonSerializer.Serialize(new{status="PASS_SEPARATE_GLOBAL_INPUT_COMPONENT",checks,setting="sound/Volume0",old,changed,
            nativeStorage="INI sound registered integer472530/474870 reused724;not all preference classification.",runtimeOwner="NativeSoundInput724 typed input;physical owner/effect not exercised.",originalRestored=false,valuesAndEffectsVerified=false,newSaveWritten=false,processRestartRoundtrip=false,
            scope="Same genuine olderDAT/two supplied globalINI inputs,non-target preference byte preservation. DoesNOT prove native precedence,live preference change-before-load,callback/postload gain,text/display/input policy or processrestart."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS918 separate global configuration input:{checks}checks;native/live precedence unverified");
    }
}
