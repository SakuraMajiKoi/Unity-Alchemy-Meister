#nullable enable
using System;
using Kamidori.Scripting;
using Kamidori.Vfs;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;

namespace Kamidori.Runtime
{
// What the player is told when a numbered save did not succeed.
//
// Native (static reading of age.exe 977923a7...): 428610 cannot open the slot
// for writing (428731), or 430500 cannot write it (40DF8C). Both call
// 409240(window,575C90,5) inside the held 19E. Kind 5 formats 575C90 with
// 5758C0 and shows MessageBoxA(MB_YESNO|MB_ICONERROR) with the caption 575958.
// Both callers ignore its answer: Yes and No continue the script with result 1
// (not opened) or 4 (not written). SAVE@3468 only tests for 0 and stays open.
//
// The texts are read from the user's own engine file; none is copied here. A
// problem that the original does not have, or an unread engine file, gives only
// the port's own notice, which says that it is one.
internal sealed class Sys4SaveNotice959
{
    internal const string DevelopmentCaption="Development notice (not part of the original game)";
    internal sealed class NativeTexts
    {
        private const int Message=0x174490,Frame=0x1740C0,Title=0x174158; // File offsets of 575C90, 5758C0 and 575958 in the reviewed image.
        internal readonly string Caption,Body;
        private NativeTexts(string caption,string body){Caption=caption;Body=body;}
        internal static NativeTexts FromImage(byte[] image)
        {
            Sys4NativeEngineIdentity954.FromImage(image); // Refuses every other image; the offsets hold for this one.
            string Text(int at)=>Sys4TextEncoding.ShiftJis.GetString(image,at,Array.IndexOf(image,(byte)0,at)-at);
            string frame=Text(Frame);
            if(!frame.StartsWith("%s%s",StringComparison.Ordinal))throw new NotSupportedException("The native error format differs.");
            return new NativeTexts(Text(Title),(Text(Message)+frame.Substring(4)).Replace("\r\n","\n").TrimEnd('\n')); // The second %s is empty without flag 10000.
        }
        // Null: the notice then does without the native text.
        internal static NativeTexts? FromInstallation(IReadOnlyVfs vfs)
        {
            try{return vfs.TryResolve(Sys4NativeEngineIdentity954.ImageName,out var entry)?FromImage(entry.ReadAllBytes()):null;}
            catch(Exception e)when(e is NotSupportedException or System.IO.IOException or UnauthorizedAccessException){return null;}
        }
    }
    internal readonly int Slot;internal readonly bool Native;internal readonly string Caption,Body,Note,Kind;
    private Sys4SaveNotice959(int slot,bool native,string kind,string caption,string body,string note){Slot=slot;Native=native;Kind=kind;Caption=caption;Body=body;Note=note;}

    // 970: a save that the port does not load from the running game. The original has no message there, so this is always the port's own.
    internal static Sys4SaveNotice959 ForLoad970(int slot,string reason)=>new Sys4SaveNotice959(slot,false,"LoadRefused",DevelopmentCaption,"Slot "+slot+" was not loaded.\n"+reason+"\nThe game continues.","");

    // 974: a row of the Save side at a place where the port does not save yet.
    internal static Sys4SaveNotice959 ForSave974(int slot,string reason)=>new Sys4SaveNotice959(slot,false,"SaveRefused",DevelopmentCaption,"Slot "+slot+" was not saved.\n"+reason+"\nThe game continues.","");

    // The native box stands for a file that could not be opened or written.
    private static bool FileProblem(Store.Reason reason)=>reason is Store.Reason.DiskFull or Store.Reason.Locked or Store.Reason.AccessDenied or Store.Reason.FileError;
    internal static Sys4SaveNotice959 For(Sys4CanonicalSaveOwner956.Attempt attempt,NativeTexts? texts)
    {
        var o=attempt.Outcome;bool open=o!=null&&o.State is Store.State.Pending or Store.State.Unknown,native=o is{State:Store.State.Failed}&&FileProblem(o.Reason);
        string kind=o==null?"Refused":o.State+"/"+o.Reason;
        string what=open?"Slot "+attempt.Slot+": saving did not finish. The next save or start completes or undoes it.":"Slot "+attempt.Slot+" was not saved."+(attempt.Existed?" Its earlier save is unchanged.":"");
        string why=o==null?attempt.Refusal??"":o.Reason switch
        {
            Store.Reason.DiskFull=>"The disk is full.",Store.Reason.Locked=>"Another program is using a save file.",Store.Reason.AccessDenied=>"The save folder does not allow writing.",
            Store.Reason.FileError=>"A file could not be written.",Store.Reason.SlotExists=>"A file for this slot appeared that the list did not show.",
            _=>"Reason: "+o.Reason+"."
        };
        string note=what+(why.Length==0?"":"\n"+why)+"\nThe game continues.";
        if(native&&texts!=null)return new Sys4SaveNotice959(attempt.Slot,true,kind,texts.Caption,texts.Body,"Note of the port, not of the original: "+note+" Both answers do the same here, as in the original.");
        return new Sys4SaveNotice959(attempt.Slot,false,kind,DevelopmentCaption,note,"");
    }
}
}
