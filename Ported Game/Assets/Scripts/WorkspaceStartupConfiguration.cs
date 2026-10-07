#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Kamidori.Scripting;

namespace Kamidori.Runtime
{
// Initial replay dependencies, captured before GAMESTART; never final gameplay state.
internal sealed class WorkspaceStartupConfiguration
{
    private const int MaximumPreferenceCells=100000;
    private readonly Sys4GlobalDataSnapshot globals;
    private readonly bool[] present=new bool[41];
    private readonly int[] values=new int[41];
    private readonly int speed,voicedDelay,unvoicedDelay,alpha;

    private WorkspaceStartupConfiguration(Sys4GlobalDataSnapshot globals,bool[] present,int[] values,
        int speed,int voicedDelay,int unvoicedDelay,int alpha)
    {
        this.globals=globals;this.present=(bool[])present.Clone();this.values=(int[])values.Clone();
        this.speed=speed;this.voicedDelay=voicedDelay;this.unvoicedDelay=unvoicedDelay;this.alpha=alpha;
    }

    internal static WorkspaceStartupConfiguration Capture(Sys4Vm vm)
    {
        var present=new bool[41];var values=new int[41];
        for(var bank=0;bank<5;bank++)present[bank]=vm.AudioState.TryGetNativeVolumeBank(bank,out values[bank]);
        for(var bank=1;bank<=4;bank++)present[bank+4]=vm.AudioState.TryGetNativeEnableBank(bank,out values[bank+4]);
        for(var index=0;index<32;index++)present[index+9]=vm.InputState.TryGetNativeBinding(index,out values[index+9]);
        return new WorkspaceStartupConfiguration(vm.CapturePreferenceGlobalDataSnapshot(),present,values,
            vm.TextState.MessageSpeed,vm.TextState.VoicedAutoMessageTime,vm.TextState.UnvoicedAutoMessageTime,vm.MessageWindowAlpha);
    }

    internal void Apply(Sys4Vm vm)
    {
        vm.ApplyPreferenceGlobalDataSnapshot(globals);
        for(var bank=0;bank<5;bank++)if(present[bank])vm.AudioState.TrySetNativeVolumeBank(bank,values[bank]);
        for(var bank=1;bank<=4;bank++)if(present[bank+4])vm.AudioState.TrySetNativeEnableBank(bank,values[bank+4]);
        for(var index=0;index<32;index++)if(present[index+9])vm.InputState.TrySetNativeBinding(index,values[index+9]);
        vm.TextState.SetMessageSpeed(speed);vm.TextState.TrySetAutoMessageTime(0,voicedDelay);
        vm.TextState.TrySetAutoMessageTime(1,unvoicedDelay);vm.MessageWindowAlpha=alpha;
    }

    internal void Write(BinaryWriter writer)
    {
        if(globals.Integers.Count>MaximumPreferenceCells||globals.Strings.Count>MaximumPreferenceCells)
            throw new InvalidDataException("Initial replay preference count exceeds workspace bound.");
        writer.Write(globals.Integers.Count);
        foreach(var pair in globals.Integers.OrderBy(p=>p.Key)){writer.Write(pair.Key);writer.Write(pair.Value);}
        writer.Write(globals.Strings.Count);
        foreach(var pair in globals.Strings.OrderBy(p=>p.Key)){writer.Write(pair.Key);writer.Write(pair.Value);}
        for(var index=0;index<present.Length;index++){writer.Write(present[index]);writer.Write(values[index]);}
        writer.Write(speed);writer.Write(voicedDelay);writer.Write(unvoicedDelay);writer.Write(alpha);
    }

    internal static WorkspaceStartupConfiguration Read(BinaryReader reader)
    {
        int Count()
        {
            var count=reader.ReadInt32();
            if(count<0||count>MaximumPreferenceCells)throw new InvalidDataException("Initial replay preference count is invalid.");
            return count;
        }
        var integers=new Dictionary<uint,int>();var strings=new Dictionary<uint,string>();
        var integerCount=Count();
        for(var n=0;n<integerCount;n++)
            if(!integers.TryAdd(reader.ReadUInt32(),reader.ReadInt32()))
                throw new InvalidDataException("Duplicate initial replay integer preference.");
        var stringCount=Count();
        for(var n=0;n<stringCount;n++)
            if(!strings.TryAdd(reader.ReadUInt32(),reader.ReadString()))
                throw new InvalidDataException("Duplicate initial replay string preference.");
        var present=new bool[41];var values=new int[41];
        for(var index=0;index<present.Length;index++)
        {
            var flag=reader.ReadByte();if(flag>1)throw new InvalidDataException("Initial replay presence flag is invalid.");
            present[index]=flag!=0;values[index]=reader.ReadInt32();
        }
        return new WorkspaceStartupConfiguration(new Sys4GlobalDataSnapshot(integers,new Dictionary<uint,float>(),strings),
            present,values,reader.ReadInt32(),reader.ReadInt32(),reader.ReadInt32(),reader.ReadInt32());
    }
}
}
