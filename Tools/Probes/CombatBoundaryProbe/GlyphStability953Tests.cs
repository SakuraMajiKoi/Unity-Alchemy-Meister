using System.Collections;
using System.Reflection;
using System.Security.Cryptography;
using Kamidori.Scripting;
// 953: does Windows answer the same glyph query always alike? Takes the queries of
// one complete load and repeats them through the unchanged original call sequence.
// Numbers and hashes only; neither characters nor shapes are written.
internal static class GlyphStability953Tests
{
    internal static void Run(string root,string output,string request)
    {
        int seconds=int.Parse(request);const BindingFlags Hidden=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Static;
        LoadCost953Tests.Load(root,Path.Combine(output,"load"),106,0,null,null);
        var store=(Sys4GdiFontFacts953)typeof(Sys4GdiFontFacts953).GetField("idle",Hidden)!.GetValue(null)!;
        var fonts=((IEnumerable)typeof(Sys4GdiFontFacts953).GetField("fonts",Hidden)!.GetValue(store)!).Cast<object>().Select(p=>(Sys4GdiFontFacts953.Font)p.GetType().GetProperty("Value")!.GetValue(p)!).ToArray();
        var queries=fonts.Select(f=>(f.Raw,Sets:f.Outlines.GroupBy(o=>(int)((uint)o.Key>>1)).Select(g=>(Format:g.Key,Codes:g.Select(o=>(uint)(o.Key>>32)).Distinct().ToArray())).ToArray())).Where(f=>f.Sets.Length>0).ToArray();
        long total=queries.Sum(f=>f.Sets.Sum(s=>(long)s.Codes.Length)),answers=0,changed=0,passes=0,metricChanges=0;
        Console.WriteLine($"GLYPHS953 fonts={queries.Length} queries={total}");
        var seen=new Dictionary<(int,int,uint),Dictionary<string,(byte[] Gm,byte[] Bitmap,int X,int Y,long First)>>();var metrics=new Dictionary<int,HashSet<string>>();
        var watch=System.Diagnostics.Stopwatch.StartNew();
        while(watch.Elapsed.TotalSeconds<seconds)
        {
            for(int f=0;f<queries.Length;f++)foreach(var set in queries[f].Sets)
            {
                var font=Sys4PreparedNativeFont.Prepare(queries[f].Raw,set.Codes,new[]{set.Format});
                if(!metrics.TryGetValue(f,out var m))metrics.Add(f,m=new());if(m.Add(Convert.ToHexString(font.CopyTextMetrics()))&&m.Count>1){metricChanges++;Console.WriteLine($"METRIC-CHANGE953 font={f} pass={passes} ms={watch.ElapsedMilliseconds}");}
                foreach(uint code in set.Codes)
                {
                    var g=font.GetGlyph(code,set.Format);var gm=g.CopyMetrics();var bitmap=g.CopyBitmap();answers++;
                    var h=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);h.AppendData(gm);h.AppendData(bitmap);h.AppendData(BitConverter.GetBytes((set.Format==0?g.TextExtent.Width:0)));h.AppendData(BitConverter.GetBytes((set.Format==0?g.TextExtent.Height:0)));
                    string key=Convert.ToHexString(h.GetHashAndReset());h.Dispose();
                    if(!seen.TryGetValue((f,set.Format,code),out var variants))seen.Add((f,set.Format,code),variants=new());
                    if(variants.ContainsKey(key))continue;
                    variants.Add(key,(gm,bitmap,(set.Format==0?g.TextExtent.Width:0),(set.Format==0?g.TextExtent.Height:0),passes));if(variants.Count==1)continue;
                    changed++;var a=variants.Values.First();
                    if(changed<=40)Console.WriteLine($"CHANGE953 font={f} height={BitConverter.ToInt32(queries[f].Raw,0)} weight={BitConverter.ToInt32(queries[f].Raw,16)} format={set.Format} bytes={(code<256?1:2)} pass={passes} ms={watch.ElapsedMilliseconds} gm={Convert.ToHexString(a.Gm)}/{Convert.ToHexString(gm)} length={a.Bitmap.Length}/{bitmap.Length} differingBytes={(a.Bitmap.Length==bitmap.Length?a.Bitmap.Zip(bitmap).Count(p=>p.First!=p.Second):-1)} extent={a.X},{a.Y}/{(set.Format==0?g.TextExtent.Width:0)},{(set.Format==0?g.TextExtent.Height:0)}");
                }
            }
            passes++;
        }
        Console.WriteLine($"STABILITY953 passes={passes} answers={answers} changedAnswers={changed} metricChanges={metricChanges} queriesWithVariants={seen.Count(s=>s.Value.Count>1)}");
    }
}
