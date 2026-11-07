#nullable enable
using System;
namespace Kamidori.Scripting
{
// CPU ownership for explicit Begin16. Source/device/ring-buffer owners remain required.
internal interface ISys4PreparedSpriteBatchSink
{
    void Submit(object texture,uint[] vertices,int vertexWordOffset,int quadCount);
}
internal sealed class Sys4NativeSpriteBatchState
{
    private readonly uint[] vertices,matrix=new uint[16];
    private readonly object?[] textures;
    private readonly int threshold;
    private readonly ISys4PreparedSpriteBatchSink sink;
    private bool identity,active,faulted;
    private int queued,transformed;
    internal int Queued=>queued;
    internal int Transformed=>transformed;
    internal bool Active=>active;
    internal Sys4NativeSpriteBatchState(int capacity,int bulkThreshold,uint[] initialMatrix,ISys4PreparedSpriteBatchSink sink)
    {
        if(capacity<1||capacity>int.MaxValue/24||bulkThreshold!=10&&bulkThreshold!=12)throw new ArgumentException("Prepared native sprite capacity/dispatch required.");
        this.sink=sink??throw new ArgumentNullException(nameof(sink));threshold=bulkThreshold;
        vertices=new uint[capacity*24];textures=new object?[capacity];SetTransform(initialMatrix);
        Sys4NativeSpriteTransformMath.Prepare();
    }
    private void RequireUsable(){if(faulted)throw new InvalidOperationException("Native sprite batch requires retirement after failed preparation/submission.");}
    private void TransformPending()
    {
        var timed=System.Diagnostics.Stopwatch.GetTimestamp();try{TransformPendingCore();}finally{Sys4RecordDrawTiming.Add(6,timed);}
    }
    private void TransformPendingCore()
    {
        if(!identity&&queued>transformed)
        {
            try{TransformRange(transformed*24,(queued-transformed)*4);}
            catch{faulted=true;throw;}
        }
        transformed=queued;
    }
    // 669P: TransformCoordinatesRange is a pure function of (vertex count, bulk threshold, 16 matrix words, each vertex's x/y/z words); it writes only
    // x/y/z. A bit-identical input reuses the stored x/y/z (Sys4ExactWordMemo; Verify recomputes and compares). Unchanged map sprites repeat every frame.
    internal static readonly Sys4ExactWordMemo TransformMemo=new Sys4ExactWordMemo("sprite-transform",32768);
    private uint[] memoKey=new uint[18+3*48],memoValue=new uint[3*48];
    private void TransformRange(int offset,int count)
    {
        var length=18+3*count;
        if(memoKey.Length<length){memoKey=new uint[length];memoValue=new uint[3*count];}
        memoKey[0]=unchecked((uint)count);memoKey[1]=unchecked((uint)threshold);Array.Copy(matrix,0,memoKey,2,16);
        for(var n=0;n<count;n++){var at=offset+6*n;memoKey[18+3*n]=vertices[at];memoKey[19+3*n]=vertices[at+1];memoKey[20+3*n]=vertices[at+2];}
        var hash=Sys4ExactWordMemo.Hash(memoKey,length);
        var hit=TransformMemo.Find(memoKey,length,hash);
        if(hit!=null&&!Sys4ExactWordMemo.Verify)
        {
            for(var n=0;n<count;n++){var at=offset+6*n;vertices[at]=hit[3*n];vertices[at+1]=hit[3*n+1];vertices[at+2]=hit[3*n+2];}
            return;
        }
        Sys4NativeSpriteTransformMath.TransformCoordinatesRange(matrix,vertices,offset,count,threshold);
        for(var n=0;n<count;n++){var at=offset+6*n;memoValue[3*n]=vertices[at];memoValue[3*n+1]=vertices[at+1];memoValue[3*n+2]=vertices[at+2];}
        if(hit!=null)TransformMemo.RequireSame(hit,memoValue,0,3*count);
        else TransformMemo.Store(memoKey,length,hash,memoValue,0,3*count);
    }
    internal void SetTransform(uint[] value)
    {
        RequireUsable();
        if(value==null||value.Length!=16)throw new ArgumentException("Required native sprite16-word transform.");
        for(var n=0;n<16;n++)
        {
            var magnitude=value[n]&0x7fffffff;
            if(magnitude>=0x7f800000||magnitude!=0&&magnitude<0x800000)throw new NotSupportedException("Native sprite matrix outside prepared normal arithmetic domain.");
        }
        if(active)TransformPending();
        Array.Copy(value,matrix,16);identity=true;
        for(var n=0;n<16;n++)
        {
            var expected=n%5==0?1f:0f;
            if(BitConverter.Int32BitsToSingle(unchecked((int)matrix[n]))!=expected)identity=false;
        }
    }
    internal void Begin16()
    {
        RequireUsable();if(active)throw new InvalidOperationException("Native sprite Begin requires inactive owner.");
        queued=transformed=0;active=true;
    }
    internal void DrawPreparedQuad(object texture,uint[] words,int offset)
    {
        RequireUsable();if(!active)throw new InvalidOperationException("Native sprite Draw requires active Begin.");
        if(texture==null||words==null||offset<0||offset>words.Length-24)throw new ArgumentException("Required prepared texture and24 quad words.");
        if(queued==textures.Length)throw new InvalidOperationException("Native sprite capacity must be prepared before active gameplay.");
        Array.Copy(words,offset,vertices,queued*24,24);textures[queued]=texture;queued++;
    }
    internal void Flush()
    {
        RequireUsable();if(!active)throw new InvalidOperationException("Native sprite Flush requires active Begin.");
        TransformPending();
        try
        {
            for(var first=0;first<queued;)
            {
                var count=1;
                while(first+count<queued&&ReferenceEquals(textures[first],textures[first+count]))count++;
                sink.Submit(textures[first]!,vertices,first*24,count);first+=count;
            }
        }
        catch{faulted=true;throw;}
        Array.Clear(textures,0,queued);queued=transformed=0;
    }
    internal void End()
    {
        RequireUsable();if(!active)throw new InvalidOperationException("Native sprite End requires active Begin.");
        if(queued!=0)Flush();active=false;
    }
}
}
