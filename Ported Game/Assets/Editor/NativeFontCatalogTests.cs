using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using Kamidori.Scripting;
internal static class NativeFontCatalogTests
{
    internal static void Run(string fixture,string output)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));var oracle=File.ReadAllBytes(Path.Combine(fixture,"repeat-0.bin"));
        if(input.Length!=2308||!oracle.AsSpan().SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"repeat-1.bin"))))throw new InvalidOperationException("Native font catalog oracle incomplete.");
        var checks=0;var packets=0;var at=4;var gdiCalls=0;Sys4PreparedNativeFontCatalog warm=null;byte[] warmQuery=null;var warmLength=0;Sys4PreparedNativeFontCatalogCommands warmAdapter=null;string warmName=null;
        void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native font catalog: "+label);}
        for(var n=0;n<32;n++)
        {
            var source=4+n*72;var permit=BitConverter.ToInt32(input,source);var blockedMask=BitConverter.ToInt32(input,source+4);var policy=BitConverter.ToInt32(input,source+8);
            var primary=new byte[60];Buffer.BlockCopy(input,source+12,primary,0,60);
            var blocked=new System.Collections.Generic.List<byte[]>();if((blockedMask&1)!=0)blocked.Add(Sys4TextEncoding.ShiftJis.GetBytes("ＭＳ ゴシック"));if((blockedMask&2)!=0)blocked.Add(System.Text.Encoding.ASCII.GetBytes("AbsentNativeFontFixture"));
            var glyphs=policy==0?Array.Empty<uint>():new[]{policy==1?0x8c83u:policy==2?0x20u:0x8140u};
            var dpi=GetThreadDpiAwarenessContext();var catalog=Sys4PreparedNativeFontCatalog.Prepare(primary,permit,blocked.ToArray(),glyphs);gdiCalls+=catalog.NativeCallCount;
            Check(AreDpiAwarenessContextsEqual(dpi,GetThreadDpiAwarenessContext()),"caller DPI restored after catalog preparation");
            var count=BitConverter.ToInt32(oracle,at);var stock=BitConverter.ToInt32(oracle,at+4);at+=8;
            var adapterVm=new Sys4Vm();var adapterSources=new Sys4NativeRecordRegistry(new Sys4NativeGraphicsWaitState(adapterVm.TransitionState)).Surfaces;
            var adapter=new Sys4PreparedNativeFontCatalogCommands(adapterVm,adapterSources,catalog);
            Check(adapter.IsOwnedBy(adapterVm,adapterSources)&&!adapter.IsOwnedBy(new Sys4Vm(),adapterSources),"concrete catalog adapter owns captured VM/source table");
            Check(adapter.Count()==catalog.NativeCount&&adapter.Name(-1)==""&&adapter.Name(int.MaxValue)=="","concrete adapter count/signed name boundaries");
            adapter.PrepareQuery("AbsentNativeFontFixture");
            Check(adapter.Find("AbsentNativeFontFixture",out var absent)&&absent==-1&&!adapter.Find("unprepared-fixture-query",out _),"concrete adapter separates proven absent from unprepared ANSI query");
            Check(catalog.Count==count&&catalog.FinalSelectedStock==(stock!=0),"exact pruned count/end-selected owner");
            Check(catalog.NativeCount==(count==0?-1:count),"native empty catalog count minus1");
            for(var f=0;f<count;f++)
            {
                for(var b=0;b<32;b++)Check(catalog.FaceByte(f,b)==oracle[at+b],"exact ordered ANSI face bytes");
                Check(catalog.Pitch(f)==BitConverter.ToInt32(oracle,at+32),"native LOGFONT pitch/family flag");at+=36;packets++;
                var face=catalog.CopyFace(f);var length=Array.IndexOf(face,(byte)0);var expected=f;
                for(var earlier=0;earlier<f;earlier++){var equal=true;for(var b=0;b<32;b++)if(catalog.FaceByte(earlier,b)!=face[b]){equal=false;break;}if(equal){expected=earlier;break;}}
                Check(catalog.FindAnsi(face,length)==expected,"native first-index exact ANSI lookup");
                var decoded=Sys4TextEncoding.ShiftJis.GetString(face,0,length);
                Check(adapter.Name(f)==decoded&&adapter.Find(decoded,out var decodedIndex)&&decodedIndex==expected,"concrete prepared name/query retains exact native index");
                Check(adapter.Find("@"+decoded,out var atIndex)&&atIndex==expected&&adapter.Find("@@"+decoded,out var twiceIndex)&&twiceIndex==-1,"concrete adapter preserves exact one-at prefix semantics");
                var prefixed=new byte[length+2];prefixed[0]=(byte)'@';Buffer.BlockCopy(face,0,prefixed,1,length);
                Check(catalog.FindAnsi(prefixed,length+1)==expected,"native lookup ignores exactly one leading at sign");
                var doublePrefix=new byte[length+2];doublePrefix[0]=doublePrefix[1]=(byte)'@';Buffer.BlockCopy(face,0,doublePrefix,2,length);
                Check(catalog.FindAnsi(doublePrefix,doublePrefix.Length)==-1,"native lookup does not strip two at signs");
                var longQuery=new byte[32];Buffer.BlockCopy(face,0,longQuery,0,length);for(var b=length;b<32;b++)longQuery[b]=(byte)'!';
                Check(catalog.FindAnsi(longQuery,longQuery.Length)==-1,"native exact length rejects query beyond bounded family-name length");
                var before=catalog.FaceByte(f,0);face[0]^=1;Check(catalog.FaceByte(f,0)==before,"copied face cannot mutate prepared catalog");
            }
            Check(catalog.FindAnsi(new byte[]{(byte)'!'},1)==-1,"native absent face yields minus1");
            var queryRejected=false;try{adapter.PrepareQuery("NUL\0fixture");}catch(NotSupportedException){queryRejected=true;}Check(queryRejected,"ambiguous native string/NUL domain remains gate");
            if(count>0){warmAdapter=adapter;warmName=adapter.Name(0);warm=catalog;warmQuery=catalog.CopyFace(0);warmLength=Array.IndexOf(warmQuery,(byte)0);}
            else Check(catalog.FindAnsi(Array.Empty<byte>(),0)==-1,"empty catalog lookup remains minus1");
        }
        Check(at==oracle.Length&&warm!=null,"all ordered catalog packet bytes consumed");
        var calls=warm.NativeCallCount;for(var n=0;n<100;n++){warm.FindAnsi(warmQuery,warmLength);warmAdapter.Find(warmName,out _);warmAdapter.Name(0);warmAdapter.Count();}var times=new double[128];var allocation=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<128;n++){var start=Stopwatch.GetTimestamp();if(warm.FindAnsi(warmQuery,warmLength)!=0||warm.NativeCallCount!=calls||!warmAdapter.Find(warmName,out var cachedIndex)||cachedIndex!=0||warmAdapter.Name(0)!=warmName||warmAdapter.Count()!=warm.Count)throw new InvalidOperationException("Prepared catalog lookup mutated or called GDI.");times[n]=(Stopwatch.GetTimestamp()-start)*1000.0/Stopwatch.Frequency;}
        allocation=GC.GetAllocatedBytesForCurrentThread()-allocation;Array.Sort(times);Check(allocation==0&&times[121]<=16.67,"prepared ANSI lookup and concrete command adapter have no allocation/GDI");
        File.WriteAllText(Path.Combine(output,"native-font-catalog-tests.json"),"{\"status\":\"PASS\",\"cases\":32,\"families\":"+packets+",\"checks\":"+checks+",\"bytes\":"+oracle.Length+",\"preparationGdiCalls\":"+gdiCalls+",\"activeGdiCalls\":0,\"allocationBytes\":"+allocation+",\"samples\":128,\"p95Ms\":"+times[121].ToString("R",CultureInfo.InvariantCulture)+",\"maxMs\":"+times[127].ToString("R",CultureInfo.InvariantCulture)+",\"scope\":\"Native enumeration/pruning/ordered ANSI face+pitch/lookup for explicit configurations versus owned x86; actual startup caller configuration/default fonts/aspect/save/factory/video/gameplay acceptance remains required; canonical2DC-2DE sequencing separately verified\"}");
    }
    [DllImport("user32.dll",ExactSpelling=true)] private static extern IntPtr GetThreadDpiAwarenessContext();
    [DllImport("user32.dll",ExactSpelling=true)] private static extern bool AreDpiAwarenessContextsEqual(IntPtr first,IntPtr second);
}
