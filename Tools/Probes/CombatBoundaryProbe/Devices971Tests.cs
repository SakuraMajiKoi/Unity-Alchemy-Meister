#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 971: a picture that a load takes from the reserved device holds the bytes that the load would have uploaded; anything else is uploaded.
// Hashes and counts only: no picture is shown, written or described.
internal static class Devices971Tests
{
    private static int checks;private static readonly List<string> failures=new();
    private static void Check(bool ok,string why){checks++;if(!ok){failures.Add(why);Console.WriteLine("FAIL "+why);}}
    private static Sys4RasterDevices971.Picture P(int id,uint key,int edge)=>new(id,key,edge);
    private static bool Until(Func<bool> done,int ms=8000){var w=Stopwatch.StartNew();while(!done()){if(w.ElapsedMilliseconds>ms)return false;Thread.Sleep(5);}return true;}
    internal static void Run(string root,string output)
    {
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"mods"),Path.Combine(output,"remaster"));
        var parameters=Sys4CanonicalDeviceStack.QueryParameters();
        // The first pictures of the archive table that decode, and one that is larger than a tile.
        var ids=new List<int>();var images=new Dictionary<int,Sys4NativeImageRgba>();
        for(int id=0;id<vfs.ArchiveEntryCount&&ids.Count<24;id+=37)
        {
            if(!vfs.GetNumericLogicalId(id).EndsWith(".AGF",StringComparison.OrdinalIgnoreCase))continue;
            try{var image=Sys4NativeImageRgba.DecodeKept963(vfs.ResolveNumeric(id),32);if(image.Pixels.Length>8<<20)continue;images.Add(id,image);ids.Add(id);}catch(Exception e)when(e is InvalidDataException or NotSupportedException or FileNotFoundException){}
        }
        Check(ids.Count==24&&images.Values.Any(i=>Math.Max(i.Width,i.Height)>256),"24 pictures, one of them larger than a tile: "+ids.Count);
        var plan=ids.SelectMany((id,n)=>n%3==0?new[]{P(id,0,0),P(id,0,256)}:n%3==1?new[]{P(id,0,0),P(id,0x80FF00FF,0)}:new[]{P(id,0,256)}).ToArray();
        // What a load uploads without any reserve.
        byte[] Pixels(Sys4PreparedTargetRaster r,ulong key){var t=r.PreparedSource(key);var b=new byte[t.Width*t.Height*4];r.ReadSource(key,t,b);return b;}
        void Put(Sys4PreparedTargetRaster r,ulong key,Sys4RasterDevices971.Picture p)=>r.PreparePicture971(key,p.Resource,images[p.Resource],p.PackedKey,p.Edge);
        var other=new[]{P(ids[2],0x80FF00FF,256),P(ids[0],0,128),P(ids[1],0x8000FF00,0)}; // same files, another key or tile size
        var expected=new List<byte[]>();
        Sys4RasterDevices971.DiagnosticOff971=true;
        using(var plain=new Sys4PreparedTargetRaster(parameters,1,0)){ulong k=1;foreach(var p in plan.Concat(other)){Put(plain,k,p);expected.Add(Pixels(plain,k++));}Check(plain.AdoptedPictures971==0,"without a reserve nothing is taken");}
        Sys4RasterDevices971.DiagnosticOff971=false;Check(Sys4RasterDevices971.Made==0,"and no device thread was used");
        object first=new(),second=new();int planned=0;
        void Reserve(object origin,Sys4RasterDevices971.Picture[]? pictures=null)=>Sys4RasterDevices971.Prepare(parameters,1,0,vfs,origin,()=>{planned++;return pictures??plan;});
        bool Filled(){var fields=typeof(Sys4RasterDevices971).GetField("reserve",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)!.GetValue(null);
            return fields!=null&&((ManualResetEventSlim)fields.GetType().GetField("Done",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!.GetValue(fields)!).IsSet;}
        Sys4PreparedTargetRaster Load(string name,int adopted,bool wait=true)
        {
            if(wait)Check(Until(Filled),name+": the reserve is filled");
            var r=Sys4PreparedTargetRaster.CreateCanonical971(parameters,1,0);ulong k=1;int bad=0,n=0;foreach(var p in plan){Put(r,k,p);if(!Pixels(r,k++).AsSpan().SequenceEqual(expected[n++]))bad++;}
            Check(bad==0,name+": pictures with other bytes: "+bad);if(adopted>=0)Check(r.AdoptedPictures971==adopted,name+": taken from the reserve "+r.AdoptedPictures971+" of "+adopted);
            foreach(var p in other){int before=r.AdoptedPictures971;Put(r,k,p);Check(r.AdoptedPictures971==before&&Pixels(r,k++).AsSpan().SequenceEqual(expected[n++]),name+": another key or tile size is made anew");}
            int again=r.AdoptedPictures971;Put(r,k,plan[0]);Check(r.AdoptedPictures971==again&&Pixels(r,k).AsSpan().SequenceEqual(expected[0])&&r.PreparedSource(k)!=r.PreparedSource(1),name+": a second source of the same picture has a texture of its own");
            r.SealPictures971();Check(r.Pictures971!.Take(plan.Length).SequenceEqual(plan),name+": the list for the next load");return r;
        }
        Reserve(first);Reserve(first);var one=Load("first",plan.Length);Check(planned==1,"the same question again keeps the reserve");
        // A load that is refused: its candidate ends, the running device and its pictures stay.
        Reserve(second);using(var refused=Load("refused",plan.Length)){}
        Check(!Sys4RasterDevices971.Waiting&&Sys4RasterDevices971.Made-Sys4RasterDevices971.Ended==1,"after a refused load only the running device lives");
        Check(Enumerable.Range(0,plan.Length).All(n=>Pixels(one,(ulong)n+1).AsSpan().SequenceEqual(expected[n])),"and its pictures are unchanged");
        // The next load replaces the running session: the old device has ended when the scope has.
        Reserve(first);var two=Load("second",plan.Length);int ended=Sys4RasterDevices971.Ended;using(Sys4RasterDevices971.Handover())one.Dispose();
        Check(Sys4RasterDevices971.Ended==ended+1,"the replaced device has ended with the handover");Check(Enumerable.Range(0,plan.Length).All(n=>Pixels(two,(ulong)n+1).AsSpan().SequenceEqual(expected[n])),"and the new one keeps its pictures");
        // Confirmed at once, other parameters, another origin, a broken plan, no reserve.
        Reserve(second);var quick=Load("at once",-1,false);quick.Dispose();
        var narrow=parameters;object boxed=narrow;var word=typeof(Sys4NativeDeviceParameters).GetFields(System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Public).First(f=>f.Name.Contains("Width"));
        word.SetValue(boxed,Convert.ChangeType(Convert.ToInt64(word.GetValue(boxed))-32,word.FieldType));narrow=(Sys4NativeDeviceParameters)boxed;
        Sys4RasterDevices971.Prepare(narrow,1,0,vfs,first,()=>plan);Load("other parameters",0).Dispose();
        ended=Sys4RasterDevices971.Ended;Reserve(first);Check(Until(Filled),"filled");Reserve(second);Check(Until(()=>Sys4RasterDevices971.Ended==ended+1)&&Until(Filled),"another session's reserve replaces the old one");Load("replaced",plan.Length).Dispose();
        int failed=Sys4RasterDevices971.Failures;Sys4RasterDevices971.Prepare(parameters,1,0,vfs,first,()=>throw new InvalidOperationException("test"));Load("broken plan",0).Dispose();Check(Sys4RasterDevices971.Failures==failed+1,"a broken plan is reported once");
        Load("no reserve",0,false).Dispose();
        // Nobody confirms: the reserve ends by itself.
        Sys4RasterDevices971.IdleMilliseconds=150;Reserve(first);Check(Until(()=>Sys4RasterDevices971.Waiting)&&Until(()=>!Sys4RasterDevices971.Waiting),"an unused reserve ends");Sys4RasterDevices971.IdleMilliseconds=60000;
        // The end of the session takes a waiting reserve with it.
        Reserve(first);Check(Until(Filled),"filled");two.Dispose();Check(!Sys4RasterDevices971.Waiting&&Sys4RasterDevices971.Made==Sys4RasterDevices971.Ended,"no device is left: made "+Sys4RasterDevices971.Made+" ended "+Sys4RasterDevices971.Ended);
        Console.WriteLine("DEVICES971 checks="+checks+" failures="+failures.Count+" pictures="+plan.Length+" made="+Sys4RasterDevices971.Made+" ended="+Sys4RasterDevices971.Ended);
        if(failures.Count!=0)Environment.ExitCode=1;
    }
}
