using System.Buffers.Binary;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
// SETMAPTEX append sheets 282/283: effective bytes, planner refusals and the
// measured preparation cost in genuine Field restores. IDs, offsets, dimensions
// and times only; no picture is written or viewed.
internal static class MapSheets946Tests
{
    private const string SetMapTexSha="5c9175dc4513cde0cf5b19cb0fae0a56efcb588cc60e81a8b75ec0d5584f92a8";
    private static readonly int[] Sheets={unchecked((int)Sys4CanonicalMapImages.AppendMapSheet282),unchecked((int)Sys4CanonicalMapImages.AppendMapSheet283)};
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("MapSheets946: "+why);}
        var vfs=LoadAdmission946Tests.Vfs(root,output);byte[] bytes=vfs.ResolveNumeric(Sys4CanonicalMapImages.SetMapTex).ReadAllBytes();
        Check(vfs.GetNumericLogicalId(Sys4CanonicalMapImages.SetMapTex)=="SETMAPTEX.BIN"&&LoadAdmission946Tests.Hash(bytes)==SetMapTexSha,"effective SETMAPTEX identity");
        // The file words themselves, not the parser: opcode, then type/value pairs.
        void Words(int at,params uint[] expected)
        {for(int k=0;k<expected.Length;k++)Check(BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(at+4*k))==expected[k],"word "+(at+4*k).ToString("X"));}
        Words(0x778,0x56,9,7,3,0x321E,0,0x20);
        Words(0x7B0,0x51,9,7,0,0,0,1);Words(0x7CC,0x1F9,0,0x0300047C,0,282,9,7);
        Words(0x7E8,0x51,9,7,0,0,0,1);Words(0x804,0x1F9,0,0x0300047D,0,283,9,7);
        var script=Sys4ScriptParser.Parse(bytes);var list=script.Instructions.ToList();
        // The branch between the test and the first load skips exactly this block.
        var branch=script.Instructions.Single(i=>i.ByteOffset==0x794);
        Check(branch.Opcode==0xA0&&branch.Arguments.Any(a=>a.Type==9&&a.RawValue==7),"0x794 branches on the option test");
        Check(list.Where(i=>i.ByteOffset is >=0x778 and <0x820).Select(i=>(i.ByteOffset,(int)i.Opcode)).SequenceEqual(new[]{(0x778,0x56),(0x794,0xA0),(0x7B0,0x51),(0x7CC,0x1F9),(0x7E8,0x51),(0x804,0x1F9)})&&list.Single(i=>i.ByteOffset==0x820).Opcode==2,"guarded block layout");
        Check(list.Count(i=>i.Opcode is 0x1F9 or 0x249&&i.Argument(0).Type==0&&i.Argument(0).RawValue>>24!=0)==2,"no third literal append picture in SETMAPTEX");

        // Planner over SETMAPTEX alone, with a counting stub and one synthetic pixel.
        var bmp=new byte[58];bmp[0]=(byte)'B';bmp[1]=(byte)'M';foreach(var (at,v) in new[]{(2,58),(10,54),(14,40),(18,1),(22,1),(26,0x200001)})BinaryPrimitives.WriteInt32LittleEndian(bmp.AsSpan(at),v);
        var pixel=Sys4NativeImageRgba.Decode(bmp,32);var asked=new List<(int Id,bool Divided)>();
        Check(!list.Any(i=>i.Opcode==0x1F8),"SETMAPTEX alone needs no target creation");
        Sys4CanonicalMapImages Plan(IReadOnlyList<Sys4Instruction> instructions,bool mounted)
        {
            asked.Clear();var closure=new Dictionary<int,Sys4ResolvedScript>{[Sys4CanonicalMapImages.SetMapTex]=new(Sys4CanonicalMapImages.SetMapTex,"SETMAPTEX.BIN",new Sys4Script(script.Header,instructions,script.InstructionDataEnd))};
            if(mounted)closure.Add(3<<24,new(3<<24,"$3$AUTORUN.BIN",new Sys4Script(script.Header,Array.Empty<Sys4Instruction>(),script.InstructionDataEnd)));
            return Sys4CanonicalMapImages.Prepare(closure,null!,null!,null!,null!,null,(id,divided)=>{asked.Add((id,divided));return pixel;},(_,_)=>throw new InvalidOperationException("no keyed sprite expected"),null!,false);
        }
        var plan=Plan(list,true);
        Check(asked.OrderBy(a=>a.Id).SequenceEqual(new[]{(13360,false),(17566,false),(Sheets[0],false),(Sheets[1],false)}.OrderBy(a=>a.Item1)),"mounted: both sheets once, whole");
        Check(plan.AppendUnprepared.Count==0&&Sheets.All(id=>plan.MapFacts.Count(f=>f.Resource==id&&!f.Divided&&f.Key==0&&f.Kind==Sys4CanonicalMapImages.FactKind.Map)==1),"mounted: recorded facts");
        plan=Plan(list,false);
        Check(asked.Select(a=>a.Id).SequenceEqual(new[]{13360,17566})&&plan.AppendUnprepared.SequenceEqual(Sheets),"missing append archive: reported, never requested");
        // Every authored word is load-bearing: one change refuses before any request.
        int refusals=0;
        void Changed(int offset,Func<Sys4Instruction,Sys4Instruction> change,string why)
        {
            var copy=list.Select(i=>i.ByteOffset==offset?change(i):i).ToList();InvalidOperationException? seen=null;
            try{Plan(copy,true);}catch(InvalidOperationException e){seen=e;}
            Check(seen?.Message.StartsWith("Canonical map images: SETMAPTEX authors",StringComparison.Ordinal)==true&&asked.Count==0,"changed script refused: "+why);refusals++;
        }
        Sys4Instruction Op(Sys4Instruction i,uint op)=>new(i.ByteOffset,op,i.Label,i.Arguments);
        Func<Sys4Instruction,Sys4Instruction> Arg(int n,uint type,uint value)=>i=>
        {var a=i.Arguments.ToArray();var changed=MakeArgument(type,value);Check(a[n].Type!=changed.Type||a[n].RawValue!=changed.RawValue,"the operand really changes");a[n]=changed;return new(i.ByteOffset,i.Opcode,i.Label,a);};
        Changed(0x778,i=>Op(i,0x57),"0x778 opcode");Changed(0x778,Arg(1,3,0x321F),"0x778 global");Changed(0x778,Arg(1,9,0x321E),"0x778 operand type");Changed(0x778,Arg(2,0,0x40),"0x778 mask");
        foreach(var (at,id,slot) in new[]{(0x7CC,0x0300047Cu,282u),(0x804,0x0300047Du,283u)})
        {
            Changed(at,i=>Op(i,0x249),at.ToString("X")+" opcode");Changed(at,Arg(0,0,id+2),at.ToString("X")+" picture");Changed(at,Arg(0,3,id),at.ToString("X")+" picture type");Changed(at,Arg(1,0,slot+2),at.ToString("X")+" slot");Changed(at,Arg(1,3,slot),at.ToString("X")+" slot type");
        }

        // Real cost: slot74 has the option bit set, slot19 does not.
        var restores=new List<object>();
        foreach(int slot in new[]{74,19})
        {
            string dir=Path.Combine(output,"slot"+slot.ToString("000"));Directory.CreateDirectory(dir);string fixture=Path.Combine(LoadAdmission946Tests.Inputs.Replace('/','\\'),"SAVE",Sys4NativeSaveListing.SlotFileName(slot));
            using var images=new Sys4ImagePreparationCosts938();
            RestoreSession788Tests.Run(root,dir,true,true,owned832:true,fixture907:fixture,modes946:true);
            var rows=images.Samples.Where(s=>Sheets.Contains(s.Resource)).ToArray();
            Check(images.Dropped==0&&rows.Select(r=>r.Resource).OrderBy(i=>i).SequenceEqual(Sheets)&&rows.All(r=>r.Complete&&!r.Divided&&r.Width>0&&r.Height>0),"slot"+slot+" prepares each sheet exactly once, whole");
            restores.Add(new{slot,sheets=rows.Select(r=>new{id=r.Resource.ToString("X8"),r.Key,r.Width,r.Height,r.TotalMilliseconds,stages=r.Stages.Select(p=>new{p.Stage,p.Milliseconds})}),addedMs=rows.Sum(r=>r.TotalMilliseconds),allImages=images.Samples.Count,allImagesMs=images.Samples.Sum(s=>s.TotalMilliseconds)});
            Console.WriteLine($"MAPSHEETS946 slot={slot} addedMs={rows.Sum(r=>r.TotalMilliseconds):F1} allImages={images.Samples.Count} allImagesMs={images.Samples.Sum(s=>s.TotalMilliseconds):F1}");
        }
        File.WriteAllText(Path.Combine(output,"map-sheets946.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,refusals,setMapTexSha=SetMapTexSha,restores,
            scope="Effective SETMAPTEX words, planner refusal and mount rules on synthetic closures, and headless preparation cost in two genuine Field restores. No Unity upload, native pixel, frame or 2s acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS map-sheets946: {checks} checks, {refusals} changed operands refused.");
    }
    private static Sys4Argument MakeArgument(uint type,uint value)=>new(type,value);
}
