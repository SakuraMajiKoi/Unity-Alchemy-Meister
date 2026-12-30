#nullable enable
using System;
using System.IO;

namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // Complete live inputs of40D1E0/430500 at the paused19E command. The one
    // exclusive owner lease covers all payload fields, so no VM instruction,
    // host pass or other capture can run between two of them. Reads only:
    // draws are computed on a copy of the stream, see CommitNativeSaveDraws948.
    // localTime is the host's GetLocalTime. Clock observations happen after the
    // payload (native430500 order) and only when they can be used: with a
    // complete capture, or in an explicit diagnostic. history is the finished
    // trailer (450E90), made by its own service from the same held command. It
    // is never replaced by an empty history.
    internal Sys4NativeSaveCapture948 CaptureNativeSavePacket948(Sys4NativeGameAdmission711 admission,Sys4NativeEngineIdentity954? engine,Func<ushort[]>? localTime,byte[]? history,bool diagnostic,string? historyRefusal=null)
    {
        if(admission==null)throw new ArgumentNullException(nameof(admission));
        var refusals=new string?[Sys4NativeSaveCapture948.FieldCount];
        void Unproved(Sys4NativeSaveField948 field,string reason)=>refusals[(int)field]??=reason;
        bool Ok(Sys4NativeSaveField948 field)=>refusals[(int)field]==null;
        Sys4NativeSavePacket947? payload=null;Sys4NativeSaveCapture948.Parts? parts=null;
        uint before,after;var draws=new int[3];
        using(var lease=EnterOwnerCapture())
        {
            RequireNativeSaveCaptureHeld945();
            //VM+A5038: requested music track, not the audible stream.
            int music=0;
            if(AudioState.NativeBgm is {} bgm)music=bgm.DesiredTrack;
            else Unproved(Sys4NativeSaveField948.MusicTrack,"no native music owner is attached");
            //VM+144D8 = SE manager+4BC, ten identities.
            var effects=SaveSoundIdentities974()??new int[0];
            if(effects.Length==0)Unproved(Sys4NativeSaveField948.SoundEffects,"channel identities are not known");

            var registry=_nativeRangeRenderPass?.NativeRecordRegistry;var view=_nativeRangeRenderPass?.ConfiguredViewState;
            //VM+415C: legacy descriptor backup. Only48CFE0 and opcode71
            //(41C680..41C69C) write it; the live3CAC bank is not saved.
            var primary=new Sys4NativeSaveResources764.Primary[Sys4NativeSavePacket947.PrimaryCount];
            if(nativeAdvLayouts is {FreshBlockOwnership:true} layouts&&OwnsNativeSourceTable(layouts.Sources))
                for(int n=0;n<primary.Length;n++)primary[n]=new Sys4NativeSaveResources764.Primary(unchecked((int)layouts.LegacyBackupWord(n*3)),
                    unchecked((int)layouts.LegacyBackupWord(n*3+1)),layouts.LegacyBackupWord(n*3+2));
            else Unproved(Sys4NativeSaveField948.PrimaryRows,"legacy descriptor backup owner is absent");
            //VM+4FDBC: graphics descriptor backup (manager+5538), written by
            //478940 and opcode71 (41C691..41C6A6); not the live4AF9C bank.
            var secondary=new Sys4NativeSaveResources764.Secondary[Sys4NativeSavePacket947.SecondaryCount];
            if(registry==null)Unproved(Sys4NativeSaveField948.SecondaryRows,"graphics record owner is absent");
            else for(int n=0;n<secondary.Length;n++)
            {
                var s=registry.Surfaces;
                if(!s.TryReadDescriptorBackup(n,0,out uint id)||!s.TryReadDescriptorBackup(n,1,out uint parameter)||
                    !s.TryReadDescriptorBackup(n,2,out uint flag)||!s.TryReadDescriptorBackup(n,3,out uint word3)||!s.TryReadDescriptorBackup(n,4,out uint word4))
                {Unproved(Sys4NativeSaveField948.SecondaryRows,"descriptor backup row "+n+" is not known");break;}
                secondary[n]=new Sys4NativeSaveResources764.Secondary(unchecked((int)id),parameter,unchecked((int)flag),word3,word4);
            }
            var frames=CollectNativeSaveFrames948(Unproved);
            RefuseUnloadableSave968(frames,primary,secondary,Unproved);
            RefuseUnprovedStorySave971(frames,primary,secondary,Unproved);

            //Bank lengths are S4IC header+F0. Every saved cell must be known.
            var integers=ReadOnlySpan<int>.Empty;int integerCount=checked((int)admission.SavedLength(0)); // 974: in a started session an unwritten cell is a proved zero.
            if(freshSaves974)integers=FreshIntegers974(integerCount);else
            if(integerCount>_globalIntegers.NativeValues.Length)Unproved(Sys4NativeSaveField948.Integers,"the live bank is shorter than its saved length");
            else
            {
                int unknown=_globalIntegers.NativePresence.AsSpan(0,integerCount).IndexOf((byte)0);
                if(unknown>=0)Unproved(Sys4NativeSaveField948.Integers,"cell "+unknown+" is not known");
                else integers=_globalIntegers.NativeValues.AsSpan(0,integerCount);
            }
            var floats=new uint[checked((int)admission.SavedLength(1))];
            for(int n=0;n<floats.Length;n++)
            {
                if(!_globalFloats.TryGetValue((uint)n,out float value)&&!freshSaves974){Unproved(Sys4NativeSaveField948.Floats,"cell "+n+" is not known");break;}
                floats[n]=unchecked((uint)BitConverter.SingleToInt32Bits(value));
            }
            var strings=new byte[checked((int)admission.SavedLength(2))][];
            for(int n=0;n<strings.Length;n++)
            {
                if(!_globalStrings.TryGetValue((uint)n,out var text)&&freshSaves974)text="";
                if(text==null){Unproved(Sys4NativeSaveField948.Strings,"entry "+n+" is not known");break;}
                if(!Sys4NativeSaveText948.TryEncode(text,out strings[n],out var reason)){Unproved(Sys4NativeSaveField948.Strings,"entry "+n+" "+reason);break;}
            }
            //Banks3/4 are raw process addresses. Zero is proved only as "no
            //pointer was written"; a live pointer has no native address here.
            var integerPointers=new uint[checked((int)admission.SavedLength(3))];
            for(uint n=0;n<integerPointers.Length;n++)if(_globalIntegerPointers.TryGetValue(n,out _))
            {Unproved(Sys4NativeSaveField948.IntegerPointers,"live pointer "+n+" has no proved native address");break;}
            var stringPointers=new uint[checked((int)admission.SavedLength(4))];
            for(uint n=0;n<stringPointers.Length;n++)if(_globalStringPointers.ContainsKey(n))
            {Unproved(Sys4NativeSaveField948.StringPointers,"live pointer "+n+" has no proved native address");break;}

            var records=Array.Empty<Sys4NativeSavePacket947.Record>();
            if(registry==null)Unproved(Sys4NativeSaveField948.Records,"graphics record owner is absent");
            else
            {
                records=new Sys4NativeSavePacket947.Record[registry.Count];var words=new uint[Sys4NativeSavePacket947.RecordWords];
                for(int n=0;n<records.Length;n++){int id=registry.IdAt(n);registry.RequireExisting(id).CopyWordsTo(words);records[n]=new Sys4NativeSavePacket947.Record(id,words);}
            }
            //VM+4ACAC/4ACB0/4ACB4 = graphics manager+428/+42C/+430, the
            //configured view. The registry's CopiedRecord is a different owner:
            //native4864E0 copies a drawn record to its stack (48652C..486532).
            var copied=new uint[Sys4NativeSavePacket947.RecordWords];int first=0,count=0;
            if(view==null)
            {
                Unproved(Sys4NativeSaveField948.ManagerRange,"configured view owner is absent");
                Unproved(Sys4NativeSaveField948.CopiedRecord,"configured view owner is absent");
            }
            else{first=view.First428;count=view.Count42C;for(int n=0;n<copied.Length;n++)copied[n]=view.RecordWord(n*4);}

            int ignored=checked((int)admission.SavedLength(5));bool complete=true;
            for(int n=0;n<=(int)Sys4NativeSaveField948.CopiedRecord;n++)complete&=refusals[n]==null;
            //The admission makes the packet check every bank count.
            if(complete)payload=new Sys4NativeSavePacket947(music,effects,primary,secondary,frames,integers,floats,strings,integerPointers,stringPointers,
                ignored,records,unchecked((uint)first),unchecked((uint)count),copied,admission);
            else parts=new Sys4NativeSaveCapture948.Parts
            {
                MusicTrack=Ok(Sys4NativeSaveField948.MusicTrack)?music:(int?)null,SoundEffects=Ok(Sys4NativeSaveField948.SoundEffects)?effects:null,
                Primary=Ok(Sys4NativeSaveField948.PrimaryRows)?primary:null,Secondary=Ok(Sys4NativeSaveField948.SecondaryRows)?secondary:null,
                Frames=Ok(Sys4NativeSaveField948.Frames)?frames:null,Integers=Ok(Sys4NativeSaveField948.Integers)?integers.ToArray():null,
                FloatBits=Ok(Sys4NativeSaveField948.Floats)?floats:null,Strings=Ok(Sys4NativeSaveField948.Strings)?strings:null,
                IntegerPointers=Ok(Sys4NativeSaveField948.IntegerPointers)?integerPointers:null,StringPointers=Ok(Sys4NativeSaveField948.StringPointers)?stringPointers:null,
                IgnoredBank5Count=ignored,Records=Ok(Sys4NativeSaveField948.Records)?records:null,
                ManagerRange=Ok(Sys4NativeSaveField948.ManagerRange)?(first,count):((int,int)?)null,CopiedRecord=Ok(Sys4NativeSaveField948.CopiedRecord)?copied:null
            };
            before=after=_randomState;for(int n=0;n<3;n++)draws[n]=Sys4NativeSaveCapture948.Draw(ref after);
            RequireNativeSaveCaptureHeld945();
        }
        //VM+57E00, set once at startup from the engine's own version resource.
        if(engine==null)Unproved(Sys4NativeSaveField948.HeaderFormatTag,"no reviewed engine identity is available");
        //Called at40DF5A after430500, receiver VM+14938.
        if(history==null)Unproved(Sys4NativeSaveField948.History,historyRefusal??"no message-history trailer was supplied");
        else if(!Sys4NativeSaveCapture948.IsFramedHistory(history))Unproved(Sys4NativeSaveField948.History,"the supplied message-history trailer is not completely framed");
        var clock=CaptureNativeDataClock773();
        if(clock.Faulted||!clock.Epoch.HasValue||!clock.Accumulated.HasValue)Unproved(Sys4NativeSaveField948.HeaderPlaySeconds,"the native Data clock is not known");
        ushort[]? time=null;uint? seconds=null;
        bool observe=localTime!=null&&(diagnostic||Array.TrueForAll(refusals,r=>r==null));
        if(!observe)
        {
            string why=localTime==null?"the host supplied no local-time source":"not observed because the capture is incomplete";
            Unproved(Sys4NativeSaveField948.HeaderLocalTime,why);Unproved(Sys4NativeSaveField948.HeaderPlaySeconds,why);
        }
        else
        {
            //430500 calls GetLocalTime@4307F2, then timeGetTime@4307F8.
            time=(ushort[]?)localTime!()?.Clone();
            if(time==null||time.Length!=8){time=null;Unproved(Sys4NativeSaveField948.HeaderLocalTime,"the host local time is not a SYSTEMTIME");}
            //A refused save leaves no Data clock observation in the journal.
            if(time==null)Unproved(Sys4NativeSaveField948.HeaderPlaySeconds,"not observed because the host local time was refused");
            if(Ok(Sys4NativeSaveField948.HeaderPlaySeconds))seconds=ObserveNativeDataSaveSeconds773();
        }
        return new Sys4NativeSaveCapture948(refusals,payload,parts,admission.GameIdentity.Span,before,after,draws,time,seconds,Ok(Sys4NativeSaveField948.History)?history:null,engine?.FormatTag);
    }

    private Sys4NativeSavePacket947.Frame[] CollectNativeSaveFrames948(Action<Sys4NativeSaveField948,string> unproved)
    {
        const Sys4NativeSaveField948 F=Sys4NativeSaveField948.Frames;var none=Array.Empty<Sys4NativeSavePacket947.Frame>();
        int cutoff=saveCaptureCutoff945;
        if(cutoff>=Sys4NativeSavePacket947.MaximumFrames){unproved(F,(cutoff+1L)+" frames exceed the native 40-frame scratch area");return none;}
        for(int slot=0;slot<=cutoff;slot++)
            if(_nativeContexts.TryGetValue(slot,out var context)&&(context.NativeLoadParent57FEC==-10||context.NativeLoadParent57FEC==-11))
            {unproved(F,"context "+slot+" has the unreviewed native parent "+context.NativeLoadParent57FEC);return none;}
        Sys4NativeSaveSlot710.Frame[] encoded;
        //The unmatched-prefix rule40DB30..40DB68 is admitted for the cutoff.
        //An ancestor with an unmatched return still refuses.
        try{encoded=CollectNativeFrames945(cutoff,true);}
        catch(Exception e) when(e is InvalidOperationException||e is InvalidDataException){unproved(F,e.Message);return none;}
        var result=new Sys4NativeSavePacket947.Frame[encoded.Length];
        for(int slot=0;slot<encoded.Length;slot++)
        {
            var f=encoded[slot];int live=_nativeContexts[slot].ReturnStack.Count;
            result[slot]=new Sys4NativeSavePacket947.Frame(f.Parent,f.ScriptId,f.ReturnIndices,f.BlockIndex,f.CodeIndex,live>f.ReturnIndices.Length);
        }
        return result;
    }

    // One numbered save per held command. Checked before a capture observes the
    // host time or the Data clock, and again at the commit.
    internal void RequireNativeSaveUncommitted954()
    {if(committedSaveExecuted954==_cumulativeExecuted)throw new InvalidOperationException("The held save command already committed its draws.");}

    // Native430500 draws before any fallible work of its own, so the stream
    // advances once per writer call, also when the later file IO fails. The
    // caller commits exactly one complete capture; opcode60's phase and count
    // are not part of the random routine and stay unchanged.
    internal void CommitNativeSaveDraws948(Sys4NativeSaveCapture948 capture)
    {
        if(capture==null)throw new ArgumentNullException(nameof(capture));
        using var lease=EnterOwnerCapture();RequireNativeSaveCaptureHeld945();
        capture.RequireComplete();
        if(_randomState!=capture.RandomBefore)throw new InvalidOperationException("The random stream changed after this save capture.");
        RequireNativeSaveUncommitted954();
        _randomState=capture.RandomAfter;committedSave954=capture;committedSaveExecuted954=_cumulativeExecuted;
    }
}
}
