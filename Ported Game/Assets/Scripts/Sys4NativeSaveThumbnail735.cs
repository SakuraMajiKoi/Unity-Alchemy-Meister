#nullable enable
using System;
using System.IO;
using System.Collections.Generic;
using System.Buffers.Binary;
namespace Kamidori.Scripting
{
//Development-only opaque thumbnail capability. File handles are read-only,
//share0; only54header bytes ever enter managed memory. Pixels are host black.
//Unsupported formats are refused, never represented as native decode failures.
//959: the only exception is EnablePictures959, for slots that its caller admits.
internal sealed class Sys4NativeSaveThumbnail735
{
    private readonly string root;
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly ISys4PreparedNativeSurfaceLoader loader;
    private readonly Dictionary<string,int> prepared=new();
    internal int Queries{get;private set;}internal long HeaderBytesRead{get;private set;}
    // 956: a slot of the own root may have no picture (a failed 1AE); the empty
    // answer then also counts as an answered row.
    internal bool AllowMissing956{get;set;}
    internal bool Answered956=>Loads>0||AllowMissing956&&Queries>0;
    internal int Loads{get;private set;}internal int PreparedHeaders{get;private set;}
    // 959: what may be seen of a slot. Null: nothing, the row stays black and its
    // pixels are not read. A SHA-256: a file with exactly these bytes. AnyPicture:
    // the user's own presentation. adopt makes a source of decoded RGBA pixels.
    internal const string AnyPicture959="any";
    private const int PictureTokens=0x40000000; // Above every header token; private to this loader.
    private Func<int,string?>? admits959;private Action<int,byte[],string>? adopt959;private int opened959=-1;
    private readonly Dictionary<string,int> pictures959=new();
    internal int Pictures959{get;private set;}internal int PictureSources959=>pictures959.Count;
    internal void EnablePictures959(Func<int,string?> admits,Action<int,byte[],string> adopt)
    {
        if(admits959!=null)throw new InvalidOperationException("One picture rule per thumbnail owner.");
        admits959=admits??throw new ArgumentNullException(nameof(admits));adopt959=adopt??throw new ArgumentNullException(nameof(adopt));
    }
    // The token of the real picture, or -1. Every doubt ends in the black source.
    // 974: pictures decoded before the list asks for them, for the hash that is computed here. Null: decoded here.
    internal Kamidori.Runtime.Sys4SaveListAhead974? Ahead974{get;set;}private byte[]? file974;
    internal static string Sha(byte[] file)=>BitConverter.ToString(Sys4Sha256Bytes961.Hash(file)).Replace("-","").ToLowerInvariant();
    private int seen974;
    // Owner thread, outside the list: one picture of the look-ahead becomes a source now instead of in the frame of the list.
    internal void Adopt974()
    {
        if(adopt959==null||!sources.SourceSetupAllowed||Ahead974?.Next(ref seen974) is not {} next||pictures959.ContainsKey(next.Sha))return;
        Source974(next.Sha,next.Rgba);
    }
    private int Source974(string sha,byte[] rgba)
    {int token=PictureTokens+pictures959.Count;adopt959!(token,rgba,sha);pictures959.Add(sha,token);return token;}
    private int Picture959(FileStream file)
    {
        if(admits959?.Invoke(opened959) is not {} wanted||file.Length!=Sys4NativeSaveThumbnail955.FileBytes)return -1;
        try
        {
            var bytes=file974??=new byte[Sys4NativeSaveThumbnail955.FileBytes];int got=0;
            while(got<bytes.Length){int n=file.Read(bytes,got,bytes.Length-got);if(n==0)return -1;got+=n;}
            string sha=Sha(bytes);
            if(wanted!=AnyPicture959&&wanted!=sha)return -1;
            if(!pictures959.TryGetValue(sha,out int token))
                token=Source974(sha,Ahead974?.Picture(sha,bytes)??Sys4NativeSaveThumbnail955.Decode(bytes));
            return token;
        }
        catch(Exception e)when(e is IOException or NotSupportedException){return -1;}
        finally{file.Position=0;}
    }
    internal Sys4NativeSaveThumbnail735(string root,int drawMode,Sys4NativeSurfaceGeometryRegistry sources,ISys4PreparedNativeSurfaceLoader loader)
    {
        if(drawMode!=1)throw new NotSupportedException("Thumbnail735 supports only proven DrawMode1 handle owner.");
        if(string.IsNullOrEmpty(root)||sources==null||loader==null||!loader.IsOwnedBy(sources))throw new ArgumentException("Thumbnail requires explicit same-table owner and root.");
        this.root=Path.GetFullPath(root);this.sources=sources;this.loader=loader;
    }
    internal readonly struct Header
    {
        internal readonly int Width,Height;internal readonly string Key;
        internal string Sha256{get{return BitConverter.ToString(Sys4Sha256Bytes961.Hash(Convert.FromBase64String(Key))).Replace("-","").ToLowerInvariant();}}
        internal Header(int width,int height,string key){Width=width;Height=height;Key=key;}
    }
    internal Header ReadHeader(FileStream file)
    {
        var b=new byte[54];int got=0;
        while(got<b.Length){int n=file.Read(b,got,b.Length-got);HeaderBytesRead+=n;if(n==0)throw new NotSupportedException("Truncated thumbnail header outside guarded profile.");got+=n;}
        return ParseHeader(b,file.Length);
    }
    //Pure header rule, shared with the save writer (949). Pixels are never read.
    internal static Header ParseHeader(byte[] b,long fileLength)
    {
        int I(int at)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(at,4));
        int U(int at)=>BinaryPrimitives.ReadUInt16LittleEndian(b.AsSpan(at,2));
        int width=I(18),height=I(22);
        if(U(0)!=0x4d42||I(10)!=54||I(14)!=40||U(26)!=1||U(28)!=24||I(30)!=0||width<=0||height<=0)
            throw new NotSupportedException("Thumbnail format outside guarded BMP24 bottom-up profile.");
        long stride=((long)width*24+31)/32*4;
        if(stride*height>fileLength-54)throw new NotSupportedException("Thumbnail physical extent outside guarded profile.");
        //Native parser ignores historical bfSize14-short quirk and biSizeImage.
        return new Header(width,height,Convert.ToBase64String(b,0,54));
    }
    // written: header of the pictures that this session itself will save (956).
    internal void Prepare(Action<int,Header> prepare,byte[]? written=null)
    {
        if(prepared.Count!=0||PreparedHeaders!=0||!sources.SourceSetupAllowed)throw new InvalidOperationException("Thumbnail preparation is one inactive operation.");
        foreach(var path in Directory.EnumerateFiles(root,"*",SearchOption.TopDirectoryOnly))
        {
            var name=Path.GetFileName(path);
            if(!name.StartsWith("SAVE",StringComparison.OrdinalIgnoreCase)||!name.EndsWith(".STH",StringComparison.OrdinalIgnoreCase)||!int.TryParse(name.Substring(4,name.Length-8),out _))continue;
            Header h;
            try{lock(Kamidori.Runtime.Sys4SaveListAhead974.Files){using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.None,1,FileOptions.None);h=ReadHeader(file);}}
            catch(Exception e)when(AllowMissing956&&(e is NotSupportedException or IOException or UnauthorizedAccessException)){continue;} // Load answers for it.
            PreparedHeaders++;
            if(prepared.ContainsKey(h.Key))continue;
            //Private cache token only; never a native VFS/resource identity.
            int token=prepared.Count;prepare(token,h);prepared.Add(h.Key,token);
        }
        if(written==null)return;
        var own=ParseHeader(written,written.Length);if(prepared.ContainsKey(own.Key))return;
        prepare(prepared.Count,own);prepared.Add(own.Key,prepared.Count);
    }
    internal FileStream? Open(int slot)
    {
        if(!Directory.Exists(root))throw new NotSupportedException("Read-only thumbnail root must exist; creation is forbidden.");
        Queries++;opened959=slot;
        var path=Path.Combine(root,Path.ChangeExtension(Sys4NativeSaveListing.SlotFileName(slot),"STH"));
        if(!File.Exists(path))return null;
        try{lock(Kamidori.Runtime.Sys4SaveListAhead974.Files)return new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.None,1,FileOptions.None);}
        catch(Exception e)when(e is IOException or UnauthorizedAccessException){return null;}
    }
    internal int Load(FileStream file,int destination)
    {
        int picture=Picture959(file);Header? known=null;
        // Own root: a damaged picture answers like a missing one, not as a native
        // decode result, and leaves the destination alone. The list stays usable.
        if(picture<0&&AllowMissing956)
        {
            try{known=ReadHeader(file);}catch(Exception e)when(e is NotSupportedException or IOException){return 1;}
            if(!prepared.ContainsKey(known.Value.Key))return 1;
        }
        bool ok=sources.LoadFileForCommand735(destination,loader,()=>
        {
            if(picture>=0){Pictures959++;return loader.Resolve(picture);}
            var h=known??ReadHeader(file);
            if(!prepared.TryGetValue(h.Key,out int token))throw new NotSupportedException("Thumbnail header was not prepared; no live pixel fallback permitted.");
            return loader.Resolve(token);
        });
        if(ok)Loads++;return ok?0:2;
    }
}
}
