using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kamidori.Scripting;

// Reusable cold preparation plus reached font-command replay. Explicit roots
// are fixtures, not recovered startup policy; no original text is published.
internal static class NativeReachedFontPreparation
{
    internal sealed record PreparedProfile(Sys4PreparedNativeFontCatalog Catalog,Sys4PreparedNativeFontLayout Layout,Sys4PreparedNativeFontRebuild Gdi,Sys4PreparedNativeFontGraph Graph,List<(int Op,int Value,string Face,int Node)> Steps);
    internal static PreparedProfile Prepare(JsonElement[] events,string initialFace)
    {
        var faces=new[]{"ＭＳ ゴシック","ＭＳ 明朝"};var ansi=Sys4TextEncoding.ShiftJis.GetBytes(initialFace);
        var bootstrap=Sys4PreparedNativeFontBootstrap.Prepare(new byte[60],ansi);var primary=bootstrap.CopyRecord(0);var rotated=bootstrap.CopyRecord(2);
        var catalog=Sys4PreparedNativeFontCatalog.Prepare(primary,1,Array.Empty<byte[]>(),Array.Empty<uint>());var index=catalog.FindAnsi(ansi,ansi.Length);if(index<0)throw new InvalidOperationException("Explicit initial font unavailable");
        var layout=Sys4PreparedNativeFontLayout.Prepare(primary,rotated,24,false,1,1,1,0,0,0,index,catalog.Pitch(index));
        var gdi=Sys4PreparedNativeFontRebuild.Prepare(0,Enumerable.Range(0,4).Select(layout.CopyRecord).ToArray(),layout);
        var initial=new Sys4PreparedNativeFontNode(layout,gdi,Sys4PreparedNativeFontFamilyHistory.PrepareBootstrap(ansi),initialFace,24,0,0,index,catalog.Pitch(index));
        var graph=new Sys4PreparedNativeFontGraph(initial,catalog,1,1,1,0);var steps=new List<(int Op,int Value,string Face,int Node)>();var node=0;var selected=initialFace;
        for(var e=0;e<events.Length;e++){
            var item=events[e];if(item.GetProperty("boundary").GetString()!="before")continue;var op=item.GetProperty("opcode").GetInt32();if(op is not (0x75 or 0x76 or 0x77 or 0x78 or 0x1a5 or 0x2bd))continue;
            if(e+1>=events.Length||events[e+1].GetProperty("boundary").GetString()!="after-font")throw new InvalidOperationException("Reached font boundary missing");
            var state=events[e+1].GetProperty("state");if(state.GetProperty("NativeField313D0").GetInt32()!=0)throw new NotSupportedException("Reached nonzero aspect needs explicit current geometry history");
            var value=op==0x1a5?0:item.GetProperty("arguments")[0].GetProperty("integer").GetInt32();
            if(op==0x1a5)selected=faces.Single(face=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(face)))==state.GetProperty("faceSha256").GetString());
            node=graph.PrepareTransition(node,op==0x75?1:op==0x1a5?2:0,state.GetProperty("FontSize").GetInt32(),state.GetProperty("FontWeight").GetInt32(),0,selected);steps.Add((op,value,selected,node));
        }
        if(steps.Count!=1049)throw new InvalidOperationException("Incomplete reached font sequence");graph.Seal();return new PreparedProfile(catalog,layout,gdi,graph,steps);
    }
    internal static void Run(string workspace,string destination)
    {
        var root=Path.GetFullPath(workspace);var output=Path.GetFullPath(destination);
        if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||Directory.Exists(output))throw new ArgumentException("Fresh workspace font evidence required");Directory.CreateDirectory(output);
        var bytes=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativePrefixOwnership300Targets/repeat-0/native-prefix-ownership-inventory.json"));
        if(Convert.ToHexString(SHA256.HashData(bytes))!="B560E4DA99FE9EE75F95A9CDD05EAF1B222E03839022ADC542260D09FBCB6736")throw new InvalidOperationException("Reached font inventory changed");
        using var inventory=JsonDocument.Parse(bytes);var events=inventory.RootElement.GetProperty("events").EnumerateArray().ToArray();
        var faces=new[]{"ＭＳ ゴシック","ＭＳ 明朝"};var profiles=new List<object>();
        foreach(var initialFace in faces)
        {
            var prepared=Prepare(events,initialFace);var catalog=prepared.Catalog;var layout=prepared.Layout;var gdi=prepared.Gdi;var graph=prepared.Graph;var planned=prepared.Steps;var initial=graph.Node(0);var index=initial.CatalogIndex;var primary=layout.CopyRecord(0);
            var vm=new Sys4Vm();vm.TextState.SetFontSize(24);vm.TextState.SetFontFace(initialFace);var rng=vm.RandomState;
            var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);var sources=new Sys4NativeRecordRegistry(manager).Surfaces;sources.InitializeFreshNativeOwnership();
            var gm=Enumerable.Range(0,20).Select(b=>layout.ReadByte(336+b)).ToArray();
            var packet=Sys4PreparedNativeDirectGlyph.Prepare(primary,24,0,0,index,catalog.Pitch(index),unchecked((uint)layout.ReadIntReferenceBox()),0,0x30,5,gm);
            var shared=new Sys4PreparedNativeDirectTextState(vm,sources,new[]{packet},gm,0,0);
            var owner=new Sys4PreparedNativeFontSession(vm,sources,shared,graph);var checks=0;var rebuilds=0;
            using var digest=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            foreach(var step in planned)
            {
                bool success;
                if(step.Op==0x1a5)success=owner.SelectFaceAndRebuild(step.Face);
                else{
                    if(step.Op==0x75)vm.TextState.SetFontSize(step.Value);
                    else if(step.Op is 0x76 or 0x77)vm.TextState.SetColor(step.Op==0x77,step.Value);
                    else if(step.Op==0x78)vm.TextState.SetNativeField55C(step.Value);
                    else vm.TextState.SetFontWeightEnabled(step.Value);
                    success=step.Op==0x75?owner.SetSizeAndRebuild(step.Value):owner.Rebuild();
                }
                checks++;if(!success||owner.CurrentNode!=step.Node||!owner.EpochCurrent)throw new InvalidOperationException("Reached font owner transition mismatch");rebuilds++;
                var raw=Enumerable.Range(0,356).Select(owner.Current.Layout.ReadByte).ToArray();digest.AppendData(raw);
                for(var b=0;b<20;b++){checks++;if(shared.ReferenceByte(b)!=raw[336+b])throw new InvalidOperationException("Same shared font geometry publication mismatch");}
            }
            checks++;if(vm.RandomState!=rng||graph.NativeCallCount==0||owner.RebuildGeneration!=1049)throw new InvalidOperationException("Reached font replay ownership/RNG mismatch");
            profiles.Add(new{initialFace,commands=planned.Count,nodes=graph.Count,rebuilds,checks,rawSequenceSha256=Convert.ToHexString(digest.GetHashAndReset()),preparationGdiCalls=graph.NativeCallCount+catalog.NativeCallCount+layout.NativeCallCount+gdi.NativeCallCount+packet.NativeCallCount,activeGdiCalls=0,finalSize=owner.Current.Size,finalWeight=owner.Current.Weight,primaryFamilies=owner.CurrentHistory.PrimaryCount,rotatedFamilies=owner.CurrentHistory.RotatedCount});
        }
        File.WriteAllText(Path.Combine(output,"native-reached-font319.json"),JsonSerializer.Serialize(new{status="PASS_EXPLICIT_ROOT_FONT_REPLAY_ONLY",profiles,scope="All1049 witnessed font commands replayed through sealed graph and same VM/source/shared reference owner, no active GDI. Two explicit known-family/zero-tail/proportional1/empty-filter/scales1/aspect0 fixtures, not recovered complete native startup/catalog or text/pixel/cache/clock/save/factory/video/gameplay acceptance."}));
    }
}
