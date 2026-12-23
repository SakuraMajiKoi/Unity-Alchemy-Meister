using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;

// 959 review: a truncated, empty, damaged, locked or missing picture of an own
// slot must leave the session, the list and the next save usable. The planted
// files are generated; no picture is stored or shown.
internal static partial class NativeSaveReload954Tests
{
    private static string Picture959(string folder,int slot)=>Path.Combine(folder,Path.ChangeExtension(Sys4NativeSaveListing.SlotFileName(slot),"STH"));
    private static FileStream PlantDamaged959(string inputs,string folder)
    {
        foreach(int slot in new[]{1,2,3,4,5,8})Plant959(inputs,folder,slot);
        byte[] whole=S.Read(Picture959(folder,8)),garbage=new byte[whole.Length];for(int n=0;n<garbage.Length;n++)garbage[n]=(byte)(n*31+5);
        File.WriteAllBytes(Picture959(folder,1),whole[..100]);File.WriteAllBytes(Picture959(folder,2),Array.Empty<byte>());File.WriteAllBytes(Picture959(folder,3),garbage);File.Delete(Picture959(folder,4));
        return new FileStream(Picture959(folder,5),FileMode.Open,FileAccess.Read,FileShare.None); // Another program.
    }
    private static void Damaged959(S.Checks c,Play956 play,Saves saves,string folder,FileStream locked,Action<Sys4CanonicalSaveOwner956.Attempt?,int,bool> saved)
    {
        var live=play.Live;string Row(int slot){try{return Surface959(live,Rows959+slot);}catch(NotSupportedException){return "undefined";}} // As for a slot without a picture.
        void Open()=>c.Check(play.Save(9,false)==null&&play.Route.Idle=="SAVE.BIN","the list is open: "+play.Route.Idle);
        Open();c.Check(Row(8)==Black959,"the intact row is shown beside the damaged ones");
        foreach(int slot in new[]{1,2,3,5})c.Check(Row(slot)==Row(4),"slot "+slot+" is left like the slot without a picture: "+Row(slot)+"/"+Row(4));
        play.Leave();locked.Dispose();
        saved(play.Save(1),1,true);string own=Pixels959(Sth959(folder,1));Open();c.Check(Row(1)==own&&own!=Black959,"after a new save the damaged slot has its picture");play.Leave();
        // Damaged while the game runs, after the headers were prepared.
        File.WriteAllBytes(Picture959(folder,8),S.Read(Picture959(folder,3)));File.WriteAllBytes(Picture959(folder,1),S.Read(Picture959(folder,1))[..1000]);
        Open();c.Check(play.Route.Idle=="SAVE.BIN","the list survives a file that is damaged later");play.Leave();
        saved(play.Save(1),1,true);
        // The user's own presentation of the same folder.
        var registry=live.Core.Registry.Surfaces;var loader=new Sys4PreparedCachedImageLoader(registry,live.Host);
        foreach(var (slot,expected) in new[]{(1,0),(2,1),(3,1),(8,1)})
        {
            var list=Sys4CanonicalSaveCaller956.Thumbnails(live,saves,1,true);using var file=list.Open(slot)!;int result=list.Load(file,Rows959+slot);
            c.Check(result==expected,"thumbnail command for slot "+slot+" answers "+result+", expected "+expected);
        }
    }
}
