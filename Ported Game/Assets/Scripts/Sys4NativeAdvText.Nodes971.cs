#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kamidori.Scripting
{
// 971: one text after another for a fixed list of nodes. The result is that of PrepareText node by node: the same packets with the same ids in
// the same order, and the same counters. Only the repeated questions are gone: a character that every node holds is not looked up again, and what
// a node needs for a new packet is found once. A text or a node outside the plain case is left to PrepareText, which also reports it.
internal sealed partial class Sys4NativeAdvText
{
    [ThreadStatic] internal static bool DiagnosticOriginal971;
    internal sealed class Nodes971
    {
        private readonly Sys4NativeAdvText owner;private readonly int[] ids;private readonly Sys4PreparedNativeFontNode[] nodes;private readonly bool plain;
        private readonly HashSet<uint> everywhere=new HashSet<uint>();private readonly List<Sys4PreparedTextTokens940.Token> wanted=new List<Sys4PreparedTextTokens940.Token>();
        private GlyphBatchScope935? batch;private readonly GlyphInputs935?[] inputs;
        internal Nodes971(Sys4NativeAdvText owner,IEnumerable<int> wantedNodes)
        {
            this.owner=owner;ids=wantedNodes.ToArray();nodes=Array.ConvertAll(ids,owner.font.PreparedNode);inputs=new GlyphInputs935?[ids.Length];
            // With these a glyph request is always accepted (Sys4PreparedNativeDirectGlyph.OnDemand964).
            plain=!DiagnosticOriginal971&&!DiagnosticOriginalTextScan940&&!Sys4PreparedNativeDirectGlyph.DiagnosticEager964&&nodes.All(n=>n.Aspect==1&&n.Size is >=1 and <=4096);
        }
        internal bool Plain=>plain&&owner.glyphBatch935!=null;
        // False: nothing was done, the caller asks PrepareText for each node.
        internal bool Prepare(string? text)
        {
            var open=owner.glyphBatch935;if(!plain||text==null||open==null||owner.sealedPreparation||!owner.sources.SourceSetupAllowed)return false;
            if(!ReferenceEquals(batch,open)){batch=open;Array.Clear(inputs,0,inputs.Length);}
            var parsed=open.Encode(text).Parsed;var tokens=parsed.Tokens;
            foreach(var token in tokens)if(token.Truncated||!token.Wide&&(token.Code<0x20||token.Code==0x7f))return false;
            wanted.Clear();foreach(var token in tokens)if(!everywhere.Contains(token.Code)&&!(token.Wide&&DrawsNothing970(token.Code)))wanted.Add(token);
            var ids953=owner.packetIds;var shared=owner.shared;int covered=0;
            if(wanted.Count==0)covered=ids.Length;
            else for(var n=0;n<ids.Length;n++)
            {
                var id=ids[n];var added=false;
                for(var t=0;t<wanted.Count;t++)
                {
                    var token=wanted[t];if(ids953.Find(id,token.Code)!=0)continue;added=true;
                    var node=nodes[n];var current=inputs[n]??=open.Inputs(id,node);var templates=open.Templates953(current,token.Wide,shared.Format);
                    if(templates.TryGetValue(token.Code,out var packet))open.TemplateHits953++;
                    else
                    {
                        packet=owner.PrepareGlyph935(token.Wide?current.Wide:current.Primary,-node.Layout.Field(2),node.Size,node.Aspect,current.Weight,node.CatalogIndex,node.CatalogPitch,
                            unchecked((uint)node.Layout.ReadIntReferenceBox()),0,token.Code,shared.Format,current.Reference);
                        if(packet.Calibrated==token.Wide||packet.WritesCurrentReference||packet.KnownWithoutBitmap964)throw new InvalidOperationException("Native ADV glyph request outside its checked domain.");
                        templates.Add(token.Code,packet);
                    }
                    ids953.Add((id,token.Code),shared.AddPreparedPacket(packet));if(!token.Wide)open.Covered971(id,(byte)token.Code);
                }
                if(!added)covered++;
            }
            foreach(var token in wanted)everywhere.Add(token.Code);
            owner.BatchTextCalls940+=ids.Length;if(!parsed.ValidSingleByteOnly)covered=0;
            owner.CoveredTextCalls940+=covered;owner.DistinctTokenVisits940+=(long)(ids.Length-covered)*tokens.Length;return true;
        }
    }
    internal void CountCovered971(int texts)=>CoveredTexts953+=texts;
    internal Nodes971 BeginNodes971(IEnumerable<int> nodes)=>new Nodes971(this,nodes);
}
}
