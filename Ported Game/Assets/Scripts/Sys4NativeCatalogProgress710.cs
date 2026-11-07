#nullable enable
using System;
using System.IO;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
//40CBB0 +478590: decode nonzero saved catalog flags as ordered updates.
//Zero entries leave the native catalog's existing flags untouched. Baseline
//catalog/source admission and applying updates are separate, unimplemented gates.
internal sealed class Sys4NativeCatalogProgress710
{
    internal readonly struct Update
    {
        internal readonly uint ResourceId,Flags;
        internal Update(uint resource,uint flags){ResourceId=resource;Flags=flags;}
    }
    internal readonly Update[] Updates;
    private Sys4NativeCatalogProgress710(Update[] updates){Updates=updates;}
    internal static uint Power(uint value,uint exponent,uint modulus)
    {
        if(modulus==0)throw new InvalidDataException("Native catalog modulus is zero.");
        uint result=1;
        //Native always performs32 squarings, including exponent0. Its initial
        //result stays1 when exponent0/modulus1; do not normalize that to0.
        for(int bit=0;bit<32;bit++)
        {
            if((exponent&(1u<<bit))!=0)result=(uint)(((ulong)result*value)%modulus);
            value=(uint)(((ulong)value*value)%modulus);
        }
        return result;
    }
    internal static Sys4NativeCatalogProgress710 Read(Sys4NativeShared710 shared)
    {
        var updates=new List<Update>();var catalog=shared.Catalog;
        if(catalog.Length<8)throw new InvalidDataException("Native3.20 catalog encryption header is incomplete.");
        uint Word(ReadOnlyMemory<byte> block,int at)=>Sys4NativeSaveContainer710.U(block.Span,at*4);
        void Decode(ReadOnlyMemory<byte> block,bool extended)
        {
            int count=block.Length/4;
            if(extended&&count<=2)return; //Native only enters extended loop when count>2.
            uint exponent=Word(block,0)^0x87912345u,modulus=Word(block,1);
            for(int index=0;index<count-2;index++)
            {
                uint value=Word(block,index+2);if(value==0)continue;
                uint resource=(uint)index;
                if(extended)
                {
                    long remaining=index;int selector=0;
                    while(selector<256)
                    {
                        uint length=Word(shared.Selectors,selector);
                        if(length>int.MaxValue)throw new InvalidDataException("Negative native selector extent refused.");
                        if(remaining<length)break;
                        remaining-=length;selector++;
                    }
                    if(selector==256)throw new InvalidDataException("Native extended catalog exceeds selector coverage.");
                    resource=((uint)selector<<24)|((uint)remaining&0x00ffffffu);
                }
                updates.Add(new Update(resource,Power(value,exponent,modulus)));
            }
        }
        Decode(catalog,false);Decode(shared.Extended,true);
        return new Sys4NativeCatalogProgress710(updates.ToArray());
    }
}
}
