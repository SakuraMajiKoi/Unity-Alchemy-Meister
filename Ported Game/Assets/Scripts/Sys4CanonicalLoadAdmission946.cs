#nullable enable
using System;
using System.IO;
using Kamidori.Scripting;
using Kamidori.Vfs;
namespace Kamidori.Runtime
{
// Development-only admission of an original save by proved properties instead of
// a per-file hash. The numbered slot only selects which listing row may be
// pressed; it never implies a mode, source or day. The second-load pins and
// disabled shipping Save/Load are unchanged. Admission is not callback, frame or
// gameplay acceptance.
// Checked: frame chain, mode/source pair, day, absence of saved image reloads,
// and exact source bytes. 965: a save made inside a story (mode 1) names its
// scenario itself; the event table proves it, and its saved pictures are restored
// by their owner (877), as many as the save has. Primary reloads have no owner. NOT checked: the saved sound-effect, music and
// furniture resource IDs. They pass to their ordinary owners as saved; no proved
// list of ordinary sound-effect IDs exists, so none is claimed here.
// Story scripts reached later run through Sys4CanonicalRestoredStory964.
internal sealed class Sys4CanonicalLoadAdmission946
{
    internal const string Flag="--canonical-original-slot";
    internal const int MaximumSlot=(Sys4CanonicalDevelopmentInput.SaveLastPage-Sys4CanonicalDevelopmentInput.SaveFirstPage+1)*Sys4CanonicalDevelopmentInput.SaveRows-1; // 21 authored tabs x 10 rows: 0..209.
    private const int MaximumBytes=64*1024*1024; // Host allocation ceiling of the existing private load, not a native constant.
    // 974: the cell counts the days since the last settlement and has no upper bound of its own. TOWN@1CCC/276C/44C8 and ALLMAP@F0C ask only
    // "30 or more"; a rest of three days or a stage goes beyond it (TOWN@1E1C/228, FIELD@A00), CHECKREWARD@BF0 sets it to 0 again.
    internal const int MaximumDay=int.MaxValue;
    internal int Slot{get;}
    internal string DatSha{get;}
    internal string IniSha{get;}
    internal int Mode{get;}
    internal int Day{get;}
    private Sys4CanonicalLoadAdmission946(int slot,string dat,string ini,int mode,int day)
    {Slot=slot;DatSha=dat;IniSha=ini;Mode=mode;Day=day;}

    // Both the local-input manual startup and its guarded startup test follow
    // the restoreManual835 branch, so either one satisfies that requirement.
    internal static int? ReadRequest(string[] args)
    {
        if(args==null)throw new ArgumentNullException(nameof(args));
        string? request=null;
        foreach(string arg in args)
        {
            if(!arg.StartsWith(Flag,StringComparison.Ordinal))continue;
            if(request!=null)throw new ArgumentException("Slot946 may be requested only once.");
            request=arg;
        }
        if(request==null)return null;
        int slot=0;string digits=request.StartsWith(Flag+"=",StringComparison.Ordinal)?request.Substring(Flag.Length+1):"";
        bool valid=digits.Length is >0 and <=3&&(digits.Length==1||digits[0]!='0');
        foreach(char c in digits)
        {
            if(c<'0'||c>'9'){valid=false;break;}
            if(valid)slot=slot*10+(c-'0');
        }
        if(!valid||!Sys4CanonicalLoadCaller736.AdmittedSlot837(slot))
            throw new ArgumentException("Slot946 requires one plain decimal slot from 0 to "+MaximumSlot+".");
        bool Has(string flag)=>Array.IndexOf(args,flag)>=0;
        if(!Has("--canonical-title-development")||!Has("--canonical-title-restore835-manual")&&!Has("--canonical-title-restore836-startup-test"))
            throw new ArgumentException("Slot946 requires the Title manual startup or its guarded startup test.");
        foreach(string arg in args)
            if(arg!=request&&(arg.StartsWith("--canonical-original-",StringComparison.Ordinal)|| // Map/Field/Workshop/story/reload933 profiles
                arg.StartsWith("--canonical-restore-",StringComparison.Ordinal)|| // second-load, preference, message and cost observations
                arg.StartsWith("--canonical-user-",StringComparison.Ordinal)||arg.StartsWith("--user-",StringComparison.Ordinal)||
                arg is "--canonical-title-restore836-legacy-repro" or "--canonical-shared-title926-test" or "--canonical-workshop919-effects" or
                    "--canonical-workshop-save-capture945" or "--canonical-load-preparation-cost934"))
                throw new ArgumentException("Slot946 cannot share another original-save, repeat or observation profile.");
        return slot;
    }

    // Saved numeric metadata and catalogue names only: no source is resolved.
    internal static (int Mode,int Day) CheckFrames(Sys4NativeSaveSlot710 slot,IReadOnlyVfsResourceCatalog catalogue)
    {
        if(slot==null||catalogue==null)throw new ArgumentNullException();
        if(slot.Cutoff!=1||slot.Frames.Length!=2||slot.Frames[0].ScriptId!=0)
            throw new NotSupportedException("Slot946 requires the two-frame SYSTEM4 save layout.");
        if((uint)slot.BankCounts[0]<=Sys4CanonicalRestoreAction829.ElapsedDays)
            throw new NotSupportedException("Slot946 saved mode/day words are missing.");
        int mode=slot.Integer(0),day=slot.Integer(Sys4CanonicalRestoreAction829.ElapsedDays);
        bool story=mode==Sys4CanonicalStoryRestoreProfile891.Mode;
        if(!story&&mode is not (Sys4CanonicalRestoreModes837.Map or Sys4CanonicalRestoreModes837.Town or Sys4CanonicalRestoreModes837.Field855 or Sys4CanonicalRestoreModes837.Workshop871))
            throw new NotSupportedException("Slot946 saved mode is not admitted.");
        int source=unchecked((int)slot.Frames[1].ScriptId);
        if(story?!Sys4CanonicalStoryRestoreProfile907.IsEvent965(catalogue as IReadOnlyVfs??throw new NotSupportedException("Slot946 requires the installed event table."),source)
            :catalogue.GetNumericLogicalId(source)!=Sys4CanonicalRestoreModes837.Source855(mode))
            throw new NotSupportedException("Slot946 saved source does not match its mode.");
        if(day<0||day>MaximumDay)throw new NotSupportedException("Slot946 saved day is negative.");
        if(slot.Resources764.PrimaryReloadCount!=0||!story&&slot.Resources764.SecondaryReloadCount!=0)
            throw new NotSupportedException("Slot946 refuses saved image reloads: saved images unproved.");
        return (mode,day);
    }

    // Exact effective bytes of the whole prepared source closure.
    internal static int CheckSources(Sys4NativeLoadPreparation733 preparation)
    {
        if(preparation==null)throw new ArgumentNullException(nameof(preparation));
        // The profile checks the callback, SYSTEM4 and the event table; saved positions are checked against the source bytes (711).
        if(preparation.SavedMode834==Sys4CanonicalStoryRestoreProfile891.Mode)return Sys4CanonicalRestoreModes837.RequireSaved(preparation);
        var expected=preparation.SavedMode834 switch
        {
            Sys4CanonicalRestoreModes837.Map=>(Id:17567u,Sha:"9d37fa9d901faf528e26d23af640e0db64b2cb334625e5accefc40682f76a636"),
            Sys4CanonicalRestoreModes837.Town=>(Id:17734u,Sha:"a1e9acb0fdb07b5bc9bd1b1b3fdfed967eb6cf2e1b42f3253cc528fde6412c0e"),
            Sys4CanonicalRestoreModes837.Field855=>(Id:17735u,Sha:"0c93c6815a7b6903564000ff470d4c5854b5baac4c994cddcda81899e25cbfd4"),
            Sys4CanonicalRestoreModes837.Workshop871=>(Id:17736u,Sha:"4a26757e7c952dce82f650f4f9b45c32adad1096951a280968482b22fc63cf12"),
            _=>throw new NotSupportedException("Slot946 prepared mode is not admitted.")
        };
        string name=Sys4CanonicalRestoreModes837.Source855(preparation.SavedMode834!.Value);
        bool Has(uint id,string logical,string sha)
        {int count=0;foreach(var s in preparation.Sources)if(s.Id==id&&s.LogicalId==logical&&s.Sha256==sha)count++;return count==1;}
        // Callback/root identities equal Sys4CanonicalStoryRestoreProfile907's pins.
        if(preparation.Cutoff!=1||preparation.RootScriptId!=0||preparation.Sources.Count!=3||
            !Has(17624,"CALLBACK_LOAD.BIN","1ae75a93ef537cb4bfce2e24ff44c53a77f1c45fb88479b2469d0d58d224a49c")||
            !Has(0,"SYSTEM4.BIN","5849e286afea8defe5a8d7612330277433b4636b14f888290e437bde638ba7bf")||
            !Has(expected.Id,name,expected.Sha))
            throw new NotSupportedException("Slot946 effective source closure differs from its pinned scripts.");
        return Sys4CanonicalRestoreModes837.RequireSaved(preparation);
    }

    // Setup inspection reads metadata (for a story also the event table), but no frame script.
    // 974: known and opened are the same facts of the same files, made before (Sys4SaveListAhead974); without them they are read here.
    internal static Sys4CanonicalLoadAdmission946 Inspect(IReadOnlyVfs vfs,int slot,byte[] dat,byte[] ini,Sys4CanonicalRegisteredSources? known=null,Sys4NativeSaveContainer710.Document? opened=null)
    {
        if(vfs==null||dat==null||ini==null)throw new ArgumentNullException();
        if(!Sys4CanonicalLoadCaller736.AdmittedSlot837(slot))throw new ArgumentOutOfRangeException(nameof(slot));
        if(vfs is not IReadOnlyVfsResourceCatalog catalogue)throw new NotSupportedException("Load admission requires catalogue metadata.");
        if(dat.Length>MaximumBytes||ini.Length>MaximumBytes)throw new InvalidDataException("Load input exceeds explicit host budget.");
        var saved=Sys4NativeSaveSlot710.Read(opened??Sys4NativeSaveContainer710.ReadKept966(dat,MaximumBytes));
        Sys4NativeLoadPreparation733.DemandSavedFrames(known??Sys4CanonicalRegisteredSources.Read(vfs),catalogue,saved);
        var (mode,day)=CheckFrames(saved,catalogue);
        return new Sys4CanonicalLoadAdmission946(slot,Hash(dat),Hash(ini),mode,day);
    }
    // 974: for the helper of the list. It keeps out of the documents that a load keeps (ReadKept966) until its row is pressed.
    internal static Sys4NativeSaveContainer710.Document Open974(byte[] dat)
    {if(dat.Length>MaximumBytes)throw new InvalidDataException("Load input exceeds explicit host budget.");return Sys4NativeSaveContainer710.Read(dat,MaximumBytes);}
    internal static void Keep974(byte[] dat,Sys4NativeSaveContainer710.Document opened)=>Sys4NativeSaveContainer710.Keep974(dat,MaximumBytes,opened);
    internal bool Same974(byte[] dat)=>Hash(dat)==DatSha;
    internal void RequireInput(int slot,ReadOnlySpan<byte> dat,ReadOnlySpan<byte> ini)
    {
        if(slot!=Slot||Hash(dat.ToArray())!=DatSha||Hash(ini.ToArray())!=IniSha)
            throw new InvalidOperationException("Slot946 input differs from its inspected slot, DAT or INI.");
    }
    internal void RequireFrames(Sys4NativeSaveSlot710 slot,IReadOnlyVfsResourceCatalog catalogue)
    {
        if(CheckFrames(slot,catalogue)!=(Mode,Day))
            throw new InvalidOperationException("Slot946 saved mode or day differs from its inspection.");
    }
    private static string Hash(byte[] bytes)
    =>BitConverter.ToString(Sys4Sha256Bytes961.Hash(bytes)).Replace("-","").ToLowerInvariant();
}
}
