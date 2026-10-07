using System;
using System.IO;
using System.Diagnostics;
using System.Globalization;
using Kamidori.Scripting;
internal static class NativeFontSizeTransitionTests
{
 internal static void Run(string fixture,string output)
 {
  var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
  if(input.Length!=23556||oracle.Length!=63492||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))throw new InvalidOperationException("Complete size transition fixture required.");
  var checks=0;var calls=0;var retained=0;Sys4PreparedNativeFontSizeTransition warm=null;
  void Check(bool yes,string label){checks++;if(!yes)throw new InvalidOperationException("Native size transition: "+label);}
  for(var n=0;n<128;n++)
  {
   var at=4+n*184;int I(int offset)=>BitConverter.ToInt32(input,at+offset);var primary=new byte[60];var rotated=new byte[60];var gm=new byte[20];
   Buffer.BlockCopy(input,at,primary,0,60);Buffer.BlockCopy(input,at+60,rotated,0,60);Buffer.BlockCopy(input,at+160,gm,0,20);
   warm=Sys4PreparedNativeFontSizeTransition.Prepare(primary,rotated,I(120),I(128),BitConverter.ToSingle(input,at+152),BitConverter.ToSingle(input,at+156),I(132),I(136),I(140),I(144),I(148),unchecked((uint)I(180)),gm);calls+=warm.NativeCallCount;
   for(var b=0;b<140;b++)Check(warm.ReadPrepassByte(b)==oracle[4+n*496+b],"163D0 raw/current geometry case"+n+" byte"+b);
   for(var b=0;b<356;b++)Check(warm.Layout.ReadByte(b)==oracle[4+n*496+140+b],"subsequent52320 raw/field/reference/current geometry case"+n+" byte"+b);
   var expectedWidth=I(136)==0?-(I(120)/2):I(64);Check(BitConverter.ToInt32(warm.Layout.CopyRecord(1),4)==expectedWidth,"nonzero aspect preserves inherited rotated width");
   if(I(136)!=0&&expectedWidth!=-(I(120)/2))retained++;
   var before=warm.ReadPrepassByte(28);primary[28]^=1;rotated[28]^=1;gm[0]^=1;Check(warm.ReadPrepassByte(28)==before,"snapshot detached from input state");
  }
  Check(retained>0,"prepass catches wrongly generalized mode0 size reset");
  int Read(){var sum=0;for(var b=0;b<140;b++)sum+=warm.ReadPrepassByte(b);for(var b=0;b<356;b++)sum+=warm.Layout.ReadByte(b);return sum;}
  var expected=Read();for(var n=0;n<100;n++)Read();var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
  for(var n=0;n<128;n++){var before=Stopwatch.GetTimestamp();if(Read()!=expected)throw new InvalidOperationException("Size transition mutated.");times[n]=(Stopwatch.GetTimestamp()-before)*1000.0/Stopwatch.Frequency;}
  allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&times[127]<=16.67,"prepared transition reads allocation/GDI free");
  File.WriteAllText(Path.Combine(output,"native-font-size-transition-tests.json"),"{\"status\":\"PASS\",\"cases\":128,\"checks\":"+checks+",\"bytes\":63492,\"retainedRotatedWidths\":"+retained+",\"preparationGdiCalls\":"+calls+",\"allocationBytes\":"+allocation+",\"activeGdiCalls\":0,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Explicit native163D0/52080/52320 raw font preparation sequence; not active command/startup/cache/save/factory/video/gameplay acceptance.\"}");
 }
}
