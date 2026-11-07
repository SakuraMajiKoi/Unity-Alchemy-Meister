using System.Diagnostics;
using System.Reflection;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class ImageKey931Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("ImageKey931: "+why);}
        var raw=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
        NativeImageRgbaTests.Run(Sys4CanonicalRegisteredSources.Read(raw).Guard(raw),output);
        // Synthetic BMP32 includes every alpha and each byte value in RGB,
        // hidden RGB, transparent black, opaque and partial-alpha pixels.
        byte[] Bitmap(int width,int height)
        {
            var bytes=new byte[checked(54+width*height*4)];bytes[0]=(byte)'B';bytes[1]=(byte)'M';
            void I(int at,int value)=>BitConverter.GetBytes(value).CopyTo(bytes,at);
            I(2,bytes.Length);I(10,54);I(14,40);I(18,width);I(22,height);bytes[26]=1;bytes[28]=32;
            for(int i=0;i<width*height;i++)
            {int at=54+i*4;bytes[at]=(byte)(i>>8);bytes[at+1]=(byte)i;bytes[at+2]=(byte)(i>>16);bytes[at+3]=(byte)(i>>4);}
            return bytes;
        }
        var data=Bitmap(1024,576);var image=Sys4NativeImageRgba.Decode(data,32);
        var before=(byte[])image.Pixels.Clone();var keyed=image.WithColorKey(0);
        Check(keyed.AsSpan().SequenceEqual(before),"zero-key exact identity over varied ARGB values");
        Check(!ReferenceEquals(keyed,image.Pixels),"fresh independent result");
        keyed[0]^=255;Check(image.Pixels.AsSpan().SequenceEqual(before),"mutating result cannot alter source");
        image.Pixels[1]^=255;Check(keyed[1]==before[1],"mutating source cannot alter prior result");image.Pixels[1]^=255;
        Check(image.WithColorKey(0).AsSpan().SequenceEqual(before),"repeated call sees unmodified source");
        string baseline=Path.Combine(root,"Tools/Artifacts/Save930/HeadlessB/Build/CombatBoundaryProbe.dll");
        var context=new AssemblyLoadContext("unmodified930-image-key",isCollectible:true);
        var assembly=context.LoadFromAssemblyPath(baseline);
        Check(!ReferenceEquals(assembly,typeof(ImageKey931Tests).Assembly),"baseline is separately loaded frozen930 binary");
        var type=assembly.GetType("Kamidori.Scripting.Sys4NativeImageRgba",throwOnError:true)!;
        var old=type.GetMethod("Decode",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,new object[]{data,32})!;
        var oldKey=(Func<uint,byte[]>)type.GetMethod("WithColorKey",BindingFlags.Instance|BindingFlags.NonPublic)!.CreateDelegate(typeof(Func<uint,byte[]>),old);
        foreach(uint key in new[]{0u,0xff000000u,0xff112233u,0x80112233u,0x00000001u,uint.MaxValue})
            Check(image.WithColorKey(key).AsSpan().SequenceEqual(oldKey(key)),"exact frozen930 output for zero and nonzero keys");
        // Isolated .NET microbenchmark only, not a frame/loading claim.
        double Measure(Func<uint,byte[]> f)
        {var watch=Stopwatch.StartNew();int sink=0;for(int n=0;n<8;n++){var bytes=f(0);sink^=bytes[0];GC.KeepAlive(bytes);}GC.KeepAlive(sink);return watch.Elapsed.TotalMilliseconds;}
        Measure(oldKey);Measure(image.WithColorKey);
        var times=new List<object>();var oldTimes=new List<double>();var newTimes=new List<double>();
        for(int n=0;n<7;n++)
        {
            double a,b;if((n&1)==0){a=Measure(oldKey);b=Measure(image.WithColorKey);}else{b=Measure(image.WithColorKey);a=Measure(oldKey);}
            oldTimes.Add(a);newTimes.Add(b);times.Add(new{trial=n,oldMs=a,currentMs=b,iterations=8});
        }
        oldTimes.Sort();newTimes.Sort();context.Unload();
        string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        File.WriteAllText(Path.Combine(output,"image-key931.json"),JsonSerializer.Serialize(new{status="PASS_BYTE_EXACT_ZERO_KEY_FAST_PATH",checks,
            fixturePixels=1024*576,baselineAssemblySha256=Hash(File.ReadAllBytes(baseline)),sourcePixelSha256=Hash(before),times,
            oldMedianMs=oldTimes[3],currentMedianMs=newTimes[3],
            scope="Existing native32 image decoder fixtures and two prior admitted original first-battle images, synthetic full-alpha/hidden-RGB identity and independent-array mutation checks; direct frozen930 separate-assembly comparison across six keys. Microbenchmark is .NET only, no Unity/loading/native timing claim; no protected scene/CG/voice content or frames saved/viewed."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS931 exact image-key output/isolation;checks={checks};microbenchmark old={oldTimes[3]:F3}ms/current={newTimes[3]:F3}ms per8;actual loading unverified");
    }
}
