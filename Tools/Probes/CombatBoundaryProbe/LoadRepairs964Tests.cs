#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 964: repairs of the review of the faster load. Synthetic sound, pictures and font records only.
// Written against names that exist before and after the repairs, so the same test shows both.
internal static class LoadRepairs964Tests
{
    private const BindingFlags Any=BindingFlags.Instance|BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic;
    private static int checks;private static readonly List<string> failures=new(),notices=new();
    private static void Check(bool ok,string why){checks++;Console.WriteLine((ok?"ok      ":"FAILED964 ")+why);if(!ok)failures.Add(why);}
    private static void Listen(){notices.Clear();typeof(Sys4GdiFontFacts953).Assembly.GetType("Kamidori.Scripting.Sys4HostNotice964")?.GetField("Observer",Any)!.SetValue(null,(Action<string>)(s=>{lock(notices)notices.Add(s);}));}
    private static byte[] Wave(int seconds)
    {
        const int rate=44100,align=4;int size=rate*align*seconds;var b=new byte[44+size];void Text(int at,string s){for(int n=0;n<4;n++)b[at+n]=(byte)s[n];}
        Text(0,"RIFF");BitConverter.GetBytes(36+size).CopyTo(b,4);Text(8,"WAVE");Text(12,"fmt ");b[16]=16;b[20]=1;b[22]=2;BitConverter.GetBytes(rate).CopyTo(b,24);BitConverter.GetBytes(rate*align).CopyTo(b,28);b[32]=align;b[34]=16;Text(36,"data");BitConverter.GetBytes(size).CopyTo(b,40);
        for(int n=44;n<b.Length;n+=2)b[n]=(byte)(n>>4);return b;
    }
    // A mod supplies the saved track as RIFF: the load plays it, and the session ends without a late error. LoadCost953Tests.Load retires the client itself.
    internal static void Music(string root,string output,int slot,string track,string kind)
    {
        Listen();var folder=Path.Combine(output,kind+slot);var mods=Path.Combine(folder,"NoMods");Directory.CreateDirectory(mods);
        var data=kind=="riff"?Wave(4):new byte[4096];if(kind!="riff"){data[0]=data[1]=(byte)'O';data[1]=data[2]=(byte)'g';data[3]=(byte)'S';} // OggS and zeros
        File.WriteAllBytes(Path.Combine(mods,track),data);string seen="",error="";
        try
        {
            LoadCost953Tests.Load(root,folder,slot,0,client=>{seen="decoders="+string.Join(",",Enumerable.Range(0,13).Select(c=>client.Sound.Protocol.ReadKnownChannel(c)).Where(c=>c!=null).Select(Decoder))+" outcomes="+string.Join(",",client.Sound.Streams.Outcomes)+" readiness="+client.Sound.Streams.Readiness();return "";});
        }
        catch(Exception e){error=e.ToString();}
        Console.WriteLine("MUSIC964 "+kind+" slot="+slot+" "+seen);foreach(var n in notices)Console.WriteLine("NOTICE964 "+n);if(error!="")Console.WriteLine("ERROR964 "+error);
        if(kind=="riff"){Check(seen.Split("Sys4NativeWavePcm").Length>=3,"the restored session plays the RIFF track (beside one RIFF effect)");Check(error=="","the session retires without a late preparation error");}
        else Check(!error.Contains("retirement"),"a damaged Ogg track is never reported by the retirement");
        Check(notices.Count(n=>n.StartsWith("SOUND964_AHEAD_DISCARDED source="+track))==1,"the discarded preparation is logged once");
    }
    private static string Decoder(object? channel)
    {
        // The channel device behind the owned channel; its type name only.
        var todo=new Queue<(object,int)>();todo.Enqueue((channel!,0));var known=new HashSet<object>(ReferenceEqualityComparer.Instance);
        while(todo.Count>0)
        {
            var (o,depth)=todo.Dequeue();if(!known.Add(o)||depth>3)continue;var t=o.GetType();if(t.Name=="Sys4NativeWavePcm")return t.Name;
            foreach(var f in t.GetFields(Any).Where(f=>!f.IsStatic&&!f.FieldType.IsPrimitive&&f.FieldType!=typeof(string)&&!f.FieldType.IsArray&&f.FieldType.Namespace?.StartsWith("System")!=true))if(f.GetValue(o) is {} v&&v.GetType().Namespace=="Kamidori.Scripting")todo.Enqueue((v,depth+1));
        }
        return "other";
    }
    internal static void Pictures(string root,string output)
    {
        // 4096 x 4096 pixels, all zero: 64 MiB decoded, so four fill the bound.
        string mods=Path.Combine(output,"mods964");Directory.CreateDirectory(mods);const int count=6;var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),mods,Path.Combine(output,"none"));
        string File1(int n)=>Path.Combine(mods,"PIC964"+n+".BMP");
        try
        {
            for(int n=0;n<count;n++)
            {
                var h=new byte[54];h[0]=(byte)'B';h[1]=(byte)'M';h[10]=54;h[14]=40;BitConverter.GetBytes(4096).CopyTo(h,18);BitConverter.GetBytes(4096).CopyTo(h,22);h[26]=1;h[28]=24;
                using var f=File.Create(File1(n));f.Write(h);f.SetLength(54+4096L*4096*3);
            }
            Sys4NativeImageRgba.ForgetKept963();Sys4NativeImageRgba Ask(int n){var i=Sys4NativeImageRgba.DecodeKept963(vfs.Resolve("PIC964"+n+".BMP"),32);Check(Sys4NativeImageRgba.KeptBytes963<=256L<<20,"the bound holds after picture "+n+": "+(Sys4NativeImageRgba.KeptBytes963>>20));return i;}
            var first=Enumerable.Range(0,4).Select(Ask).ToArray();Check(Sys4NativeImageRgba.KeptBytes963==256L<<20,"startup fills the bound");
            Check(ReferenceEquals(Ask(0),first[0]),"picture 0 is kept and used again");
            var four=Ask(4);Check(ReferenceEquals(Ask(4),four),"a picture that only a load needs is kept although startup filled the bound");
            Check(ReferenceEquals(Ask(0),first[0]),"a picture in use stays");Check(!ReferenceEquals(Ask(1),first[1]),"the picture unused for the longest time made room");
        }
        finally{Sys4NativeImageRgba.ForgetKept963();for(int n=0;n<count;n++)File.Delete(File1(n));}
    }
    private static Sys4GdiFontFacts953? Idle()=>(Sys4GdiFontFacts953?)typeof(Sys4GdiFontFacts953).GetField("idle",Any)!.GetValue(null);
    private static byte[] Record(int size){var r=new byte[60];BitConverter.GetBytes(-size).CopyTo(r,0);BitConverter.GetBytes(400).CopyTo(r,16);r[23]=128;Sys4TextEncoding.ShiftJis.GetBytes("\uff2d\uff33 \u30b4\u30b7\u30c3\u30af").CopyTo(r,28);return r;}
    internal static void Facts()
    {
        Listen();
        foreach(int count in new[]{40,8}) // helper tasks, and the owner itself
        {
            void Use(Action<Sys4GdiFontFacts953>? also=null){using(Sys4GdiFontFacts953.Begin(true)){var f=Sys4GdiFontFacts953.Current!;for(int n=0;n<count;n++)f.Query(f.Get(Record(12+n)),0x82a0,6,false);also?.Invoke(f);}}
            string Try(Action a){try{a();return "";}catch(InvalidOperationException e){return e.Message;}}
            Sys4GdiFontFacts953.Forget();Use();Use();var store=Idle()!;
            var fonts=((IEnumerable)store.GetType().GetField("fonts",Any)!.GetValue(store)!).Cast<object>().Select(p=>(Sys4GdiFontFacts953.Font)p.GetType().GetProperty("Value")!.GetValue(p)!).ToArray();
            var raw=typeof(Sys4GdiFontFacts953.Font).GetField("Raw",Any)!;var good=raw.GetValue(fonts[3]);long failed=Sys4GdiFontFacts953.LateFailures963;notices.Clear();
            typeof(Sys4GdiFontFacts953).GetMethod("Join",Any)!.Invoke(store,null); // the sample check of the last scope is finished
            raw.SetValue(fonts[3],new byte[3]); // one query of the start check cannot run
            Check(Try(()=>Use())!="",count+" fonts: a failed check at load start fails this load");
            Check(Idle()==null,count+" fonts: the store with the failed check is dropped");
            Check(Try(()=>Use())=="",count+" fonts: the next load works");
            Check(Sys4GdiFontFacts953.LateFailures963==failed+1,count+" fonts: the failure is counted: "+(Sys4GdiFontFacts953.LateFailures963-failed));
            Check(notices.Count(n=>n.StartsWith("FONT964_CHECK_FAILED")&&n.Contains("failures="+Sys4GdiFontFacts953.LateFailures963+" "))==1,count+" fonts: the counter is logged once");
            raw.SetValue(fonts[3],good);
            // The check after a scope outside a load: the scope's answers stand, the store does not.
            Sys4GdiFontFacts953.Forget();failed=Sys4GdiFontFacts953.LateFailures963;
            string late=Try(()=>{using(Sys4GdiFontFacts953.Begin()){var f=Sys4GdiFontFacts953.Current!;for(int n=0;n<count;n++)f.Query(f.Get(Record(12+n)),0x82a0,6,false);raw.SetValue(f.Get(Record(14)),new byte[3]);}});
            Check(late==""&&Try(()=>{using(Sys4GdiFontFacts953.Begin(true)){}})==""&&Sys4GdiFontFacts953.LateFailures963==failed+1,count+" fonts: a sample check that cannot run after a scope only ends the store: '"+late+"'");
        }
        Sys4GdiFontFacts953.Forget();
    }
    internal static void Run(string root,string output,string part)
    {
        var p=part.Split(':');
        if(p[0]=="pictures")Pictures(root,output);else if(p[0]=="facts")Facts();else if(p[0]=="riff"||p[0]=="damaged")Music(root,output,int.Parse(p[1]),p[2],p[0]);else throw new ArgumentException(part);
        Console.WriteLine("REPAIRS964 "+part+" checks="+checks+" failures="+failures.Count);if(failures.Count!=0)throw new InvalidDataException("Load repairs964: "+failures.Count+" failures");Console.WriteLine("PASS load-repairs964");
    }
}
