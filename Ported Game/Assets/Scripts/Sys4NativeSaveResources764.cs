#nullable enable
using System;
using System.IO;

namespace Kamidori.Scripting
{
// Immutable admission metadata, NOT installed textures/surfaces or a second
// live graphics manager. Proven40D1E0writer/40FAA0loops; see763native oracle.
internal sealed class Sys4NativeSaveResources764
{
    internal readonly struct Primary
    {
        internal readonly int Id,Flag;internal readonly uint OpaqueWord;
        internal bool Reload=>Flag==1&&Id>=0;
        internal Primary(int id,int flag,uint opaque){Id=id;Flag=flag;OpaqueWord=opaque;}
    }
    internal readonly struct Secondary
    {
        internal readonly int Id,Flag;internal readonly uint Parameter,OpaqueWord3,OpaqueWord4;
        internal bool Reload=>Flag==1&&Id>=0;
        internal Secondary(int id,uint parameter,int flag,uint a,uint b){Id=id;Parameter=parameter;Flag=flag;OpaqueWord3=a;OpaqueWord4=b;}
    }
    private readonly Primary[] primary=new Primary[100]; //410B10 bound;12byte stride.
    private readonly Secondary[] secondary=new Secondary[1000]; //410C43 bound;20byte stride.
    internal ReadOnlySpan<Primary> PrimaryRecords=>primary;
    internal ReadOnlySpan<Secondary> SecondaryRecords=>secondary;
    internal int PrimaryReloadCount {get;}
    internal int SecondaryReloadCount {get;}
    internal Sys4NativeSaveResources764(ReadOnlySpan<byte> payload)
    {
        if(payload.Length<0x5304)throw new InvalidDataException("Saved resource tables are truncated.");
        for(int i=0;i<primary.Length;i++)
        {int at=0x34+i*12;primary[i]=new Primary(I(payload,at),I(payload,at+4),U(payload,at+8));if(primary[i].Reload)PrimaryReloadCount++;}
        for(int i=0;i<secondary.Length;i++)
        {int at=0x4e4+i*20;secondary[i]=new Secondary(I(payload,at),U(payload,at+4),I(payload,at+8),U(payload,at+12),U(payload,at+16));if(secondary[i].Reload)SecondaryReloadCount++;}
    }
    private static uint U(ReadOnlySpan<byte> p,int at)=>Sys4NativeSaveContainer710.U(p,at);
    private static int I(ReadOnlySpan<byte> p,int at)=>unchecked((int)U(p,at));
}
}
