using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class NativeMusicIndexTests
{
    private static byte[] Blob(params int[] words)
    {
        using var stream=new MemoryStream();using var writer=new BinaryWriter(stream);
        writer.Write(1);writer.Write(new byte[256]);writer.Write(0);
        foreach(var word in words)writer.Write(word);
        return stream.ToArray();
    }
    internal static void Run(string output)
    {
        var checks=0;void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException("Native music index: "+message);}
        foreach(var presence in new[]{0,-1,int.MinValue})
        {
            var value=Sys4IndexReader.ReadNativeMusicBlob(Blob(presence,999));
            Check(value.FirstBackendWords.Count==0&&value.PcmBackendWords.Count==0,"signed absent marker consumes no vector");
            Check(value.StartOffset==264&&value.EndOffset==268&&value.PresenceWord==presence,"exact caller cursor after absent marker");
        }
        foreach(var marker in new[]{1,168,int.MaxValue})
        {
            var value=Sys4IndexReader.ReadNativeMusicBlob(Blob(marker,2,101,102,3,201,202,203,999));
            Check(value.FirstBackendWords.SequenceEqual(new uint[]{101,102})&&value.PcmBackendWords.SequenceEqual(new uint[]{201,202,203}),"two owner vectors in native order");
            Check(value.EndOffset==296,"positive marker does not impose a synthetic seek length");
        }
        foreach(var count in new[]{0,-1,int.MinValue})
        {
            var value=Sys4IndexReader.ReadNativeMusicBlob(Blob(1,count,1,unchecked((int)0x80000001u),999));
            Check(value.FirstBackendWords.Count==0&&value.PcmBackendWords[0]==0x80000001u,"native signed nonpositive first count, raw unsigned words");
            Check(value.EndOffset==280,"empty vector still consumes its count");
        }
        foreach(var bytes in new[]{Blob(),Blob(1),Blob(1,1),Blob(1,0),Blob(1,0,2,8),Blob(1,int.MaxValue)})
        {
            try{Sys4IndexReader.ReadNativeMusicBlob(bytes);Check(false,"truncation must reject");}
            catch(InvalidDataException){Check(true,"bounded truncation rejects before allocation/read");}
        }
        var authored=new List<uint>{0,35,0x81000001};var tables=new Sys4NativePcmInitialMusicTables(authored);authored[1]=999;
        Check(tables.FlatCount==3&&tables.PackedBankCount==0&&(uint)tables.ReadFlatWord(1)==35,"fresh packed constructor and immutable authored copy");
        Check((uint)tables.ReadFlatWord(0)==0&&(uint)tables.ReadFlatWord(2)==0x81000001u,"flat words preserve zero/signed bits without interpretation");
        try{tables.ReadPackedCount(0);Check(false,"unowned packed bank cannot be read");}
        catch(NotSupportedException){Check(true,"unowned packed bank fails closed");}
        try{tables.ReadPackedAllocationWord(0,1);Check(false,"unowned packed allocation cannot be read");}
        catch(NotSupportedException){Check(true,"unowned packed allocation fails closed");}
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output,"native-music-index366-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"scope\":\"Native music vector/cursor/unsigned-word/fresh packed knownness contracts. No physical audio, canonical producer activation, save or C3 acceptance.\"}");
    }
    internal static void RunAuthored(string root,string output)
    {
        Run(output);
        var data=File.ReadAllBytes(Path.Combine(root,"Ported Game/Original Game/SYS4INI.BIN"));
        string hash;using(var digest=SHA256.Create())hash=BitConverter.ToString(digest.ComputeHash(data)).Replace("-","");
        if(hash!="0F061F10505631B10DA734B090F6F424247FD95C96C4121AD823C837B7CBC652")throw new InvalidDataException("Authored music index identity changed.");
        var music=Sys4IndexReader.ReadNativeMusic(data);
        uint[] expected={1,2,3,4,5,6,7,8,9,10,1,12,13,1,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,31,32,33,34,35,36,37,38,39,40};
        if(music.StartOffset!=1473688||music.EndOffset!=1473860||music.PresenceWord!=168||music.FirstBackendWords.Count!=0||!music.PcmBackendWords.SequenceEqual(expected))
            throw new InvalidDataException("Authored music vectors differ from independently extracted numeric oracle.");
        var index=Sys4IndexReader.Read(data);
        if(index.Entries[(int)music.PcmBackendWords[34]].Name!="BGM036.OGG")throw new InvalidDataException("Title36 table/catalog provenance differs.");
        File.WriteAllText(Path.Combine(output,"native-music-index366-authored.json"),"{\"status\":\"PASS_SCOPED_AUTHORED_MUSIC\",\"firstCount\":0,\"pcmCount\":40,\"presenceWord\":168,\"selection36Resource\":35,\"sha256\":\""+hash+"\",\"scope\":\"Exact native index vectors including aliases, compared to independent numeric extraction. No physical audio or startup acceptance.\"}");
    }
}
