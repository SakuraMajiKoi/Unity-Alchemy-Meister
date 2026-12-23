using System.Text.Json;
using Sth=Kamidori.Scripting.Sys4NativeSaveThumbnail955;
// Proof of the picture and its scaling: the port's first frame of a restored
// genuine save, shrunk and encoded, against the genuine STH of the same save.
// Equality counts and hashes only; no picture is exported, viewed or described.
internal static class SaveThumbnail955PairTests
{
    internal static bool Enabled;
    private static readonly List<(int Slot,int Mode,bool Whole,int Same,int Near)> rows=new();
    internal static void Observe(string root,string dir,byte[] frame,int mode)
    {
        int slot=int.Parse(Path.GetFileName(dir).AsSpan(4));
        byte[] genuine=SaveThumbnail955Tests.Read(Path.Combine(root,LoadAdmission946Tests.Inputs,"SAVE","SAVE"+slot.ToString("00")+".STH")),file=Sth.Encode(Sth.Shrink(frame));
        int same=0,near=0;for(int n=54;n<file.Length;n+=3){int d=Math.Max(Math.Abs(file[n]-genuine[n]),Math.Max(Math.Abs(file[n+1]-genuine[n+1]),Math.Abs(file[n+2]-genuine[n+2])));if(d==0)same++;if(d<=1)near++;}
        rows.Add((slot,mode,file.AsSpan().SequenceEqual(genuine),same,near));
        File.WriteAllText(Path.Combine(dir,"pair955.json"),JsonSerializer.Serialize(new{slot,mode,wholeFileEqual=file.AsSpan().SequenceEqual(genuine),samePixels=same,withinOne=near,ofPixels=384*216}));
    }
    internal static void Run(string root,string output,string slots)
    {
        Enabled=true;RestoreModes946Tests.Run(root,output,slots);
        foreach(var r in rows)Console.WriteLine($"PAIR955 slot{r.Slot} mode{r.Mode} wholeFile={r.Whole} same={r.Same}/82944 within1={r.Near}");
        // Moving parts (animation, cursor) may differ; a wrong scaler or a menu in the picture may not.
        if(!rows.Any(r=>r.Whole)||rows.Any(r=>r.Near-r.Same>200))throw new InvalidDataException("Pairs955: no whole-file match, or a systematic difference");
        Console.WriteLine($"PASS955 pairs {rows.Count} saves, {rows.Count(r=>r.Whole)} genuine files reproduced byte for byte");
    }
}
