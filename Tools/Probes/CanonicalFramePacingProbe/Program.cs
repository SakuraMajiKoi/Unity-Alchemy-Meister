using System.Diagnostics;
using System.Text.Json;
using Kamidori.Editor;

if(args.Length != 1) throw new ArgumentException("Fresh result directory required");
var output = Path.GetFullPath(args[0]);
if(!Directory.Exists(output) || Directory.EnumerateFileSystemEntries(output).Any()) throw new InvalidOperationException("Existing empty output directory required");
var checks=0; var stamps=new List<object>();
void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException(name);}
long Capture(CanonicalProbeFramePacer pacer,bool unpaced,string name)
{
    var before=Stopwatch.GetTimestamp();var returned=pacer.WaitForNext(unpaced);var after=Stopwatch.GetTimestamp();
    Check(before<=returned&&returned<=after,name+" fabricated or backdated timestamp");
    stamps.Add(new{name,unpaced,before,returned,after,waitMs=(after-before)*1000.0/Stopwatch.Frequency});
    return returned;
}
var p=new CanonicalProbeFramePacer();
var first=Capture(p,false,"first");var second=Capture(p,false,"next deadline");
Check(second-first>=(long)(Stopwatch.Frequency/60.0),"initial deadline returned early");
Thread.Sleep(80); // Explicit synthetic missed-deadline fixture, no game clock.
Capture(p,false,"after missing slots");Capture(p,false,"following live deadline");
var reset=Capture(p,true,"unpaced immediate rebase");var rebased=Capture(p,false,"after rebase");
Check(rebased-reset>=(long)(Stopwatch.Frequency/60.0),"unpaced branch failed to rebase following deadline");
p=new CanonicalProbeFramePacer();var origin=Capture(p,true,"series0");long last=origin;
for(int i=1;i<32;i++)last=Capture(p,false,"series"+i);
Check(last-origin>=(long)(31*Stopwatch.Frequency/60.0),"normal series ran ahead of real deadlines");
var result=new{status="PASS",checks,returnedStamps=stamps.Count,spanMeanMs=(last-origin)*1000.0/Stopwatch.Frequency/31,stamps,
    scope="Exact linked editor pacer actual wall timestamps, first/normal/missed/unpaced-rebase paths; synthetic fixture only, no Unity/native/game cadence acceptance"};
using(var f=new FileStream(Path.Combine(output,"result.json"),FileMode.CreateNew,FileAccess.Write))JsonSerializer.Serialize(f,result,new JsonSerializerOptions{WriteIndented=true});
Console.WriteLine($"PASS {checks} checks / {stamps.Count} actual timestamps");
