#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
namespace Kamidori.Scripting
{
// 662 FIELD Config (FIELD focus15 → CONFIG17530 → CONFIG1..5 17638..17642) cold image admission. Does not
// execute scripts or write VM state. CONFIG authors one literal image load (0x1F9 17643, slot192, key local0=-1
// at 0x1D4); the pages author none. Their redraw helpers (DRAWCHP/DRAWCH/READICON, DRAWOBJ without loads) belong to
// the map-image plan; DRAWBUILD (CONFIG1 G[0]==6 branches) is not reachable from FIELD (G[0]=4) and stays unprepared.
internal sealed class Sys4CanonicalConfigImages
{
    internal const int Config=17530,Image=17643;
    internal static readonly int[] Pages={17638,17639,17640,17641,17642};
    internal bool Reused;internal long Pixels;
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Canonical Config images: "+why);}
    internal static int Plan(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
    {
        Sys4Script S(int id){Require(scripts.TryGetValue(id,out var r)&&r.NumericId==id,"prepared Config script "+id);return r!.Script;}
        var config=S(Config);
        Require(config.Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249).Select(i=>i.ByteOffset).SequenceEqual(new[]{0x1F0}),"all CONFIG image-load sites classified");
        Require(config.TryGetInstruction(0x1D4,out var key)&&key.Opcode==0x51&&key.ArgumentCount==3&&key.Argument(0).Type==9&&key.Argument(0).RawValue==0&&key.Argument(1).Type==0&&key.Argument(1).RawValue==0&&key.Argument(2).Type==0&&key.Argument(2).RawValue==1,"CONFIG local0=0-1 key recipe");
        Require(config.TryGetInstruction(0x1F0,out var load)&&load.ArgumentCount==3&&load.Argument(0).Type==0&&load.Argument(0).RawValue==Image&&load.Argument(1).Type==0&&load.Argument(1).RawValue==192&&load.Argument(2).Type==9&&load.Argument(2).RawValue==0,"CONFIG literal sheet 17643 → slot192");
        Require(config.Instructions.Where(i=>i.Opcode==3).Select(i=>(int)i.Argument(0).RawValue).SequenceEqual(Pages),"CONFIG calls pages 1..5");
        foreach(var page in Pages)Require(!S(page).Instructions.Any(i=>i.Opcode is 0x1F9 or 0x249),"page "+page+" authors no image loads");
        return Image;
    }
    internal static Sys4CanonicalConfigImages Prepare(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepareImage)
    {
        var image=Plan(scripts);var result=new Sys4CanonicalConfigImages();
        if(loader.HasVariant(image,0,false)){result.Reused=true;return result;}
        var rgba=prepareImage(image,false);result.Pixels=(long)rgba.Width*rgba.Height;
        return result;
    }
}
}
