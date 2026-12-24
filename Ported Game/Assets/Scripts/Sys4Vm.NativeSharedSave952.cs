#nullable enable
using System;
using System.Collections.Generic;
using Kamidori.Runtime;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // Live inputs of 40C7C0 at the held 19E command. Reads only; draws nothing
    // and observes no clock. The header fields stay refused until the numbered
    // file is captured (CompleteNativeSharedSave952), so an unproved owner is
    // known before the random stream moves.
    internal Sys4NativeSharedCapture952 CaptureNativeSharedOwners952()
    {
        RequireRunning964();using var lease=EnterOwnerCapture();RequireNativeSaveCaptureHeld945();
        return CollectNativeSharedOwners952();
    }
    private Sys4NativeSharedCapture952 CollectNativeSharedOwners952()
    {
        var refusals=new string?[Sys4NativeSharedCapture952.FieldCount];
        void Unproved(Sys4NativeSharedField952 field,string reason)=>refusals[(int)field]??=reason;
        foreach(var field in Sys4NativeSharedCapture952.HeaderFields)Unproved(field,Sys4NativeSharedCapture952.NoNumberedFile);
        KeyValuePair<uint,int>[] integers;KeyValuePair<uint,byte[]>[] strings;Sys4NativeReadTextPacket952.Record[] records;Sys4NativeSharedCatalog952? catalog=null;
        var origin=NativeSharedOrigin952;var used=NativeCatalogUse952;
        const string NoProfile="the session was not started with a shared profile";
        if(origin==null){Unproved(Sys4NativeSharedField952.Origin,NoProfile);Unproved(Sys4NativeSharedField952.ReadTextFlags,NoProfile);}
        else if(nativeSavedProfile952&&!(NativeSavedSharedBound762&&NativeSavedReadTextBound764))
            Unproved(Sys4NativeSharedField952.Origin,"the load did not carry over the shared maps and the read text");
        if(used==null){Unproved(Sys4NativeSharedField952.CatalogLayout,NoProfile);Unproved(Sys4NativeSharedField952.CatalogFlags,NoProfile);Unproved(Sys4NativeSharedField952.CatalogKey,NoProfile);}
        else if(used.Refusal!=null)Unproved(Sys4NativeSharedField952.CatalogFlags,used.Refusal);
        else catalog=used.Capture();
        //VM+5190 and VM+51E0, written by 1A2/1A9 and read by 1A3/1AA.
        integers=new KeyValuePair<uint,int>[_currentDataIntegers.Count];int at=0;foreach(var pair in _currentDataIntegers)integers[at++]=pair;
        strings=new KeyValuePair<uint,byte[]>[_currentDataStrings.Count];at=0;
        foreach(var pair in _currentDataStrings)
        {
            string? reason="has no value";var bytes=Array.Empty<byte>();
            if(pair.Value==null||!Sys4NativeSaveText948.TryEncode(pair.Value,out bytes,out reason)){Unproved(Sys4NativeSharedField952.Strings,"entry "+at+" "+reason);break;}
            strings[at++]=new KeyValuePair<uint,byte[]>(pair.Key,bytes);
        }
        records=NativeReadText764.CopyRecords952(); //VM+49F24.
        return new Sys4NativeSharedCapture952(refusals,catalog,used?.Key,integers,strings,records,origin);
    }
    // The shared file enters430500 again (43155C) after the numbered file was
    // written: three draws, GetLocalTime, timeGetTime. Call this in the same held
    // command once the store reports the numbered file (40DF61). A refusal draws
    // nothing and observes no clock; TakeNativeSharedDraws954 is the only draw.
    internal Sys4NativeSharedFiles952 CompleteNativeSharedSave952(Sys4NativeSharedCapture952 owners,Sys4NativeSaveCapture948 numbered,Func<ushort[]> localTime)
    {
        if(owners==null||numbered==null||localTime==null)throw new ArgumentNullException();
        RequireRunning964();
        using(var lease=EnterOwnerCapture()){RequireNativeSaveCaptureHeld945();if(!ReferenceEquals(numbered,committedSave954)||committedSaveExecuted954!=_cumulativeExecuted)throw new InvalidOperationException("The shared files need the committed numbered save of this command.");}
        owners.RequireOwners();
        void Require(bool ok,Sys4NativeSharedField952 field,string reason)=>Sys4NativeSharedRefusal952.Require(ok,field,reason);
        Require(numbered.FormatTag.HasValue,Sys4NativeSharedField952.HeaderFormatTag,"the numbered capture has no format tag");
        Require(numbered.GameIdentity.Length!=0&&numbered.GameIdentity.IndexOf((byte)0)!=0,Sys4NativeSharedField952.HeaderIdentity,"the admitted source has no identity");
        var clock=CaptureNativeDataClock773();
        Require(!clock.Faulted&&clock.Epoch.HasValue&&clock.Accumulated.HasValue,Sys4NativeSharedField952.HeaderPlaySeconds,"the native Data clock is not known");
        var time=(ushort[]?)localTime()?.Clone();Require(time!=null&&time.Length==8,Sys4NativeSharedField952.HeaderLocalTime,"the host local time is not a SYSTEMTIME");
        var draws=TakeNativeSharedDraws954(numbered);
        return owners.Complete(new Sys4NativeSaveHeader947(numbered.FormatTag!.Value,numbered.GameIdentity,time!,ObserveNativeDataSaveSeconds773()),draws);
    }
    // 48E0D2: the closing window writes both shared files once more, without a
    // numbered file. That is how SAVE's slot labels, which the script stores
    // only after 19E, reach the disk. Same header, clock and three draws as
    // above. Between two passes, with no save held; a refusal draws nothing.
    internal Sys4NativeSharedFiles952 CaptureNativeSharedClose956(Sys4NativeGameAdmission711 admission,Sys4NativeEngineIdentity954? engine,Func<ushort[]> localTime)
    {
        if(admission==null||localTime==null)throw new ArgumentNullException();
        RequireRunning964();
        Sys4NativeSharedCapture952 owners;
        using(var lease=EnterOwnerCapture())
        {
            if(NativeSaveCapturePending945)throw new InvalidOperationException("The closing shared write waits for the held save.");
            owners=CollectNativeSharedOwners952();
        }
        owners.RequireOwners();
        void Require(bool ok,Sys4NativeSharedField952 field,string reason)=>Sys4NativeSharedRefusal952.Require(ok,field,reason);
        Require(engine!=null,Sys4NativeSharedField952.HeaderFormatTag,"no reviewed engine identity is available");
        var clock=CaptureNativeDataClock773();
        Require(!clock.Faulted&&clock.Epoch.HasValue&&clock.Accumulated.HasValue,Sys4NativeSharedField952.HeaderPlaySeconds,"the native Data clock is not known");
        var time=(ushort[]?)localTime()?.Clone();Require(time!=null&&time.Length==8,Sys4NativeSharedField952.HeaderLocalTime,"the host local time is not a SYSTEMTIME");
        uint before=_randomState,state=before;
        int high=Sys4NativeSaveCapture948.Draw(ref state),low=Sys4NativeSaveCapture948.Draw(ref state),divisor=Sys4NativeSaveCapture948.Draw(ref state);_randomState=state;
        return owners.Complete(new Sys4NativeSaveHeader947(engine!.FormatTag,admission.GameIdentity.Span,time!,ObserveNativeDataSaveSeconds773()),new Sys4NativeSharedDraws954(high,low,divisor,before,state));
    }
}
internal sealed partial class Sys4NativeReadTextDb
{
    // Marks only. Queued entries are not in the native file either (46E700
    // reads the table at +408, not the queue at +458).
    internal Sys4NativeReadTextPacket952.Record[] CopyRecords952()
    {
        var result=new Sys4NativeReadTextPacket952.Record[flags.Count];int at=0;
        foreach(var pair in flags){var copy=new uint[pair.Value.Length];for(int n=0;n<copy.Length;n++)copy[n]=unchecked((uint)pair.Value[n]);result[at++]=new Sys4NativeReadTextPacket952.Record(pair.Key,copy,0);}
        return result;
    }
}
}
