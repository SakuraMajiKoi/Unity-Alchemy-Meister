using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class RestoreFontCosts934Tests
{
    internal static void Run(Sys4NativeLoadPreparation733 preparation,Sys4NativeRestoreCaller788 caller,Sys4NativeBgmFadeManager.Snapshot730 music,
        Func<Sys4CanonicalSoundHost> sound,Sys4CanonicalRuntimeFiles files,Sys4CanonicalFonts.CatalogInputs catalog,string output)
    {
        if(preparation.SavedMode834!=Sys4CanonicalRestoreModes837.Workshop871)throw new InvalidDataException("Font934 probe requires the authenticated Workshop32.");
        object? font=null;var costs=new Sys4CanonicalLoadCosts934();
        using var c=Sys4CanonicalRestoreClient832.Prepare(preparation,caller,music,sound,files,catalog,beforeFirst834:s=>{
            var selection=s.RestoreFontSelection838!;var f=s.Fonts!;var d=s.Direct!;var a=s.Adv!;
            font=new{graphCount=f.Graph.Count,f.ClosureNodes,f.ClosureGraphNodes,f.ClosureMerges,f.ClosureMilliseconds,
                f.Graph.NativeCallCount,f.Graph.MemoHits,selection.CatalogNamesAdded,
                extensions=selection.Extensions.Select(e=>new{e.Kind,e.NodesAdded,e.ProfilesAdded,e.PartyStarts,e.PartyNodes,e.Faces,e.Visited,e.GraphMilliseconds,e.DirectMilliseconds,e.Milliseconds}),
                direct=new{d.Signatures,d.Packets,d.Profiles,d.Metrics,d.ExtendedNodes,d.PlannerMilliseconds,d.PacketsMilliseconds,d.ProfilesMilliseconds,d.TotalMilliseconds},
                adv=new{a.PartyShows,a.PartyRefused,a.PartyRuby,a.PartyRubyRefused,a.PartyPackets,a.PartyMilliseconds,partyNodes=a.PartyNodes.Length,
                    a.Text.GlyphBatchCount935,a.Text.GlyphBatchHits935,a.Text.GlyphBatchQueries935},
                packets=f.Session.Shared.PacketCount,currentNode=f.Session.CurrentNode,
                packetSelection937=new{f.Session.Shared.PacketIndexQueries,f.Session.Shared.PacketIndexVisits,f.Session.Shared.PacketIndexOracleVisits,f.Session.Shared.PacketSnapshotBuilds937},
                text940=new{a.Text.BatchTextCalls940,a.Text.CoveredTextCalls940,a.Text.DistinctTokenVisits940,packetDigest=PreparedPacketDigest940.Compute(f.Session.Shared)}};
        },costs934:costs);
        c.Dispose();
        if(!c.Lifetime.Complete||c.Game.HasCanonicalSession||!c.Sound.Retired729||font==null)throw new InvalidDataException("Font934 private owner retirement incomplete.");
        File.WriteAllText(Path.Combine(output,"restored-font-cost934.json"),JsonSerializer.Serialize(new{status="MEASURED_ORIGINAL32_PRIVATE_FONT_PREPARATION",font,stages=costs.Stages.Select(s=>new{s.Name,s.Milliseconds,s.TotalMilliseconds}),
            first=new{c.First.CompleteFrameCount,c.First.MaximumFrameMilliseconds,c.First.Milliseconds,frames=c.First.CompleteFrames.Select(f=>new{f.Milliseconds,source=f.Trace.ActiveScriptName,f.Trace.StopOpcode,f.Trace.StopByteOffset})},
            scope="Genuine original32 and shared maps through existing canonical private constructor witness;real GDI/native packets,firstWorkshop outcome/retirement. Synthetic caller/fonts capture,not actualTitle/currentplayer/normalUnity/framebudget/native acceptance. Numeric counts/costs only,no text/images/voices exported."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS934 measured original32 private font graph/direct/ADV preparation;all owners retired");
    }
}
