#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Kamidori.Scripting;

internal static class NativePcmQuantizationTests
{
    private const string OraclePath = "Tools/Artifacts/CombatC3Animated/NativeSound370Machine/repeat-0.bin";
    internal static void Run(string root, string output)
    {
        int checks=0;
        void Check(bool value,string meaning){checks++;if(!value)throw new InvalidOperationException("PCM370: "+meaning);}
        var precisions=new[]{Sys4NativePcmPrecision.Single24,Sys4NativePcmPrecision.Double53,Sys4NativePcmPrecision.Extended64};
        foreach(var precision in precisions)
        {
            Check(Sys4NativePcmQuantization.Integral(1,precision)==32767,"authored factor+1");
            Check(Sys4NativePcmQuantization.Integral(-1,precision)==-32767,"authored factor-1");
            Check(Sys4NativePcmQuantization.Integral(.5f,precision)==16383 &&
                Sys4NativePcmQuantization.Integral(-.5f,precision)==-16383,"truncate toward zero");
            var bytes=Enumerable.Repeat((byte)0xcc,16).ToArray();
            var n=Sys4NativePcmQuantization.Convert(new[]{new[]{1f,.5f,2f},new[]{-1f,-.5f,-2f}},3,precision,bytes,out var clipped);
            Check(n==12&&clipped&&bytes.SequenceEqual(new byte[]{255,127,1,128,255,63,1,192,255,127,0,128,204,204,204,204}),
                "literal signed16 interleave/clipping/untouched tail");
            var many=new[]{new float[5000],new float[5000],new float[5000]};
            Check(Sys4NativePcmQuantization.Convert(many,5000,precision,new byte[8192],out clipped)==8190&&!clipped,
                "4096/channels native frame cap");
        }
        var edge=BitConverter.Int32BitsToSingle(0x3f800100);
        Check(Sys4NativePcmQuantization.Integral(edge,Sys4NativePcmPrecision.Single24)==32768 &&
            Sys4NativePcmQuantization.Integral(edge,Sys4NativePcmPrecision.Double53)==32767,
            "precision24 rounds sample product across clip boundary");
        foreach(var bad in new[]{float.NaN,float.PositiveInfinity,float.NegativeInfinity,float.MaxValue})
        {
            var bytes=new byte[]{91,92,93,94};
            try{Sys4NativePcmQuantization.Convert(new[]{new[]{.5f,bad}},2,Sys4NativePcmPrecision.Single24,bytes,out _);Check(false,"unknown domain rejects");}
            catch(NotSupportedException){Check(bytes.SequenceEqual(new byte[]{91,92,93,94}),"reject before output mutation");}
        }
        try{Sys4NativePcmQuantization.Integral(1,(Sys4NativePcmPrecision)99);Check(false,"unknown precision rejects");}
        catch(NotSupportedException){Check(true,"unknown precision");}
        try{Sys4NativePcmQuantization.Convert(new[]{Array.Empty<float>()},0,(Sys4NativePcmPrecision)99,Array.Empty<byte>(),out _);Check(false,"empty unknown precision rejects");}
        catch(NotSupportedException){Check(true,"empty conversion requires known precision");}
        try{Sys4NativePcmQuantization.Convert(Array.Empty<float[]>(),1,precisions[0],new byte[8],out _);Check(false,"missing channels reject");}
        catch(NotSupportedException){Check(true,"missing allocation");}
        Directory.CreateDirectory(output);
        // Golden is an owned mathematical oracle, never game audio. Identity
        // reviewed by the publisher; reader also pins bytes before comparison.
        var path=Path.Combine(root,OraclePath);
        var data=File.ReadAllBytes(path);
        using(var sha=System.Security.Cryptography.SHA256.Create())
            Check(BitConverter.ToString(sha.ComputeHash(data)).Replace("-","")==
                "A61083B88071CCD4834033992CC8F82E1EE952AC52C4B56AD284774B1543C128","physical oracle identity");
        using(var reader=new BinaryReader(new MemoryStream(data)))
        {
            Check(reader.ReadUInt32()==0x50513453&&reader.ReadUInt32()==90124,"owned oracle header");
            uint creator=reader.ReadUInt32(),worker=reader.ReadUInt32();
            Check(creator==0x7f&&worker==0x27f,"fixture thread control observations, not native adoption");
            for(int sample=0;sample<90124;sample++)
            {
                var raw=reader.ReadInt32();var value=BitConverter.Int32BitsToSingle(raw);
                for(int implementation=0;implementation<2;implementation++)
                    foreach(var precision in precisions)
                    {
                        int expected=reader.ReadInt32();
                        if(Sys4NativePcmQuantization.Integral(value,precision)!=expected)
                            throw new InvalidOperationException("PCM370 machine mismatch sample="+sample+" raw="+raw.ToString("X8")+" precision="+precision+" oracle="+implementation);
                    }
            }
            Check(reader.BaseStream.Position==data.Length,"exact golden consumed");
        }
        File.WriteAllText(Path.Combine(output,"native-pcm-quantization370-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,machineSamples=90124,machineConversions=540744,
            scope="Explicit nearest x8724/53/64 signed32-domain PCM scale/truncate/clip/interleave; independent owned x86 SSE2/FISTP oracle. No actual codec, native caller/worker FPU adoption, physical audio or persistence."},new JsonSerializerOptions{WriteIndented=true}));
    }
}
