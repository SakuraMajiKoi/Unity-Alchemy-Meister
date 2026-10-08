using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
// Precomputed native ANSI query results. No active encoding/GDI or case-folded fallback.
internal sealed class Sys4PreparedNativeFontCatalogCommands:ISys4PreparedNativeFontCatalogCommands
{
    private readonly Sys4Vm vm;
    private readonly Sys4NativeSurfaceGeometryRegistry sources;
    private readonly Sys4PreparedNativeFontCatalog catalog;
    private readonly string[] names;
    private readonly Dictionary<string,int> queries=new Dictionary<string,int>(StringComparer.Ordinal);
    internal Sys4PreparedNativeFontCatalogCommands(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry sources,Sys4PreparedNativeFontCatalog catalog)
    {
        if(vm==null||sources==null||catalog==null||!sources.SourceSetupAllowed)throw new ArgumentException("Inactive prepared native catalog owner required.");
        this.vm=vm;this.sources=sources;this.catalog=catalog;names=new string[catalog.Count];
        for(var n=0;n<names.Length;n++)
        {
            var raw=catalog.CopyFace(n);var length=Array.IndexOf(raw,(byte)0);names[n]=Sys4TextEncoding.ShiftJis.GetString(raw,0,length);
            if(!Sys4TextEncoding.ShiftJis.GetBytes(names[n]).AsSpan().SequenceEqual(raw.AsSpan(0,length)))throw new NotSupportedException("Ambiguous ANSI family decoding requires separate native string recovery.");
            PrepareQuery(names[n]);PrepareQuery("@"+names[n]);PrepareQuery("@@"+names[n]);
        }
        PrepareQuery("");
    }
    internal void PrepareQuery(string query)
    {
        if(query==null||!sources.SourceSetupAllowed)throw new InvalidOperationException("Native font query preparation requires inactive source owner.");
        if(queries.ContainsKey(query))return;
        var raw=Sys4TextEncoding.ShiftJis.GetBytes(query);var length=Array.IndexOf(raw,(byte)0);if(length<0)length=raw.Length;
        if(length!=raw.Length||!string.Equals(Sys4TextEncoding.ShiftJis.GetString(raw),query,StringComparison.Ordinal))throw new NotSupportedException("Native ANSI query roundtrip/NUL policy requires separate recovery.");
        queries.Add(query,catalog.FindAnsi(raw,length));
    }
    public bool IsOwnedBy(Sys4Vm owner,Sys4NativeSurfaceGeometryRegistry table)=>ReferenceEquals(owner,vm)&&ReferenceEquals(table,sources);
    internal bool EnumerationPrepared=>catalog.EnumerationPrepared;
    public int Count()=>catalog.NativeCount;
    public string Name(int index)=>(uint)index<(uint)names.Length?names[index]:"";
    public bool Find(string query,out int index)
    {if(!catalog.EnumerationPrepared){index=-1;return true;}return queries.TryGetValue(query,out index);} //423A50 constructor-empty vector reads no family bytes; prepared adapters retain explicit query provenance.
}
}
