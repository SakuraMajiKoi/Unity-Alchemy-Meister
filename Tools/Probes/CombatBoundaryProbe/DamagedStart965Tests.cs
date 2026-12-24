#nullable enable
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Scripting;
// 965: a damaged start music track that nobody plays (synthetic: 'OggS' and zeros, as a mod file).
// The start succeeds, the first use fails, and the end of the session (load, Title, exit) does not.
internal static class DamagedStart965Tests
{
    internal static void Run(string root,string output,string track)
    {
        var mods=Path.Combine(output,"mods965");Directory.CreateDirectory(mods);var data=new byte[4096];data[0]=(byte)'O';data[1]=data[2]=(byte)'g';data[3]=(byte)'S';File.WriteAllBytes(Path.Combine(mods,track),data);
        var notices=new List<string>();var failures=new List<string>();int checks=0;
        void Check(bool ok,string why){checks++;Console.WriteLine((ok?"ok      ":"FAILED965 ")+why);if(!ok)failures.Add(why);}
        string Try(Action a){try{a();return "";}catch(Exception e){return e.GetType().Name+": "+(e.InnerException??e).Message;}}
        Sys4HostNotice964.Observer=s=>{lock(notices)notices.Add(s);};
        try
        {
            var clock=Stopwatch.StartNew();var client=SetupCosts941Tests.Fresh963(root,true,mods:mods);Console.WriteLine("START965 "+clock.ElapsedMilliseconds+" ms");
            var late="";
            try
            {
                Check(Try(client.JoinStartMusic964)!="","the damaged track is one of the start tracks");
                Check(client.Sound.Streams.Readiness().Failed==1,"exactly one preparation failed: "+client.Sound.Streams.Readiness());
                int id=Enumerable.Range(1,400).First(n=>client.Sound.Pcm.ResolveForPreparation(n)?.LogicalId.Equals(track,StringComparison.OrdinalIgnoreCase)==true);
                var music=(Sys4CanonicalLoopMusicPreparation)typeof(Sys4CanonicalBootstrapClient).GetField("loopMusic",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(client)!;
                for(int n=0;n<2;n++){var use=Try(()=>music.PrepareIds(new[]{id}));Check(use!="","use "+(n+1)+" of the track fails: "+use);}
            }
            finally{late=Try(client.Dispose);}
            Check(late=="","the session ends without an error: "+late);
            Check(client.Sound.Bank==null||Try(client.Sound.Dispose)=="","the sound owner is retired completely");
        }
        finally{Sys4HostNotice964.Observer=null;}
        foreach(var n in notices)Console.WriteLine("NOTICE965 "+n);
        Check(notices.Count(n=>n.StartsWith("SOUND965_START_DISCARDED source="+track,StringComparison.OrdinalIgnoreCase))==1,"the failed preparation is logged once");
        Console.WriteLine("DAMAGED965 checks="+checks+" failures="+failures.Count);if(failures.Count!=0)throw new InvalidDataException("Damaged start965: "+string.Join("; ",failures));Console.WriteLine("PASS damaged-start965");
    }
}
