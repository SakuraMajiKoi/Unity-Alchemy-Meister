#nullable enable
using System;

namespace Kamidori.Scripting
{
// The game picture of one authored numbered save. SAVE removes its own menu
// records, renders the remaining scene into surface 2 and shrinks that surface
// into surface 195 with opcode 0x32 at 2F14; 1AE later writes surface 195. This
// owner copies surface 2 at 2F14 and hands the copy over at the held 19E. It
// has no file access, changes no gate and never shows its pixels.
internal sealed class Sys4NativeSaveThumbnailCapture955
{
    internal enum Presentation{Refused,Black,Game}
    // Immutable. EncodeFile may run on any thread, once or more often.
    internal sealed class Snapshot
    {
        private readonly byte[]? rgba;
        internal bool Black=>rgba==null;
        internal Snapshot(byte[]? owned){rgba=owned;}
        internal byte[] EncodeFile()=>rgba==null?Sys4NativeSaveThumbnail955.BlackFile():Sys4NativeSaveThumbnail955.Encode(Sys4NativeSaveThumbnail955.Shrink(rgba));
    }
    private const int Scene=2,Thumbnail=195;
    private readonly Sys4CanonicalSession session;
    private readonly bool userPresentation;
    private byte[]? buffer;private bool copied,taken;
    private Presentation shown;
    private Sys4PreparedTargetRaster.SourceToken? thumbnail;private ulong thumbnailVersion;
    internal string? Refusal{get;private set;}
    internal double CopyMilliseconds{get;private set;}
    internal int SceneReads{get;private set;}
    private Sys4NativeSaveThumbnailCapture955(Sys4CanonicalSession session,bool userPresentation)
    {this.session=session;this.userPresentation=userPresentation;buffer=new byte[Sys4NativeSaveThumbnail955.SourceBytes];}
    // userPresentation: only the explicit user launch profile may pass true.
    internal static Sys4NativeSaveThumbnailCapture955 Attach(Sys4CanonicalSession session,bool userPresentation)
    {
        if(session?.Device==null)throw new InvalidOperationException("Save picture requires a canonical session with its device.");
        var owner=new Sys4NativeSaveThumbnailCapture955(session,userPresentation);
        session.Core.Vm.AttachNativeSaveThumbnail955(owner);return owner;
    }
    // Fail closed. Real pixels need the user's own presentation, or a restore
    // whose live resolver refuses every story and registered scene script. Any
    // origin that ever had an opaque guard gives black without reading a surface.
    internal static Presentation Decide(Sys4CanonicalSession session,bool userPresentation)
    {
        var vm=session.Core.Vm;
        if(vm.NativeRestoreFaulted817)return Presentation.Refused;
        if(vm.OpaqueNativePresentation698!=null&&vm.OpaqueNativePresentation698()||vm.OpaqueNativeTextReads698!=0||session.RestoreStoryGuard892!=null||
            session.Host.SuppressPhysicalRecords691!=null&&session.Host.SuppressPhysicalRecords691())return Presentation.Black;
        if(userPresentation)return Presentation.Game;
        if(session.RestoreUserStoryPrepared899||session.ReplayPlayback698!=null||session.Appendix691!=null)return Presentation.Black;
        return session.StoryRefusal946 is{Installed:true}?Presentation.Game:Presentation.Black;
    }
    // Called by the VM for the authenticated 0x32 at SAVE@2F14. Never throws
    // into the running script: a problem only makes TakeAtSave refuse.
    internal void CopyScene()
    {
        long began=System.Diagnostics.Stopwatch.GetTimestamp();
        try
        {
            if(copied||Refusal!=null)throw new InvalidOperationException("one save picture per attached owner");
            shown=Decide(session,userPresentation);
            if(shown==Presentation.Refused)throw new InvalidOperationException("the session is faulted");
            var target=Require(Thumbnail,Sys4NativeSaveThumbnail955.Width,Sys4NativeSaveThumbnail955.Height,out _);
            thumbnail=target;thumbnailVersion=target.ContentVersion;
            if(shown==Presentation.Game)
            {
                Require(Scene,Sys4NativeSaveThumbnail955.SourceWidth,Sys4NativeSaveThumbnail955.SourceHeight,out ulong key).RequireDefined();
                session.Raster.Read(key,buffer!);SceneReads++;
            }
            copied=true;
        }
        catch(Exception e)when(e is InvalidOperationException or NotSupportedException or ArgumentException){Refuse("the scene surface could not be copied: "+e.Message);}
        finally{CopyMilliseconds=(System.Diagnostics.Stopwatch.GetTimestamp()-began)*1000.0/System.Diagnostics.Stopwatch.Frequency;}
    }
    private Sys4PreparedTargetRaster.SourceToken Require(int surface,int width,int height,out ulong key)
    {
        if(!session.Device!.Targets.TryReadCurrentPhysicalKey(surface,out key))throw new InvalidOperationException("surface "+surface+" is not a current render target");
        var token=session.Raster.PreparedTarget(key).AliasSource;
        if(token==null||token.Width!=width||token.Height!=height)throw new InvalidOperationException("surface "+surface+" has unexpected dimensions");
        return token;
    }
    private void Refuse(string why){Refusal="Save picture 955: "+why+".";buffer=null;}
    // At the held 19E. Decides the guard again, so a guard installed between
    // the two commands still turns the picture black.
    internal Snapshot TakeAtSave()
    {
        var vm=session.Core.Vm;
        if(Refusal!=null)throw new InvalidOperationException(Refusal);
        if(!vm.NativeSaveCapturePending945||!copied||taken||vm.QuarantinedSaveCopies945!=1)throw new InvalidOperationException("Save picture 955 requires the held save command and its one scene copy.");
        // SAVE@30F4..3364 replaces the picture of a displayed catalogue CG by an
        // authored one, drawn on surface 195. Composing that is not implemented.
        if(!ReferenceEquals(Require(Thumbnail,Sys4NativeSaveThumbnail955.Width,Sys4NativeSaveThumbnail955.Height,out _),thumbnail)||thumbnail!.ContentVersion!=thumbnailVersion)
        {
            if(Decide(session,userPresentation)!=Presentation.Black){Refuse("the script drew its replacement picture, which is not implemented");throw new NotSupportedException(Refusal);}
            shown=Presentation.Black;
        }
        var now=Decide(session,userPresentation);
        if(now==Presentation.Refused){Refuse("the session is faulted");throw new InvalidOperationException(Refusal);}
        taken=true;var pixels=buffer;buffer=null;
        return new Snapshot(shown==Presentation.Game&&now==Presentation.Game?pixels:null);
    }
}
public sealed partial class Sys4Vm
{
    private Sys4NativeSaveThumbnailCapture955? saveThumbnail955;
    internal void AttachNativeSaveThumbnail955(Sys4NativeSaveThumbnailCapture955 owner)
    {
        using var lease=EnterOwnerCapture();
        if(saveThumbnail955!=null||QuarantinedSaveCopies945!=0)throw new InvalidOperationException("Save picture 955 attaches once, before the save picture command.");
        saveThumbnail955=owner??throw new ArgumentNullException(nameof(owner));
    }
}
}
