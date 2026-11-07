#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
//4864E0/79170 local B590 composition. Required reached window/projection inputs.
// Does not append view, draw or commit copied raw record.
internal sealed class Sys4PreparedRecordMatrixHost
{
    private readonly Sys4NativeRecordMatrices record;
    private readonly Sys4NativeGraphicsWaitState manager;
    private readonly Func<Sys4NativeAdjustedPivot> adjustedAnchor;
    private readonly Func<bool> perspectiveTranslation;
    private readonly uint[] matrix=new uint[16],translation=new uint[16],channel=new uint[16],scratch=new uint[16];
    private bool ready;
    // 537: content-addressed cache of the non-ambient composition. The result is a pure function of the adjusted anchor and the 48 prepared channel words
    // (MultiplySse/Translation are pure), so a hit returns the bit-identical matrix; the finite preparation itself still runs every update. VerifyCache
    // recomputes on every hit and throws on any difference (proof runs). Bounded; cleared when full.
    internal static bool VerifyCache;
    internal static long CacheHits,CacheMisses,CacheVerified;
    private const int KeyWords=51,CacheLimit=16384;
    private sealed class CacheEntry{internal readonly uint[] Key=new uint[KeyWords],Matrix=new uint[16];}
    private readonly Dictionary<ulong,CacheEntry> cache=new();
    private readonly uint[] key=new uint[KeyWords],verify=new uint[16];
    private readonly Sys4PreparedAmbientWindowPivotHost? ambientAnchor;
    private readonly Func<bool>? ambientPerspectiveTranslation;
    internal Sys4PreparedRecordMatrixHost(Sys4NativeRecordMatrices record,Sys4NativeGraphicsWaitState manager,
        Func<Sys4NativeAdjustedPivot> adjustedAnchor,Func<bool> perspectiveTranslation,
        Sys4PreparedAmbientWindowPivotHost? ambientAnchor=null,Func<bool>? ambientPerspectiveTranslation=null)
    {
        if(record==null||!record.IsOwnedBy(manager))throw new ArgumentException("Record composition requires matching manager.");
        if((ambientAnchor==null)!=(ambientPerspectiveTranslation==null)||ambientAnchor!=null&&!ambientAnchor.IsOwnedBy(record,manager))
            throw new ArgumentException("Ambient composition requires paired matching pivot/projection owners.");
        this.ambientAnchor=ambientAnchor;this.ambientPerspectiveTranslation=ambientPerspectiveTranslation;
        this.record=record;this.manager=manager;
        this.adjustedAnchor=adjustedAnchor??throw new ArgumentNullException(nameof(adjustedAnchor));
        this.perspectiveTranslation=perspectiveTranslation??throw new ArgumentNullException(nameof(perspectiveTranslation));
    }
    internal bool MatrixReady=>ready;
    internal uint MatrixWord(int coefficient)
    {if(!ready)throw new InvalidOperationException("Record matrix has no completed owner pass.");return matrix[coefficient];}
    internal bool IsOwnedBy(Sys4NativeRecordMatrices state,Sys4NativeGraphicsWaitState owner)
        =>ReferenceEquals(record,state)&&ReferenceEquals(manager,owner);
    private static uint Raw(float value)=>unchecked((uint)BitConverter.SingleToInt32Bits(value));
    private static void Identity(uint[] words)
    {for(var n=0;n<16;n++)words[n]=n%5==0?0x3f800000u:0u;}
    private void Translation(float x,float y,float z)
    {Identity(translation);translation[12]=Raw(x);translation[13]=Raw(y);translation[14]=Raw(z);}
    internal bool Update(uint capturedClock)
    {
        if(!manager.ManagerPassActive||manager.ClockB56C!=capturedClock)
            throw new InvalidOperationException("Record composition requires active captured manager.");
        if((record.Word(0)&1)==0)return false;
        ready=false;
        var ambient=(record.Word(0)&4)!=0;
        if(ambient&&ambientAnchor==null)throw new InvalidOperationException("Reached ambient record requires its native window/projection owners.");
        var ambientPerspective=ambient&&ambientPerspectiveTranslation!();
        if(ambient)record.ValidateAmbient(ambientPerspective);
        var timed=System.Diagnostics.Stopwatch.GetTimestamp();
        var anchor=adjustedAnchor();
        record.PrepareFiniteMatrices(capturedClock,perspectiveTranslation());
        timed=Sys4RecordDrawTiming.Mark(10,timed); // 669T: anchor and finite preparation
        // The anchor is read before the finite preparation, as before; the composition below only reads it and the prepared words, so its order is unchanged.
        key[0]=Raw(anchor.X);key[1]=Raw(anchor.Y);key[2]=Raw(anchor.Z);
        for(var block=0;block<3;block++)for(var n=0;n<16;n++)key[3+16*block+n]=record.PreparedWord(block,n);
        ulong hash=14695981039346656037UL;for(var n=0;n<KeyWords;n++)hash=(hash^key[n])*1099511628211UL;
        if(!ambient&&cache.TryGetValue(hash,out var hit)&&SameKey(hit.Key))
        {
            CacheHits++;
            if(VerifyCache)
            {
                Compose(anchor,verify);
                for(var n=0;n<16;n++)if(verify[n]!=hit.Matrix[n])throw new InvalidOperationException("Record composition cache differs from recomputation at word "+n);
                CacheVerified++;
            }
            Array.Copy(hit.Matrix,matrix,16);ready=true;Sys4RecordDrawTiming.Mark(11,timed);return true;
        }
        Compose(anchor,matrix);
        if(!ambient)
        {
            CacheMisses++;if(cache.Count>=CacheLimit)cache.Clear();
            var entry=new CacheEntry();Array.Copy(key,entry.Key,KeyWords);Array.Copy(matrix,entry.Matrix,16);cache[hash]=entry;
        }
        if(ambient)
        {
            anchor=ambientAnchor!.AdjustRecord();
            Translation(-anchor.X,-anchor.Y,-anchor.Z);
            Sys4NativeMatrixMath.MultiplySse(matrix,matrix,translation,0,scratch);
            record.PrepareAmbientOutputs(capturedClock,ambientPerspective);
            for(var block=0;block<3;block++)
            {
                //A400 multiplies only channels with positive periods.
                if(unchecked((int)record.Word(block==0?0x224:block==1?0x228:0x22c))<=0)continue;
                for(var n=0;n<16;n++)channel[n]=record.AmbientMatrixWord(block,n);
                Sys4NativeMatrixMath.MultiplySse(matrix,matrix,channel,0,scratch);
            }
            Translation(anchor.X,anchor.Y,anchor.Z);
            Sys4NativeMatrixMath.MultiplySse(matrix,matrix,translation,0,scratch);
        }
        ready=true;return true;
    }
    private bool SameKey(uint[] other){for(var n=0;n<KeyWords;n++)if(other[n]!=key[n])return false;return true;}
    // The original non-ambient composition: identity, -anchor, the three prepared channel blocks, +anchor.
    private void Compose(Sys4NativeAdjustedPivot anchor,uint[] output)
    {
        Identity(output);
        Translation(-anchor.X,-anchor.Y,-anchor.Z);
        Sys4NativeMatrixMath.MultiplySse(output,output,translation,0,scratch);
        for(var block=0;block<3;block++)
        {
            for(var n=0;n<16;n++)channel[n]=record.PreparedWord(block,n);
            Sys4NativeMatrixMath.MultiplySse(output,output,channel,0,scratch);
        }
        Translation(anchor.X,anchor.Y,anchor.Z);
        Sys4NativeMatrixMath.MultiplySse(output,output,translation,0,scratch);
    }
}
}
