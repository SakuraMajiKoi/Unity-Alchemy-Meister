#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
internal interface ISys4FontLinkInputApi
{
    int Open(out IntPtr key);
    int Enumerate(IntPtr key,uint index,out byte[] name);
    int Close(IntPtr key);
}
// Live read-only replacement for catalog-inputs351.json. Same32-bit FontLink
// view, ANSI names, whitelist and raw S4IC checker inputs as retained351 proof.
// Unsupported provider failures reject this profile; no missing inputs become
// fabricated empty native state. Runtime does not write registry/preferences.
internal sealed class Sys4CanonicalCatalogInputCapture
{
    internal const string FontLinkPath="SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\FontLink\\SystemLink";
    private readonly byte[][] blocked;
    private readonly uint[] glyphs;
    internal int EnumeratedNames {get;}
    internal int BlockedNames=>blocked.Length;
    internal int RequiredGlyphs=>glyphs.Length;
    private Sys4CanonicalCatalogInputCapture(byte[][] blocked,uint[] glyphs,int enumerated)
    {this.blocked=blocked;this.glyphs=glyphs;EnumeratedNames=enumerated;}
    internal Sys4CanonicalFonts.CatalogInputs CreateInputs()
    {
        var copy=new byte[blocked.Length][];for(var n=0;n<copy.Length;n++)copy[n]=(byte[])blocked[n].Clone();
        return new Sys4CanonicalFonts.CatalogInputs{Blocked=copy,Glyphs=(uint[])glyphs.Clone()};
    }
    internal static Sys4CanonicalCatalogInputCapture Capture(byte[] settings,ISys4FontLinkInputApi? api=null)
    {
        var checkerValues=Sys4IndexReader.ReadStartupValues(settings,"VALIDFONTCHECKER");var glyphs=new uint[checkerValues.Count];
        for(var n=0;n<glyphs.Length;n++)
        {
            var bytes=checkerValues[n];
            if(bytes.Length is <1 or >2)throw new NotSupportedException("Native font checker exceeds the supported one/two-byte profile.");
            uint value=0;foreach(var b in bytes)value=(value<<8)|b;
            if(value==0)throw new InvalidDataException("Native font checker cannot be zero.");glyphs[n]=value;
        }
        api??=new Win32();var status=api.Open(out var key);
        if(status!=0||key==IntPtr.Zero)throw new NotSupportedException("Read-only32-bit font-link input provider unavailable: "+status);
        var blocked=new List<byte[]>();var enumerated=0;Exception? primaryFailure=null;
        try
        {
            for(uint index=0;;index++)
            {
                // Compatibility resource bound, not a recovered native count.
                if(index>=65536)throw new NotSupportedException("Font-link input enumeration exceeds supported profile.");
                status=api.Enumerate(key,index,out var name);if(status==259)break;
                if(status!=0)throw new NotSupportedException("Font-link enumeration incomplete: "+status);
                enumerated++;
                if(Allowed(name))continue;
                if(name.Length>31||Array.IndexOf(name,(byte)0)>=0)throw new NotSupportedException("Blocked font family exceeds supported native face input.");
                blocked.Add((byte[])name.Clone());
            }
        }
        catch(Exception e){primaryFailure=e;throw;}
        finally
        {
            try{if(api.Close(key)!=0)throw new InvalidOperationException("Read-only font-link key retirement failed.");}
            catch(Exception cleanup){if(primaryFailure!=null)throw new AggregateException(primaryFailure,cleanup);throw;}
        }
        return new Sys4CanonicalCatalogInputCapture(blocked.ToArray(),glyphs,enumerated);
    }
    private static readonly string[] AllowedFaces={"Meiryo","Meiryo Bold","Meiryo UI","Meiryo UI Bold","MS Gothic","MS PGothic","MS PGothic MC","MS UI Gothic","MS Mincho","MS PMincho"};
    private static bool Allowed(byte[] name)
    {
        foreach(var text in AllowedFaces)
        {
            if(name.Length!=text.Length)continue;var equal=true;
            for(var n=0;n<name.Length;n++)if(name[n]!=(byte)text[n]){equal=false;break;}
            if(equal)return true;
        }
        return false;
    }
    private sealed class Win32 : ISys4FontLinkInputApi
    {
        public int Open(out IntPtr key)=>RegOpenKeyExA(new IntPtr(unchecked((int)0x80000002)),FontLinkPath,0,0x20019|0x200,out key);
        public int Enumerate(IntPtr key,uint index,out byte[] name)
        {
            var buffer=new byte[260];var payload=new byte[4096];uint length=256,bytes=4096;
            var result=RegEnumValueA(key,index,buffer,ref length,IntPtr.Zero,IntPtr.Zero,payload,ref bytes);
            name=result==0?buffer.AsSpan(0,checked((int)length)).ToArray():Array.Empty<byte>();return result;
        }
        public int Close(IntPtr key)=>RegCloseKey(key);
        [DllImport("advapi32.dll",ExactSpelling=true,CharSet=CharSet.Ansi)]private static extern int RegOpenKeyExA(IntPtr root,string path,uint options,uint access,out IntPtr key);
        [DllImport("advapi32.dll",ExactSpelling=true)]private static extern int RegEnumValueA(IntPtr key,uint index,byte[] name,ref uint nameLength,IntPtr reserved,IntPtr type,byte[] data,ref uint dataLength);
        [DllImport("advapi32.dll",ExactSpelling=true)]private static extern int RegCloseKey(IntPtr key);
    }
}
}
