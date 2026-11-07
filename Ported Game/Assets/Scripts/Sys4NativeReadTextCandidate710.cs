#nullable enable
using System;

namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeReadTextDb
{
    //46F690 creates the empty queue/hash owner;46F880 allocates fresh flag
    //arrays and reads raw DWORDs. Only a fresh candidate may use this factory.
    //Applying a file to an existing database/queue has different lifetime
    //semantics and is deliberately not exposed here.
    internal static Sys4NativeReadTextDb CreateFreshNativeCandidate710(Sys4NativeReadTextFile710 file)
    {
        if(file==null)throw new ArgumentNullException(nameof(file));
        var candidate=new Sys4NativeReadTextDb();
        foreach(var record in file.Records)
        {
            var words=new int[record.Count];
            for(int n=0;n<words.Length;n++)words[n]=unchecked((int)record.Flag(n));
            candidate.flags.Add(record.ScriptId,words);
        }
        return candidate;
    }
}
}
