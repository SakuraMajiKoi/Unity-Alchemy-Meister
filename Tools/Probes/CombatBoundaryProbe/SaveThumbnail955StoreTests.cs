using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Store=Kamidori.Runtime.Sys4NativeSaveStore949;
using Request=Kamidori.Runtime.Sys4NativeSaveRequest949;
using Sth=Kamidori.Scripting.Sys4NativeSaveThumbnail955;
// The slot writer949 with pictures made by955 (synthetic and black). Adapted to
// 952: a request no longer carries the shared draws.
internal static class SaveThumbnail955StoreTests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Store955: "+why);}
        // Reuses the writer suite's own genuine packet parts; only the picture is ours.
        const BindingFlags all=BindingFlags.Static|BindingFlags.NonPublic;var suite=typeof(NativeSaveStore949Tests);
        object admission=suite.GetMethod("Admission",all)!.Invoke(null,new object[]{root,output})!;
        dynamic Get(object tuple,string field)=>tuple.GetType().GetField(field)!.GetValue(tuple)!;
        object x=suite.GetMethod("Parts",all)!.Invoke(null,new object[]{root,"Ported Game/Saves/NativeImport710/InputsA/SAVE/SAVE32.DAT",admission})!;
        string folder=Path.GetFullPath(Path.Combine(output,"Slots"));Directory.CreateDirectory(folder);var store=Store.OpenIsolatedTest(true,folder);
        var pictures=new[]{Sth.Encode(Sth.Shrink(SaveThumbnail955Tests.Picture(955))),Sth.BlackFile()};
        for(int slot=0;slot<pictures.Length;slot++)
        {
            var request=new Request(slot,(Sys4NativeSavePacket947)Get(x,"Item1"),(Sys4NativeSaveHeader947)Get(x,"Item2"),(Sys4NativeSaveEncoder947.Keys)Get(x,"Item3"),(byte[])Get(x,"Item4"),pictures[slot]);
            Check(store.Submit(request)==Store.Admission.Accepted,"accepted "+slot);Store.Outcome? r=null;var watch=System.Diagnostics.Stopwatch.StartNew();
            while((r=store.Poll())==null&&watch.Elapsed.TotalSeconds<60)Thread.Sleep(5);
            Check(r!=null&&r.State==Store.State.Saved&&r.ThumbnailSha256==SaveThumbnail955Tests.Sha(pictures[slot]),"saved "+slot+": "+r?.State+"/"+r?.Reason+" "+r?.Error);
            byte[] back=SaveThumbnail955Tests.Read(Path.Combine(folder,"SAVE0"+slot+".STH"));Check(back.AsSpan().SequenceEqual(pictures[slot])&&Sth.Encode(Sth.Decode(back)).AsSpan().SequenceEqual(back),"published picture reads back "+slot);
        }
        Check(store.Close(5000),"writer closes");Console.WriteLine("PASS955 store949 "+checks+" checks");
    }
}
