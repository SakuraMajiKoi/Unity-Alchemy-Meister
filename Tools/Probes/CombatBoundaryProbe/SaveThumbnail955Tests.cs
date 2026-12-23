using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using Kamidori.Scripting;
using Sth=Kamidori.Scripting.Sys4NativeSaveThumbnail955;
using Owner=Kamidori.Scripting.Sys4NativeSaveThumbnailCapture955;
// Genuine STH files are opaque bytes here: hashes, sizes and equality only.
// Nothing is exported, converted to a viewable picture or described.
internal static class SaveThumbnail955Tests
{
    internal static string Sha(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    internal static byte[] Read(string path){using var s=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);var b=new byte[s.Length];s.ReadExactly(b);return b;}
    internal static byte[] Picture(int seed,int mask=255){var b=new byte[Sth.SourceBytes];uint v=(uint)seed;for(int i=0;i<b.Length;i++){v=(v*1103515245u+12345u)&0x7fffffffu;b[i]=(byte)((v>>16)&(uint)mask);}return b;}
    private static double Ms(long from)=>(Stopwatch.GetTimestamp()-from)*1000.0/Stopwatch.Frequency;
    private static object Stats(List<double> v){v.Sort();return new{n=v.Count,median=Math.Round(v[v.Count/2],3),p95=Math.Round(v[(int)(v.Count*.95)],3),max=Math.Round(v[^1],3)};}

    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Thumbnail955: "+why);}
        void Refuse(Action a,string why){bool refused=false;try{a();}catch(Exception e)when(e is NotSupportedException or ArgumentException){refused=true;}Check(refused,why);}
        // Every genuine file: decode, encode, compare all bytes.
        var distinct=new HashSet<string>();int files=0;byte[]? sample=null;
        foreach(string corpus in new[]{"Ported Game/Saves/NativeImport710/InputsA","Original Save Games"})
            foreach(string path in Directory.EnumerateFiles(Path.Combine(root,corpus),"*",SearchOption.AllDirectories).Where(p=>Path.GetExtension(p).Equals(".STH",StringComparison.OrdinalIgnoreCase)))
            {
                byte[] file=Read(path);files++;sample??=file;
                if(distinct.Add(Sha(file)))Check(Sth.Encode(Sth.Decode(file)).AsSpan().SequenceEqual(file),"genuine bytes return exactly: "+Path.GetFileName(path));
            }
        Check(files==331&&distinct.Count==128,"whole corpus read: "+files+"/"+distinct.Count);
        // Header and extent: any single changed header byte, or any other length, is refused.
        for(int n=0;n<54;n++){var bad=(byte[])sample!.Clone();bad[n]^=1;Refuse(()=>Sth.Decode(bad),"changed header byte "+n);}
        foreach(int length in new[]{0,53,54,Sth.FileBytes-1,Sth.FileBytes+1}){var bad=new byte[length];sample!.AsSpan(0,Math.Min(length,sample.Length)).CopyTo(bad);Refuse(()=>Sth.Decode(bad),"file length "+length);}
        foreach(int length in new[]{0,Sth.PixelBytes-4,Sth.PixelBytes+4,Sth.SourceBytes,384*216*3})Refuse(()=>Sth.Encode(new byte[length]),"encoder length "+length);
        foreach(int length in new[]{0,Sth.SourceBytes-4,Sth.SourceBytes+4,Sth.PixelBytes,1024*576*3})Refuse(()=>Sth.Shrink(new byte[length]),"shrink length "+length);
        // Channel and row order, one marked pixel at a time, against file positions written out here.
        foreach(var (x,y) in new[]{(0,0),(383,0),(0,215),(383,215),(1,0),(0,1),(200,100)})
        {
            var p=new byte[Sth.PixelBytes];int at=(y*384+x)*4;p[at]=11;p[at+1]=22;p[at+2]=33;p[at+3]=44;
            var f=Sth.Encode(p);int to=54+(215-y)*1152+x*3;
            Check(f[to]==33&&f[to+1]==22&&f[to+2]==11&&f.Skip(54).Count(b=>b!=0)==3,"BGR and bottom-up position "+x+","+y);
            var back=Sth.Decode(f);Check(back[at]==11&&back[at+1]==22&&back[at+2]==33&&back[at+3]==255&&back[3]==255,"alpha is dropped and reads opaque");
        }
        Check(Sth.BlackFile().AsSpan().SequenceEqual(Sth.Encode(new byte[Sth.PixelBytes])),"black file");
        var alpha=new byte[Sth.PixelBytes];for(int n=3;n<alpha.Length;n+=4)alpha[n]=(byte)n;Check(Sth.Encode(alpha).AsSpan().SequenceEqual(Sth.BlackFile()),"alpha never reaches the file");
        // Shrink: hashes computed separately in numpy single precision (Tools/Artifacts/Save955/oracle.py).
        foreach(var (seed,mask,input,expected) in new[]{(955,255,"42632a1ea70d37c00683fed2264b4cad04a98c4dca350bc87df995665286cf5d","68f4811cb7b12f883b2ca2c8c9fe3a842708f49a844694b12d6ae4a09fca3275"),
            (1,255,"ac5b93a6397939ded563f57ce01a15b9877d9e19d2b787e691660b7cd1314025","e15063c92aabfcdce1022fd7b86d98715fd1c1aeafb3fc737f95dded7104d5f5"),
            (7,3,"22bd3c25feff3e0f575fab7ec7fc825b98c29fa72d4d96b3914c5b9948729380","d15b9d312f514a8ad1eaa2a53984fb2cb0d00e7e52ea0e27f59b3bb055d0b99a")})
        {
            byte[] p=Picture(seed,mask);Check(Sha(p)==input,"synthetic input "+seed);byte[] small=Sth.Shrink(p);
            Check(Sha(Sth.Encode(small))==expected,"shrink equals the separate single-precision oracle, seed "+seed);
            // Exact rational area average, for every channel value that is not an exact half.
            int ties=0,down=0;
            for(int y=0;y<216;y++)for(int x=0;x<384;x++)for(int c=0;c<4;c++)
            {
                if(c==3){if(small[(y*384+x)*4+3]!=255)throw new InvalidDataException("alpha");continue;}
                long sum=0;for(int sy=y*8/3;sy*3<y*8+8;sy++)for(int sx=x*8/3;sx*3<x*8+8;sx++)
                    sum+=(Math.Min(y*8+8,sy*3+3)-Math.Max(y*8,sy*3))*(Math.Min(x*8+8,sx*3+3)-Math.Max(x*8,sx*3))*p[(sy*1024+sx)*4+c];
                int got=small[(y*384+x)*4+c],q=(int)(sum/64),r=(int)(sum%64);
                if(r==32){ties++;if(got==q)down++;else if(got!=q+1)throw new InvalidDataException("half "+x+","+y);}
                else if(got!=(r>32?q+1:q))throw new InvalidDataException("exact area average at "+x+","+y);
            }
            Check(ties>1000&&down>0&&down<ties,"halves go both ways as in genuine files: "+down+"/"+ties);
        }
        foreach(byte level in new byte[]{0,1,127,128,254,255}){var p=new byte[Sth.SourceBytes];Array.Fill(p,level);var s=Sth.Shrink(p);bool flat=true;for(int n=0;n<s.Length;n++)flat&=s[n]==(n%4==3?255:level);Check(flat,"flat level "+level+" keeps its value at every edge");}
        // A lit last source row/column reaches only the last output row/column.
        {var p=new byte[Sth.SourceBytes];for(int y=0;y<576;y++)p[(y*1024+1023)*4]=255;for(int x=0;x<1024;x++)p[(575*1024+x)*4+1]=255;var s=Sth.Shrink(p);bool ok=true;
         for(int y=0;y<216;y++)for(int x=0;x<384;x++){ok&=(s[(y*384+x)*4]!=0)==(x==383);ok&=(s[(y*384+x)*4+1]!=0)==(y==215);ok&=s[(y*384+x)*4+2]==0;}Check(ok,"right and bottom edges");}
        // The existing 735 reader's own header rules accept the output.
        string file735=Path.Combine(output,"SAVE00.STH");File.WriteAllBytes(file735,Sth.Encode(Sth.Shrink(Picture(955))));
        using(var f=new FileStream(file735,FileMode.Open,FileAccess.Read,FileShare.None,1))
        {
            var manager=new Sys4NativeGraphicsWaitState();var sources=new Sys4NativeSurfaceGeometryRegistry(manager);sources.InitializeFreshNativeOwnership();sources.InitializeFreshNativeDescriptors();
            var h=new Sys4NativeSaveThumbnail735(output,1,sources,new NoLoader(sources)).ReadHeader(f);Check(h.Width==384&&h.Height==216,"735 reads the written header");
        }
        var results=new byte[8][];var one=Picture(1);Parallel.For(0,8,n=>results[n]=Sth.Encode(Sth.Shrink(one)));Check(results.All(r=>Sha(r)=="e15063c92aabfcdce1022fd7b86d98715fd1c1aeafb3fc737f95dded7104d5f5"),"same bytes on worker threads");
        Console.WriteLine($"PASS955 pure {checks} checks; {files} genuine files, {distinct.Count} distinct, all returned byte for byte");
    }
    private sealed class NoLoader(Sys4NativeSurfaceGeometryRegistry registry):ISys4PreparedNativeSurfaceLoader
    {
        public bool IsOwnedBy(Sys4NativeSurfaceGeometryRegistry r)=>ReferenceEquals(r,registry);
        public Sys4NativeResolvedImage Resolve(int id)=>throw new NotSupportedException();public Sys4NativeCreatedSurface Construct(int slot,bool divided)=>throw new NotSupportedException();
        public bool Initialize(Sys4NativeCreatedSurface source,Sys4NativeResolvedImage image,uint key,bool divided)=>throw new NotSupportedException();public void Bind(int slot,Sys4NativeCreatedSurface source)=>throw new NotSupportedException();
        public void Release(Sys4NativeResolvedImage image)=>throw new NotSupportedException();
    }

    // The authored Workshop save route of genuine SAVE32 up to the held 19E.
    // kind: game, guarded, guarded-late, unproved, user, overdrawn, cost.
    internal static void Live(string root,string output,string kind)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Live955 "+kind+": "+why);}
        void Refuse(Action a,string why){bool refused=false;try{a();}catch(Exception e)when(e is InvalidOperationException or NotSupportedException){refused=true;}Check(refused,why);}
        const string fixture="Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE32.DAT";object? facts=null;
        RestoreSession788Tests.Run(root,output,true,true,owned832:true,fixture907:fixture,live946:(prep,packet,music,sound,files,catalog,_)=>
        {
            string empty=Path.Combine(output,"EmptyListing");Directory.CreateDirectory(empty);Owner? owner=null;Sys4CanonicalSession? attached=null;int? selectedBefore=null;int guardedAt=0;long gpuFrom=0,cpuFrom=0;
            using var client=Sys4CanonicalRestoreClient832.Prepare(prep,packet,music,sound,files,catalog,beforeFirst834:s=>
            {
                Sys4CanonicalSaveCaller945.Attach(s,empty);attached=s;owner=Owner.Attach(s,kind=="user");
                Refuse(()=>Owner.Attach(s,false),"second owner");Refuse(()=>owner.TakeAtSave(),"nothing to take before the save");
                // The opaque guard also replaces 204 text, whose placeholder glyphs this ordinary
                // route never prepared: from the start it stops the Workshop redraw (2DFC/2E08)
                // before any picture. Installed here it is live before the scene is rendered.
                if(kind=="guarded")s.Core.Vm.ManagedInstruction+=(_,i)=>{if(i.Opcode==0x20C&&i.ByteOffset==0x2E5C){guardedAt++;s.Core.Vm.OpaqueNativePresentation698=()=>true;}};
                s.Core.Vm.ManagedInstruction+=(_,i)=>{if(i.Opcode==0x32&&i.ByteOffset==0x2F14){gpuFrom=Sys4RasterTiming.PhaseTicks[5];cpuFrom=Sys4RasterTiming.PhaseTicks[6];}if(i.Opcode==0x32&&i.ByteOffset==0x2F14)selectedBefore=s.Device!.Targets.SelectedSourceId;
                    if(i.Opcode==0x1FA&&i.ByteOffset==0x2F68)selectedBefore=selectedBefore==s.Device!.Targets.SelectedSourceId?selectedBefore:-999;};
            },prepareHostInput834:true);
            var session=client.Session;var vm=session.Core.Vm;var bridge=session.RestoreInputBridge834!;var input=Sys4InputSnapshot.AvailableIdle;
            Check(ReferenceEquals(session,attached)&&session.StoryRefusal946 is{Installed:true},"property-admitted session with its live story refusal");
            Check(Owner.Decide(session,false)==Owner.Presentation.Game&&Owner.Decide(session,true)==Owner.Presentation.Game,"ordinary session shows the game");
            var resolver=vm.ExternalScriptResolver!;
            void Opaque(bool on)=>vm.OpaqueNativePresentation698=on?()=>true:null;
            Opaque(true);Check(Owner.Decide(session,false)==Owner.Presentation.Black&&Owner.Decide(session,true)==Owner.Presentation.Black,"an opaque guard is black for every caller");Opaque(false);
            var records=session.Host.SuppressPhysicalRecords691;session.Host.SuppressPhysicalRecords691=()=>true;Check(Owner.Decide(session,true)==Owner.Presentation.Black,"suppressed records are black");session.Host.SuppressPhysicalRecords691=records;
            vm.ExternalScriptResolver=id=>resolver(id);Check(Owner.Decide(session,false)==Owner.Presentation.Black&&Owner.Decide(session,true)==Owner.Presentation.Game,"without its story refusal an agent session is black");
            if(kind!="unproved"&&kind!="user")vm.ExternalScriptResolver=resolver;
            bool reached=false;var watch=Stopwatch.StartNew();
            using(var route=new CanonicalSaveCapture945(session,s=>input=s,()=>session.RestoreNativePresents827))
                while(!reached&&watch.Elapsed.TotalSeconds<60)
                {
                    var tick=client.Game.Tick(client.Game.CanonicalWorkPending?default:bridge.Observe(input));var t=tick.Trace;
                    if(tick.Status!=GameTickStatus.Advanced)throw new InvalidOperationException("Live955 route stopped: "+t.ActiveScriptName+"/"+t.StopByteOffset.ToString("X")+"/"+t.StopLabel);
                    if(!client.Game.CanonicalWorkPending)client.Game.PresentCanonicalFrame();
                    route.Step(t);reached=route.Reached;
                    if(t.FrameExecutedInstructionCount==0||Sys4CanonicalFrameHost.IsBlockedHostPass(t))Thread.Sleep(1);
                }
            Check(reached&&vm.NativeSaveCapturePending945&&vm.QuarantinedSaveCopies945==1,"authored save command held");
            Check(selectedBefore!=null&&selectedBefore!=-999,"the copy leaves the selected render target alone");
            Check(guardedAt==(kind=="guarded"?1:0),"guard installed once, before the scene render");
            bool reads=kind is"game" or"guarded-late" or"user" or"overdrawn" or"cost";
            Check(owner!.Refusal==null&&owner.SceneReads==(reads?1:0),"scene reads "+owner.SceneReads+", refusal "+owner.Refusal);
            if(kind=="overdrawn")
            {
                Check(session.Device!.Targets.TryReadCurrentPhysicalKey(195,out ulong key),"surface195 is current");
                session.Raster.Clear(key);Refuse(()=>owner.TakeAtSave(),"replacement picture is refused");Refuse(()=>owner.TakeAtSave(),"the refusal stays");Check(owner.Refusal!=null,"named refusal");
                facts=new{kind,checks,owner.Refusal};return;
            }
            if(kind=="guarded-late")Opaque(true);
            double part(int n,long from)=>(Sys4RasterTiming.PhaseTicks[n]-from)*1000.0/Stopwatch.Frequency;double gpuWait=part(5,gpuFrom),cpuCopy=part(6,cpuFrom);
            var snapshot=owner.TakeAtSave();Refuse(()=>owner.TakeAtSave(),"one picture per save");
            int caller=Environment.CurrentManagedThreadId,worker=0;byte[] file=Array.Empty<byte>();var thread=new Thread(()=>{worker=Environment.CurrentManagedThreadId;file=snapshot.EncodeFile();});thread.Start();thread.Join();
            Check(worker!=caller&&file.Length==Sth.FileBytes&&snapshot.EncodeFile().AsSpan().SequenceEqual(file),"encoded on another thread, repeatable");
            bool black=kind is"guarded" or"guarded-late" or"unproved";
            Check(snapshot.Black==black&&file.AsSpan().SequenceEqual(Sth.BlackFile())==black,"black exactly for guarded or unproved sessions");
            // The genuine picture of the same save: equality counts only.
            byte[] genuine=Read(Path.Combine(root,Path.ChangeExtension(fixture,"STH")));int same=0,near=0;int left=384,right=-1,top=216,bottom=-1;
            for(int n=54;n<file.Length;n+=3){int d=Math.Max(Math.Abs(file[n]-genuine[n]),Math.Max(Math.Abs(file[n+1]-genuine[n+1]),Math.Abs(file[n+2]-genuine[n+2])));if(d==0)same++;else{int i=(n-54)/3,x=i%384,y=215-i/384;left=Math.Min(left,x);right=Math.Max(right,x);top=Math.Min(top,y);bottom=Math.Max(bottom,y);}if(d<=1)near++;}
            object? cost=null;
            if(kind=="cost")
            {
                var read=new List<double>();var shrink=new List<double>();var encode=new List<double>();var bytes=new byte[Sth.SourceBytes];var small=Array.Empty<byte>();
                for(int n=0;n<200;n++){long at=Stopwatch.GetTimestamp();session.Raster.Read(Sys4CanonicalDeviceStack.BackbufferKey,bytes);read.Add(Ms(at));}
                for(int n=0;n<60;n++){long at=Stopwatch.GetTimestamp();small=Sth.Shrink(bytes);shrink.Add(Ms(at));at=Stopwatch.GetTimestamp();Sth.Encode(small);encode.Add(Ms(at));}
                cost=new{backbufferRead=Stats(read),shrink=Stats(shrink),encode=Stats(encode)};
            }
            facts=new{kind,checks,copyMilliseconds=owner.CopyMilliseconds,readGpuWait=gpuWait,readCpuCopy=cpuCopy,owner.SceneReads,snapshot.Black,genuinePixels=384*216,samePixels=same,withinOne=near,differenceBox=black?null:new[]{left,top,right,bottom},fileSha256=Sha(file),cost};
            Check(black||same>82000,"game picture equals the genuine picture of this save in "+same+" of 82944 pixels");
            Check(!Directory.EnumerateFileSystemEntries(empty).Any(),"nothing was written");
            client.Dispose();Check(client.Lifetime.Complete,"owners retire");
        });
        File.WriteAllText(Path.Combine(output,"live955.json"),JsonSerializer.Serialize(facts,new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS955 live {kind} {checks} checks "+JsonSerializer.Serialize(facts));
    }
}
