#nullable enable
using System;
using System.IO;
using System.Collections.Generic;
using System.Buffers.Binary;
using System.Security.Cryptography;
namespace Kamidori.Scripting
{
//Development-only opaque thumbnail capability. File handles are read-only,
//share0; only54header bytes ever enter managed memory. Pixels are host black.
//Unsupported formats are refused, never represented as native decode failures.
internal sealed class Sys4NativeSaveThumbnail735
{
    private readonly string root;
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly ISys4PreparedNativeSurfaceLoader loader;
    private readonly Dictionary<string,int> prepared=new();
    internal int Queries{get;private set;}internal long HeaderBytesRead{get;private set;}
    internal int Loads{get;private set;}internal int PreparedHeaders{get;private set;}
    internal Sys4NativeSaveThumbnail735(string root,int drawMode,Sys4NativeSurfaceGeometryRegistry sources,ISys4PreparedNativeSurfaceLoader loader)
    {
        if(drawMode!=1)throw new NotSupportedException("Thumbnail735 supports only proven DrawMode1 handle owner.");
        if(string.IsNullOrEmpty(root)||sources==null||loader==null||!loader.IsOwnedBy(sources))throw new ArgumentException("Thumbnail requires explicit same-table owner and root.");
        this.root=Path.GetFullPath(root);this.sources=sources;this.loader=loader;
    }
    internal readonly struct Header
    {
        internal readonly int Width,Height;internal readonly string Key;
        internal string Sha256{get{using var hash=SHA256.Create();return BitConverter.ToString(hash.ComputeHash(Convert.FromBase64String(Key))).Replace("-","").ToLowerInvariant();}}
        internal Header(int width,int height,string key){Width=width;Height=height;Key=key;}
    }
    internal Header ReadHeader(FileStream file)
    {
        var b=new byte[54];int got=0;
        while(got<b.Length){int n=file.Read(b,got,b.Length-got);HeaderBytesRead+=n;if(n==0)throw new NotSupportedException("Truncated thumbnail header outside guarded profile.");got+=n;}
        int I(int at)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(at,4));
        int U(int at)=>BinaryPrimitives.ReadUInt16LittleEndian(b.AsSpan(at,2));
        int width=I(18),height=I(22);
        if(U(0)!=0x4d42||I(10)!=54||I(14)!=40||U(26)!=1||U(28)!=24||I(30)!=0||width<=0||height<=0)
            throw new NotSupportedException("Thumbnail format outside guarded BMP24 bottom-up profile.");
        long stride=((long)width*24+31)/32*4;
        if(stride*height>file.Length-54)throw new NotSupportedException("Thumbnail physical extent outside guarded profile.");
        //Native parser ignores historical bfSize14-short quirk and biSizeImage.
        return new Header(width,height,Convert.ToBase64String(b));
    }
    internal void Prepare(Action<int,Header> prepare)
    {
        if(prepared.Count!=0||PreparedHeaders!=0||!sources.SourceSetupAllowed)throw new InvalidOperationException("Thumbnail preparation is one inactive operation.");
        foreach(var path in Directory.EnumerateFiles(root,"*",SearchOption.TopDirectoryOnly))
        {
            var name=Path.GetFileName(path);
            if(!name.StartsWith("SAVE",StringComparison.OrdinalIgnoreCase)||!name.EndsWith(".STH",StringComparison.OrdinalIgnoreCase)||!int.TryParse(name.Substring(4,name.Length-8),out _))continue;
            using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.None,1,FileOptions.None);
            var h=ReadHeader(file);PreparedHeaders++;
            if(prepared.ContainsKey(h.Key))continue;
            //Private cache token only; never a native VFS/resource identity.
            int token=prepared.Count;prepare(token,h);prepared.Add(h.Key,token);
        }
    }
    internal FileStream? Open(int slot)
    {
        if(!Directory.Exists(root))throw new NotSupportedException("Read-only thumbnail root must exist; creation is forbidden.");
        Queries++;
        var name=Path.ChangeExtension(Sys4NativeSaveListing.SlotFileName(slot),"STH");
        try{return new FileStream(Path.Combine(root,name),FileMode.Open,FileAccess.Read,FileShare.None,1,FileOptions.None);}
        catch(Exception e)when(e is IOException or UnauthorizedAccessException){return null;}
    }
    internal int Load(FileStream file,int destination)
    {
        bool ok=sources.LoadFileForCommand735(destination,loader,()=>
        {
            var h=ReadHeader(file);
            if(!prepared.TryGetValue(h.Key,out int token))throw new NotSupportedException("Thumbnail header was not prepared; no live pixel fallback permitted.");
            return loader.Resolve(token);
        });
        if(ok)Loads++;return ok?0:2;
    }
}
}
