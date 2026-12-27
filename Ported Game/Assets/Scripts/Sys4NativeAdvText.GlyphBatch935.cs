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
            p=>!p.KnownWithoutBitmap964&&!p.WritesCurrentReference&&p.Calibrated==(p.Character<0x100));
        private bool disposed;
        private readonly Sys4GdiFontFacts953.Scope facts953=Sys4GdiFontFacts953.Begin();
        private string? lastText953;private Sys4PreparedTextInput940? lastInput953;
        private readonly Dictionary<string,Dictionary<uint,Sys4PreparedNativeDirectGlyph>> templates953=new(StringComparer.Ordinal);
        internal int TemplateHits953;
        internal GlyphBatchScope935(Sys4NativeAdvText owner){this.owner=owner;}
        // 953: packets by character for one complete set of glyph-query inputs. Nodes with byte-identical inputs share
        // it. A descriptor is immutable (its arrays are private and only copied out), so packets share the instance.
        internal Dictionary<uint,Sys4PreparedNativeDirectGlyph> Templates953(GlyphInputs935 input,bool wide,int format)
        {
            ref var known=ref (wide?ref input.WideTemplates953:ref input.PrimaryTemplates953);if(known!=null)return known;
            var node=input.Node;
            var key=(wide?"W":"P")+Convert.ToBase64String(wide?input.Wide:input.Primary)+Convert.ToBase64String(input.Reference)+"|"+node.Layout.Field(2)+"|"+node.Size+"|"+node.Aspect+"|"+input.Weight+"|"+
                node.CatalogIndex+"|"+node.CatalogPitch+"|"+node.Layout.ReadIntReferenceBox()+"|"+format+"|"+System.Threading.Thread.CurrentThread.ManagedThreadId;
            if(!templates953.TryGetValue(key,out var shared))templates953.Add(key,shared=new Dictionary<uint,Sys4PreparedNativeDirectGlyph>());
            return known=shared;
        }
        internal Sys4PreparedTextInput940 Encode(string text)
        {
            if(text==null)return new Sys4PreparedTextInput940(Sys4TextEncoding.ShiftJis.GetBytes(text!));
            if(ReferenceEquals(text,lastText953))return lastInput953!; // one text is prepared for every node in turn
            if(!encoded.TryGetValue(text,out var bytes)){bytes=new Sys4PreparedTextInput940(Sys4TextEncoding.ShiftJis.GetBytes(text));encoded.Add(text,bytes);}
            lastText953=text;lastInput953=bytes;return bytes;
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
        // 971: a packet added beside Coverage940.
        internal void Covered971(int id,byte code){if(coverage940.TryGetValue(id,out var known))known.Prepared.Add(code);}
        public void Dispose()
        {
            if(disposed)return;
            if(!ReferenceEquals(owner.glyphBatch935,this))throw new InvalidOperationException("ADV glyph batch owner changed.");
            owner.GlyphBatchHits935+=Prepared.Hits+TemplateHits953;owner.GlyphBatchQueries935+=Prepared.Queries;
            owner.glyphBatch935=null;disposed=true;facts953.Dispose();
        }
    }
    private sealed class GlyphInputs935
    {
        internal readonly Sys4PreparedNativeFontNode Node;
        internal readonly byte[] Primary,Reference;
        internal readonly int Weight;
        internal Dictionary<uint,Sys4PreparedNativeDirectGlyph>? PrimaryTemplates953,WideTemplates953;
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
        if(glyphBatch935==null)return Sys4PreparedNativeDirectGlyph.OnDemand964(primary,local,requested,aspect,weight,index,pitch,box,flag,character,format,reference);
        return PrepareBatchedGlyph935(glyphBatch935.Prepared,primary,local,requested,aspect,weight,index,pitch,box,flag,character,format,reference);
    }
    private static Sys4PreparedNativeDirectGlyph PrepareBatchedGlyph935(Sys4PreparedGlyphBatch935<Sys4PreparedNativeDirectGlyph> batch,byte[] primary,int local,int requested,int aspect,int weight,int index,int pitch,uint box,int flag,uint character,int format,byte[] reference)
    {
        var key=new Sys4GlyphQueryKey935(primary,local,requested,aspect,weight,index,pitch,box,flag,character,format,reference);
        return batch.Resolve(key,()=>Sys4PreparedNativeDirectGlyph.OnDemand964(primary,local,requested,aspect,weight,index,pitch,box,flag,character,format,reference));
    }
}
}
