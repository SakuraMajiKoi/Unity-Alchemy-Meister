#nullable enable
using System;
using System.IO;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
//42DFE0/428BD0 use raw tag3 + "%8.8x" address;42E060 uses tag5
//for strings. Shared431880 loads these same integer/string maps. Opaque
//string bytes are not converted to dialogue text or applied to a session.
internal sealed class Sys4NativeSharedVariables710
{
    internal readonly IReadOnlyDictionary<uint,int> Integers;
    internal readonly IReadOnlyDictionary<uint,ReadOnlyMemory<byte>> Strings;
    private Sys4NativeSharedVariables710(Dictionary<uint,int> integers,Dictionary<uint,ReadOnlyMemory<byte>> strings)
    {Integers=integers;Strings=strings;}
    private static uint Address(ReadOnlySpan<byte> key,byte tag)
    {
        if(key.Length!=9||key[0]!=tag)throw new InvalidDataException("Unreviewed shared variable key type/width.");
        uint address=0;
        for(int n=1;n<9;n++)
        {
            byte b=key[n];int digit=b>=0x30&&b<=0x39?b-0x30:b>=0x61&&b<=0x66?b-0x61+10:-1;
            if(digit<0)throw new InvalidDataException("Shared address is not native lowercase eight-digit hexadecimal.");
            address=(address<<4)|(uint)digit;
        }
        return address;
    }
    internal static Sys4NativeSharedVariables710 Read(Sys4NativeShared710 shared)
    {
        var integers=new Dictionary<uint,int>();var strings=new Dictionary<uint,ReadOnlyMemory<byte>>();
        foreach(var entry in shared.Integers)integers.Add(Address(entry.Key.Span,3),unchecked((int)entry.Value));
        foreach(var entry in shared.Strings)strings.Add(Address(entry.Key.Span,5),entry.Value);
        return new Sys4NativeSharedVariables710(integers,strings);
    }
}
}
