#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
namespace Kamidori.Scripting
{
// 663 listing-only Save/Load (FIELD focus13/14 → SAVE17529) cold image admission. Does not execute scripts or write
// VM state. SAVE authors two literal image loads (0x1F9, slot192, key local2C2 = 0-1): 17721 at 0x58B8 in the screen
// setup routine (label 1618), and 17479 at 0x2DCC inside the Save commit (label B41, G[0]==6 studio branch). The
// commit is blocked by the development listing guard and unreachable from FIELD (G[0]=4). A third, dynamic load at
// 0x312C (source from table G[FEC76] into slot42) also lies in the Save commit after the 0x2F14 capture. Only 17721
// is prepared.
internal sealed class Sys4CanonicalSaveImages
{
    internal const int Save=17529,Image=17721,CommitImage=17479;
    internal bool Reused;internal long Pixels;
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Canonical Save images: "+why);}
    private static bool Load(Sys4Script s,int recipe,int at,int image)=>
        s.TryGetInstruction(recipe,out var key)&&key.Opcode==0x51&&key.ArgumentCount==3&&key.Argument(0).Type==9&&key.Argument(0).RawValue==0x2C2&&key.Argument(1).Type==0&&key.Argument(1).RawValue==0&&key.Argument(2).Type==0&&key.Argument(2).RawValue==1
        &&s.TryGetInstruction(at,out var load)&&load.Opcode==0x1F9&&load.ArgumentCount==3&&load.Argument(0).Type==0&&load.Argument(0).RawValue==(uint)image&&load.Argument(1).Type==0&&load.Argument(1).RawValue==192&&load.Argument(2).Type==9&&load.Argument(2).RawValue==0x2C2;
    internal static int Plan(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts)
    {
        Require(scripts.TryGetValue(Save,out var r)&&r.NumericId==Save,"prepared SAVE script");var s=r!.Script;
        Require(s.Instructions.Where(i=>i.Opcode is 0x1F9 or 0x249).Select(i=>(int)i.ByteOffset).SequenceEqual(new[]{0x2DCC,0x312C,0x58B8}),"all SAVE image-load sites classified");
        Require(s.TryGetInstruction(0x312C,out var dynamicLoad)&&dynamicLoad.ArgumentCount==3&&dynamicLoad.Argument(1).Type==0&&dynamicLoad.Argument(1).RawValue==42,"SAVE commit dynamic load (blocked) into slot42");
        Require(Load(s,0x589C,0x58B8,Image),"SAVE setup literal 17721 → slot192 key local2C2=-1");
        Require(Load(s,0x2DB0,0x2DCC,CommitImage),"SAVE commit literal 17479 (blocked, G[0]==6)");
        return Image;
    }
    internal static Sys4CanonicalSaveImages Prepare(IReadOnlyDictionary<int,Sys4ResolvedScript> scripts,Sys4PreparedCachedImageLoader loader,Func<int,bool,Sys4NativeImageRgba> prepareImage)
    {
        var image=Plan(scripts);var result=new Sys4CanonicalSaveImages();
        if(loader.HasVariant(image,0,false)){result.Reused=true;return result;}
        var rgba=prepareImage(image,false);result.Pixels=(long)rgba.Width*rgba.Height;
        return result;
    }
}
}
