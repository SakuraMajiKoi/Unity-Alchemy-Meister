#nullable enable
using System;
using System.IO;
using System.Security.Cryptography;
using Kamidori.Legacy;
using Kamidori.Vfs;
namespace Kamidori.Scripting
{
// Metadata-only preparation, structurally separate from pixel source resolve/
// decode. Source classification MUST precede this lookup. Reads BMP metadata
// or only ACGF's first (bitmap-header) section; never RGB/alpha sections.
internal static class Sys4CollectionHeader693
{
 internal readonly struct Fact
 {
  internal readonly int Width,Height,BytesRead;internal readonly string HeaderSha256;
  internal Fact(int width,int height,int bytes,string sha){Width=width;Height=height;BytesRead=bytes;HeaderSha256=sha;}
 }
 internal static Fact Read(IReadOnlyVfs vfs,int sourceId,Func<int,bool> classifiedProtected)
 {
  if(!classifiedProtected(sourceId))throw new InvalidOperationException("Collection header requires prior protected-source classification.");
  var entry=vfs.ResolveNumeric(sourceId);
  using var stream=new FileStream(entry.SourcePath,FileMode.Open,FileAccess.Read,FileShare.Read);
  stream.Position=entry.Offset;return ReadBounded(stream,entry.Length);
 }
 internal static Fact ReadBounded(Stream stream,int entryLength)
 {
  if(stream==null||!stream.CanRead||entryLength<24)throw new InvalidDataException("Collection image metadata missing.");
  void Exact(byte[] bytes,int start,int count){while(count>0){var n=stream.Read(bytes,start,count);if(n==0)throw new EndOfStreamException("Collection metadata truncated.");start+=n;count-=n;}}
  var prefix=new byte[24];Exact(prefix,0,24);byte[] header;
  if(prefix[0]=='B'&&prefix[1]=='M')
  {
   if(entryLength<26)throw new InvalidDataException("Collection BMP header truncated.");header=new byte[26];Array.Copy(prefix,header,24);Exact(header,24,2);
  }
  else
  {
   if(!LegacyImageMetadata.IsAcgfContainer(prefix))throw new NotSupportedException("Collection metadata format unavailable.");
   int I(int at)=>prefix[at]|prefix[at+1]<<8|prefix[at+2]<<16|prefix[at+3]<<24;
   var expanded=I(12);var duplicate=I(16);var stored=I(20);
   if(expanded<28||expanded!=duplicate||expanded>0x1000000||stored<0||stored>entryLength-24||stored>0x1000000)throw new InvalidDataException("Collection bitmap-header bounds invalid.");
   header=new byte[checked(24+stored)];Array.Copy(prefix,header,24);Exact(header,24,stored);
  }
  if(!LegacyImageMetadata.TryRead(header,out var size))throw new InvalidDataException("Collection image dimensions unavailable.");
  using var sha=SHA256.Create();var hash=BitConverter.ToString(sha.ComputeHash(header)).Replace("-","");
  return new Fact(size.Width,size.Height,header.Length,hash);
 }
}
}
