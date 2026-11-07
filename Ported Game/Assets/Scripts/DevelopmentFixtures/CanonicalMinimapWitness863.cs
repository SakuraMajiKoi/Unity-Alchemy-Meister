#nullable enable
using System;
using System.IO;
using System.Security.Cryptography;
using Kamidori.Scripting;
namespace Kamidori.Runtime.Fixtures
{
// Diagnostic only: current game-owned Field buffer and authored minimap records.
// Never infers visible absence from a flag or from a final two-click frame.
internal static class CanonicalMinimapWitness863
{
    internal sealed class Snapshot
    {
        public int Flags,ActiveRecords,FirstRecord,RecordSpan,X,Y,Width,Height,NativePresents;
        public bool Hidden;
        public string FullSha256="",RegionSha256="";
        public double CaptureMilliseconds;
        public uint BackdropFlags,BackdropArgb,BackdropTargetArgb;
        public int BackdropSource;
        public bool CanvasDefined,CanvasAllWhite,BackdropPresent,SavedBackdropPresent,CanCheckUniformBackdrop,UniformBackdrop;
        public int[] FirstCurrentIds=Array.Empty<int>();
        public ulong CanvasVersion;
        public byte[] CanvasFirstPixel=Array.Empty<byte>();
        public override string ToString()=>"hidden="+Hidden+" flags="+Flags+" activeRecords="+ActiveRecords+" first="+FirstRecord+" count="+RecordSpan+" x="+X+" y="+Y+" width="+Width+" height="+Height+" presents="+NativePresents+" sha256="+FullSha256+" regionSha256="+RegionSha256+" backdropPresent="+BackdropPresent+" savedBackdropPresent="+SavedBackdropPresent+" backdropFlags="+BackdropFlags.ToString("X")+" backdropSource="+BackdropSource+" backdropArgb="+BackdropArgb.ToString("X8")+" backdropTargetArgb="+BackdropTargetArgb.ToString("X8")+" canvasDefined="+CanvasDefined+" canvasAllWhite="+CanvasAllWhite+" uniformBackdrop="+UniformBackdrop+" canCheckUniformBackdrop="+CanCheckUniformBackdrop+" canvasVersion="+CanvasVersion+" canvasPixel="+BitConverter.ToString(CanvasFirstPixel)+" captureMs="+CaptureMilliseconds.ToString("R",System.Globalization.CultureInfo.InvariantCulture);
    }
    internal static Snapshot Capture(Sys4CanonicalSession session,Sys4Script field,string directory,string stage)
    {
        var watch=System.Diagnostics.Stopwatch.StartNew();var vm=session.Core.Vm;
        if(vm.NativeRestoreActiveSource857!="FIELD.BIN"||!vm.TryGetGlobalInteger(0,out int mode)||mode!=Sys4CanonicalRestoreModes837.Field855||
            !field.TryGetInstruction(0x2B9D8,out var draw)||draw.Opcode!=0x1FB||draw.ArgumentCount!=8||
            !field.TryGetInstruction(0x2BCB0,out var erase)||erase.Opcode!=0x1F7||erase.ArgumentCount!=2||
            !field.TryGetInstruction(0xA944,out var set)||set.Opcode!=0x135||set.Argument(0).Type!=3||set.Argument(1).Type!=0||set.Argument(1).RawValue!=8)
            throw new InvalidOperationException("Minimap witness requires authenticated live Field and authored draw/erase sites.");
        int Literal(Sys4Argument a)=>a.Type==0?unchecked((int)a.RawValue):throw new InvalidOperationException("Minimap witness expected an authored integer literal.");
        int Global(Sys4Argument a)=>a.Type==3&&vm.TryGetGlobalInteger(a.RawValue,out int value)?value:throw new InvalidOperationException("Minimap witness expected a known authored global.");
        if(!vm.TryGetGlobalInteger(set.Argument(0).RawValue,out int flags))throw new InvalidOperationException("Minimap flags missing.");
        var r=new Snapshot{Flags=flags,Hidden=(flags&(1<<Literal(set.Argument(1))))!=0,FirstRecord=Literal(erase.Argument(0)),RecordSpan=Literal(erase.Argument(1)),X=Literal(draw.Argument(6)),Y=Literal(draw.Argument(7)),Width=Global(draw.Argument(4)),Height=Global(draw.Argument(5)),NativePresents=session.RestoreNativePresents827};
        if(r.FirstRecord!=Literal(draw.Argument(0))||r.RecordSpan<=0||r.X<0||r.Y<0||r.Width<=0||r.Height<=0||r.X+r.Width>Sys4CanonicalDeviceStack.Width||r.Y+r.Height>Sys4CanonicalDeviceStack.Height)
            throw new InvalidOperationException("Minimap witness source geometry/range differs.");
        for(int n=0;n<r.RecordSpan;n++)if(session.Core.Registry.QueryActiveSource(checked(r.FirstRecord+n))!=-1)r.ActiveRecords++;
        // DRAWMAP@438 creates background record0, using the SYSTEM4 shared
        // canvas. Read-only diagnostics; undefined bytes are never inspected.
        r.FirstCurrentIds=new int[Math.Min(16,session.Core.Registry.Count)];
        for(int n=0;n<session.Core.Registry.Count;n++){int id=session.Core.Registry.IdAt(n);if(n<r.FirstCurrentIds.Length)r.FirstCurrentIds[n]=id;if(id==0)r.BackdropPresent=true;}
        var saved=vm.NativeSavedRecordGraph723!.Input;for(int n=0;n<saved.Count;n++)if(saved.IdAt(n)==0)r.SavedBackdropPresent=true;
        r.BackdropSource=Kamidori.Runtime.AuthoredStartupSurface.SharedCanvasId;
        if(r.BackdropPresent){var backdrop=session.Core.Registry.RequireExisting(0);r.BackdropFlags=backdrop.Word(0);r.BackdropSource=unchecked((int)backdrop.Word(4));r.BackdropArgb=backdrop.Word(0x60);r.BackdropTargetArgb=backdrop.Word(0x64);}
        if(!session.Core.Registry.Surfaces.TryReadTextSource(r.BackdropSource,out var geometry)||geometry==null)throw new InvalidOperationException("Field backdrop source missing.");
        var content=session.Host.RequireCurrentSourceForRead(r.BackdropSource,geometry);r.CanvasDefined=content.Token.PixelsDefined;r.CanvasVersion=content.Token.ContentVersion;
        if(r.CanvasDefined){var pixels=new byte[checked(geometry.Width*geometry.Height*4)];session.Raster.ReadSource(content.Key,content.Token,pixels);r.CanvasFirstPixel=new byte[4];Array.Copy(pixels,r.CanvasFirstPixel,4);r.CanvasAllWhite=true;for(int n=0;n<pixels.Length;n++)if(pixels[n]!=255){r.CanvasAllWhite=false;break;}}
        var raw=new byte[checked(Sys4CanonicalDeviceStack.Width*Sys4CanonicalDeviceStack.Height*4)];session.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,raw);
        var region=new byte[checked(r.Width*r.Height*4)];
        for(int y=0;y<r.Height;y++)Array.Copy(raw,checked(((r.Y+y)*Sys4CanonicalDeviceStack.Width+r.X)*4),region,y*r.Width*4,r.Width*4);
        r.CanCheckUniformBackdrop=r.BackdropPresent&&r.CanvasAllWhite&&(r.BackdropArgb>>24)==255;r.UniformBackdrop=r.CanCheckUniformBackdrop;
        if(r.CanCheckUniformBackdrop)for(int n=0;n<region.Length;n+=4)if(region[n]!=(byte)(r.BackdropArgb>>16)||region[n+1]!=(byte)(r.BackdropArgb>>8)||region[n+2]!=(byte)r.BackdropArgb||region[n+3]!=255){r.UniformBackdrop=false;break;}
        using(var sha=SHA256.Create()){r.FullSha256=BitConverter.ToString(sha.ComputeHash(raw)).Replace("-","").ToLowerInvariant();r.RegionSha256=BitConverter.ToString(sha.ComputeHash(region)).Replace("-","").ToLowerInvariant();}
        if(directory.Length!=0){Directory.CreateDirectory(directory);using var file=new FileStream(Path.Combine(directory,"minimap863-"+stage+".rgba"),FileMode.CreateNew);file.Write(raw,0,raw.Length);}
        r.CaptureMilliseconds=watch.Elapsed.TotalMilliseconds;return r;
    }
}
}
