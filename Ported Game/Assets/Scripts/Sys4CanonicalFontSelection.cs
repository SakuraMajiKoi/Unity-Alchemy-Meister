#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace Kamidori.Scripting
{
// 664 development font selection (FIELD development profile only; user decisions 2026-10-20 in Doc/Plan.md).
// Native 2C080 appends every selected face to the family histories, so the CONFIG2 font chooser (SELFONT17647) moves all later
// font state into graph regions the cold startup closure cannot contain. On a missing prepared transition the font session calls
// OnMissing before failing; this owner extends the sealed graph with the same verified transitions and the same text owners, then
// reseals, and the session retries once. It never changes the current node or logical state, and it only extends idle owners.
//  - Any miss while SELFONT runs (list faces at 0x2E68 and the list routine's return to 0x27A at 0x2EDC; SELFONT only draws the list):
//    that single transition and its direct text (short pause per new face).
//  - Any other miss: the full FIELD closure from the reached node (startup sizes/weights/aspects; startup faces plus the current
//    configured faces 0x279/0x27A, the chooser face 0x2262 and the requested face), its direct text, its effect-3 ellipses and the
//    Party text from the region's counterparts of the startup ADV nodes (one longer pause, e.g. when the list closes).
internal sealed class Sys4CanonicalFontSelection
{
    internal const int SelFont=17647,ListSite=0x2E68;
    internal sealed class Extension
    {
        internal string Context="";internal int Kind,NodesAdded,ProfilesAdded,PartyStarts,PartyNodes,Faces,Visited;internal double Milliseconds,GraphMilliseconds,DirectMilliseconds;
        private static string F(double v)=>v.ToString("F1",System.Globalization.CultureInfo.InvariantCulture);
        public override string ToString()=>Context+":kind"+Kind+":faces"+Faces+":visited"+Visited+":nodes"+NodesAdded+":profiles"+ProfilesAdded+":partyStarts"+PartyStarts+":partyNodes"+PartyNodes+":graphMs"+F(GraphMilliseconds)+":directMs"+F(DirectMilliseconds)+":ms"+F(Milliseconds);
    }
    private readonly Sys4Vm vm;private readonly Sys4PreparedNativeFontSession session;private readonly Sys4PreparedNativeFontGraph graph;
    private readonly Sys4CanonicalFonts fonts;private readonly Sys4CanonicalDirectText direct;private readonly Sys4CanonicalAdvText? adv;private readonly Sys4Script selfont;
    private readonly (int Size,int Weight,int Aspect)[] advStates;
    internal readonly List<Extension> Extensions=new();
    internal int CatalogNamesAdded {get;private set;}
    internal Action<Extension>? Logged {get;set;}
    internal const int GraphNodeBound=262144,RegionBound=65536; // development extension bounds (startup closure keeps 4096)
    private static void Require(bool ok,string why){if(!ok)throw new InvalidOperationException("Canonical font selection: "+why);}

    internal Sys4CanonicalFontSelection(Sys4Vm vm,Sys4CanonicalFonts fonts,Sys4CanonicalDirectText direct,Sys4CanonicalAdvText? adv,Sys4Script selfont)
    {
        this.vm=vm;this.fonts=fonts;this.direct=direct;this.adv=adv;this.selfont=selfont;session=fonts.Session;graph=session.Graph;
        Require(fonts.ClosurePrepared&&graph.IsSealed,"sealed startup font closure required");
        Require(selfont.TryGetInstruction(ListSite,out var site)&&site.Opcode==0x1A5&&site.ArgumentCount==1,"SELFONT list set-font site 0x2E68");
        advStates=fonts.SizedNodes.Select(n=>{var f=graph.Node(n);return (f.Size,f.Weight,f.Aspect);}).Distinct().ToArray();
        // SELFONT and CONFIG2 draw catalog face names (0x2DD into local/global strings): planner-unresolved sources, so the
        // whole enumerated catalog joins the direct-text vocabulary once (append-only, as at a script-load boundary).
        var catalog=graph.Catalog;var names=new List<string>();
        for(var i=0;i<catalog.Count;i++){var raw=catalog.CopyFace(i);var length=Array.IndexOf(raw,(byte)0);names.Add(Sys4TextEncoding.ShiftJis.GetString(raw,0,length<0?raw.Length:length));}
        CatalogNamesAdded=direct.PrepareStrings(names)[0];
        session.MissingTransition=OnMissing;
    }

    private string GlobalString(uint index)=>vm.TryGetGlobalString(index,out var value)?value:"";
    private bool CatalogPresent(string face){if(string.IsNullOrEmpty(face))return false;var b=Sys4TextEncoding.ShiftJis.GetBytes(face);return graph.Catalog.FindAnsi(b,b.Length)>=0;}

    internal bool OnMissing(Sys4NativeFontTransitionKey key)
    {
        if(key.Kind==2&&!CatalogPresent(key.Face))return false; // absent family stays fail-closed (native logging policy unrecovered)
        Require(graph.Count<GraphNodeBound,"bounded development font graph");using var facts953=Sys4GdiFontFacts953.Begin();
        var watch=System.Diagnostics.Stopwatch.StartNew();var list=vm.IsExecutingScript(selfont);int regionFaces=0,regionVisited=0;
        var begin=graph.BeginExtension();
        try
        {
            string From(string stage,string[] faces)=>stage+":"+string.Join(",",new[]{key.From,key.Kind,key.Size,key.Weight,key.Aspect})+":"+Sys4CanonicalFonts.Key963(key.Face)+":"+string.Join(",",fonts.ClosureSizes)+":"+string.Join(",",fonts.ClosureWeights)+":"+string.Join(",",fonts.ClosureAspects)+":"+string.Join("/",faces.Select(Sys4CanonicalFonts.Key963));
            if(list)graph.PrepareCanonicalTransition(key.From,key.Kind,key.Size,key.Weight,key.Aspect,key.Face);
            else
            {
                var faces=fonts.ClosureFaceNames.Concat(new[]{GlobalString(0x279),GlobalString(0x27A),GlobalString(0x2262),key.Face}).Where(CatalogPresent).Distinct(StringComparer.Ordinal).OrderBy(f=>f,StringComparer.Ordinal).ToArray();
                // 963: a load that reaches the same region from the same kept graph takes the kept region.
                regionVisited=graph.Stage963(From("region",faces),()=>
                {
                    var start=graph.PrepareCanonicalTransition(key.From,key.Kind,key.Size,key.Weight,key.Aspect,key.Face);
                    return new[]{new[]{Sys4CanonicalFonts.CloseOver(graph,new[]{start},fonts.ClosureSizes,fonts.ClosureWeights,fonts.ClosureAspects,faces,RegionBound).Count}};
                })[0][0];regionFaces=faces.Length;
            }
        }
        finally{graph.Seal();}
        var graphMs=watch.Elapsed.TotalMilliseconds;var added=Enumerable.Range(begin,graph.Count-begin).ToArray();var profiles=direct.Profiles;
        var ellipse=added.Length==0?new List<Sys4PreparedNativeDirectText>():direct.ExtendNodes(added);
        var directMs=watch.Elapsed.TotalMilliseconds-graphMs;
        // Party text starts: the region's counterparts of the startup ADV nodes in every region face. The message face 0x279 can later become
        // any of them (a chooser pick among faces already in the region, or Default) without a new graph miss, so all must be ready (664G).
        var partyStarts=list?Array.Empty<int>():added.Where(n=>{var f=graph.Node(n);return advStates.Contains((f.Size,f.Weight,f.Aspect));}).ToArray();
        var partyBefore=adv?.PartyNodes.Length??0;
        adv?.ExtendNodes(partyStarts,ellipse);
        Extensions.Add(new Extension{Context=list?"list":"region",Kind=key.Kind,NodesAdded=added.Length,ProfilesAdded=direct.Profiles-profiles,PartyStarts=partyStarts.Length,PartyNodes=(adv?.PartyNodes.Length??0)-partyBefore,Faces=regionFaces,Visited=regionVisited,GraphMilliseconds=graphMs,DirectMilliseconds=directMs,Milliseconds=watch.Elapsed.TotalMilliseconds});
        Logged?.Invoke(Extensions[Extensions.Count-1]);
        return true;
    }
}
}
