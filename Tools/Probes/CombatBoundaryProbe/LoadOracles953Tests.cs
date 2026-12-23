using System.Text;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 953: the replaced decoder/decompressor kept as oracles, and the rules of the
// process-lifetime stores. Numbers and hashes only; no image or text leaves it.
internal static class LoadOracles953Tests
{
    private static byte[] OldLzss(ReadOnlySpan<byte> input,int expectedLength)
    {
        const int windowSize=4096,maxMatch=18;var output=new byte[expectedLength];var window=new byte[windowSize];
        var windowCursor=windowSize-maxMatch;var inputCursor=0;var outputCursor=0;uint flags=0;
        while(inputCursor<input.Length&&outputCursor<output.Length)
        {
            flags>>=1;if((flags&0x100)==0)flags=(uint)(input[inputCursor++]|0xFF00);
            if((flags&1)!=0){var value=input[inputCursor++];output[outputCursor++]=value;window[windowCursor]=value;windowCursor=(windowCursor+1)%windowSize;continue;}
            if(inputCursor+1>=input.Length)break;
            var first=input[inputCursor++];var second=input[inputCursor++];var position=first|((second&0xF0)<<4);var length=(second&0x0F)+3;
            for(var i=0;i<length&&outputCursor<output.Length;i++)
            {var value=window[(position+i)%windowSize];output[outputCursor++]=value;window[windowCursor]=value;windowCursor=(windowCursor+1)%windowSize;}
        }
        if(outputCursor!=output.Length)throw new InvalidDataException($"LZSS output short: {outputCursor}/{output.Length}.");
        return output;
    }
    private static int I(byte[] d,int at)=>BitConverter.ToInt32(d,at);
    private static byte[] OldPixels(byte[] data)
    {
        byte[] Section(ref int cursor)
        {int expanded=I(data,cursor),stored=I(data,cursor+8);cursor+=12;var b=stored==expanded?data.AsSpan(cursor,stored).ToArray():OldLzss(data.AsSpan(cursor,stored),expanded);cursor+=stored;return b;}
        int width,height,bits,stride,paletteOffset=56,rgbOffset=0;byte[] rgb;byte[]? alpha=null,header=null;
        if(data[0]=='B'&&data[1]=='M'){width=I(data,18);height=I(data,22);bits=BitConverter.ToUInt16(data,28);rgb=data;rgbOffset=54;stride=(width*(bits/8)+3)&~3;}
        else
        {
            var cursor=12;header=Section(ref cursor);rgb=Section(ref cursor);width=I(header,20);height=I(header,24);bits=BitConverter.ToUInt16(header,30);stride=(width*(bits/8)+3)&~3;
            if(I(data,4)==2){cursor+=24;alpha=Section(ref cursor);}
        }
        var pixels=new byte[width*height*4];
        for(var y=0;y<height;y++)for(var x=0;x<width;x++)
        {
            var from=rgbOffset+(height-1-y)*stride+x*(bits/8);var to=(y*width+x)*4;
            if(bits==8){var entry=paletteOffset+4*rgb[from];pixels[to]=header![entry+2];pixels[to+1]=header[entry+1];pixels[to+2]=header[entry];}
            else{pixels[to]=rgb[from+2];pixels[to+1]=rgb[from+1];pixels[to+2]=rgb[from];}
            pixels[to+3]=alpha!=null?alpha[y*width+x]:bits==32?rgb[from+3]:(byte)255;
        }
        return pixels;
    }
    private sealed class Stub:IReadOnlyVfs
    {
        internal readonly System.Collections.Concurrent.ConcurrentQueue<int> Resolved=new();
        public VfsEntry Resolve(string id)=>throw new NotSupportedException();
        public bool TryResolve(string id,out VfsEntry entry)=>throw new NotSupportedException();
        public VfsEntry ResolveNumeric(int id){Resolved.Enqueue(id);throw new FileNotFoundException("synthetic "+id);}
        public byte[] ReadAllBytes(string id)=>throw new NotSupportedException();
    }
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Oracle953: "+why);}
        static string Outcome(Func<byte[]> act){try{return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(act()));}catch(Exception e){return e.GetType().Name+":"+e.Message;}}
        // 1. Decompressor: random streams, including short and truncated ones.
        var random=new Random(953);int refused=0;
        for(int n=0;n<20000;n++)
        {
            var input=new byte[random.Next(0,n%10==0?6000:200)];random.NextBytes(input);if(n%3==0)for(int k=0;k<input.Length;k+=9)input[k]=0;
            int expected=random.Next(0,n%4==0?12000:300);var a=Outcome(()=>OldLzss(input,expected));var b=Outcome(()=>Lzss.Decompress(input,expected));
            if(a.Contains(':'))refused++;Check(a==b,"decompressor outcome "+n+" "+a+" / "+b);
        }
        // 2. Parsed-script store.
        Sys4ScriptSources953.Forget();
        // 3. Display query memo.
        static byte[] Bytes(Sys4NativeDeviceParameters p){var b=new byte[52];System.Runtime.InteropServices.MemoryMarshal.Write(b,in p);return b;}
        Sys4CanonicalDeviceStack.DiagnosticOriginal953=true;var original=Bytes(Sys4CanonicalDeviceStack.QueryParameters());Sys4CanonicalDeviceStack.DiagnosticOriginal953=false;
        var first=Bytes(Sys4CanonicalDeviceStack.QueryParameters());int queried=Sys4CanonicalDeviceStack.DisplayQueries953;var second=Bytes(Sys4CanonicalDeviceStack.QueryParameters());
        Check(original.AsSpan().SequenceEqual(first)&&first.AsSpan().SequenceEqual(second)&&Sys4CanonicalDeviceStack.DisplayQueries953==queried,"display memo returns the queried parameters");
        // 4. Font facts: nesting, thread isolation, recheck and discard.
        var raw=new byte[60];BitConverter.GetBytes(-22).CopyTo(raw,0);BitConverter.GetBytes(400).CopyTo(raw,16);raw[23]=128;Encoding.ASCII.GetBytes("MS Gothic").CopyTo(raw,28);
        uint[] characters={0x41,0x67,0x82A0,0x8ABF};int[] formats={0,1,5,6};
        string Font(){var f=Sys4PreparedNativeFont.Prepare(raw,characters,formats);return PreparedFont(f);}
        Sys4GdiFontFacts953.Forget();Sys4GdiFontFacts953.DiagnosticOriginal953=true;var plain=Font();Sys4GdiFontFacts953.DiagnosticOriginal953=false;Check(plain==Font(),"no scope keeps the original sequence");
        Sys4GdiFontFacts953 facts;
        using(Sys4GdiFontFacts953.Begin())
        {
            facts=Sys4GdiFontFacts953.Current!;Check(Font()==plain,"facts equal original results");long queries=facts.OutlineQueries;
            using(Sys4GdiFontFacts953.Begin()){Check(ReferenceEquals(facts,Sys4GdiFontFacts953.Current),"nested scope joins");Check(Font()==plain&&facts.OutlineQueries==queries,"repeat needs no query");}
            Check(ReferenceEquals(facts,Sys4GdiFontFacts953.Current),"inner end keeps outer");
            string other="";bool separate=false;Exception? failure=null;
            var thread=new Thread(()=>{try{Check(Sys4GdiFontFacts953.Current==null,"no foreign scope");using(Sys4GdiFontFacts953.Begin()){separate=!ReferenceEquals(facts,Sys4GdiFontFacts953.Current);other=Font();}}catch(Exception e){failure=e;}});
            thread.Start();thread.Join();if(failure!=null)throw failure;Check(separate&&other==plain,"second thread owns separate facts");
        }
        Check(Sys4GdiFontFacts953.Current==null,"scope closed");Sys4GdiFontFacts953.Forget();
        using(Sys4GdiFontFacts953.Begin()){facts=Sys4GdiFontFacts953.Current!;Font();}
        long before=facts.OutlineQueries,fontChecks=facts.FontChecks;
        using(Sys4GdiFontFacts953.Begin()){Check(ReferenceEquals(facts,Sys4GdiFontFacts953.Current),"facts survive a scope");Check(Font()==plain&&facts.OutlineQueries==before&&facts.FontChecks==fontChecks+1&&facts.FontsDiscarded==0,"later scope rechecks the font, not its glyphs");
            facts.Get(raw).Metrics[3]^=1;}
        using(Sys4GdiFontFacts953.Begin())Check(Font()==plain&&facts.FontsDiscarded==1&&facts.OutlineQueries>before,"changed font evidence discards its glyphs");
        // 4b. Packet table against the dictionary it replaced.
        var table=new Sys4PreparedPacketIds953();var dictionary=new Dictionary<(int Node,uint Character),int>();
        for(int n=0;n<200000;n++)
        {
            var key=(random.Next(0,n<1000?3:90),(uint)random.Next(0,n%50==0?65536:700));
            Check(table.ContainsKey(key)==dictionary.ContainsKey(key),"packet table membership");
            if(!dictionary.ContainsKey(key)){table.Add(key,n+1);dictionary.Add(key,n+1);}
            else{Check(table[key]==dictionary[key],"packet table value");if(n%97==0){bool twice=false;try{table.Add(key,n+1);}catch(ArgumentException){twice=true;}Check(twice,"packet table refuses a second entry");}}
        }
        Check(table.Count==dictionary.Count&&table.OrderBy(p=>p.Key.Node).ThenBy(p=>p.Key.Character).SequenceEqual(dictionary.OrderBy(p=>p.Key.Node).ThenBy(p=>p.Key.Character)),"packet table content");
        // 4c. A plan is only reused for the same scripts, names, order and strings.
        var script=(Sys4Script)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Sys4Script));
        var changed=(Sys4Script)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Sys4Script));
        static Dictionary<int,Sys4ResolvedScript> Set(params (int Id,string Name,Sys4Script Script)[] parts){var d=new Dictionary<int,Sys4ResolvedScript>();foreach(var p in parts)d.Add(p.Id,new Sys4ResolvedScript(p.Id,p.Name,p.Script));return d;}
        var plans=new Sys4PreparedPlans953<object>();var plan=new object();var words=new[]{"a","b"};plans.Keep(Set((1,"A",script),(2,"B",script)),words,plan);
        Check(ReferenceEquals(plan,plans.Find(Set((1,"A",script),(2,"B",script)),new[]{"a","b"})),"same inputs reuse the plan");
        foreach(var set in new[]{Set((1,"A",changed),(2,"B",script)),Set((2,"B",script),(1,"A",script)),Set((1,"A",script)),Set((1,"A",script),(2,"C",script)),Set((1,"A",script),(3,"B",script))})Check(plans.Find(set,words)==null,"changed scripts plan again");
        Check(plans.Find(Set((1,"A",script),(2,"B",script)),new[]{"a","c"})==null,"changed strings plan again");
        for(int n=0;n<4;n++)plans.Keep(Set((n+5,"A",script)),words,new object());Check(plans.Find(Set((1,"A",script),(2,"B",script)),words)==null,"bounded plan memory");
        // 5. Read-ahead rules on a failing source.
        var stub=new Stub();
        using(var ahead=new Sys4ImageReadAhead953(stub,32,id=>id==3,new[]{1,2,3,4},_=>{}))
        {
            Check(ahead.Take(9)==null&&ahead.Take(3)==null,"unplanned and quarantined images stay with the caller");
            string error="";try{ahead.Take(4);}catch(FileNotFoundException e){error=e.Message;}Check(error=="synthetic 4","original error at its own request");
        }
        Check(!stub.Resolved.Contains(3),"quarantined source never resolved");
        // 6. Every image of a Workshop load and of its menus (957 leaves those to play), through the read-ahead, against the old decoder; and script reuse on the same sources.
        int images=0,atLoad=0,scripts=0;int[] imageIds=Array.Empty<int>();Directory.CreateDirectory(Path.Combine(output,"workshop"));
        RestoreSession788Tests.Run(root,Path.Combine(output,"workshop"),true,true,owned832:true,fixture907:LoadCost953Tests.Fixture(32),live946:(prep,packet,music,sound,files,catalog,_)=>
        {
            using var observed=new Sys4ImagePreparationCosts938();
            var client=Sys4CanonicalRestoreClient832.Prepare(prep,packet,music,sound,files,catalog);
            var vfs=prep.GuardedVfs788;var loaded=observed.Samples.Select(s=>s.Resource).Distinct().ToArray();atLoad=loaded.Length;
            var menus=client.Session.MenuImages957!;var ids=loaded.Union(menus.Classified.Order.Where(menus.Admits)).ToArray();imageIds=ids;
            var own=(Sys4PreparedNativeImagePreparation)typeof(Sys4CanonicalMenuImages957).GetField("images",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(menus)!;
            using(var ahead=new Sys4ImageReadAhead953(vfs,32,null,ids,_=>{}))foreach(int id in ids)
            {
                var made=ahead.Take(id)??throw new InvalidDataException("Oracle953 image missing.");var data=vfs.ResolveNumeric(id).ReadAllBytes();
                var old=OldPixels(data);Check(made.Pixels.AsSpan().SequenceEqual(old),"decoded pixels of resource "+id);images++;
                if(menus.Admits(id))Check(own.Decode957(id,0,data).Pixels.AsSpan().SequenceEqual(old),"pixels of menu image "+id);
            }
            foreach(var pair in client.Session.Closure)
            {
                if(scripts>=400)break;var entry=vfs.ResolveNumeric(pair.Key);var bytes=entry.ReadAllBytes();
                var a=Sys4ScriptSources953.Parse(pair.Key,entry.LogicalId,bytes);var b=Sys4ScriptParser.Parse(bytes);
                Check(ReferenceEquals(a,Sys4ScriptSources953.Parse(pair.Key,entry.LogicalId,(byte[])bytes.Clone()))&&!ReferenceEquals(a,Sys4ScriptSources953.Parse(-7,entry.LogicalId,bytes)),"store keyed by id and content");
                Check(a.Instructions.Count==b.Instructions.Count&&a.InstructionDataEnd==b.InstructionDataEnd&&a.DataArrays.Count==b.DataArrays.Count&&a.DataStrings.All(s=>b.DataStrings[s.Key]==s.Value)&&
                    Enumerable.Range(0,a.Instructions.Count).All(n=>a.Instructions[n].ByteOffset==b.Instructions[n].ByteOffset&&a.Instructions[n].Opcode==b.Instructions[n].Opcode&&
                        Enumerable.Range(0,a.Instructions[n].ArgumentCount).All(k=>a.Instructions[n].Argument(k).Type==b.Instructions[n].Argument(k).Type&&a.Instructions[n].Argument(k).RawValue==b.Instructions[n].Argument(k).RawValue)),"retained script "+pair.Key+" equals a fresh parse");
                if(scripts++==0)
                {
                    var broken=(byte[])bytes.Clone();broken[0x3C]=broken[0x3D]=broken[0x3E]=broken[0x3F]=0;
                    string Fail(Func<object> f){try{f();return "none";}catch(Exception e){return e.GetType().Name+":"+e.Message;}}
                    var fresh=Fail(()=>Sys4ScriptParser.Parse(broken));Check(fresh!="none"&&fresh==Fail(()=>Sys4ScriptSources953.Parse(pair.Key,entry.LogicalId,broken))&&fresh==Fail(()=>Sys4ScriptSources953.Parse(pair.Key,entry.LogicalId,broken)),"failed parse keeps its error");
                    Check(Fail(()=>new Sys4NativeAuxiliarySource791(pair.Key,entry.LogicalId,bytes,0))==Fail(()=>Sys4ScriptSources953.Auxiliary(pair.Key,entry.LogicalId,bytes,0)),"size limit keeps its error");
                }
            }
            client.Dispose();
        });
        // Save 32 records 329 images at load once 957 leaves the menu images to play (1614 before). 300 leaves room for a small change of the preparation,
        // but fails when a further image group, or all of them, no longer reaches the load. The limit for the whole set does not notice that: the menus alone pass it.
        Check(atLoad>=300,$"images recorded at load: {atLoad}");
        Check(images>1000&&scripts>300,$"complete Workshop image and script set: {images} images ({atLoad} at load), {scripts} scripts");
        File.WriteAllText(Path.Combine(output,"oracles953.json"),JsonSerializer.Serialize(new{status="PASS",checks,refusedStreams=refused,images,atLoad,scripts,imageIds}));
        Console.WriteLine($"PASS953 oracles: {checks} checks, {refused} refused streams, {images} images ({atLoad} at load), {scripts} scripts");
    }
    private static string PreparedFont(Sys4PreparedNativeFont font)=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(Describe(font)));
    private static byte[] Describe(Sys4PreparedNativeFont font)
    {
        using var m=new MemoryStream();using var w=new BinaryWriter(m);var rows=new PreparedStateDigest953(Array.Empty<string>()).Compute(new object[]{font});
        foreach(var r in rows){w.Write(r.Key);w.Write(r.Value.Sha256);}w.Flush();return m.ToArray();
    }
}
