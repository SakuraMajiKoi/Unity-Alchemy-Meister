#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
namespace Kamidori.Scripting
{
// Exact native glyph-query inputs. Only a synchronous preparation batch owns
// this key/cache; no cross-session, font-source or provider lifetime is assumed.
internal readonly struct Sys4GlyphQueryKey935:IEquatable<Sys4GlyphQueryKey935>
{
    private readonly string primary,reference;
    private readonly (int Local,int Requested,int Aspect,int Weight,int Index,int Pitch,uint Box,int Flag,uint Character,int Format,int Thread) values;
    internal Sys4GlyphQueryKey935(byte[] primary,int local,int requested,int aspect,int weight,int index,int pitch,uint box,int flag,uint character,int format,byte[] reference)
    {
        if(primary==null||primary.Length!=60||reference==null||reference.Length!=20)
            throw new ArgumentException("Explicit selected primary and current31424 records required.");
        this.primary=Convert.ToBase64String(primary);this.reference=Convert.ToBase64String(reference);
        values=(local,requested,aspect,weight,index,pitch,box,flag,character,format,Thread.CurrentThread.ManagedThreadId);
    }
    public bool Equals(Sys4GlyphQueryKey935 other)=>primary==other.primary&&reference==other.reference&&values.Equals(other.values);
    internal bool IsInitialized=>primary!=null&&reference!=null;
    public override bool Equals(object? value)=>value is Sys4GlyphQueryKey935 other&&Equals(other);
    public override int GetHashCode()=>unchecked((StringComparer.Ordinal.GetHashCode(primary??string.Empty)*397^StringComparer.Ordinal.GetHashCode(reference??string.Empty))*397^values.GetHashCode());
}
// The private template never leaves the cache. Every packet retains independent
// mutable descriptor storage. The caller chooses full copies or939 private
// immutable bitmap sharing; no bitmap array escapes that producer. Failed or
// domain-refused results are never memoized.
internal sealed class Sys4PreparedGlyphBatch935<T> where T:class
{
    private readonly Dictionary<Sys4GlyphQueryKey935,T> prepared=new();
    private readonly Func<T,T> clone;
    private readonly Predicate<T> admitted;
    internal int Hits{get;private set;}
    internal int Queries{get;private set;}
    internal Sys4PreparedGlyphBatch935(Func<T,T> clone,Predicate<T> admitted)
    {this.clone=clone??throw new ArgumentNullException(nameof(clone));this.admitted=admitted??throw new ArgumentNullException(nameof(admitted));}
    internal T Resolve(Sys4GlyphQueryKey935 key,Func<T> query)
    {
        if(query==null)throw new ArgumentNullException(nameof(query));
        if(!key.IsInitialized)throw new ArgumentException("Glyph batch requires captured query inputs.",nameof(key));
        if(prepared.TryGetValue(key,out var template)){Hits++;return clone(template);}
        Queries++;var value=query();
        if(admitted(value))prepared.Add(key,clone(value));
        return value;
    }
}
}
