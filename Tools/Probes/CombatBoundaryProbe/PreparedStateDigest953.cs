using System.Collections;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Kamidori.Scripting;
// 953 equality oracle: walks the complete object graph reachable from one restored
// owner and keeps one ordered SHA-256 per declaring type and field, so two builds
// can be compared field by field. Object identity and aliasing are part of the
// digest (visit ordinals), except for the types in ByContent, which are immutable
// values: there only the content counts, because sharing them cannot be observed.
// Hashes and counts only; no text, pixel or sound value is ever written.
internal sealed class PreparedStateDigest953
{
    // Immutable after construction; no array of theirs escapes un-copied.
    internal static readonly string[] ByContent=
    {
        "Sys4PreparedNativeDirectGlyph","Sys4PreparedNativeFont","Sys4PreparedNativeFont+Glyph","Sys4PreparedNativeFont+Glyph+ImmutableBitmaps939",
        "Sys4PreparedNativeFontLayout","Sys4PreparedNativeFontRebuild","Sys4PreparedNativeFontFamilyHistory",
        "Sys4GlyphPacketSelection937+Snapshot","Sys4PreparedNativeDirectText+EncodedString"
    };
    // Collections that are never written after construction: content and order only.
    internal static readonly string[] ByContentFields={"Kamidori.Scripting.Sys4PreparedNativeDirectText+PreparedVocabulary.admitted"};
    private readonly Dictionary<object,int> visited=new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<object,byte[]> content=new(ReferenceEqualityComparer.Instance);
    private readonly Dictionary<string,(IncrementalHash Hash,long Count)> fields=new(StringComparer.Ordinal);
    private readonly Dictionary<Type,FieldInfo[]> layouts=new();
    private readonly Queue<(object Owner,string Path)> pending=new();
    private readonly HashSet<string> excluded;
    internal long Objects=>visited.Count;
    internal readonly SortedSet<string> Opaque=new(StringComparer.Ordinal);
    internal PreparedStateDigest953(IEnumerable<string> excluded){this.excluded=new(excluded,StringComparer.Ordinal);}
    // Compiler-generated names carry a member ordinal that shifts with any added member.
    private static string Plain(string n)=>System.Text.RegularExpressions.Regex.Replace(n,@"(c__DisplayClass|b__|d__)\d+","$1N");
    private static string Name(Type t)=>t.FullName is {} n?Plain(n).Split('[')[0]+(t.IsGenericType?"<"+string.Join(",",t.GetGenericArguments().Select(a=>a.Name))+">":""):t.Name;
    private FieldInfo[] Layout(Type type)
    {
        if(layouts.TryGetValue(type,out var known))return known;
        var all=new List<FieldInfo>();
        for(var t=type;t!=null&&t!=typeof(object)&&t!=typeof(ValueType);t=t.BaseType)
            all.AddRange(t.GetFields(BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.DeclaredOnly).OrderBy(f=>f.Name,StringComparer.Ordinal));
        return layouts[type]=all.ToArray();
    }
    private void Put(string field,ReadOnlySpan<byte> bytes)
    {
        ref var slot=ref CollectionsMarshal.GetValueRefOrAddDefault(fields,field,out bool exists);
        if(!exists)slot=(IncrementalHash.CreateHash(HashAlgorithmName.SHA256),0);
        slot.Hash.AppendData(bytes);slot.Count++;
    }
    private static bool IsOpaque(Type t)=>typeof(Delegate).IsAssignableFrom(t)||typeof(MemberInfo).IsAssignableFrom(t)||typeof(Pointer).IsAssignableFrom(t)||
        typeof(System.Threading.Thread).IsAssignableFrom(t)||typeof(System.Threading.WaitHandle).IsAssignableFrom(t)||typeof(System.Threading.Tasks.Task).IsAssignableFrom(t)||
        typeof(SafeHandle).IsAssignableFrom(t)||typeof(Stream).IsAssignableFrom(t)||typeof(Exception).IsAssignableFrom(t)||
        t.Namespace!=null&&(t.Namespace.StartsWith("System.Diagnostics")||t.Namespace.StartsWith("System.Threading")||t.Namespace.StartsWith("System.IO")||t.Namespace.StartsWith("System.Reflection")||t.Namespace.StartsWith("System.Text")||t.Namespace.StartsWith("Microsoft"));
    private static bool Blittable(Type t)=>t.IsPrimitive&&t!=typeof(IntPtr)&&t!=typeof(UIntPtr)||t.IsEnum;
    private static byte[] Bits(object v)
    {
        var t=v.GetType();if(t.IsEnum)v=Convert.ChangeType(v,Enum.GetUnderlyingType(t));
        return v switch{bool b=>new[]{b?(byte)1:(byte)0},byte b=>new[]{b},sbyte b=>new[]{unchecked((byte)b)},char c=>BitConverter.GetBytes(c),short s=>BitConverter.GetBytes(s),ushort s=>BitConverter.GetBytes(s),
            int i=>BitConverter.GetBytes(i),uint i=>BitConverter.GetBytes(i),long l=>BitConverter.GetBytes(l),ulong l=>BitConverter.GetBytes(l),float f=>BitConverter.GetBytes(f),double d=>BitConverter.GetBytes(d),_=>throw new InvalidDataException("Digest953 primitive "+t)};
    }
    private static byte[] Raw(Array a)
    {
        var bytes=new byte[Buffer.ByteLength(a)];Buffer.BlockCopy(a,0,bytes,0,bytes.Length);return bytes;
    }
    private static bool IsContent(Type t)=>t.FullName!=null&&t.Namespace=="Kamidori.Scripting"&&Array.IndexOf(ByContent,t.FullName.Substring("Kamidori.Scripting.".Length))>=0;
    // Content digest of an immutable value, independent of sharing.
    private byte[] Content(object o)
    {
        if(content.TryGetValue(o,out var known))return known;
        using var h=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        void One(object? v)
        {
            if(v==null){h.AppendData(new byte[]{0});return;}
            var t=v.GetType();h.AppendData(new byte[]{1});
            if(Blittable(t)){h.AppendData(Bits(v));return;}
            if(v is string s){h.AppendData(BitConverter.GetBytes(s.Length));h.AppendData(Encoding.Unicode.GetBytes(s));return;}
            if(v is Array a){h.AppendData(BitConverter.GetBytes(a.Length));if(Blittable(t.GetElementType()!))h.AppendData(SHA256.HashData(Raw(a)));else foreach(var x in a)One(x);return;}
            if(v is IDictionary d){h.AppendData(BitConverter.GetBytes(d.Count));foreach(DictionaryEntry e in d){One(e.Key);One(e.Value);}return;}
            if(v is IEnumerable list&&t.Namespace!=null&&t.Namespace.StartsWith("System")){foreach(var x in list)One(x);h.AppendData(new byte[]{2});return;}
            if(IsContent(t)){h.AppendData(Content(v));return;}
            if(t.IsValueType){foreach(var f in Layout(t))One(f.GetValue(v));return;}
            throw new InvalidDataException("Digest953 content type holds "+t);
        }
        foreach(var f in Layout(o.GetType()))if(!excluded.Contains(Name(f.DeclaringType!)+"."+f.Name))One(f.GetValue(o));
        return content[o]=h.GetHashAndReset();
    }
    private void Value(string field,object? v)
    {
        if(v==null){Put(field,new byte[]{0});return;}
        var t=v.GetType();
        if(Blittable(t)){Put(field,Bits(v));return;}
        if(v is string s){Put(field,SHA256.HashData(Encoding.Unicode.GetBytes(s)));return;}
        if(v is IntPtr p){Put(field,new[]{p==IntPtr.Zero?(byte)0:(byte)1});return;}
        if(v is UIntPtr u){Put(field,new[]{u==UIntPtr.Zero?(byte)0:(byte)1});return;}
        if(v is decimal||v is DateTime||v is TimeSpan||v is Guid){Put(field,Encoding.ASCII.GetBytes(t.Name));return;}
        if(IsContent(t)){Put(field,Content(v));return;}
        if(IsOpaque(t))
        {
            Opaque.Add(Name(t));Put(field,Encoding.ASCII.GetBytes(v is Delegate d?"delegate "+Name(d.Method.DeclaringType!)+"."+Plain(d.Method.Name):Name(t)));
            if(v is Delegate g)foreach(var part in g.GetInvocationList())if(part.Target!=null&&!IsOpaque(part.Target.GetType()))Value(field+"@target",part.Target);
            return;
        }
        if(t.IsValueType){foreach(var f in Layout(t))Field(f,v,field);return;}
        if(visited.TryGetValue(v,out int id)){Put(field,BitConverter.GetBytes(id));return;}
        id=visited.Count+1;visited.Add(v,id);Put(field,BitConverter.GetBytes(-id));Put(field+"@type",Encoding.ASCII.GetBytes(Name(t)));
        pending.Enqueue((v,field));
    }
    private void Field(FieldInfo f,object owner,string prefix)
    {
        string name=Name(f.DeclaringType!)+"."+f.Name;if(excluded.Contains(name))return;
        if(f.FieldType.IsPointer||f.FieldType.IsByRef)return;
        // Two lookup tables whose layout differs between builds: compare their complete content.
        if(name=="Kamidori.Scripting.Sys4NativeAdvText.packetIds"){Put(name,Pairs((IEnumerable<KeyValuePair<(int Node,uint Character),int>>)f.GetValue(owner)!));return;}
        if(name=="Kamidori.Scripting.Sys4PreparedNativeDirectText.appendedVocabularies953")return; // joined to strings below
        if(name=="Kamidori.Scripting.Sys4PreparedNativeDirectText.strings"){Put(name,Strings(owner,(Dictionary<string,byte[]>)f.GetValue(owner)!));return;}
        if(f.DeclaringType!.Namespace?.StartsWith("System")==true)name=prefix+"/"+name;
        if(Array.IndexOf(ByContentFields,name)>=0){Put(name,Fixed(f.GetValue(owner)!));return;}
        Value(name,f.GetValue(owner));
    }
    private static byte[] Pairs(IEnumerable<KeyValuePair<(int Node,uint Character),int>> ids)
    {
        using var h=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach(var p in ids.OrderBy(p=>p.Key.Node).ThenBy(p=>p.Key.Character)){h.AppendData(BitConverter.GetBytes(p.Key.Node));h.AppendData(BitConverter.GetBytes(p.Key.Character));h.AppendData(BitConverter.GetBytes(p.Value));}
        return h.GetHashAndReset();
    }
    private readonly Dictionary<object,(string Text,byte[] Hash)[]> tables=new(ReferenceEqualityComparer.Instance);
    private byte[] Strings(object owner,Dictionary<string,byte[]> own)
    {
        static (string Text,byte[] Hash)[] Rows(Dictionary<string,byte[]> t)=>t.Select(p=>(p.Key,SHA256.HashData(p.Value))).ToArray();
        var rows=Rows(own).AsEnumerable();
        if(owner.GetType().GetField("appendedVocabularies953",BindingFlags.Instance|BindingFlags.NonPublic)?.GetValue(owner) is Array many)foreach(var shared in many)
        {
            var table=(Dictionary<string,byte[]>)shared.GetType().GetField("admitted",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(shared)!;
            if(!tables.TryGetValue(table,out var known))tables.Add(table,known=Rows(table));
            // A string of the main table is never kept twice by the earlier build.
            var main=owner.GetType().GetField("preparedVocabulary",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(owner)!;
            var admitted=(Dictionary<string,byte[]>)main.GetType().GetField("admitted",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(main)!;
            rows=rows.Concat(known.Where(r=>!admitted.ContainsKey(r.Text)));
        }
        using var h=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach(var r in rows.OrderBy(r=>r.Text,StringComparer.Ordinal)){h.AppendData(SHA256.HashData(Encoding.Unicode.GetBytes(r.Text)));h.AppendData(r.Hash);}
        return h.GetHashAndReset();
    }
    private byte[] Fixed(object o)
    {
        if(content.TryGetValue(o,out var known))return known;
        using var h=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach(var (text,bytes) in (Dictionary<string,byte[]>)o){h.AppendData(SHA256.HashData(Encoding.Unicode.GetBytes(text)));h.AppendData(SHA256.HashData(bytes));}
        return content[o]=h.GetHashAndReset();
    }
    // Arrays and collections are recorded under the field that first reaches them.
    private void Visit(object o,string path)
    {
        var t=o.GetType();string name=t.IsArray||t.Namespace?.StartsWith("System")==true?path:Name(t);
        if(o is Array a)
        {
            var e=t.GetElementType()!;Put(name+"[]",BitConverter.GetBytes(a.Length));
            if(Blittable(e))Put(name+"[]",SHA256.HashData(Raw(a)));else foreach(var x in a)Value(name+"[*]",x);
            return;
        }
        if(t.Namespace?.StartsWith("System")==true)
        {
            // Collections by their enumeration order; capacities and hash layouts are not state.
            if(o is IDictionary d){Put(name+"#",BitConverter.GetBytes(d.Count));foreach(DictionaryEntry e in d){Value(name+".key",e.Key);Value(name+".value",e.Value);}return;}
            if(o is IEnumerable list){int n=0;foreach(var x in list){Value(name+".item",x);n++;}Put(name+"#",BitConverter.GetBytes(n));return;}
        }
        foreach(var f in Layout(t))Field(f,o,name);
    }
    internal SortedDictionary<string,(string Sha256,long Count)> Compute(params object[] roots)
    {
        foreach(var r in roots)Value("root",r);
        while(pending.Count>0){var (owner,path)=pending.Dequeue();Visit(owner,path);}
        var result=new SortedDictionary<string,(string,long)>(StringComparer.Ordinal);
        foreach(var (k,v) in fields)result.Add(k,(Convert.ToHexString(v.Hash.GetHashAndReset()).ToLowerInvariant(),v.Count));
        return result;
    }
}
