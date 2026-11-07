#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // Normal frames, manager/input/audio passes and adoption stay blocked.
    //718 admits only preflighted scalar restoration initialization through a
    //separate internal entry point; it grants no normal execution activation.
    private readonly bool nativeSaveCandidateIncomplete712;
    internal bool NativeSaveCandidateIncomplete712=>nativeSaveCandidateIncomplete712;
    internal Sys4NativeLoadSequence713? PendingNativeLoad713 {get;}

    private Sys4Vm(Sys4IntegerCells integers,Dictionary<uint,float> floats,
        Dictionary<uint,string> strings,Sys4NativeSaveSlot710 slot,Sys4NativeLoadSequence713? load=null,Sys4NativeSavedRecords723? records=null):this()
    {
        nativeSaveCandidateIncomplete712=true;
        _globalIntegers=integers;_globalFloats=floats;_globalStrings=strings;
        PendingNativeLoad713=load;
        StageNativeDataReader773(slot);
        if(records!=null)nativeSavedRecordGraph723=new Sys4NativeSavedRecordGraph723(TransitionState,records);
    }

    // No existing VM/owner argument: prepare every owned value first, then
    // publish a fresh blocked VM. All input bytes remain read-only. This joins
    // the reviewed711 projections to the actual canonical storage, without
    // enabling a save callback, session replacement or shipping writes.
    internal static Sys4Vm CreateNativeSaveCandidate712(Sys4NativeSaveSlot710 slot,
        Sys4NativeGameAdmission711 admission,int maximumIntegerCells,
        int maximumOtherCells,int maximumStringBytes)
    {
        var values=Sys4NativeValueBanks711.Read(slot,admission,maximumOtherCells,maximumStringBytes);
        values.RequireNullPointerSubset();
        var strings=values.CreateFreshStringOwner(Sys4TextEncoding.ShiftJis);
        var integers=Sys4NativeIntegerCandidate711.Create(slot,admission,maximumIntegerCells);
        return new Sys4Vm(integers,values.Floats,strings,slot);
    }

    // Prepared frame/return subset only. The readonly execution guard remains
    // mandatory: no caller can mistake this staged sequence for a live graph.
    internal static Sys4Vm CreateNativeSaveCandidate713(Sys4NativeSaveSlot710 slot,
        Sys4NativeGameAdmission711 admission,int maximumIntegerCells,
        int maximumOtherCells,int maximumStringBytes,int maximumLocalCells,
        Func<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)> resolve)
    {
        var load=Sys4NativeLoadSequence713.Prepare(slot,admission,resolve,maximumLocalCells);
        var values=Sys4NativeValueBanks711.Read(slot,admission,maximumOtherCells,maximumStringBytes);
        values.RequireNullPointerSubset();
        var strings=values.CreateFreshStringOwner(Sys4TextEncoding.ShiftJis);
        var integers=Sys4NativeIntegerCandidate711.Create(slot,admission,maximumIntegerCells);
        return new Sys4Vm(integers,values.Floats,strings,slot,load);
    }

    internal static Sys4Vm CreateNativeSaveCandidate714(Sys4NativeSaveSlot710 slot,
        Sys4NativeGameAdmission711 admission,int maximumIntegerCells,
        int maximumOtherCells,int maximumStringBytes,int maximumLocalNativeWords,
        Func<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)> resolve)
        =>CreateNativeSaveCandidate714Core723(slot,admission,maximumIntegerCells,maximumOtherCells,maximumStringBytes,maximumLocalNativeWords,resolve,null);

    private static Sys4Vm CreateNativeSaveCandidate714Core723(Sys4NativeSaveSlot710 slot,
        Sys4NativeGameAdmission711 admission,int maximumIntegerCells,
        int maximumOtherCells,int maximumStringBytes,int maximumLocalNativeWords,
        Func<uint,(ReadOnlyMemory<byte> Source,Sys4NativeInstructionBoundaries711 Boundaries)> resolve,Sys4NativeSavedRecords723? records)
    {
        var load=Sys4NativeLoadSequence713.Prepare(slot,admission,resolve,maximumLocalNativeWords,true);
        var values=Sys4NativeValueBanks711.Read(slot,admission,maximumOtherCells,maximumStringBytes);
        values.RequireNullPointerSubset();
        var strings=values.CreateFreshStringOwner(Sys4TextEncoding.ShiftJis);
        var integers=Sys4NativeIntegerCandidate711.Create(slot,admission,maximumIntegerCells);
        return new Sys4Vm(integers,values.Floats,strings,slot,load,records);
    }
}
}
