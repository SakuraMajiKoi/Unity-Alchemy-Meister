using System;
namespace Kamidori.Scripting
{
//46038D–4605EB direct35598=0/31478=0 key, including native C-string truncation.
internal readonly struct Sys4NativeDecoratedGlyphKey
{
    private readonly ulong raw;
    internal readonly ulong Value;
    internal readonly int Length;
    private Sys4NativeDecoratedGlyphKey(ulong raw)
    {
        this.raw=raw;var length=0;while(length<6&&((raw>>(length*8))&255)!=0)length++;
        Length=length;Value=length==0?0:raw&((1UL<<(length*8))-1);
    }
    internal byte RawByte(int at){if((uint)at>6)throw new ArgumentOutOfRangeException();return (byte)(raw>>(at*8));}
    internal static Sys4NativeDecoratedGlyphKey Create(int primaryHeight,int weight,int existingFamilyIndex,ushort character)
    {
        if(existingFamilyIndex<1||existingFamilyIndex>4094||character==0)
            throw new NotSupportedException("Native cache requires existing bounded face-history index/nonzero word.");
        var family=unchecked((ushort)((((existingFamilyIndex&0xffc0)|0xc040)*2)|(existingFamilyIndex&0x7f)));
        var value=unchecked((ulong)(byte)(-primaryHeight)|((ulong)(byte)(weight+1)<<8)|((ulong)family<<16)|((ulong)character<<32));
        return new Sys4NativeDecoratedGlyphKey(value);
    }
    internal uint Hash()
    {
        uint hash=0;for(var b=0;b<Length;b++)hash=unchecked(hash*33+(uint)(sbyte)(Value>>(b*8)));return hash;
    }
}
// Native logical residency, not pointers/STL RAM. Positive prepared packet IDs represent allocated GGO pairs.
//4097 buckets/75% historical insertion count; ring4096 advances2; erasure creates real empty holes.
internal sealed class Sys4NativeDecoratedGlyphCache
{
    private const int InitialBuckets=4097,MaximumBuckets=InitialBuckets*3,Slots=4096;
    private Sys4NativeDecoratedGlyphKey[] keys=new Sys4NativeDecoratedGlyphKey[MaximumBuckets],scratchKeys=new Sys4NativeDecoratedGlyphKey[MaximumBuckets];
    private int[] values=new int[MaximumBuckets],scratchValues=new int[MaximumBuckets];
    private readonly int[] packets=new int[Slots/2];
    private bool pending;
    internal int BucketCount {get;private set;}=InitialBuckets;
    internal int HistoricalInsertCount {get;private set;}
    internal int NextSlot {get;private set;}
    internal bool MissPending=>pending;
    internal Sys4NativeDecoratedGlyphKey KeyAt(int bucket)=>keys[bucket];
    internal int ValueAt(int bucket)=>values[bucket];
    internal int PacketAt(int slot)=>packets[slot/2];
    private void RequireIdle(){if(pending)throw new InvalidOperationException("Native glyph replacement not completed.");}
    private int Find(Sys4NativeDecoratedGlyphKey key)
    {
        var at=(int)(key.Hash()%(uint)BucketCount);
        for(var n=0;n<BucketCount;n++,at=(at+1)%BucketCount)
        {if(keys[at].Length==0)return -1;if(keys[at].Length==key.Length&&keys[at].Value==key.Value)return at;}
        throw new NotSupportedException("Native full-table loop/failure policy remains unrecovered.");
    }
    internal bool TryFind(Sys4NativeDecoratedGlyphKey key,out int slot,out int packetId)
    {
        RequireIdle();var index=Find(key);slot=index<0?-1:values[index];packetId=index<0?0:packets[slot/2];return index>=0;
    }
    internal int BeginMiss()
    {
        RequireIdle();var previous=packets[NextSlot/2];
        if(previous!=0)
        {
            //46063A ascending hash scan erases first occupied node whose value is this ring slot.
            for(var n=0;n<BucketCount;n++)if(keys[n].Length!=0&&values[n]==NextSlot){keys[n]=default;break;}
        }
        packets[NextSlot/2]=0;pending=true;return previous;
    }
    internal void CompleteMiss(Sys4NativeDecoratedGlyphKey key,int preparedPacketId)
    {
        if(!pending||preparedPacketId<=0)throw new InvalidOperationException("Native positive prepared packet and pending replacement required.");
        // Preflight bounded growth before publishing packet/hash changes; actual exceptional allocator paths excluded.
        var index=Find(key);var inserted=index<0;
        if(inserted&&HistoricalInsertCount+1>BucketCount*75/100&&BucketCount==MaximumBuckets)
            throw new NotSupportedException("Prepared native glyph hash growth bound exhausted.");
        packets[NextSlot/2]=preparedPacketId;
        if(inserted){index=(int)(key.Hash()%(uint)BucketCount);while(keys[index].Length!=0)index=(index+1)%BucketCount;HistoricalInsertCount++;}
        keys[index]=key;values[index]=NextSlot;
        if(inserted&&HistoricalInsertCount>BucketCount*75/100)Grow();
        NextSlot=(NextSlot+2)&4095;pending=false;
    }
    private void Grow()
    {
        var next=BucketCount+InitialBuckets;Array.Clear(scratchKeys,0,next);Array.Clear(scratchValues,0,next);
        for(var n=0;n<BucketCount;n++)if(keys[n].Length!=0)
        {
            var at=(int)(keys[n].Hash()%(uint)next);while(scratchKeys[at].Length!=0)at=(at+1)%next;
            scratchKeys[at]=keys[n];scratchValues[at]=values[n];
        }
        var oldKeys=keys;keys=scratchKeys;scratchKeys=oldKeys;var oldValues=values;values=scratchValues;scratchValues=oldValues;BucketCount=next;
        //2D990 preserves historical insertion count, even after eviction holes discarded during growth.
    }
    internal void Reset()
    {
        //413DC0 changed548 calls413D40(4097), resets ring and zeroes both pointer arrays.
        Array.Clear(keys,0,MaximumBuckets);Array.Clear(values,0,MaximumBuckets);Array.Clear(packets,0,packets.Length);
        BucketCount=InitialBuckets;HistoricalInsertCount=0;NextSlot=0;pending=false;
    }
}
}
