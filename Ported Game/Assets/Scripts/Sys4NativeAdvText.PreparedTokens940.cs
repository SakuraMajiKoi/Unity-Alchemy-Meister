#nullable enable
using System;

namespace Kamidori.Scripting
{
internal sealed partial class Sys4NativeAdvText
{
    [ThreadStatic] internal static bool DiagnosticOriginalTextScan940;
    internal long BatchTextCalls940{get;private set;}
    internal long CoveredTextCalls940{get;private set;}
    internal long DistinctTokenVisits940{get;private set;}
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
                var wide=PrepareGlyph935(current.Wide,-node.Layout.Field(2),node.Size,node.Aspect,current.Weight,node.CatalogIndex,node.CatalogPitch,
                    unchecked((uint)node.Layout.ReadIntReferenceBox()),0,code,shared.Format,current.Reference);
                if(wide.Calibrated||wide.WritesCurrentReference||!wide.Glyph.HasBitmap)throw new NotSupportedException("Native ADV double-byte glyph outside the uncalibrated bitmap domain.");
                packetIds.Add((nodeId,code),shared.AddPreparedPacket(wide));
            }
            else
            {
                if(packetIds.ContainsKey((nodeId,code)))continue;
                if(code<0x20||code==0x7f)throw new NotSupportedException("Native ADV control glyph policy remains unrecovered.");
                var current=inputs??=batch.Inputs(nodeId,node);
                var packet=PrepareGlyph935(current.Primary,-node.Layout.Field(2),node.Size,node.Aspect,current.Weight,node.CatalogIndex,node.CatalogPitch,
                    unchecked((uint)node.Layout.ReadIntReferenceBox()),0,code,shared.Format,current.Reference);
                if(!packet.Calibrated||packet.WritesCurrentReference||!packet.Glyph.HasBitmap)throw new NotSupportedException("Native ADV glyph outside calibrated aspect1 bitmap domain.");
                packetIds.Add((nodeId,code),shared.AddPreparedPacket(packet));coverage.Prepared.Add((byte)code);
            }
        }
    }
}
}
