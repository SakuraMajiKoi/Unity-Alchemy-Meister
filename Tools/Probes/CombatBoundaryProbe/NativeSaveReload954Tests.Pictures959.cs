using System.Diagnostics;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using S=NativeSharedSave952Tests;
using Saves=Kamidori.Runtime.Sys4DevelopmentSaves956;

// 959: which pictures the authored save list shows. SAVE@6C5C loads the picture
// of each row into surface 196+row; the test reads those surfaces and compares
// hashes. No picture is stored or shown. Slot 8 is a planted save with a generated
// picture: without proof of its origin the menu must keep it black.
internal static partial class NativeSaveReload954Tests
{
    private const int Rows959=196;
    private static readonly string Black959=S.Sha(Sys4NativeSaveThumbnail955.Decode(Sys4NativeSaveThumbnail955.BlackFile()));
    private static byte[] Sth959(string folder,int slot)=>S.Read(Path.Combine(folder,Path.ChangeExtension(Sys4NativeSaveListing.SlotFileName(slot),"STH")));
    private static string Pixels959(byte[] sth)=>S.Sha(Sys4NativeSaveThumbnail955.Decode(sth));
    private static string Surface959(Sys4CanonicalSession s,int slot)
    {
        if(!s.Core.Registry.Surfaces.TryReadTextSource(slot,out var geometry)||geometry==null)return "none";
        if(geometry.Width!=Sys4NativeSaveThumbnail955.Width||geometry.Height!=Sys4NativeSaveThumbnail955.Height)return "size";
        var (key,token)=s.Host.RequireCurrentSourceForRead(slot,geometry);var pixels=new byte[Sys4NativeSaveThumbnail955.PixelBytes];
        try{s.Raster.ReadSource(key,token,pixels);}catch(InvalidOperationException){return "undefined";}
        return S.Sha(pixels);
    }
    private static void Plant959(string inputs,string folder,int slot)
    {
        File.Copy(Path.Combine(inputs,"SAVE","SAVE05.DAT"),Path.Combine(folder,Sys4NativeSaveListing.SlotFileName(slot)));
        var picture=Sys4NativeSaveThumbnail955.BlackFile();for(int n=picture.Length-Sys4NativeSaveThumbnail955.Width*Sys4NativeSaveThumbnail955.Height*3;n<picture.Length;n++)picture[n]=(byte)(n*7+n/1152);
        File.WriteAllBytes(Path.Combine(folder,Path.ChangeExtension(Sys4NativeSaveListing.SlotFileName(slot),"STH")),picture);
    }

    private static void Pictures959(S.Checks c,Play956 play,Saves saves,string folder,Action<Sys4CanonicalSaveOwner956.Attempt?,int,bool> saved)
    {
        var live=play.Live;var vm=play.Vm;string planted=Pixels959(Sth959(folder,8));
        string Row(int slot)=>Surface959(live,Rows959+slot%10);
        // Opens the menu on the page of an empty slot and answers its question with No.
        void Open(int empty)=>c.Check(play.Save(empty,false)==null&&play.Route.Idle=="SAVE.BIN","the list is open on the page of slot "+empty+": "+play.Route.Idle);
        byte[] Frame(){live.BeginNextNativeRestoreWitness829();int mark=live.RestoreNativePresents827;play.Drive(()=>live.RestoreNativePresents827>mark&&live.RestoreFirstFrame828.Length!=0,_=>{},"list frame");return live.RestoreFirstFrame828.ToArray();}
        Open(9);c.Check(planted!=Black959&&Row(8)==Black959,"a file that this process did not write stays black");
        c.Check(saves.ShownPicture959(8)==null&&saves.ShownPicture959(7)==null,"no proof before a save");var empty=Frame();
        saved(play.Save(7),7,false);string first=Pixels959(Sth959(folder,7));
        Open(9);c.Check(first!=Black959&&Row(7)==first,"the own picture is shown, byte for byte: "+(Row(7)==Black959?"black":Row(7)[..8])+" expected "+first[..8]);
        c.Check(Row(8)==Black959,"the planted slot is still black beside it");
        var shown=Frame();c.Check(!shown.AsSpan().SequenceEqual(empty),"the list on the screen has changed");
        c.Check(vm.NativeSaveThumbnail735!.PictureSources959==1,"one source for one picture: "+vm.NativeSaveThumbnail735.PictureSources959);
        play.Leave();play.Session.Synthesize();saved(play.Save(7),7,true);string second=Pixels959(Sth959(folder,7));
        Open(9);c.Check(second!=first&&Row(7)==second,"after overwriting the list shows the new picture");
        play.Leave();
        // The same slot with other bytes: the proof belongs to the file, not to the slot number.
        string own=Path.Combine(folder,"SAVE07.STH");var kept=S.Read(own);File.WriteAllBytes(own,Sth959(folder,8));
        Open(9);c.Check(Row(7)==Black959,"a replaced file is black again");play.Leave();File.WriteAllBytes(own,kept);
        // A picture that the filter hides is written black and never recorded.
        var host=live.Host;var records=host.SuppressPhysicalRecords691;host.SuppressPhysicalRecords691=()=>true;
        try{c.Check(play.Save(6) is{Result:0,Black:true}&&saves.ShownPicture959(6)==null&&saves.ShownPicture959(7)!=null,"a black picture gives no proof");}finally{host.SuppressPhysicalRecords691=records;}
        // From the command line to the picture, for the lists of the own and of the imported folder. Slot 8 is hidden only by the player's filter (user decision 2026-12-24; before: in every line without the user's pictures option).
        play.Leave();string[] manual={"--canonical-field-development","--canonical-title-development","--canonical-title-restore835-manual",Saves.Flag},guarded={"--canonical-title-development","--canonical-title-restore836-startup-test",Saves.RootFlag+folder,Saves.TestFlag+"load:7"};
        var registry=live.Core.Registry.Surfaces;
        Sys4NativeSaveThumbnail735 List(string[] line,Func<int,string?> proved)
        {
            var loader=new Sys4PreparedCachedImageLoader(registry,live.Host);var list=new Sys4NativeSaveThumbnail735(folder,1,registry,loader);var payloads=new Dictionary<(int,int),Sys4PreparedRecordRasterHost.PreparedSourcePayload>();
            list.Prepare((token,header)=>{if(!payloads.TryGetValue((header.Width,header.Height),out var payload)){var black=new byte[header.Width*header.Height*4];for(int n=3;n<black.Length;n+=4)black[n]=255;var id=live.Keys.Next();live.Raster.PrepareSource(id,header.Width,header.Height,header.Width,black);payloads[(header.Width,header.Height)]=payload=live.Host.PrepareSourcePayload(id,live.Raster.PreparedSource(id),header.Width);}loader.PrepareQuarantined693(token,header.Width,header.Height,header.Sha256,payload);});
            Sys4CanonicalSaveCaller956.ShowPictures959(list,live,loader,Saves.PictureRule959(Saves.ReadRequest(line)!,proved));return list;
        }
        void Shows(Sys4NativeSaveThumbnail735 list,int slot,string expected,string what){using var file=list.Open(slot)!;int result=list.Load(file,Rows959+slot);c.Check(result==0&&Row(slot)==expected,what+" slot "+slot+": "+(Row(slot)==Black959?"black":"picture"));}
        const string filter="--registered-scene-safety";
        foreach(var (line,id) in new[]{(guarded.Append(filter).ToArray(),"test with the filter"),(manual.Append(filter).ToArray(),"manual with the filter"),(manual.Append(filter).Append("--canonical-original-slot=5").ToArray(),"manual with the filter and an original slot")})
        {
            var own959=List(line,saves.ShownPicture959);Shows(own959,8,Black959,id+", own folder,");Shows(own959,7,second,id+", own folder,");
            var imported=List(line,_=>null);Shows(imported,8,Black959,id+", imported folder,");Shows(imported,7,Black959,id+", imported folder,");
        }
        foreach(var line in new[]{guarded,manual,manual.Append(Saves.PicturesFlag).Append("--canonical-original-slot=5").ToArray()})Shows(List(line,_=>null),8,planted,"without the filter, imported folder,");
        var user=List(manual,saves.ShownPicture959);
        double worst=0;foreach(int slot in new[]{8,7,8}){using var file=user.Open(slot)!;var clock=Stopwatch.StartNew();int result=user.Load(file,Rows959+slot);worst=Math.Max(worst,clock.Elapsed.TotalMilliseconds);c.Check(result==0&&Row(slot)==(slot==8?planted:second),"the user sees slot "+slot);}
        c.Check(user.PictureSources959==2&&user.Pictures959==3,"a repeated picture is prepared once");Console.WriteLine("959 worst picture load "+worst.ToString("F2",System.Globalization.CultureInfo.InvariantCulture)+" ms");
        string proof=saves.ShownPicture959(7)!;saves.Finish(true);c.Check(saves.ShownPicture959(7)==proof&&proof==S.Sha(Sth959(folder,7)),"the proof outlives 009 inside this process");
    }
}
