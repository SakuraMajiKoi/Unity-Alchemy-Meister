using Kamidori.Runtime;
using Kamidori.Scripting;

// A 0x204 draw takes only prepared strings. The planner follows the strings that
// prepared scripts can assign; a restored session also holds the strings that
// were saved. Every string cell that some prepared script draws must therefore
// be prepared with its restored value. Prints cells, lengths and hashes only.
internal static class RestoredText957Tests
{
    internal static void Run(string root,string output,string slots)
    {
        int cells=0,open=0;
        foreach(int slot in slots.Split(',').Select(int.Parse))MenuEntries957Tests.Restore(root,Path.Combine(output,"Save"+slot.ToString("000")),slot,(client,mode)=>
        {
            var s=client.Session;var direct=s.Direct??throw new InvalidDataException("direct text owner");
            var strings=s.Core.Vm.CaptureGlobalDataSnapshot().Strings;
            var literals=new HashSet<string>(s.Closure.Values.SelectMany(x=>x.Script.Instructions.SelectMany(i=>Enumerable.Range(0,i.ArgumentCount).Where(n=>i.Argument(n).Type==2).Select(n=>x.Script.TryGetDataString(i.Argument(n).RawValue,out var t)?t:null))).OfType<string>(),StringComparer.Ordinal);
            var drawn=strings.Where(x=>s.DirectGlobals.Contains(x.Key)||s.DirectBanks.Any(b=>x.Key>=b[0]&&x.Key<b[1])).OrderBy(x=>x.Key).ToArray();
            var missing=drawn.Where(x=>!direct.Strings.Contains(x.Value)).ToArray();cells+=drawn.Length;open+=missing.Length;
            Console.WriteLine("TEXT save="+slot+" mode="+mode+" string cells="+strings.Count+" drawn="+drawn.Length+" prepared="+direct.Strings.Count+" missing="+missing.Length+" of them literal in a prepared script="+missing.Count(x=>literals.Contains(x.Value)));
            foreach(var x in missing.Take(60))Console.WriteLine("  MISSING "+x.Key.ToString("X")+" length="+x.Value.Length+" sha="+Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.Unicode.GetBytes(x.Value)),0,6)+" literal="+literals.Contains(x.Value)+" single="+s.DirectGlobals.Contains(x.Key));
        });
        Console.WriteLine((open==0?"PASS":"FAIL")+"957_RESTORED_TEXT cells="+cells+" missing="+open);
        if(open!=0)throw new InvalidDataException("Restored text 957: "+open+" drawn string cells are not prepared.");
    }
    // A saved string with a control character: the load must still succeed with every other string prepared, and the drawing command must still refuse it.
    internal static void Unusual(string root,string output,int slot)
    {
        const uint cell=0x27B;const string odd="A\u0001B";Directory.CreateDirectory(output);string fixture="Ported Game\\Saves\\NativeImport710\\InputsA\\SAVE\\SAVE"+slot.ToString("00")+".DAT";
        RestoreSession788Tests.Run(root,output,true,true,owned832:true,fixture907:fixture,live946:(prep,caller,music,sound,files,catalog,_)=>
        {
            prep.Candidate.SetGlobalString(cell,odd);Sys4CanonicalRestoreClient832 loaded;try{loaded=Sys4CanonicalRestoreClient832.Prepare(prep,caller,music,sound,files,catalog,prepareHostInput834:true);}catch(Exception e){Console.WriteLine("UNUSUAL load failed: "+e.GetType().Name+": "+e.Message);throw;}
            using var client=loaded;
            var s=client.Session;if(!s.Core.Vm.TryGetGlobalString(cell,out var held)||held!=odd||!s.DirectGlobals.Contains(cell)&&!s.DirectBanks.Any(b=>cell>=b[0]&&cell<b[1]))throw new InvalidDataException("the odd string is not in a drawn cell");
            var missing=s.Core.Vm.CaptureGlobalDataSnapshot().Strings.Where(x=>s.DirectGlobals.Contains(x.Key)||s.DirectBanks.Any(b=>x.Key>=b[0]&&x.Key<b[1])).Where(x=>!s.Direct!.Strings.Contains(x.Value)).Select(x=>x.Key).ToArray();
            string? refusal=null;try{s.Direct!.PrepareStrings(new[]{odd});}catch(NotSupportedException e){refusal=e.Message;}
            Console.WriteLine("UNUSUAL loaded; drawn cells not prepared="+string.Join(",",missing.Select(x=>x.ToString("X")))+" refusal="+refusal);
            if(!missing.SequenceEqual(new[]{cell})||refusal==null)throw new InvalidDataException("exactly the odd string must be left out, and refused by the text owner");
        });
        Console.WriteLine("PASS957_UNUSUAL_TEXT save="+slot);
    }
}
