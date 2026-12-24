#nullable enable
using System;
using System.Collections.Generic;

namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeAdvText
{
    [ThreadStatic] internal static bool DiagnosticOriginalTextScan940;
    internal long BatchTextCalls940{get;private set;}
    internal long CoveredTextCalls940{get;private set;}
    internal long DistinctTokenVisits940{get;private set;}
    // 953: the distinct characters of texts that every node of one fixed node set has accepted completely.
    internal sealed class Coverage953
    {
        private readonly Sys4NativeAdvText owner;private readonly HashSet<uint> codes=new HashSet<uint>();private bool accepted;
        internal Coverage953(Sys4NativeAdvText owner){this.owner=owner;}
        private bool Active=>owner.glyphBatch935!=null&&!DiagnosticOriginalTextScan940;
        internal bool Holds(string text)
        {
            if(!Active||!accepted)return false; // the first complete text also proves every node admissible
            foreach(var token in owner.glyphBatch935!.Encode(text).Parsed.Tokens)if(token.Truncated||!codes.Contains(token.Code))return false;
            owner.CoveredTexts953++;return true;
        }
        internal void Add(string text){if(!Active)return;accepted=true;foreach(var token in owner.glyphBatch935!.Encode(text).Parsed.Tokens)codes.Add(token.Code);}
    }
    internal long CoveredTexts953{get;private set;}
    internal Coverage953 BeginCoverage953()=>new Coverage953(this);
    private void PrepareBatchText940(int nodeId,Sys4PreparedNativeFontNode node,Sys4PreparedTextInput940 text)
    {
        var batch=glyphBatch935!;var parsed=text.Parsed;var coverage=batch.Coverage940(nodeId,node);BatchTextCalls940++;
        if(parsed.ValidSingleByteOnly&&coverage.Prepared.ContainsAll(parsed.Required)){CoveredTextCalls940++;return;}
        GlyphInputs935? inputs=null; // Keep raw/layout reads at the original first missing glyph.
        foreach(var token in parsed.Tokens)
        {
            DistinctTokenVisits940++;
            if(token.Truncated)throw new NotSupportedException("Native ADV truncated double-byte character remains unrecovered.");
            var code=token.Code;
            if(token.Wide)
            {
                if(packetIds.ContainsKey((nodeId,code)))continue;
                if(code==0x8140)throw new NotSupportedException("Native ADV full-width blank 8140 (460250 special case) remains unrecovered.");
                var current=inputs??=batch.Inputs(nodeId,node);
                var templates=batch.Templates953(current,true,shared.Format);
                if(templates.TryGetValue(code,out var wide))batch.TemplateHits953++;
                else
                {
                    wide=PrepareGlyph935(current.Wide,-node.Layout.Field(2),node.Size,node.Aspect,current.Weight,node.CatalogIndex,node.CatalogPitch,
                        unchecked((uint)node.Layout.ReadIntReferenceBox()),0,code,shared.Format,current.Reference);
                    if(wide.Calibrated||wide.WritesCurrentReference||wide.KnownWithoutBitmap964)throw new NotSupportedException("Native ADV double-byte glyph outside the uncalibrated bitmap domain.");
                    templates.Add(code,wide);
                }
                packetIds.Add((nodeId,code),shared.AddPreparedPacket(wide));
            }
            else
            {
                if(packetIds.ContainsKey((nodeId,code)))continue;
                if(code<0x20||code==0x7f)throw new NotSupportedException("Native ADV control glyph policy remains unrecovered.");
                var current=inputs??=batch.Inputs(nodeId,node);
                var templates=batch.Templates953(current,false,shared.Format);
                if(templates.TryGetValue(code,out var packet))batch.TemplateHits953++;
                else
                {
                    packet=PrepareGlyph935(current.Primary,-node.Layout.Field(2),node.Size,node.Aspect,current.Weight,node.CatalogIndex,node.CatalogPitch,
                        unchecked((uint)node.Layout.ReadIntReferenceBox()),0,code,shared.Format,current.Reference);
                    if(!packet.Calibrated||packet.WritesCurrentReference||packet.KnownWithoutBitmap964)throw new NotSupportedException("Native ADV glyph outside calibrated aspect1 bitmap domain.");
                    templates.Add(code,packet);
                }
                packetIds.Add((nodeId,code),shared.AddPreparedPacket(packet));coverage.Prepared.Add((byte)code);
            }
        }
    }
}
}
