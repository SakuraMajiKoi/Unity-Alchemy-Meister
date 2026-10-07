using System;
using System.IO;
using System.Collections.Generic;
using System.Security.Cryptography;
using Kamidori.Scripting;
using Kamidori.Vfs;
#if UNITY_EDITOR
using Kamidori.Legacy;
using UnityEngine;
#endif
internal static class NativeImageRgbaTests
{
    internal static void Run(IReadOnlyVfs vfs,string output)
    {
        var checks=0;var words=0;void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Native image bytes: "+message);}
        void Int(byte[] b,int at,int value)=>BitConverter.GetBytes(value).CopyTo(b,at);
        byte[] Bitmap(byte[] top,int bits)
        {
            const int w=3,h=2;var stride=(w*(bits/8)+3)&~3;var b=new byte[54+stride*h];b[0]=(byte)'B';b[1]=(byte)'M';Int(b,2,b.Length);Int(b,10,54);Int(b,14,40);Int(b,18,w);Int(b,22,h);b[26]=1;b[28]=(byte)bits;
            for(var y=0;y<h;y++)for(var x=0;x<w;x++){var from=(y*w+x)*4;var to=54+(h-1-y)*stride+x*(bits/8);b[to]=top[from+2];b[to+1]=top[from+1];b[to+2]=top[from];if(bits==32)b[to+3]=top[from+3];}return b;
        }
        byte[] Section(byte[] raw,bool compressed)
        {
            var stored=new List<byte>();if(compressed){for(var n=0;n<raw.Length;n+=8){stored.Add(255);for(var j=n;j<Math.Min(n+8,raw.Length);j++)stored.Add(raw[j]);}}else stored.AddRange(raw);
            var b=new byte[12+stored.Count];Int(b,0,raw.Length);Int(b,4,raw.Length);Int(b,8,stored.Count);stored.CopyTo(b,12);return b;
        }
        byte[] Container(byte[] top,bool palette,bool alpha,bool compressed)
        {
            const int w=3,h=2;var header=new byte[56+(palette?8:0)];header[0]=(byte)'B';header[1]=(byte)'M';Int(header,16,40);Int(header,20,w);Int(header,24,h);header[28]=1;header[30]=(byte)(palette?8:24);
            if(palette){Int(header,48,2);header[60]=51;header[61]=34;header[62]=17;header[63]=200;}
            var stride=(w*(palette?1:3)+3)&~3;var rgb=new byte[stride*h];var a=new byte[w*h];
            for(var y=0;y<h;y++)for(var x=0;x<w;x++){var from=(y*w+x)*4;var to=(h-1-y)*stride+x*(palette?1:3);if(palette)rgb[to]=(byte)(top[from]==0?0:1);else{rgb[to]=top[from+2];rgb[to+1]=top[from+1];rgb[to+2]=top[from];}a[y*w+x]=top[from+3];}
            var data=new List<byte>();var prefix=new byte[12];System.Text.Encoding.ASCII.GetBytes("ACGF").CopyTo(prefix,0);Int(prefix,4,alpha?2:1);data.AddRange(prefix);data.AddRange(Section(header,compressed));data.AddRange(Section(rgb,compressed));
            if(alpha){var ah=new byte[24];System.Text.Encoding.ASCII.GetBytes("ACIF").CopyTo(ah,0);Int(ah,4,1);Int(ah,12,w*h);Int(ah,16,w);Int(ah,20,h);data.AddRange(ah);data.AddRange(Section(a,compressed));}return data.ToArray();
        }
        var colors=new byte[]{17,34,51,255,17,34,51,128,9,8,7,0,0,0,0,255,0,0,0,0,254,1,127,17};
        var paletteColors=new byte[]{17,34,51,255,0,0,0,128,17,34,51,0,0,0,0,255,17,34,51,0,0,0,0,17};
        var fixtures=new List<(byte[] Data,byte[] Expected)>();
        foreach(var bits in new[]{24,32}){var expected=(byte[])colors.Clone();if(bits==24)for(var n=3;n<expected.Length;n+=4)expected[n]=255;fixtures.Add((Bitmap(colors,bits),expected));}
        foreach(var pal in new[]{false,true})foreach(var alpha in new[]{false,true})foreach(var compressed in new[]{false,true})
        {var source=pal?paletteColors:colors;var expected=(byte[])source.Clone();if(!alpha)for(var n=3;n<expected.Length;n+=4)expected[n]=255;fixtures.Add((Container(source,pal,alpha,compressed),expected));}
        foreach(var fixture in fixtures)
        {
            var decoded=Sys4NativeImageRgba.Decode(fixture.Data,32);Check(decoded.Width==3&&decoded.Height==2&&decoded.Pixels.AsSpan().SequenceEqual(fixture.Expected),"independent BMP/AGF row/palette/alpha/raw/literal-compressed packet");words+=decoded.Pixels.Length;
            foreach(var key in new[]{0u,0xff000000u,0xff112233u,0x80112233u})
            {
                var keyed=decoded.WithColorKey(key);for(var n=0;n<keyed.Length;n+=4){var expectedArgb=(ulong)fixture.Expected[n+3]*16777216+(ulong)fixture.Expected[n]*65536+(ulong)fixture.Expected[n+1]*256+fixture.Expected[n+2];
                    for(var channel=0;channel<4;channel++)Check(keyed[n+channel]==(expectedArgb==key?0:fixture.Expected[n+channel]),"fullARGB key preserves partial alpha/hidden RGB");}
            }
#if UNITY_EDITOR
            var legacy=AgfDecoder.Decode(fixture.Data,"numeric-image-packet");try{var pixels=legacy.GetPixels32();for(var y=0;y<2;y++)for(var x=0;x<3;x++){var c=pixels[(1-y)*3+x];var at=(y*3+x)*4;Check(c.r==decoded.Pixels[at]&&c.g==decoded.Pixels[at+1]&&c.b==decoded.Pixels[at+2]&&c.a==decoded.Pixels[at+3],"accepted Unity logical pixels unchanged");}}finally{UnityEngine.Object.DestroyImmediate(legacy);}
#endif
        }
        foreach(var malformed in new[]{0,1,2,3})
        {
            var data=Bitmap(colors,24);if(malformed==0)Int(data,22,-2);else if(malformed==1)Int(data,14,108);else if(malformed==2)Int(data,10,55);else data[28]=16;
            var gated=false;try{Sys4NativeImageRgba.Decode(data,32);}catch(NotSupportedException){gated=true;}Check(gated,"unrecovered BMP/profile format stays gated");
        }
        var profileGated=false;try{Sys4NativeImageRgba.Decode(fixtures[0].Data,16);}catch(NotSupportedException){profileGated=true;}Check(profileGated,"native16-bit conversion not fabricated");
        var originalPixels=0;foreach(var id in new[]{13366,14172})
        {
            var data=vfs.ResolveNumeric(id).ReadAllBytes();var decoded=Sys4NativeImageRgba.Decode(data,32);var dimensions=Kamidori.Legacy.LegacyImageMetadata.TryRead(data,out var metadata);
            Check(dimensions&&decoded.Width==metadata.Width&&decoded.Height==metadata.Height,"first-battle original metadata matches logical decode");
            using(var hash=SHA256.Create())Check(decoded.SourceSha256==BitConverter.ToString(hash.ComputeHash(data)).Replace("-",""),"original immutable payload SHA identity");originalPixels+=decoded.Width*decoded.Height;
#if UNITY_EDITOR
            var legacy=AgfDecoder.Decode(data,"numeric-pinned-image-"+id);try{var pixels=legacy.GetPixels32();for(var y=0;y<decoded.Height;y++)for(var x=0;x<decoded.Width;x++){var c=pixels[(decoded.Height-1-y)*decoded.Width+x];var at=(y*decoded.Width+x)*4;Check(c.r==decoded.Pixels[at]&&c.g==decoded.Pixels[at+1]&&c.b==decoded.Pixels[at+2]&&c.a==decoded.Pixels[at+3],"accepted original Unity logical pixel parity");}}finally{UnityEngine.Object.DestroyImmediate(legacy);}
#endif
        }
        File.WriteAllText(Path.Combine(output,"native-image-rgba-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"packets\":"+fixtures.Count+",\"packetBytes\":"+words+",\"originalPixels\":"+originalPixels+",\"scope\":\"Required native32-bit logical BMP/ACGF RGBA/header/key/hash preparation; native padding/device format/mutable/factory/video/gameplay acceptance separate\"}");
    }
}
