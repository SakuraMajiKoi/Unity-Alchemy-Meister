#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Kamidori.Runtime;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{

// C3 gate-3 owner chain, slice 7c (Doc/ProductionActivationInventory.md step 7, ADV text): fresh block ownership -> canonical ADV text owner (0x6E/0x6F/0x7F/0x1B5/0x8B) ->
// cold glyph packets for every GSMES and SC0000 0x6E literal (and 0x196 ruby bases/readings) at the reached bold size-22 nodes -> CHECKCONFIG edge-radius ellipses for the
// ADV owner and the effect-3 direct-text profiles -> seal. The scenario-load boundary (SYSTEM4 0x13E0 call-script global4F6) prepares a scheduled SCINIT event-table scenario
// or registered scene: its literal/call-table closure (parse-only), its text at the reachable font nodes, its drawn string banks, the direct-text strings it
// assigns and its picture-routine images. The player's optional scene filter gives registered scenes an opaque preparation. Refused text stays fail-closed.
internal sealed class Sys4CanonicalAdvText
{
    internal sealed class BankFact { internal uint Bank, End; internal int Literal, NonLiteral, Refused; internal SortedSet<string> Strings = new(StringComparer.Ordinal); }
    internal sealed class ScenarioLoad
    {
        internal Sys4CanonicalReplayPlayback698? ReplayOrigin702;
        internal int Id; internal string Name = ""; internal readonly List<int> Added = new(); internal int BoundaryNode; internal int[] TextNodes = Array.Empty<int>();
        internal int DirectAssignments, DirectNonLiteral; internal int[] DirectAdded = Array.Empty<int>(); internal int Shows, Refused, Ruby, RubyRefused, Packets, Reused; internal long Pixels;
        internal readonly List<BankFact> Banks = new(); internal readonly SortedDictionary<string, int> Reasons = new(); internal int[] PictureSites = Array.Empty<int>();
        internal readonly List<(int Resource, Sys4NativeImageRgba Image)> Images = new(); internal double Milliseconds;
        // Numeric diagnostics only. Admission includes the before hook/initial
        // guard; closure through image are disjoint laps of the existing inner
        // timer. BeforeCallback overlaps admission+inner; preload/music belong
        // to later session/bootstrap callbacks. None is an outer VM/frame time.
        internal double AdmissionMilliseconds,ClosureMilliseconds,FontNodeMilliseconds,TextMilliseconds,DirectMilliseconds,ImageMilliseconds,BeforeCallbackMilliseconds,PreloadMilliseconds,MusicMilliseconds;
        internal int CallTableQueries,LiteralWriteScriptsIndexed;internal long LiteralWriteInstructionsIndexed,LiteralWritesIndexed;
        internal readonly SortedSet<int> DeferredRegisteredScenes=new();
    }

    internal Sys4NativeAdvText Text { get; private set; } = null!;
    internal readonly List<(int Offset, int Node, int Length, string? Why)> GsmesPrepared = new();
    internal int Sc0000Shows, Sc0000Refused, Sc0000Ruby, Sc0000RubyRefused; internal readonly SortedDictionary<string, int> Sc0000Reasons = new(), Sc0000RubyReasons = new();
    internal double Sc0000Milliseconds; internal int Sc0000Packets, Sc0000RubyExtents; // owner counts right after the SC0000 preparation
    internal int[] EdgeRadii = Array.Empty<int>();
    // Party description text (Sys4CanonicalPartyText): numeric facts only, no content.
    internal int PartyShows, PartyRefused, PartyRuby, PartyRubyRefused, PartyPackets; internal int[] PartyNodes = Array.Empty<int>(); internal double PartyMilliseconds;
    internal readonly SortedDictionary<string, int> PartyReasons = new();

    private Sys4Vm vm = null!; private IReadOnlyVfs vfs = null!; private Dictionary<int, Sys4ResolvedScript> closure = null!; private SortedSet<int> unparsable = null!;
    private Sys4PreparedNativeFontSession session = null!; private int[] scenarioNodes = Array.Empty<int>(); private HashSet<int> eventScenarios = new(); internal IReadOnlyCollection<int> EventScenarios946 => eventScenarios;
    private Sys4PreparedCachedImageLoader? loader; private Func<int, bool, Sys4NativeImageRgba>? prepareImage; private SortedSet<uint> directGlobals = null!; private List<uint[]> directBanks = null!;
    private Func<IReadOnlyCollection<string>, int[]>? prepareDirectStrings; private Action? beforeScenarioLoad; private Action<ScenarioLoad>? scenarioLoaded;
    private Sys4CanonicalScriptIdentityCatalog? scriptIdentities;
    internal Sys4CanonicalSceneSafety964? SceneSafety964; // the player's filter; null: off
    // 664 extension state: the Party text plan and the prepared CHECKCONFIG ellipses, replayed for appended font nodes.
    private Sys4CanonicalPartyText.Plan? partyPlan; private readonly List<Sys4PreparedNativeTextEllipse> ellipses = new();
    internal int ExtensionCount { get; private set; }

    private static void Require(bool ok, string why) { if (!ok) throw new InvalidOperationException("Canonical ADV text: " + why); }

    internal static void ResetBlocks(Sys4Vm vm, Sys4NativeAdvLayouts layouts, Sys4NativeRecordRegistry registry)
    { layouts.InitializeFreshBlockOwnership(); registry.EnsureForCommand(0); registry.EnsureForCommand(1); vm.TextState.SetNativeField7207C(1); }

    internal static Sys4CanonicalAdvText Prepare(Sys4Vm vm, Sys4NativeAdvLayouts layouts, Sys4PreparedNativeSurfaceWriter writer, Sys4PreparedNativeFontSession session,
        Sys4NativeRecordRegistry registry, byte[] settings, IReadOnlyVfs vfs, Sys4Script gsmes, IReadOnlyList<int> sizedNodes, Dictionary<int, Sys4ResolvedScript> closure, SortedSet<int> unparsable,
        Sys4PreparedCachedImageLoader? loader, Func<int, bool, Sys4NativeImageRgba>? prepareImage, SortedSet<uint> directGlobals, List<uint[]> directBanks,
        Func<IReadOnlyCollection<string>, int[]>? prepareDirectStrings, IReadOnlyList<Sys4PreparedNativeDirectText> ellipseProfiles, Action? beforeScenarioLoad, Action<ScenarioLoad>? scenarioLoaded,Sys4CanonicalScriptIdentityCatalog? scriptIdentities=null,Sys4CanonicalPartyText.Plan? partyText=null,Sys4NativeMessageConfig.Snapshot819? messageConfig819=null,Func<string,Sys4Script>? readSupport821=null,bool opaqueRestoreStory908=false)
    {
        var r = new Sys4CanonicalAdvText
        {
            vm = vm, vfs = vfs, closure = closure, unparsable = unparsable, session = session, scenarioNodes = sizedNodes.ToArray(), loader = loader, prepareImage = prepareImage,
            directGlobals = directGlobals, directBanks = directBanks, prepareDirectStrings = prepareDirectStrings, beforeScenarioLoad = beforeScenarioLoad, scenarioLoaded = scenarioLoaded,scriptIdentities=scriptIdentities
        };
        var advText = r.Text = new Sys4NativeAdvText(vm, layouts, writer, session, registry, messageConfig819?.Create819()??Sys4NativeMessageConfig.ResolveFirstRun(settings), new Sys4NativeWindowGeometry(1, 0, 0, 0, 1, 1), 1);
        vm.AttachNativeAdvText(advText); // same D3D device word as the transition host
        foreach (var _ in r.Texts966(gsmes, sizedNodes, partyText, readSupport821, opaqueRestoreStory908, false)) { }
        r.PrepareEdges966(readSupport821);
        foreach (var profile in ellipseProfiles) foreach (var ellipse in r.ellipses) profile.PrepareEllipseProfile(ellipse); // effect3 direct-text profiles use the same authored edge radii
        advText.Seal();
        return r;
    }
    // 966: the owner of a start whose texts come later: attached before the first instruction, with the authored edges and without a text. A text
    // that is drawn before it is prepared is refused, as always.
    internal static Sys4CanonicalAdvText First966(Sys4Vm vm, Sys4NativeAdvLayouts layouts, Sys4PreparedNativeSurfaceWriter writer, Sys4PreparedNativeFontSession session,
        Sys4NativeRecordRegistry registry, byte[] settings, IReadOnlyVfs vfs, IReadOnlyList<int> sizedNodes, Dictionary<int, Sys4ResolvedScript> closure, SortedSet<int> unparsable,
        Sys4PreparedCachedImageLoader? loader, Func<int, bool, Sys4NativeImageRgba>? prepareImage, SortedSet<uint> directGlobals, List<uint[]> directBanks, Action? beforeScenarioLoad, Action<ScenarioLoad>? scenarioLoaded, Sys4CanonicalScriptIdentityCatalog? scriptIdentities)
    {
        var r = new Sys4CanonicalAdvText
        {
            vm = vm, vfs = vfs, closure = closure, unparsable = unparsable, session = session, scenarioNodes = sizedNodes.ToArray(), loader = loader, prepareImage = prepareImage,
            directGlobals = directGlobals, directBanks = directBanks, beforeScenarioLoad = beforeScenarioLoad, scenarioLoaded = scenarioLoaded, scriptIdentities = scriptIdentities
        };
        r.Text = new Sys4NativeAdvText(vm, layouts, writer, session, registry, Sys4NativeMessageConfig.ResolveFirstRun(settings), new Sys4NativeWindowGeometry(1, 0, 0, 0, 1, 1), 1);
        vm.AttachNativeAdvText(r.Text); r.PrepareEdges966(null); r.Text.Seal(); return r;
    }
    // The texts of First966, in slices of the owner thread. The text owner is open inside a slice only.
    internal IEnumerable<int> Rest966(Sys4Script gsmes, Sys4CanonicalPartyText.Plan? partyText, Func<IReadOnlyCollection<string>, int[]>? prepareStrings, IReadOnlyList<Sys4PreparedNativeDirectText> ellipseProfiles)
    {
        Require(partyPlan == null && eventScenarios.Count == 0 && Text.PreparedPacketCount == 0, "the texts of a start are prepared once");
        prepareDirectStrings = prepareStrings; Text.ReopenAtLoadBoundary();
        foreach (var n in Texts966(gsmes, scenarioNodes, partyText, null, false, true)) { Text.Seal(); yield return n; Text.ReopenAtLoadBoundary(); }
        Text.Seal();
        for (var n = 0; n < ellipseProfiles.Count; n++) { foreach (var ellipse in ellipses) ellipseProfiles[n].PrepareEllipseProfile(ellipse); if (n % 64 == 63) yield return n; }
    }
    private Sys4Script ReadSupport966(Func<string, Sys4Script>? readSupport821, string name) => readSupport821 != null ? readSupport821(name) : Sys4ScriptParser.Parse(vfs.ReadAllBytes(name));
    private void PrepareEdges966(Func<string, Sys4Script>? readSupport821)
    {
        // GAMESTART 0x1A4(global FD49A,FD49A)@0x7A94 reads the edge radius authored by CHECKCONFIG mov FD49A literals (1 with colour545454/effect3, or 0); unwritten globals read 0.
        var checkConfig = ReadSupport966(readSupport821, "CHECKCONFIG.BIN");
        var edges = EdgeRadii = checkConfig.Instructions.Where(i => i.Opcode == 0x55 && i.ArgumentCount == 2 && i.Argument(0).Type == 3 && i.Argument(0).RawValue == 0xFD49A && i.Argument(1).Type == 0)
            .Select(i => unchecked((int)i.Argument(1).RawValue)).Append(0).Distinct().OrderBy(x => x).ToArray();
        Require(edges.SequenceEqual(new[] { 0, 1 }), "CHECKCONFIG authors edge radii 0/1");
        foreach (var edge in edges) { var ellipse = Sys4PreparedNativeTextEllipse.Prepare(edge, edge, Sys4NativeWindowPrecision.Single24); Text.PrepareEllipse(ellipse); ellipses.Add(ellipse); }
    }
    private IEnumerable<int> Texts966(Sys4Script gsmes, IReadOnlyList<int> sizedNodes, Sys4CanonicalPartyText.Plan? partyText, Func<string,Sys4Script>? readSupport821, bool opaqueRestoreStory908, bool sliced)
    {
        var r = this; var advText = Text;
        Sys4Script ReadSupport(string name)=>readSupport821!=null?readSupport821(name):Sys4ScriptParser.Parse(vfs.ReadAllBytes(name));
        Sys4Script ReadNumeric(int id)=>readSupport821!=null?readSupport821(((IReadOnlyVfsResourceCatalog)vfs).GetNumericLogicalId(id)):Sys4ScriptParser.Parse(vfs.ResolveNumeric(id).ReadAllBytes());
        bool Literal908(Sys4Script source,uint word,bool scenario,out string? text)
        {
            if(opaqueRestoreStory908&&scenario){text=Sys4Vm.ReplayOpaqueText698;return true;}
            return source.TryGetDataString(word,out text);
        }
        foreach (var show in gsmes.Instructions.Where(i => i.Opcode == 0x6e && i.ArgumentCount == 2 && i.Argument(1).Type == 2))
        {
            if (!gsmes.TryGetDataString(show.Argument(1).RawValue, out var literal)) continue;
            foreach (var node in sizedNodes) { string? why = null; try { advText.PrepareText(node, literal); } catch (NotSupportedException e) { why = e.Message; } r.GsmesPrepared.Add((show.ByteOffset, node, literal.Length, why)); }
            yield return 0;
        }
        // SC0000 (reached via SYSTEM4 call-script global4F6) 0x6E literals: same cold per-node packet preparation; DBCS/control text stays recorded and fail-closed at draw time.
        {
            var watch = System.Diagnostics.Stopwatch.StartNew(); var sc = ReadNumeric(Sys4CanonicalColdResources.Sc0000Resource); yield return 0;
            foreach (var show in sc.Instructions.Where(i => i.Opcode == 0x6e && i.ArgumentCount == 2 && i.Argument(1).Type == 2))
            {
                if (!Literal908(sc,show.Argument(1).RawValue,true,out var literal)) continue; r.Sc0000Shows++;
                foreach (var node in sizedNodes) { try { advText.PrepareText(node, literal); } catch (NotSupportedException e) { r.Sc0000Refused++; r.Sc0000Reasons[e.Message] = r.Sc0000Reasons.GetValueOrDefault(e.Message) + 1; } }
                if (r.Sc0000Shows % 32 == 0) yield return 0;
            }
            // 0x196 (0041D3C0) base literal packets as 0x6E; readings measured on font448 (GetTextExtentPoint32A, secondary LOGFONT50C).
            foreach (var ruby in sc.Instructions.Where(i => i.Opcode == 0x196 && i.ArgumentCount == 3 && i.Argument(1).Type == 2 && i.Argument(2).Type == 2))
            {
                if (!Literal908(sc,ruby.Argument(1).RawValue,true,out var rubyBase) || !Literal908(sc,ruby.Argument(2).RawValue,true,out var rubyReading)) continue; r.Sc0000Ruby++;
                foreach (var node in sizedNodes) { try { advText.PrepareText(node, rubyBase); } catch (NotSupportedException e) { r.Sc0000RubyRefused++; r.Sc0000RubyReasons["base:" + e.Message] = r.Sc0000RubyReasons.GetValueOrDefault("base:" + e.Message) + 1; } }
                try { advText.PrepareRuby(rubyReading); } catch (NotSupportedException e) { r.Sc0000RubyRefused++; r.Sc0000RubyReasons["reading:" + e.Message] = r.Sc0000RubyReasons.GetValueOrDefault("reading:" + e.Message) + 1; }
                if (r.Sc0000Ruby % 32 == 0) yield return 0;
            }
            r.Sc0000Packets = advText.PreparedPacketCount; r.Sc0000RubyExtents = advText.PreparedRubyExtents; r.Sc0000Milliseconds = watch.Elapsed.TotalMilliseconds;
        }
        if (partyText != null)
        {
            r.partyPlan = partyText; if (sliced) foreach (var n in r.PartySlices966(partyText, sizedNodes)) yield return n; else r.PreparePartyText(partyText, sizedNodes);
            //History replays previously admitted messages at HISTORY's own font.
            //Prepare common UI literals there too; never prepare at active draw.
            var replay=r.HistoryReplayNodes().Except(sizedNodes).ToArray();
            if(replay.Length!=0)foreach(var source in new[]{gsmes,ReadNumeric(Sys4CanonicalColdResources.Sc0000Resource)})
            {
                var shown=0;var alike=Text.BeginNodes971(replay);var batch971=Text.BeginGlyphBatch935(); // 971: closed whenever the caller gets its turn
                try
                {
                foreach(var show in source.Instructions.Where(i=>i.Opcode==0x6E&&i.ArgumentCount==2&&i.Argument(1).Type==2))
                {
                    if(Literal908(source,show.Argument(1).RawValue,!ReferenceEquals(source,gsmes),out var literal)&&!alike.Prepare(literal))foreach(var n in replay)
                    {try{advText.PrepareText(n,literal);}catch(NotSupportedException e){r.PartyRefused++;var key="history:"+e.Message;r.PartyReasons[key]=r.PartyReasons.GetValueOrDefault(key)+1;}}
                    if(++shown%32==0){batch971.Dispose();yield return 0;batch971=Text.BeginGlyphBatch935();}
                }
                }
                finally{batch971.Dispose();}
            }
            yield return 0;
        }
        // Scenario-load boundary: the scheduled scenario must be a literal SCINIT event-table entry (0x1372DD..0x3D4180).
        // 668: each mounted append's $n$SCINIT (an INIT2 0x143 autorun child) writes the same event-table range with namespaced scenario IDs.
        var scinits = new List<Sys4Script> { ReadSupport("SCINIT.BIN") };
        foreach (var ns in (vfs as IReadOnlyVfsAppendMounts)?.MountedAppendNamespaces ?? Array.Empty<int>())
            if (vfs.TryResolve("$" + ns + "$SCINIT.BIN", out var appendScinit)) scinits.Add(readSupport821!=null?readSupport821(appendScinit.LogicalId):Sys4ScriptParser.Parse(appendScinit.ReadAllBytes()));
        r.eventScenarios = Sys4CanonicalStoryRestoreProfile907.Events(scinits);
    }

    // 664 development font selection: after a font graph extension, the new direct-text effect-3 profiles get the prepared edge ellipses and
    // the Party text plan is prepared from the extension's start nodes (same closure rule over the sealed graph). The ADV owner is reopened
    // and resealed as at a script-load boundary; existing packet ids are unchanged. Party counters accumulate.
    internal void ExtendNodes(IReadOnlyList<int> starts, IEnumerable<Sys4PreparedNativeDirectText> newEllipseProfiles)
    {
        foreach (var profile in newEllipseProfiles) foreach (var ellipse in ellipses) profile.PrepareEllipseProfile(ellipse);
        if (partyPlan == null || starts.Count == 0) return;
        Text.ReopenAtLoadBoundary();
        try
        {
            var nodes = PartyNodes; var ms = PartyMilliseconds; // the show/ruby/refusal counters already accumulate inside PreparePartyText
            PreparePartyText(partyPlan, starts);
            PartyNodes = nodes.Union(PartyNodes).OrderBy(x => x).ToArray(); PartyMilliseconds += ms;
            ExtensionCount++;
        }
        finally { Text.Seal(); }
    }

    // Text nodes: the reached sized ADV nodes plus every node the sealed canonical font graph reaches from them under the
    // caller's literal size/weight and (0x1A5 authored) the faces already present; other nodes stay fail-closed at draw time.
    private void PreparePartyText(Sys4CanonicalPartyText.Plan plan, IReadOnlyList<int> sizedNodes)
    {
        using var glyphBatch935=Text.BeginGlyphBatch935(); foreach (var _ in PartyTexts966(plan, sizedNodes)) { }
    }
    // 966: one glyph batch per slice, never open while the caller does something else. The batch only remembers answers: other slices, same packets.
    private const double PartySlice966 = 4; // host bound in milliseconds
    private IEnumerable<int> PartySlices966(Sys4CanonicalPartyText.Plan plan, IReadOnlyList<int> sizedNodes)
    {
        using var texts = PartyTexts966(plan, sizedNodes).GetEnumerator(); var more = true;
        while (more)
        {
            var slice = System.Diagnostics.Stopwatch.StartNew();
            using (Text.BeginGlyphBatch935()) while ((more = texts.MoveNext()) && slice.Elapsed.TotalMilliseconds < PartySlice966) { }
            yield return 0;
        }
    }
    private IEnumerable<int> PartyTexts966(Sys4CanonicalPartyText.Plan plan, IReadOnlyList<int> sizedNodes)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew(); var graph = session.Graph; var nodes = new SortedSet<int>(sizedNodes);
        var faces = plan.AuthorsFace ? nodes.Select(n => graph.Node(n).Face).Distinct().ToArray() : Array.Empty<string>();
        var q = new Queue<int>(nodes);
        while (q.Count > 0)
        {
            var n = q.Dequeue(); var at = graph.Node(n); Require(nodes.Count <= 4096, "bounded Party text node closure");
            void Next(int kind, int z, int w, string f) { if (graph.TryNext(new Sys4NativeFontTransitionKey(n, kind, z, w, at.Aspect, f), out var nx) && nodes.Add(nx)) q.Enqueue(nx); }
            Next(0, at.Size, at.Weight, at.Face); foreach (var z in plan.Sizes) Next(1, z, at.Weight, at.Face); foreach (var w in plan.Weights) Next(0, at.Size, w, at.Face); foreach (var f in faces) Next(2, at.Size, at.Weight, f);
        }
        PartyNodes = nodes.ToArray();
        var alike = Text.BeginNodes971(nodes);
        if (alike.Plain && plan.Steps is { Plain: true } steps)
        {
            // 971: the loop below for texts that no node can refuse; which of them have nothing left to prepare is known from the plan.
            void All(string text) { if (!alike.Prepare(text)) throw new InvalidOperationException("Party text preparation lost its glyph batch."); }
            foreach (var part in steps.Scripts)
            {
                PartyShows += part.Shown; PartyRuby += part.Rubies.Length; Text.CountCovered971(part.Held);
                foreach (var text in part.Shows) { yield return 0; All(text); }
                yield return 0;
                foreach (var (shown, reading) in part.Rubies)
                {
                    if (shown != null) All(shown);
                    try { Text.PrepareRuby(reading); } catch (NotSupportedException e) { PartyRubyRefused++; PartyReasons["reading:" + e.Message] = PartyReasons.GetValueOrDefault("reading:" + e.Message) + 1; }
                }
            }
            Text.CountCovered971(steps.UiHeld); foreach (var text in steps.Ui) All(text);
            PartyPackets = Text.PreparedPacketCount; PartyMilliseconds = watch.Elapsed.TotalMilliseconds; yield break;
        }
        // 953: characters every node of this set already holds; a text made only of them has nothing left to prepare or refuse.
        var everywhere = Text.BeginCoverage953();
        foreach (var sc in plan.Scripts)
        {
            foreach (var show in sc.Instructions.Where(i => i.Opcode == 0x6e && i.ArgumentCount == 2 && i.Argument(1).Type == 2))
            {
                if (!sc.TryGetDataString(show.Argument(1).RawValue, out var literal)) continue; PartyShows++; if (everywhere.Holds(literal!)) continue; var refused = PartyRefused; yield return 0;
                foreach (var n in nodes) { try { Text.PrepareText(n, literal); } catch (NotSupportedException e) { PartyRefused++; PartyReasons[e.Message] = PartyReasons.GetValueOrDefault(e.Message) + 1; } }
                if (refused == PartyRefused) everywhere.Add(literal!);
            }
            yield return 0;
            foreach (var rb in sc.Instructions.Where(i => i.Opcode == 0x196 && i.ArgumentCount == 3 && i.Argument(1).Type == 2 && i.Argument(2).Type == 2))
            {
                if (!sc.TryGetDataString(rb.Argument(1).RawValue, out var rubyBase) || !sc.TryGetDataString(rb.Argument(2).RawValue, out var reading)) continue; PartyRuby++;
                if (!everywhere.Holds(rubyBase!)) foreach (var n in nodes) { try { Text.PrepareText(n, rubyBase); } catch (NotSupportedException e) { PartyRubyRefused++; PartyReasons["base:" + e.Message] = PartyReasons.GetValueOrDefault("base:" + e.Message) + 1; } }
                try { Text.PrepareRuby(reading); } catch (NotSupportedException e) { PartyRubyRefused++; PartyReasons["reading:" + e.Message] = PartyReasons.GetValueOrDefault("reading:" + e.Message) + 1; }
            }
        }
        foreach(var text in plan.UiStrings)if(!everywhere.Holds(text))foreach(var n in nodes)
        {try{Text.PrepareText(n,text);}catch(NotSupportedException e){PartyRefused++;PartyReasons[e.Message]=PartyReasons.GetValueOrDefault(e.Message)+1;}}
        PartyPackets = Text.PreparedPacketCount; PartyMilliseconds = watch.Elapsed.TotalMilliseconds;
    }

    private IEnumerable<int> HistoryReplayNodes()=>partyPlan==null?Array.Empty<int>():PartyNodes.Where(n=>partyPlan.HistoryReplaySizes.Contains(session.Graph.Node(n).Size));

    // SYSTEM4 0x13E0 scenario-load boundary (loader 0040E6B0 parses synchronously at the call). Returns null for anything that is neither an event scenario nor a registered scene.
    internal Sys4ResolvedScript? PrepareScenario(int id)=>PrepareScenarioCore700(id,null,null);
    private HashSet<int> RegisteredScenes964()=>ReplaySceneCatalog.Read(vm,_=>true).PopulatedEntries.Select(x=>x.SceneId).ToHashSet();
    internal bool IsStory964(int id)=>eventScenarios.Contains(id)||RegisteredScenes964().Contains(id);
    internal Sys4ResolvedScript PrepareReplayForUser700(Sys4ResolvedScript source,Sys4CanonicalReplayPlayback698 origin)
    {
        if(!origin.UserPresentation700||!origin.Owns(vm)||source.NumericId!=origin.Policy.SceneId)
            throw new InvalidOperationException("Replay preparation requires its exact live source");
        return PrepareScenarioCore700(source.NumericId,source,origin)!;
    }
    internal Sys4ResolvedScript PrepareReplayGuarded702(Sys4ResolvedScript source,Sys4CanonicalReplayPlayback698 origin)
    {
        if(!origin.GuardedPreparation702||!origin.Quarantine700||!origin.Owns(vm)||source.NumericId!=origin.Policy.SceneId)
            throw new InvalidOperationException("Guarded Replay preparation requires exact isolated source capability");
        return PrepareScenarioCore700(source.NumericId,source,origin,true)!;
    }
    internal Sys4ResolvedScript PrepareRestoreStoryGuarded892(int id,Sys4CanonicalRestoreStoryGuard892 origin)
    {
        origin.DemandPreparation(vm,id);
        return PrepareScenarioCore700(id,null,null,true,origin.PrepareOpaqueImage,origin.VerifyPreparationBytes915)
            ??throw new InvalidOperationException("Restored story is outside the event catalogue.");
    }
    // 964: a story reached after a load. The ordinary boundary; its pictures wait for the command that loads them.
    internal Sys4ResolvedScript? PrepareRestoredStory964(int id,Sys4CanonicalRestoredStory964 origin,out ScenarioLoad? load)
    {
        origin.DemandPreparation(vm,id);lastLoad964=null;
        var source=PrepareScenarioCore700(id,null,null,picturesOnDemand964:true);load=lastLoad964;lastLoad964=null;return source;
    }
    // 964: immediately before a 0x6E/0x196 of a running story: its line at the live font node. HISTORY prepares its own lines (965).
    // What the glyph owner cannot prepare stays with the command, which stops there as before.
    internal void PrepareShown964(Sys4Script script,Sys4Instruction i)
    {
        if(i.ArgumentCount<2)return;var lines=new List<string>();
        foreach(int at in i.Opcode==0x196&&i.ArgumentCount==3?new[]{1,2}:new[]{1})
        {string? text=SceneSafety964?.Active==true?Sys4Vm.ReplayOpaqueText698:vm.PeekText964(script,i.Argument(at));if(text==null)return;lines.Add(text);}
        void Prepare(Action one){try{one();}catch(NotSupportedException){}}
        Text.ReopenAtLoadBoundary();
        try
        {
            Prepare(()=>Text.PrepareText(session.CurrentNode,lines[0]));
            if(lines.Count==2)Prepare(()=>Text.PrepareRuby(lines[1]));
        }
        finally{Text.Seal();}
    }
    private System.Threading.Tasks.Task<Sys4CanonicalLiteralCallWrites>? callWrites964;
    // 964: once, after a load: the literal writes of all scripts that the session already has, for the call tables of its stories.
    internal void IndexScriptsAhead964()
    {var known=closure.Values.ToArray();callWrites964??=System.Threading.Tasks.Task.Run(()=>Sys4CanonicalLiteralCallWrites.Of(known));}
    private ScenarioLoad? lastLoad964;
    // 972: the strings of a story that direct text can draw. Reads only what never changes after the setup, so the Town's look-ahead asks on a worker.
    internal List<string> StoryStrings972(Sys4Script sc,Sys4CanonicalStoryFacts972 facts,bool opaque,out int nonLiteral)
    {
        var texts=new List<string>();int other=0;bool Drawn(uint cell)=>directGlobals.Contains(cell)||directBanks.Any(b=>cell>=b[0]&&cell<b[1]);
        void Add(Sys4Instruction write){string? text=opaque?Sys4Vm.ReplayOpaqueText698:null;if(write.Argument(1).Type==2&&(opaque||sc.TryGetDataString(write.Argument(1).RawValue,out text)))texts.Add(text!);else other++;}
        foreach(var write in facts.StringWrites)if(Drawn(write.Argument(0).RawValue))Add(write);
        // ...and assignments made through a string pointer bound (0x61/0x12C within four instructions) to a drawn bank (SC2500 choice rows into BUNKI's 0x2263 bank).
        foreach(var (write,bank) in facts.PointerWrites)if(Drawn(bank))Add(write);
        nonLiteral=other;return texts;
    }
    private Sys4ResolvedScript? PrepareScenarioCore700(int id,Sys4ResolvedScript? userSource,Sys4CanonicalReplayPlayback698? userOrigin,bool opaque702=false,Action<int>? guardedImage892=null,Action<int,string,byte[]>? guardedSource915=null,bool picturesOnDemand964=false)
    {
        var admissionWatch=System.Diagnostics.Stopwatch.StartNew();
        if (userSource==null&&!IsStory964(id)) return null;
        beforeScenarioLoad?.Invoke(); // host hook at every prepared load (before preparation)
        var registeredScenes = RegisteredScenes964();
        if(userSource==null&&SceneSafety964!=null&&registeredScenes.Contains(id)){opaque702=true;guardedImage892=img=>SceneSafety964.Picture(img,0,false);}
        if(userSource!=null&&(userOrigin==null||!userOrigin.Owns(vm)||!(userOrigin.UserPresentation700||opaque702&&userOrigin.GuardedPreparation702&&userOrigin.Quarantine700)))throw new InvalidOperationException("Source capability expired during preparation");
        bool Literal702(Sys4Script owner,uint offset,out string? text)
        {
            // Only with the player's filter: the fixed ID replaces the original literal.
            if(opaque702){text=Sys4Vm.ReplayOpaqueText698;return true;}
            return owner.TryGetDataString(offset,out text);
        }
        var watch = System.Diagnostics.Stopwatch.StartNew(); var load = new ScenarioLoad { Id = id, AdmissionMilliseconds=admissionWatch.Elapsed.TotalMilliseconds,ReplayOrigin702=userOrigin };
        double stageMark=0;
        double Stage(){var now=watch.Elapsed.TotalMilliseconds;var duration=now-stageMark;stageMark=now;return duration;}
        bool IsScript(int res) { try { return vfs.ResolveNumeric(res).LogicalId.EndsWith(".BIN", StringComparison.OrdinalIgnoreCase); } catch (Exception e) when (e is IOException or InvalidDataException or KeyNotFoundException or ArgumentException) { return false; } }
        Sys4ResolvedScript[]? snapshot971=null; // the closure only grows
        var pending = new Queue<int>(); pending.Enqueue(id);Sys4CanonicalLiteralCallWrites? callWrites=picturesOnDemand964?callWrites964?.GetAwaiter().GetResult():null;
        while (pending.Count != 0)
        {
            var res = pending.Dequeue();
            // A registered scene that this scenario may call is prepared at its own
            // call, with its text and pictures, not as a part of this closure.
            if(res!=id&&registeredScenes.Contains(res)){load.DeferredRegisteredScenes.Add(res);continue;}
            Sys4Script parsed;
            if(res==id&&userSource!=null)
            {
                // Already read through 698.
                parsed=userSource.Script;closure[res]=userSource;load.Added.Add(res);
            }
            else
            {
                if (closure.ContainsKey(res) || unparsable.Contains(res) || !IsScript(res)) continue;
                var entry = vfs.ResolveNumeric(res);byte[] parsedBytes; try { parsedBytes=entry.ReadAllBytes();if(res==id)guardedSource915?.Invoke(res,entry.LogicalId,parsedBytes);parsed = Sys4ScriptSources953.Parse(res,entry.LogicalId,parsedBytes); } catch (Sys4FormatException) { unparsable.Add(res); continue; }
                scriptIdentities?.Record(parsed,res,entry,parsedBytes);
                closure.Add(res, new Sys4ResolvedScript(res, entry.LogicalId, parsed)); load.Added.Add(res);
            }
            var calls972=Sys4ScriptSources953.Calls(parsed);foreach (int called in calls972.LiteralCalls) pending.Enqueue(called);
            // authored call tables (0x61/0x12C base feeding an opcode-3 call within three instructions): literal .BIN writes into [base,base+4096) across the closure.
            foreach(uint first in calls972.GlobalTables)
            {
                if(snapshot971==null||snapshot971.Length!=closure.Count)snapshot971=closure.Values.ToArray();(callWrites??=new Sys4CanonicalLiteralCallWrites()).Append(snapshot971,first,pending);
            }
        }
        load.CallTableQueries=callWrites?.Queries??0;load.LiteralWriteScriptsIndexed=callWrites?.ScriptsIndexed??0;
        load.LiteralWriteInstructionsIndexed=callWrites?.InstructionsIndexed??0;load.LiteralWritesIndexed=callWrites?.LiteralWritesIndexed??0;
        load.ClosureMilliseconds=Stage();
        var sc = closure[id].Script; load.Name = closure[id].LogicalId; var reasons = load.Reasons;
        // Text nodes: the reached ADV nodes, the live node at the load boundary, and every node the sealed canonical graph reaches from them under the scenario's own literal
        // 0x75 sizes, 0x2BD weights and (if it authors 0x1A5) the prepared faces; other nodes stay fail-closed at draw time.
        var fontGraph = session.Graph; var boundaryNode = load.BoundaryNode = session.CurrentNode;
        var facts972 = Sys4CanonicalStoryFacts972.Of(sc); var scSizes = facts972.Sizes;
        var scWeights = facts972.Weights.Select(w => w != 0 ? 700 : 0).Distinct().ToArray();
        var scFaces = facts972.ChangesFace ? scenarioNodes.Append(boundaryNode).Select(n => fontGraph.Node(n).Face).Distinct().ToArray() : Array.Empty<string>();
        var textNodes = new SortedSet<int>(scenarioNodes) { boundaryNode };
        {
            var q = new Queue<int>(textNodes);
            while (q.Count > 0)
            {
                var n = q.Dequeue(); var at = fontGraph.Node(n); Require(textNodes.Count <= 4096, "bounded scenario text node closure");
                void Next(int kind, int z, int w, string f) { if (fontGraph.TryNext(new Sys4NativeFontTransitionKey(n, kind, z, w, at.Aspect, f), out var nx) && textNodes.Add(nx)) q.Enqueue(nx); }
                Next(0, at.Size, at.Weight, at.Face); foreach (var z in scSizes) Next(1, z, at.Weight, at.Face); foreach (var w in scWeights) Next(0, at.Size, w, at.Face); foreach (var f in scFaces) Next(2, at.Size, at.Weight, f);
            }
        }
        //The same admitted scenario strings can later be replayed by HISTORY
        //at its authored20/22-point nodes. Source admission is unchanged.
        textNodes.UnionWith(HistoryReplayNodes());
        if(picturesOnDemand964)textNodes.Clear(); // 964: PrepareShown964 prepares each line at its command, for the font node it is drawn with
        load.TextNodes = textNodes.ToArray();
        load.FontNodeMilliseconds=Stage();
        if(!picturesOnDemand964)Text.ReopenAtLoadBoundary();
        if(!picturesOnDemand964)try
        {
            foreach (var show in sc.Instructions.Where(i => i.Opcode == 0x6e && i.ArgumentCount == 2 && i.Argument(1).Type == 2))
            {
                if (!Literal702(sc,show.Argument(1).RawValue, out var literal)) continue; load.Shows++;
                foreach (var n in textNodes) { try { Text.PrepareText(n, literal); } catch (NotSupportedException e) { load.Refused++; reasons[e.Message] = reasons.GetValueOrDefault(e.Message) + 1; } }
            }
            foreach (var rb in sc.Instructions.Where(i => i.Opcode == 0x196 && i.ArgumentCount == 3 && i.Argument(1).Type == 2 && i.Argument(2).Type == 2))
            {
                if (!Literal702(sc,rb.Argument(1).RawValue, out var rubyBase) || !Literal702(sc,rb.Argument(2).RawValue, out var reading)) continue; load.Ruby++;
                foreach (var n in textNodes) { try { Text.PrepareText(n, rubyBase); } catch (NotSupportedException e) { load.RubyRefused++; reasons["base:" + e.Message] = reasons.GetValueOrDefault("base:" + e.Message) + 1; } }
                try { Text.PrepareRuby(reading); } catch (NotSupportedException e) { load.RubyRefused++; reasons["reading:" + e.Message] = reasons.GetValueOrDefault("reading:" + e.Message) + 1; }
            }
            // 0x6E drawing through a local/global string pointer bound by a 0x61/0x12C index into a type-5 global string bank (e.g. SC2000 0x12C 0x322+[306D]*5+[306F]): every literal
            // 0x192 write into that bank (extent to the next indexed type-5 base in the prepared closure) is prepared; non-literal writers stay recorded and fail closed.
            var allIns = closure.Values.SelectMany(x => x.Script.Instructions.Select(i => (x.Script, i))).ToArray();
            var stringBases = allIns.Where(t => (t.i.Opcode == 0x61 && t.i.ArgumentCount == 3 || t.i.Opcode == 0x12c && t.i.ArgumentCount == 5) && t.i.Argument(1).Type == 5).Select(t => t.i.Argument(1).RawValue).Distinct().OrderBy(x => x).ToArray();
            var drawnBanks = new SortedSet<uint>(); var scIns = sc.Instructions;
            for (var k = 0; k < scIns.Count; k++)
            {
                var i = scIns[k]; if (i.Opcode != 0x6e || i.ArgumentCount != 2 || i.Argument(1).Type is not (8 or 14)) continue;
                for (var m = k - 1; m >= Math.Max(0, k - 4); m--)
                {
                    var p = scIns[m];
                    if ((p.Opcode == 0x61 && p.ArgumentCount == 3 || p.Opcode == 0x12c && p.ArgumentCount == 5) && p.Argument(0).Type == i.Argument(1).Type && p.Argument(0).RawValue == i.Argument(1).RawValue) { if (p.Argument(1).Type == 5) drawnBanks.Add(p.Argument(1).RawValue); break; }
                }
            }
            foreach (var bank in drawnBanks)
            {
                var fact = new BankFact { Bank = bank, End = stringBases.Where(b => b > bank).DefaultIfEmpty(bank + 0x10000).First() };
                foreach (var (owner, w) in allIns.Where(t => t.i.Opcode == 0x192 && t.i.ArgumentCount == 2 && t.i.Argument(0).Type == 5 && t.i.Argument(0).RawValue >= bank && t.i.Argument(0).RawValue < fact.End))
                { if (w.Argument(1).Type != 2 || !Literal702(owner,w.Argument(1).RawValue, out var text)) { fact.NonLiteral++; continue; } fact.Literal++; fact.Strings.Add(text); }
                foreach (var text in fact.Strings) foreach (var n in textNodes) { try { Text.PrepareText(n, text); } catch (NotSupportedException e) { fact.Refused++; reasons["bank:" + e.Message] = reasons.GetValueOrDefault("bank:" + e.Message) + 1; } }
                load.Banks.Add(fact);
            }
        }
        finally { Text.Seal(); }
        load.TextMilliseconds=Stage();
        // Direct-text globals/banks drawn by cold consumers (e.g. AIM objective strings 0x27B..0x280) assigned by the loaded scenario's literal 0x192.
        var directTexts = StoryStrings972(sc, facts972, opaque702, out load.DirectNonLiteral);
        load.DirectAssignments = directTexts.Count; load.DirectAdded = prepareDirectStrings?.Invoke(directTexts) ?? Array.Empty<int>();
        load.DirectMilliseconds=Stage();
        var pictureSites = facts972.PictureSites.Select(x => x.Site).ToArray();
        foreach (var (site, before) in facts972.PictureSites)
        {
            var k = before ?? throw new InvalidOperationException("scenario " + id + " begins with its picture command");
            Require(site.Argument(1).Type == 3 && site.Argument(1).RawValue == 0xFD437 && k.Opcode == 0x51 && k.Arguments.Select(a => a.RawValue).SequenceEqual(new uint[] { 0, 0, 1 }), "scenario " + id + " picture routine authors image global FD41B, slot FD437, key local0=-1 @" + site.ByteOffset.ToString("X"));
        }
        load.PictureSites = pictureSites.Select(x => x.ByteOffset).ToArray();
        var imageIds = pictureSites.Length == 0 || picturesOnDemand964 ? Array.Empty<int>() : sc.Instructions.Where(i => i.Opcode == 0x55 && i.ArgumentCount == 2 && i.Argument(0).Type == 3 && i.Argument(0).RawValue == 0xFD41B && i.Argument(1).Type == 0).Select(i => unchecked((int)i.Argument(1).RawValue)).Distinct().OrderBy(x => x).ToArray();
        foreach (var img in imageIds) { if(opaque702){if(userOrigin!=null)userOrigin.PrepareOpaqueImage702(img);else (guardedImage892??throw new InvalidOperationException("Opaque image preparation capability absent."))(img);continue;} if (loader!.HasVariant(img, 0u, false)) { load.Reused++; continue; } var p = prepareImage!(img, false); load.Pixels += (long)p.Width * p.Height; load.Images.Add((img, p)); }
        load.ImageMilliseconds=Stage();
        load.Packets = Text.PreparedPacketCount; load.Milliseconds = watch.Elapsed.TotalMilliseconds;
        load.BeforeCallbackMilliseconds=admissionWatch.Elapsed.TotalMilliseconds;
        lastLoad964=load;if(!picturesOnDemand964)scenarioLoaded?.Invoke(load); // 964: nothing was prepared here that would need its upload
        return closure[id];
    }
}

}
