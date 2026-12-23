#nullable enable
using System;
using System.IO;
using System.Security.Cryptography;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{
// Identity of the native engine that this port reproduces. Startup48F110 calls
//48EC40 once, before the script loader: it reads FileVersion from the engine's
// own version resource and stores characters0,2,3,4 at VM+57E00. No later code
// writes them, so the value is immutable (NativeSaveFormatTag951.md).
// An instance exists only for the reviewed engine image. Saves, SYS4INI and
// scripts are no source: authored files carry"433 ", the engine writes"433F".
internal sealed class Sys4NativeEngineIdentity954
{
    internal const string ImageName="age.exe",
        ReviewedImageSha256="977923a70f4170a5bb5847cef2a1f05ef1e79b45699c1204af29243be6ee84f4",ReviewedFileVersion="4.33F";
    internal string ImageSha256{get;}
    internal string FileVersion{get;}
    internal uint FormatTag{get;}
    private Sys4NativeEngineIdentity954(string sha,string version,uint tag){ImageSha256=sha;FileVersion=version;FormatTag=tag;}

    // The review covers one image hash together with its version text.
    internal static Sys4NativeEngineIdentity954 FromProfile(string imageSha256,string fileVersion)
    {
        if(!string.Equals(imageSha256,ReviewedImageSha256,StringComparison.Ordinal))
            throw new NotSupportedException("The installed engine image is not the reviewed one: "+imageSha256);
        uint tag=TagOf(fileVersion);
        if(!string.Equals(fileVersion,ReviewedFileVersion,StringComparison.Ordinal))
            throw new NotSupportedException("The engine version is not the reviewed one.");
        return new Sys4NativeEngineIdentity954(imageSha256,fileVersion,tag);
    }
    internal static Sys4NativeEngineIdentity954 FromImage(byte[] image)
    {
        if(image==null)throw new ArgumentNullException(nameof(image));
        return FromProfile(BitConverter.ToString(Sys4Sha256Bytes961.Hash(image)).Replace("-","").ToLowerInvariant(),ReviewedFileVersion);
    }
    // Reads the user's own engine file as data. It is never executed.
    internal static Sys4NativeEngineIdentity954? FromInstallation(IReadOnlyVfs vfs,out string? refusal)
    {
        refusal=null;
        try
        {
            if(vfs!=null&&vfs.TryResolve(ImageName,out var entry))return FromImage(entry.ReadAllBytes());
            refusal="the installation has no engine image "+ImageName;
        }
        catch(NotSupportedException e){refusal=e.Message;}
        catch(IOException e){refusal="the engine image cannot be read: "+e.GetType().Name;}
        catch(UnauthorizedAccessException e){refusal="the engine image cannot be read: "+e.GetType().Name;}
        return null;
    }
    //48EC84..48ECB1: text[0],[2],[3],[4] become header bytes4..7.
    internal static uint TagOf(string version)
    {
        bool Digit(int n)=>version[n]>='0'&&version[n]<='9';
        if(version==null||version.Length!=5||version[1]!='.'||!Digit(0)||!Digit(2)||!Digit(3)||version[4]<=' '||version[4]>'~')
            throw new InvalidDataException("The engine version does not have the form digit, dot, two digits, one character.");
        return version[0]|(uint)version[2]<<8|(uint)version[3]<<16|(uint)version[4]<<24;
    }
}
}
