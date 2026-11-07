#nullable enable
using System;
using System.Collections.Generic;
using System.IO;

namespace Kamidori.Scripting
{
// A snapshot of observed canonical current-data maps, not a native preservation
// certificate or disk-profile replacement. Strings are immutable; dictionaries
// are independently owned. The host budget measures logical key/value bytes,
// excluding CLR dictionary/object overhead.
internal sealed class Sys4NativeSharedSnapshot762
{
    private readonly Dictionary<uint,int> integers;
    private readonly Dictionary<uint,string> strings;
    internal int IntegerCount=>integers.Count;
    internal int StringCount=>strings.Count;

    private Sys4NativeSharedSnapshot762(Dictionary<uint,int> integers,Dictionary<uint,string> strings)
    {this.integers=integers;this.strings=strings;}

    internal static Sys4NativeSharedSnapshot762 Capture(
        IReadOnlyDictionary<uint,int> sourceIntegers,IReadOnlyDictionary<uint,string> sourceStrings,int maximumBytes)
    {
        if(sourceIntegers==null||sourceStrings==null)throw new ArgumentNullException();
        if(maximumBytes<0)throw new ArgumentOutOfRangeException(nameof(maximumBytes));
        long bytes=(long)sourceIntegers.Count*(sizeof(uint)+sizeof(int))+(long)sourceStrings.Count*sizeof(uint);
        if(bytes>maximumBytes)throw new InvalidDataException("Shared snapshot exceeds its logical byte budget.");
        foreach(var pair in sourceStrings)
        {
            if(pair.Value==null)throw new InvalidDataException("Shared snapshot contains an invalid string value.");
            bytes+=(long)pair.Value.Length*sizeof(char);
            if(bytes>maximumBytes)throw new InvalidDataException("Shared snapshot exceeds its logical byte budget.");
        }
        var integers=new Dictionary<uint,int>(sourceIntegers.Count);
        var strings=new Dictionary<uint,string>(sourceStrings.Count);
        foreach(var pair in sourceIntegers)integers.Add(pair.Key,pair.Value);
        foreach(var pair in sourceStrings)strings.Add(pair.Key,pair.Value);
        return new Sys4NativeSharedSnapshot762(integers,strings);
    }

    internal bool Matches(IReadOnlyDictionary<uint,int> currentIntegers,IReadOnlyDictionary<uint,string> currentStrings)
    {
        if(currentIntegers.Count!=integers.Count||currentStrings.Count!=strings.Count)return false;
        foreach(var pair in integers)
            if(!currentIntegers.TryGetValue(pair.Key,out int value)||value!=pair.Value)return false;
        foreach(var pair in strings)
            if(!currentStrings.TryGetValue(pair.Key,out string? value)||!string.Equals(value,pair.Value,StringComparison.Ordinal))return false;
        return true;
    }

    internal void CopyToFresh(Dictionary<uint,int> destinationIntegers,Dictionary<uint,string> destinationStrings)
    {
        if(destinationIntegers.Count!=0||destinationStrings.Count!=0)
            throw new InvalidOperationException("Shared snapshot requires empty candidate maps.");
        foreach(var pair in integers)destinationIntegers.Add(pair.Key,pair.Value);
        foreach(var pair in strings)destinationStrings.Add(pair.Key,pair.Value);
    }
}
}
