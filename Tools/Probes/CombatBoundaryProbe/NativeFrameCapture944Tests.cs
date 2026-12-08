using System.Buffers.Binary;
using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeFrameCapture944Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Frame944: "+why);}
        bool Refuses(Action action){try{action();return false;}catch(InvalidDataException){return true;}catch(InvalidOperationException){return true;}catch(ArgumentException){return true;}catch(OverflowException){return true;}}
        // Numeric synthetic SYS4 source; sixteen actual return instructions and
        // three deliberately duplicated footer tables. No game content.
        int[][] tables={new[]{2,2,4},new[]{8,6,8},new[]{5,5,9}};
        var raw=new byte[Sys4Header.Size+16*4+tables.Sum(t=>t.Length)*4];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(raw,0);
        void Put(int at,int value)=>BinaryPrimitives.WriteInt32LittleEndian(raw.AsSpan(at,4),value);
        Put(0x20,0x1c);int cursor=16;
        for(int t=0;t<3;t++){Put(0x24+t*8,tables[t].Length);Put(0x28+t*8,cursor);foreach(int word in tables[t])Put(Sys4Header.Size+cursor++*4,word);}
        for(int n=0;n<16;n++)Put(Sys4Header.Size+n*4,2);
        var script=Sys4ScriptParser.Parse(raw);
        Check(script.FooterTablesKnown944&&script.BlockTable.SequenceEqual(tables[0])&&script.CodeTable944.SequenceEqual(tables[1])&&script.ReturnTable944.SequenceEqual(tables[2]),"all native tables are retained from the same source bytes");
        var random=new Random(944);int cases=1024;
        for(int c=0;c<cases;c++)
        {
            int block=c%7==0?-1:tables[0][random.Next(tables[0].Length)];bool cutoff=(c&1)==0;
            int callerWord=tables[1][random.Next(tables[1].Length)];
            int count=c%17==0?Sys4IntegerReturnStack.NativeCapacity:random.Next(7);
            var returnWords=Enumerable.Range(0,count).Select(_=>tables[2][random.Next(tables[2].Length)]+3).ToArray();
            var returnBytes=returnWords.Select(w=>Sys4Header.Size+w*4).ToArray();
            var frame=Sys4NativeFrameCapture944.Encode(script,-1,7,block,Sys4Header.Size+callerWord*4,returnBytes,cutoff);
            // Independent reference: raw fixture arrays/Array.IndexOf, not the
            // capture helper or parser's footer lookup implementation.
            Check(frame.BlockIndex==(block<0?-1:Array.IndexOf(tables[0],block)),"block first-match native index");
            Check(frame.CodeIndex==(cutoff?-1:Array.IndexOf(tables[1],callerWord)),"cutoff omission and parent first-match index");
            Check(frame.ReturnIndices.SequenceEqual(returnWords.Select(w=>Array.IndexOf(tables[2],w-3))),"native bottom-first return indices and +3 arithmetic");
            var restored=Sys4NativeSaveFrame710.Resolve(frame,raw);
            Check(restored.BlockWord==(block<0?(uint?)null:(uint)block)&&restored.CodeWord==(cutoff?(uint?)null:(uint)callerWord),"existing independent native reader reconstructs both registers");
            Check(restored.ReturnWords.Select(x=>checked((int)x)).SequenceEqual(returnWords),"existing reader reconstructs every return word");
        }
        var unknown=new Sys4Script(script.Header,script.Instructions,script.InstructionDataEnd,blockTable:tables[0]);
        Check(!unknown.FooterTablesKnown944&&Refuses(()=>Sys4NativeFrameCapture944.Encode(unknown,-1,7,2,92,Array.Empty<int>(),false)),"synthetic missing metadata is unknown, not empty native tables");
        Check(Refuses(()=>Sys4NativeFrameCapture944.Encode(script,-1,7,null,92,Array.Empty<int>(),false)),"unknown block register refuses");
        Check(Refuses(()=>Sys4NativeFrameCapture944.Encode(script,-1,7,2,null,Array.Empty<int>(),false)),"unknown parent continuation refuses");
        Check(Sys4NativeFrameCapture944.Encode(script,-1,7,2,null,Array.Empty<int>(),true).CodeIndex==-1,"cutoff needs no fabricated current code register");
        Check(Refuses(()=>Sys4NativeFrameCapture944.Encode(script,-1,7,15,92,Array.Empty<int>(),false)),"unmatched block refuses");
        Check(Refuses(()=>Sys4NativeFrameCapture944.Encode(script,-1,7,2,120,Array.Empty<int>(),false)),"unmatched caller refuses");
        Check(Refuses(()=>Sys4NativeFrameCapture944.Encode(script,-1,7,2,92,new[]{92,120},false)),"unmatched return refuses rather than silently truncating prefix");
        var prefix=Sys4NativeFrameCapture944.EncodeAuthoredCutoff945(script,-1,7,2,new[]{92,120,108});
        Check(prefix.ReturnIndices.SequenceEqual(new[]{0}),"only authenticated cutoff uses native first-unmatched prefix termination");
        Check(Sys4NativeSaveFrame710.Resolve(prefix,raw).ReturnWords.SequenceEqual(new uint[]{8}),"independent reader reconstructs the accepted native prefix only");
        Check(Sys4NativeFrameCapture944.EncodeAuthoredCutoff945(script,-1,7,2,new[]{120,92}).ReturnIndices.Length==0,"native prefix stops at first unmatched,not filtering later matches");
        Check(Refuses(()=>Sys4NativeFrameCapture944.Encode(script,-1,7,2,null,new[]{120,92},true)),"idle/general cutoff refusal stays strict");
        Check(Refuses(()=>Sys4NativeFrameCapture944.Encode(script,-1,7,2,91,Array.Empty<int>(),false)),"misaligned caller refuses");
        Check(Refuses(()=>Sys4NativeFrameCapture944.Encode(script,-1,7,2,92,new int[Sys4IntegerReturnStack.NativeCapacity+1],false)),"return capacity stays native owner bound");
        var copy=(byte[])raw.Clone();var frozen=Sys4ScriptParser.Parse(copy);copy[frozen.Header.Tables[1].ByteOffset]^=0x7f;
        Check(frozen.CodeTable944.SequenceEqual(tables[1]),"post-parse input mutation cannot alter native footer snapshot");
        bool readOnly=false;try{((IList<int>)frozen.CodeTable944)[0]=123;}catch(NotSupportedException){readOnly=true;}
        Check(readOnly,"footer storage is not exposed mutable");
        Check(Refuses(()=>new Sys4Vm().CaptureQuiescentNativeFrames944()),"unknown/nonrestored owner refuses before capture");
        File.WriteAllText(Path.Combine(output,"native-frame-capture944.json"),JsonSerializer.Serialize(new{status="PASS944_NATIVE_FRAME_INDEX_SUBSET",checks,cases,
            scope="Native40D1E0 first-match/cutoff/return+3 frame subset,independent fixture equations and unchanged40F0C0-style reader,source snapshot/refusal gates. Not native execution,full packet,actual19E,writer,UI,ownership reconstruction or gameplay persistence acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS944 "+checks+" native frame-index/refusal/source-ownership checks; no writer enabled");
    }
}
