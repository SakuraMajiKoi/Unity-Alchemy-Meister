#nullable enable
using System;
using System.Collections.Generic;
namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeAdvText
{
    private GlyphBatchScope935? glyphBatch935;
    internal int GlyphBatchCount935{get;private set;}
    internal int GlyphBatchHits935{get;private set;}
    internal int GlyphBatchQueries935{get;private set;}
    private sealed class GlyphBatchScope935:IDisposable
    {
        private readonly Sys4NativeAdvText owner;
        private readonly Dictionary<string,Sys4PreparedTextInput940> encoded=new(StringComparer.Ordinal);
        private readonly Dictionary<int,GlyphInputs935> nodes=new();
        private readonly Dictionary<int,GlyphCoverage940> coverage940=new();
        internal readonly Sys4PreparedGlyphBatch935<Sys4PreparedNativeDirectGlyph> Prepared=new(p=>p.CloneCaptured939(),
            p=>p.Glyph.HasBitmap&&!p.WritesCurrentReference&&p.Calibrated==(p.Character<0x100));
        private bool disposed;
        internal GlyphBatchScope935(Sys4NativeAdvText owner){this.owner=owner;}
        internal Sys4PreparedTextInput940 Encode(string text)
        {
            if(text==null)return new Sys4PreparedTextInput940(Sys4TextEncoding.ShiftJis.GetBytes(text!));
            if(!encoded.TryGetValue(text,out var bytes)){bytes=new Sys4PreparedTextInput940(Sys4TextEncoding.ShiftJis.GetBytes(text));encoded.Add(text,bytes);}return bytes;
        }
        internal GlyphInputs935 Inputs(int id,Sys4PreparedNativeFontNode node)
        {
            if(!nodes.TryGetValue(id,out var input)||!ReferenceEquals(input.Node,node))
            {
                input=new GlyphInputs935(node);
                nodes[id]=input;
            }
            return input;
        }
        internal GlyphCoverage940 Coverage940(int id,Sys4PreparedNativeFontNode node)
        {
            if(!coverage940.TryGetValue(id,out var coverage)||!ReferenceEquals(coverage.Node,node))
            {
                coverage=new GlyphCoverage940(node);
                for(uint code=0;code<=byte.MaxValue;code++)if(owner.packetIds.ContainsKey((id,code)))coverage.Prepared.Add((byte)code);
                coverage940[id]=coverage;
            }
            return coverage;
        }
        public void Dispose()
        {
            if(disposed)return;
            if(!ReferenceEquals(owner.glyphBatch935,this))throw new InvalidOperationException("ADV glyph batch owner changed.");
            owner.GlyphBatchHits935+=Prepared.Hits;owner.GlyphBatchQueries935+=Prepared.Queries;
            owner.glyphBatch935=null;disposed=true;
        }
    }
    private sealed class GlyphInputs935
    {
        internal readonly Sys4PreparedNativeFontNode Node;
        internal readonly byte[] Primary,Reference;
        internal readonly int Weight;
        private byte[]? wide;
        internal byte[] Wide=>wide??=Node.Layout.CopyRecord(3);
        internal GlyphInputs935(Sys4PreparedNativeFontNode node)
        {
            Node=node;Primary=node.Layout.CopyRecord(0);Weight=BitConverter.ToInt32(Primary,16);
            Reference=new byte[20];for(int n=0;n<20;n++)Reference[n]=node.Layout.ReadByte(336+n);
        }
    }
    private sealed class GlyphCoverage940
    {
        internal readonly Sys4PreparedNativeFontNode Node;
        internal Sys4ByteCoverage940 Prepared;
        internal GlyphCoverage940(Sys4PreparedNativeFontNode node){Node=node;}
    }
    private GlyphInputs935 PrepareGlyphInputs935(int id,Sys4PreparedNativeFontNode node)=>glyphBatch935==null?new GlyphInputs935(node):glyphBatch935.Inputs(id,node);
    internal IDisposable BeginGlyphBatch935()
    {
        if(sealedPreparation||!sources.SourceSetupAllowed||glyphBatch935!=null)
            throw new InvalidOperationException("One inactive synchronous ADV glyph batch required.");
        var batch=new GlyphBatchScope935(this);glyphBatch935=batch;GlyphBatchCount935++;return batch;
    }
    private Sys4PreparedNativeDirectGlyph PrepareGlyph935(byte[] primary,int local,int requested,int aspect,int weight,int index,int pitch,uint box,int flag,uint character,int format,byte[] reference)
    {
        if(glyphBatch935==null)return Sys4PreparedNativeDirectGlyph.Prepare(primary,local,requested,aspect,weight,index,pitch,box,flag,character,format,reference);
        return PrepareBatchedGlyph935(glyphBatch935.Prepared,primary,local,requested,aspect,weight,index,pitch,box,flag,character,format,reference);
    }
    private static Sys4PreparedNativeDirectGlyph PrepareBatchedGlyph935(Sys4PreparedGlyphBatch935<Sys4PreparedNativeDirectGlyph> batch,byte[] primary,int local,int requested,int aspect,int weight,int index,int pitch,uint box,int flag,uint character,int format,byte[] reference)
    {
        var key=new Sys4GlyphQueryKey935(primary,local,requested,aspect,weight,index,pitch,box,flag,character,format,reference);
        return batch.Resolve(key,()=>Sys4PreparedNativeDirectGlyph.Prepare(primary,local,requested,aspect,weight,index,pitch,box,flag,character,format,reference));
    }
}
}
