#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{

// C3 gate-3 owner chain, slice 7a (Doc/ProductionActivationInventory.md step 7, fonts): bootstrap -> layout -> boot catalog (enumerated from injected system font-link
// inputs, or fresh unenumerated) -> catalog commands with the authored configured faces (INITCONFIG/config 0x192 into 0x279/0x27A) -> rebuild -> initial node ->
// graph transitions of the canonical startup/INIT2/GAMESTART/SYSTEM4 ADV path -> FIELD-side font closure to a fixpoint -> seal -> text state -> direct-text state and
// font session. The supported profile is the compiled one (MS Mincho face, proportional + antialiased); anything else fails closed.
internal sealed class Sys4CanonicalFonts
{
    internal const string ProfileFace = "ＭＳ 明朝";
    internal const int InitConfigResource = 17644, CheckConfigResource = 17646; // INITCONFIG and CHECKCONFIG: the authored configured-face writers (0x192 into 0x279/0x27A)

    // Native boot catalog inputs (system font-link enumeration): the blocked family vectors and the required glyph checker vector. A host seam: recorded or live.
    internal sealed class CatalogInputs
    {
        internal byte[][] Blocked = Array.Empty<byte[]>(); internal uint[] Glyphs = Array.Empty<uint>();
    }

    internal Sys4PreparedNativeFontBootstrap Bootstrap { get; private set; } = null!;
    internal Sys4PreparedNativeFontLayout Layout { get; private set; } = null!;
    internal Sys4PreparedNativeFontCatalog Catalog { get; private set; } = null!;
    internal Sys4PreparedNativeFontGraph Graph { get; private set; } = null!;
    internal Sys4PreparedNativeFontNode Initial { get; private set; } = null!;
    internal Sys4PreparedNativeFontSession Session { get; private set; } = null!;
    internal CatalogInputs? Inputs { get; private set; }
    private Sys4PreparedNativeFontCatalogCommands commands793=null!;
    internal void PrepareRestoreQueries793(Sys4Vm vm,Sys4Script source)
    {
        foreach(uint key in new uint[]{0x279,0x27a})
            if(vm.TryGetGlobalString(key,out var value))commands793.PrepareQuery(value);
        foreach(var at in Sys4ScriptSources953.Plan968(source).FontQueries)
            if(source.TryGetDataString(at.Argument(1).RawValue,out var value))commands793.PrepareQuery(value);
    }
    internal readonly List<int> SizedNodes = new();       // reached bold size-22 nodes (GAMESTART hover / SYSTEM4 ADV loop)
    internal int[] RestoreTextNodes820 {get;private set;}=Array.Empty<int>(); // prepared possibilities, not reached font states
    internal readonly List<string> AuthoredFaces = new();
    internal int ClosureNodes, ClosureGraphNodes, ClosureMerges, ClosureFaces; internal int[] ClosureSizes = Array.Empty<int>(), ClosureWeights = Array.Empty<int>(), ClosureAspects = Array.Empty<int>();
    internal bool ClosurePrepared;
    internal string[] ClosureFaceNames = Array.Empty<string>(); // catalog-present configured faces closed over at startup (664 extensions reuse them)
    internal double ClosureMilliseconds;

    private static void Require(bool ok, string why) { if (!ok) throw new InvalidOperationException("Canonical fonts: " + why); }

    // FIELD-side font closure: from the start nodes, every authored state op (0x75 sizes, 0x2BD weights, 0x2DB aspects, 0x1A5 catalog-present
    // faces, plain kind0 rebuild) is prepared canonically (byte-identical results reuse the existing node) to a fixpoint. Used at startup and by
    // 664 development font-selection extensions on an unsealed graph.
    internal static string Key963(string text)=>string.Join("-",text.Select(c=>((int)c).ToString(System.Globalization.CultureInfo.InvariantCulture)));
    internal static bool Present965(Sys4PreparedNativeFontCatalog catalog, string face) { if (string.IsNullOrEmpty(face)) return false; var b = Sys4TextEncoding.ShiftJis.GetBytes(face); return catalog.FindAnsi(b, b.Length) >= 0; }
    // The faces of a region: those of the startup closure, the configured ones, the chooser's and the requested one.
    internal static string[] RegionFaces965(Sys4PreparedNativeFontCatalog catalog, string[] closure, IEnumerable<string> configured, string requested) =>
        closure.Concat(configured).Append(requested).Where(f => Present965(catalog, f)).Distinct(StringComparer.Ordinal).OrderBy(f => f, StringComparer.Ordinal).ToArray();
    // 963: a load that reaches the same region from the same kept graph takes the kept region.
    internal static int Region965(Sys4PreparedNativeFontGraph graph, Sys4NativeFontTransitionKey key, int[] sizes, int[] weights, int[] aspects, string[] faces) =>
        graph.Stage963("region:" + string.Join(",", new[] { key.From, key.Kind, key.Size, key.Weight, key.Aspect }) + ":" + Key963(key.Face) + ":" + string.Join(",", sizes) + ":" + string.Join(",", weights) + ":" + string.Join(",", aspects) + ":" + string.Join("/", faces.Select(Key963)), () =>
        {
            var start = graph.PrepareCanonicalTransition(key.From, key.Kind, key.Size, key.Weight, key.Aspect, key.Face);
            return new[] { new[] { CloseOver(graph, new[] { start }, sizes, weights, aspects, faces, Sys4CanonicalFontSelection.RegionBound).Count } };
        })[0][0];
    // 965: both graph stages that a load with ordinary font state asks for, built by a helper on a graph of its own and only left in the kept
    // stages (Sys4PreparedNativeFontGraph.Stage963). loaded: the scripts of a load's closure. Nothing of this session is touched: its first
    // node and its lists are only read, and the catalogue is a copy. A load with other inputs has other keys and builds its stages as before.
    internal void PrepareLoadAhead965(Sys4PreparedNativeFontCatalog.Snapshot794 observed, IEnumerable<Sys4ResolvedScript> loaded, string[] configured)
    {
        using var facts = Sys4GdiFontFacts953.Begin(true);
        var catalog = observed.Create794(); var graph = new Sys4PreparedNativeFontGraph(Initial, catalog, 0, 1, 1, 0);
        var stage = Startup965.Of(catalog, Initial, loaded, AuthoredFaces, true, true); if (!stage.Sized) return;
        int[][] made = stage.Prepare(graph); int text = made[2][0]; var at = graph.Node(text);
        void Region(Sys4NativeFontTransitionKey key) => Region965(graph, key, stage.Sizes, stage.Weights, stage.Aspects, RegionFaces965(catalog, stage.Faces, configured, key.Face));
        // 972: the load starts at the text state of its caller. SAVE.BIN@26D0..273C selects size and weight of the sized nodes and the face 0x279.
        if (configured.Length > 0 && Present965(catalog, configured[0]))
        {
            var sized = graph.Node(made[0][0]); text = new Sys4NativeTextCaller972(sized.Size, configured[0], sized.Weight, sized.Aspect, 0, 0, 0, 0, 0, 0, 0).Walk(graph, Region); at = graph.Node(text);
        }
        Region(new Sys4NativeFontTransitionKey(text, 0, at.Size, at.Weight, at.Aspect, at.Face));
        // 974: the load asks Windows for the metrics of these fonts too (Sys4CanonicalDirectText.Slices966 and ExtendNodes); here they enter the same store of answers.
        var asked = new HashSet<Sys4GdiFontFacts953.Record>();
        for (var n = 0; n < graph.Count; n++) { var raw = graph.Node(n).Layout.CopyRecord(0); if (asked.Add(new Sys4GdiFontFacts953.Record(raw))) Sys4PreparedNativeFont.Prepare(raw, new uint[] { 0x20, 0x8140 }, new[] { 0 }); }
        AheadMetrics974 = asked.Count;
    }
    internal static int AheadMetrics974; // diagnostic
    // The startup stage: its inputs, its key and its build, for a session and for the helper alike.
    private sealed class Startup965
    {
        internal int[] Sizes = Array.Empty<int>(), Weights = Array.Empty<int>(), Aspects = Array.Empty<int>(); internal string[] Faces = Array.Empty<string>(); internal bool Sized;
        private Sys4PreparedNativeFontCatalog catalog = null!; private Sys4PreparedNativeFontNode initial = null!; private string[] authored = Array.Empty<string>(); private bool followInit2, prepareCatalog;
        internal static Startup965 Of(Sys4PreparedNativeFontCatalog catalog, Sys4PreparedNativeFontNode initial, IEnumerable<Sys4ResolvedScript> scripts, IEnumerable<string> authoredFaces, bool followInit2, bool prepareCatalog)
        {
            var r = new Startup965 { catalog = catalog, initial = initial, authored = authoredFaces.ToArray(), followInit2 = followInit2, prepareCatalog = prepareCatalog };
            r.Sized = followInit2 && prepareCatalog && r.authored.Append(initial.Face).Distinct().Any(f => Found(catalog, f));
            if (!r.Sized) return r;
            var closure = scripts.ToArray(); var ins = closure.SelectMany(s => Sys4ScriptSources953.Plan968(s.Script).FontCommands).ToArray(); // 972: only the font commands are asked for below
            r.Sizes = ins.Where(i => i.Opcode == 0x75 && i.ArgumentCount == 1 && i.Argument(0).Type == 0).Select(i => unchecked((int)i.Argument(0).RawValue)).Distinct().OrderBy(x => x).ToArray();
            r.Weights = ins.Where(i => i.Opcode == 0x2bd && i.ArgumentCount == 1 && i.Argument(0).Type == 0).Select(i => i.Argument(0).RawValue != 0 ? 700 : 0).Distinct().OrderBy(x => x).ToArray();
            r.Aspects = ins.Where(i => i.Opcode == 0x2db && i.ArgumentCount == 1).Select(i => { Require(i.Argument(0).Type == 0, "literal 0x2DB aspect"); return unchecked((int)i.Argument(0).RawValue); }).Distinct().OrderBy(x => x).ToArray();
            // SELFONT.BIN@0x2E68 (config font chooser) selects an enumerated local face string: not cold-preparable, fails closed if reached.
            Require(closure.Where(s => s.LogicalId != "SELFONT.BIN").SelectMany(s => Sys4ScriptSources953.Plan968(s.Script).FontCommands).Where(i => i.Opcode == 0x1a5).All(i => i.Argument(0).Type == 5 && i.Argument(0).RawValue is 0x279 or 0x27A),
                "prepared closure 0x1A5 operands are only the configured faces 0x279/0x27A");
            r.Faces = r.authored.Distinct().Where(f => Found(catalog, f)).OrderBy(f => f, StringComparer.Ordinal).ToArray();
            return r;
        }
        private static bool Found(Sys4PreparedNativeFontCatalog catalog, string face) { var b = Sys4TextEncoding.ShiftJis.GetBytes(face); return catalog.FindAnsi(b, b.Length) >= 0; }
        // Result: the sized nodes, the closed nodes in order, the settled text node.
        internal int[][] Prepare(Sys4PreparedNativeFontGraph graph) => graph.Stage963("startup:" + followInit2 + ":" + prepareCatalog + ":" + string.Join("/", authored.Select(Key963)) + ":" + string.Join(",", Sizes) + ":" + string.Join(",", Weights) + ":" + string.Join(",", Aspects) + ":" + string.Join("/", Faces.Select(Key963)), () =>
        {
            var sizedNodes = Start966(graph, out int node);
            Require(Sized == sizedNodes.Count > 0, "sized nodes follow from the catalogue");
            return new[] { sizedNodes.ToArray(), Sized ? CloseOver(graph, sizedNodes, Sizes, Weights, Aspects, Faces).OrderBy(n => n).ToArray() : Array.Empty<int>(), new[] { node } };
        });
        // The states that the start scripts select one after another. They read no script and are the first nodes of the complete graph.
        internal List<int> Start966(Sys4PreparedNativeFontGraph graph, out int node)
        {
            var sizedNodes = new List<int>();
            node = graph.PrepareTransition(0, 0, 24, 0, 0, initial.Face); node = graph.PrepareTransition(node, 0, 24, 0, 1, initial.Face); graph.PrepareRepeatedRebuild(node);
            if (followInit2)
            {
                var sizedNode = graph.PrepareTransition(node, 1, 22, 0, 1, initial.Face);
                var colorNode = graph.PrepareTransition(sizedNode, 0, 22, 0, 1, initial.Face);
                var weightNode = graph.PrepareTransition(colorNode, 0, 22, 0, 1, initial.Face);
                graph.PrepareRepeatedRebuild(weightNode);
                if (prepareCatalog)
                    foreach (var preparedFace in authored.Append(initial.Face).Distinct())
                    {
                        if (!Found(catalog, preparedFace)) continue;
                        var familyNode = graph.PrepareTransition(weightNode, 2, 22, 0, 1, preparedFace); var boldNode = graph.PrepareTransition(familyNode, 0, 22, 700, 1, preparedFace);
                        var boldFollow = graph.PrepareTransition(boldNode, 0, 22, 700, 1, preparedFace); graph.PrepareRepeatedRebuild(boldFollow);
                        // GAMESTART hover word0x187D: 0x75(22) re-selects size22 on the reached bold node, then 0x76/0x77 colour rebuilds.
                        var gsSized = graph.PrepareTransition(boldFollow, 1, 22, 700, 1, preparedFace); graph.PrepareRepeatedRebuild(gsSized); sizedNodes.Add(gsSized);
                        // SYSTEM4 ADV loop label_47E 0x75(22)@0x125C re-selects size22 on that node every iteration (306C==2 skips set-font).
                        graph.PrepareRepeatedSizeRebuild(gsSized);
                    }
            }
            return sizedNodes;
        }
        internal static Startup965 First966(Sys4PreparedNativeFontCatalog catalog, Sys4PreparedNativeFontNode initial, IEnumerable<string> authoredFaces) =>
            new Startup965 { catalog = catalog, initial = initial, authored = authoredFaces.ToArray(), followInit2 = true, prepareCatalog = true };
    }
    // 966: the complete graph of a start whose session holds the first states only. A helper builds it from the same first node, a copy of the
    // catalogue and the parsed scripts, with the same stage; nothing of the running session is touched.
    internal sealed class Complete966 { internal Sys4PreparedNativeFontGraph Graph = null!; internal int[][] Result = Array.Empty<int[]>(); internal int[] Sizes = Array.Empty<int>(), Weights = Array.Empty<int>(), Aspects = Array.Empty<int>(); internal string[] Faces = Array.Empty<string>(); internal double Milliseconds; }
    internal Func<Complete966> CompleteLater966(IEnumerable<Sys4ResolvedScript> closure)
    {
        var observed = Catalog.Capture794(64 * 1024 * 1024); var scripts = closure.ToArray(); var authored = AuthoredFaces.ToArray(); var initial = Initial;
        return () =>
        {
            var watch = System.Diagnostics.Stopwatch.StartNew(); using var facts953 = Sys4GdiFontFacts953.Begin();
            var catalog = observed.Create794(); var graph = new Sys4PreparedNativeFontGraph(initial, catalog, 0, 1, 1, 0);
            var stage = Startup965.Of(catalog, initial, scripts, authored, true, true); var result = stage.Prepare(graph); graph.Seal();
            Require(stage.Sized, "the start scripts select a sized font");
            return new Complete966 { Graph = graph, Result = result, Sizes = stage.Sizes, Weights = stage.Weights, Aspects = stage.Aspects, Faces = stage.Faces, Milliseconds = watch.Elapsed.TotalMilliseconds };
        };
    }
    // The first states alone, as a split start has them; for tests.
    internal Sys4PreparedNativeFontGraph FirstStates966()
    {
        var graph = new Sys4PreparedNativeFontGraph(Initial, Catalog, 0, 1, 1, 0); using var facts953 = Sys4GdiFontFacts953.Begin();
        Startup965.First966(Catalog, Initial, AuthoredFaces).Start966(graph, out _); graph.Seal(); return graph;
    }
    // Owner thread, between two passes. The session keeps its current state; the complete graph has to begin with exactly the states in use.
    internal void Adopt966(Complete966 made)
    {
        Require(!ClosurePrepared && made.Result[0].SequenceEqual(SizedNodes), "the complete graph has the same sized nodes");
        Session.AdoptGraph966(made.Graph); var visited = made.Result[1];
        ClosurePrepared = true; ClosureNodes = visited.Length; ClosureFaceNames = made.Faces; ClosureGraphNodes = Graph.Count; ClosureMerges = Graph.CanonicalMergeCount;
        ClosureSizes = made.Sizes; ClosureWeights = made.Weights; ClosureAspects = made.Aspects; ClosureFaces = made.Faces.Length; ClosureMilliseconds = made.Milliseconds;
    }
    internal static HashSet<int> CloseOver(Sys4PreparedNativeFontGraph graph, IEnumerable<int> starts, int[] sizes, int[] weights, int[] aspects, string[] faces, int bound = 4096)
    {
        var pending = new Queue<int>(starts); var visited = new HashSet<int>();
        while (pending.Count > 0)
        {
            var n = pending.Dequeue(); if (!visited.Add(n)) continue; Require(visited.Count <= bound, "bounded FIELD font closure (" + bound + ")"); var at = graph.Node(n);
            void Go(int k, int z, int w, string f) { var next = graph.PrepareCanonicalTransition(n, k, z, w, at.Aspect, f); if (!visited.Contains(next)) pending.Enqueue(next); }
            void GoAspect(int q) { var next = graph.PrepareCanonicalTransition(n, 0, at.Size, at.Weight, q, at.Face); if (!visited.Contains(next)) pending.Enqueue(next); }
            Go(0, at.Size, at.Weight, at.Face); foreach (var z in sizes) Go(1, z, at.Weight, at.Face); foreach (var w in weights) Go(0, at.Size, w, at.Face); foreach (var q in aspects) GoAspect(q); foreach (var f in faces) Go(2, at.Size, at.Weight, f);
        }
        return visited;
    }

    internal static Sys4CanonicalFonts Prepare(Sys4Vm vm, Sys4NativeSurfaceGeometryRegistry sources, byte[] settings, IReadOnlyDictionary<int, Sys4ResolvedScript> closure,
        bool followInit2, bool prepareCatalog, Func<CatalogInputs>? catalogInputs,bool prepareRestoreClosure789=false,CatalogInputs? restoreCatalog793=null,string[]? restoreFaces793=null,
        Sys4PreparedNativeFontCatalog.Snapshot794? observedCatalog794=null,bool prepareRestoreText820=false,bool firstOnly966=false)
    {
        using var facts953 = Sys4GdiFontFacts953.Begin();
        var r = new Sys4CanonicalFonts();
        var font = Sys4IndexReader.ReadStartupValue(settings, "Font")!;
        Require(font != null && font.AsSpan().SequenceEqual(Sys4TextEncoding.ShiftJis.GetBytes(ProfileFace)), "effective compiled Font is the supported profile face");
        Require(Sys4IndexReader.ReadStartupInteger(settings, "UseProportionalFont") == 1 && Sys4IndexReader.ReadStartupInteger(settings, "EnableAntiFont") == 1, "effective native font numeric profile (proportional, antialiased)");
        // Opaque CLR-owned backing allocation, never asserted as native heap zeros.
        var known = new bool[60]; known[28] = true; var bootstrap = r.Bootstrap = Sys4PreparedNativeFontBootstrap.Prepare(new byte[60], known, font);
        var layout = r.Layout = Sys4PreparedNativeFontLayout.Prepare(bootstrap.CopyRecord(0), bootstrap.CopyRecord(2), 24, false, 0, 1, 1, 0, 0, 0, -1, 0);
        Sys4PreparedNativeFontCatalog catalog;
        if(observedCatalog794!=null)
        {
            Require(prepareRestoreClosure789&&observedCatalog794.EnumerationPrepared,"restoration requires an observed enumerated canonical catalog");
            catalog=observedCatalog794.Create794();r.Inputs=restoreCatalog793;
        }
        else if (prepareCatalog||restoreCatalog793!=null)
        {
            Require(restoreCatalog793!=null||followInit2, "boot catalog requires preceding canonical INIT2 profile");
            Require(restoreCatalog793!=null||catalogInputs != null, "boot catalog requires an explicit system font-link input source");
            var inputs = r.Inputs = restoreCatalog793??catalogInputs!();
            catalog = Sys4PreparedNativeFontCatalog.Prepare(layout.CopyRecord(0), 1, inputs.Blocked, inputs.Glyphs);
            Require(catalog.EnumerationPrepared && catalog.NativeCallCount > 0, "native boot enumerates/prunes before SYSTEM4 font commands");
        }
        else { catalog = Sys4PreparedNativeFontCatalog.FreshUnenumerated(); Require(catalog.NativeCount == -1 && catalog.NativeCallCount == 0, "native 588D0 catalog starts empty; no fabricated enumeration"); }
        r.Catalog = catalog;
        var catalogCommands = r.commands793 = new Sys4PreparedNativeFontCatalogCommands(vm, sources, catalog);
        if (prepareCatalog)
            foreach (var resourceId in new[] { InitConfigResource, CheckConfigResource })
            {
                var configured = vm.ExternalScriptResolver!(resourceId).Script;
                foreach (var assignment in configured.Instructions.Where(i => i.Opcode == 0x192 && i.ArgumentCount == 2 && i.Argument(0).Type == 5 && i.Argument(0).RawValue is 0x279 or 0x27a && i.Argument(1).Type == 2))
                {
                    Require(configured.TryGetDataString(assignment.Argument(1).RawValue, out var configuredFace), "authored config font literal resolves without speculative family");
                    catalogCommands.PrepareQuery(configuredFace); r.AuthoredFaces.Add(configuredFace);
                }
            }
        vm.PrepareNativeFontCatalogCommands(catalogCommands);
        var gdi = Sys4PreparedNativeFontRebuild.Prepare(0, Enumerable.Range(0, 4).Select(layout.CopyRecord).ToArray(), layout);
        var initial = r.Initial = new Sys4PreparedNativeFontNode(layout, gdi, Sys4PreparedNativeFontFamilyHistory.PrepareBootstrap(font), ProfileFace, 24, 0, 0, -1, 0, recordKnownness: bootstrap.CopyFontLayoutKnownness());
        var graph = r.Graph = new Sys4PreparedNativeFontGraph(initial, catalog, 0, 1, 1, 0);
        // 963: the inputs of all startup transitions come first, so that a later load can take the kept result of the same ones.
        // FIELD-side font closure: from the reached sized nodes, every authored state op of the prepared script closure (0x75 literal sizes, 0x2BD weights 0/700,
        // 0x1A5 catalog-present configured faces, plain kind0 colour/0x78 rebuilds) is prepared canonically (byte-identical results reuse the existing node) to a fixpoint.
        var fontClosureWatch = System.Diagnostics.Stopwatch.StartNew();
        Require(!firstOnly966 || followInit2 && prepareCatalog && !prepareRestoreClosure789 && !prepareRestoreText820, "first font states belong to a start");
        if (firstOnly966) r.SizedNodes.AddRange(Startup965.First966(catalog, initial, r.AuthoredFaces).Start966(graph, out _));
        else {
        var stage965 = Startup965.Of(catalog, initial, closure.Values, r.AuthoredFaces, followInit2, prepareCatalog);
        bool sized963 = stage965.Sized; int[] sizes = stage965.Sizes, weights = stage965.Weights, aspects = stage965.Aspects; string[] faces = stage965.Faces;
        var sizedNodes = r.SizedNodes; var kept963 = stage965.Prepare(graph);
        if (sized963)
        {
            if (sizedNodes.Count == 0) sizedNodes.AddRange(kept963[0]);
            var visited = kept963[1];
            if(prepareRestoreText820)r.RestoreTextNodes820=(int[])visited.Clone();
            r.ClosurePrepared = true; r.ClosureNodes = visited.Length; r.ClosureFaceNames = faces; r.ClosureGraphNodes = graph.Count; r.ClosureMerges = graph.CanonicalMergeCount; r.ClosureSizes = sizes; r.ClosureWeights = weights; r.ClosureAspects = aspects; r.ClosureFaces = faces.Length;
        }
        }
        r.ClosureMilliseconds = fontClosureWatch.Elapsed.TotalMilliseconds;
        if(prepareRestoreClosure789&&!prepareRestoreText820)
        {
            var instructions=closure.Values.SelectMany(s=>s.Script.Instructions).ToArray();
            var sizes789=instructions.Where(i=>i.Opcode==0x75&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue)).Distinct().ToArray();
            var aspects789=instructions.Where(i=>i.Opcode==0x2db&&i.ArgumentCount==1&&i.Argument(0).Type==0).Select(i=>unchecked((int)i.Argument(0).RawValue)).Distinct().ToArray();
            var faces789=(restoreFaces793??Array.Empty<string>()).Append(initial.Face).Distinct().Where(face=>{
                var raw=Sys4TextEncoding.ShiftJis.GetBytes(face);return catalog.EnumerationPrepared&&catalog.FindAnsi(raw,raw.Length)>=0;}).ToArray();
            r.RestoreTextNodes820=CloseOver(graph,new[]{0},sizes789,new[]{0,700},aspects789,faces789).OrderBy(n=>n).ToArray();
        }
        if(prepareRestoreText820)Require(prepareRestoreClosure789&&r.RestoreTextNodes820.Length>0,
            "restoration text uses the ordinary prepared font recipe, not a Cartesian bootstrap closure");
        graph.Seal();
        vm.TextState.SetFontFace(initial.Face); vm.TextState.SetFontSize(24); vm.TextState.SetFontWeightEnabled(0); vm.TextState.SetNativeField313D0(0); vm.TextState.SetNativeField55C(1);
        // 58C10 scalars: 564 line spacing and 355D8 secondary size (with 50C/510 and paired 18E90/18E94).
        if (bootstrap.Scalar(0) != 6 || bootstrap.Scalar(2) != 8 || BitConverter.ToInt32(bootstrap.CopyRecord(1), 0) != -bootstrap.Scalar(2) || BitConverter.ToInt32(bootstrap.CopyRecord(3), 4) != -(bootstrap.Scalar(2) / 2))
            throw new InvalidOperationException("58C10 secondary/line-spacing scalars differ");
        vm.TextState.SetNativeField564(bootstrap.Scalar(0)); vm.TextState.SetSecondaryFontSize(bootstrap.Scalar(2));
        var gm = Enumerable.Range(0, 20).Select(b => layout.ReadByte(336 + b)).ToArray();
        var shared = new Sys4PreparedNativeDirectTextState(vm, sources, Array.Empty<Sys4PreparedNativeDirectGlyph>(), gm, 0, 0, Sys4PreparedNativeFont.SelectFormat(1, 0));
        r.Session = new Sys4PreparedNativeFontSession(vm, sources, shared, graph); r.Session.PrepareSecondaryRecord(bootstrap.CopyRecord(1)); vm.PrepareNativeFontCommands(r.Session);
        return r;
    }
}

}
