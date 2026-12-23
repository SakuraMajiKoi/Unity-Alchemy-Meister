#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using Kamidori.Vfs;

namespace Kamidori.Scripting
{

// One host allocation-key cursor shared by every cold and on-demand preparation stage (physical keys are opaque host identities, consumed in order).
internal sealed class Sys4HostKeyCursor
{
    internal ulong Value { get; private set; }
    internal Sys4HostKeyCursor(ulong start) => Value = start;
    internal ulong Next() => Value++;
}

// C3 gate-3 owner chain, slice 4 (Doc/ProductionActivationInventory.md step 5): the first-battle cold resource profile, in the canonical route's order:
// SYSTEM4 layout occurrences -> shared canvas -> startup images (authored key recipe) -> LOGO movie canvases and image -> TITLE images -> GAMESTART
// targets/images -> SC0000 targets, background helper slots and their 0x223 re-creations -> SC0000 picture-routine images -> ADV layouts -> display background.
// Every preparation is derived from authored bytes; each recipe it relies on is checked and fails closed. Not a general whole-game preparation policy
// (see the 2026-10-14 decision in ProductionActivationInventory.md).
internal sealed class Sys4CanonicalColdResources
{
    // Route profile resources (canonical first-battle path): LOGO (SYSTEM4 startup modal), GAMESTART (TITLE item 0 call target), SC0000 (GAMESTART prologue scenario).
    internal const int LogoResource = 17731, GameStartResource = 17738, Sc0000Resource = 109;

    internal sealed class Options
    {
        internal Func<int,bool>? ExcludedPixelSource693;
        internal bool ResetBlocks, PrepareInitialRootRun, PrepareStartupImages, PrepareOpening, ResumeOpening, FollowOp, FollowTitle, BootSoundPresent,
            PrepareTitleImages, PrepareSharedCanvas, PrepareScriptSlots, PrepareBackground, PrepareDeviceBindings, FollowConfig, DeferImages963;
    }

    internal readonly struct ImageFact
    {
        internal readonly int Resource; internal readonly uint Slot; internal readonly uint PackedKey; internal readonly Sys4NativeImageRgba Image;
        internal ImageFact(int resource, uint slot, uint packedKey, Sys4NativeImageRgba image) { Resource = resource; Slot = slot; PackedKey = packedKey; Image = image; }
    }

    internal Sys4PreparedCachedImageLoader? Loader { get; private set; }
    internal Sys4PreparedNativeImagePreparation? Images { get; private set; }
    internal uint PackedKey { get; private set; }
    internal readonly List<ImageFact> StartupImages = new();
    internal readonly List<Sys4NativeImageRgba> ScenarioImages = new(); // SC0000 picture-routine FD41B images, ascending resource order
    internal readonly List<int> ScenarioImageIds = new();
    internal double ScenarioImageMilliseconds { get; private set; }
    internal int QuarantinedScenarioImagesSkipped693 {get;private set;}
    internal readonly List<ulong> GameStartTargetKeys = new(), ScenarioTargetKeys = new();
    internal Sys4NativeAdvLayouts AdvLayouts { get; private set; } = null!;
    internal Sys4PreparedNativeDisplayBackground? BackgroundBackend { get; private set; }
    internal Sys4NativeDisplayBackground? Background { get; private set; }

    private static void Require(bool ok, string why) { if (!ok) throw new InvalidOperationException("Canonical cold resources: " + why); }

    internal static Sys4CanonicalColdResources Prepare(Sys4CanonicalSessionCore core, Sys4CanonicalDeviceStack? device, Sys4PreparedTargetRaster raster,
        Sys4PreparedSpriteRasterHost sprite, Sys4PreparedRecordRasterHost host, Sys4PreparedNativeSurfaceCreation creator, IReadOnlyVfs vfs, Sys4Script system4,
        Sys4Script? titleScript, Sys4Script? opScript, byte[] settings, int drawMode, Sys4HostKeyCursor keys, Options o)
    {
        var r = new Sys4CanonicalColdResources(); var vm = core.Vm; var sources = core.Registry.Surfaces;
        foreach (var i in system4.Instructions.Where(i => i.Opcode == 0x70))
        {
            var a = i.Arguments.Select(x => unchecked((int)x.RawValue)).ToArray(); Require(i.Arguments.All(x => x.Type == 0), "literal effective layout operands");
            creator.PrepareOccurrence32(a[0] + 20, a[1], a[2], 0, keys.Next(), true);
        }
        if (o.PrepareSharedCanvas)
        {
            Require(o.PrepareScriptSlots, "shared canvas requires preceding canonical preload owners");
            var canvas = system4.Instructions.Single(i => i.ByteOffset == 2140);
            Require(canvas.Opcode == 0x1f8 && canvas.Arguments.All(a => a.Type == 0) && canvas.Arguments.Select(a => a.RawValue).SequenceEqual(new uint[] { 3, 1024, 576, 0 }), "effective authored ordinary canvas recipe");
            creator.PrepareOccurrence32(3, 1024, 576, 0, keys.Next(), false);
        }
        if (o.PrepareStartupImages) r.PrepareImages(core, device, raster, sprite, host, creator, vfs, system4, titleScript, opScript, keys, o);
        r.AdvLayouts = new Sys4NativeAdvLayouts(sources, drawMode, 1f, 1f, vm.NativeReadText764); vm.AttachNativeAdvLayouts(r.AdvLayouts);
        if (o.PrepareBackground)
        {
            Require(o.PrepareDeviceBindings, "background frontier requires preceding native input owners");
            var width = Sys4IndexReader.ReadStartupInteger(settings, "ScreenX")!.Value; var height = Sys4IndexReader.ReadStartupInteger(settings, "ScreenY")!.Value;
            // Explicit unit/window-mode0 cold profile, not full window initialization.
            r.BackgroundBackend = new Sys4PreparedNativeDisplayBackground(sources, host, raster, width, height);
            r.BackgroundBackend.PrepareOccurrence(keys.Next()); r.BackgroundBackend.PrepareOccurrence(keys.Next());
            r.Background = new Sys4NativeDisplayBackground(sources, 0, 0, r.BackgroundBackend); vm.AttachNativeDisplayBackground(sources, r.Background);
        }
        return r;
    }

    // A literal kind1/kind2 target occurrence selected once for sprite destination setup (same as the backbuffer/scratch targets).
    private static void Target(Sys4CanonicalDeviceStack device, Sys4PreparedTargetRaster raster, Sys4PreparedSpriteRasterHost sprite, Sys4PreparedNativeSurfaceCreation creator,
        int slot, int kind, ulong targetKey, List<ulong> into)
    {
        into.Add(targetKey); creator.PrepareOccurrence32(slot, 1024, 576, kind, targetKey, device.Profile.OpaqueCapability464);
        var token = raster.PreparedTarget(targetKey); raster.SelectNativeTarget(targetKey, token); sprite.PrepareSelectedDestinationForSetup(targetKey, token);
        device.QueueHost.PrepareCreatedDestination(slot,targetKey);
    }

    private void PrepareImages(Sys4CanonicalSessionCore core, Sys4CanonicalDeviceStack? device, Sys4PreparedTargetRaster raster, Sys4PreparedSpriteRasterHost sprite,
        Sys4PreparedRecordRasterHost host, Sys4PreparedNativeSurfaceCreation creator, IReadOnlyVfs vfs, Sys4Script system4, Sys4Script? titleScript, Sys4Script? opScript,
        Sys4HostKeyCursor keys, Options o)
    {
        var sources = core.Registry.Surfaces;
        Require(o.ResetBlocks, "startup images require explicit reached descriptor profile");
        var keyInstruction = system4.Instructions.Single(i => i.ByteOffset == 616);
        Require(keyInstruction.Opcode == 0x51 && keyInstruction.ArgumentCount == 3 && keyInstruction.Argument(0).Type == 9 && keyInstruction.Argument(0).RawValue == 0 && keyInstruction.Argument(1).Type == 0
            && keyInstruction.Argument(1).RawValue == 0 && keyInstruction.Argument(2).Type == 0 && keyInstruction.Argument(2).RawValue == 1, "effective startup authors local0=-1 before image loads");
        // The authored key recipe is evaluated by the VM itself (canonical subtraction), never assumed.
        var keyVm = new Sys4Vm(); keyVm.StartRootScript(new Sys4Script(system4.Header, new[] { keyInstruction }, 644), "NUMERIC_KEY_RECIPE.BIN");
        var keyTrace = keyVm.StepFrame(1); var keyKnown = keyVm.TryGetLocalInteger(0, out var rawKey);
        Require(keyTrace.FrameExecutedInstructionCount == 1 && keyKnown && rawKey == -1, "canonical subtraction resolves authored image key");
        PackedKey = rawKey < 0 ? 0u : 0xff000000u | (unchecked((uint)rawKey) & 0xffffffu);
        Loader = new Sys4PreparedCachedImageLoader(sources, host); sources.PrepareLoader(Loader);
        var images = Images = new Sys4PreparedNativeImagePreparation(vfs, raster, host, Loader, 32, 128);
        images.ExcludedPixelSource693=o.ExcludedPixelSource693;
        if(o.DeferImages963)images.EnableDeferral963();
        foreach (var item in system4.Instructions.Where(i => i.Opcode == 0x1f9))
        {
            Require(item.ArgumentCount == 3 && item.Argument(0).Type == 0 && item.Argument(1).Type == 0 && item.Argument(2).Type == 9 && item.Argument(2).RawValue == 0, "authored startup literal ordinary image recipe and zero key");
            var resource = unchecked((int)item.Argument(0).RawValue); StartupImages.Add(new ImageFact(resource, item.Argument(1).RawValue, PackedKey, images.Prepare(resource, PackedKey, false, keys.Next())));
        }
        if (!o.PrepareOpening) return;
        Require(o.PrepareInitialRootRun, "opening prefix requires native initial root owner");
        var logo = Sys4ScriptParser.Parse(vfs.ResolveNumeric(LogoResource).ReadAllBytes()); var subtraction = logo.Instructions[0];
        if (o.ResumeOpening)
        {
            var movieCanvas = logo.Instructions.Single(i => i.ByteOffset == 688);
            Require(movieCanvas.Opcode == 0x1f8 && movieCanvas.Arguments.All(a => a.Type == 0) && movieCanvas.Arguments.Select(a => a.RawValue).SequenceEqual(new uint[] { 42, 1024, 576, 0 }), "authored post-wait movie canvas is distinct fresh ordinary lifetime");
            creator.PrepareOccurrence32(42, 1024, 576, 0, keys.Next(), false);
            if (o.FollowOp)
            {
                var opCanvas = opScript!.Instructions.Single(i => i.ByteOffset == 64);
                Require(opCanvas.Opcode == 0x1f8 && opCanvas.Arguments.Select(a => a.RawValue).SequenceEqual(new uint[] { 42, 1024, 576, 0 }) && opCanvas.Arguments.All(a => a.Type == 0), "OP authored next source42 allocation recipe");
                creator.PrepareOccurrence32(42, 1024, 576, 0, keys.Next(), false);
            }
        }
        Require(subtraction.Opcode == 0x51 && subtraction.Arguments.Select(a => a.RawValue).SequenceEqual(new uint[] { 0, 0, 1 }) && subtraction.Arguments.Select(a => a.Type).SequenceEqual(new uint[] { 9, 0, 0 }), "LOGO authors identical negative key recipe before its image load");
        var imageInstruction = logo.Instructions.Single(i => i.Opcode == 0x1f9);
        Require(imageInstruction.ArgumentCount == 3 && imageInstruction.Argument(0).Type == 0 && imageInstruction.Argument(1).Type == 0 && imageInstruction.Argument(2).Type == 9 && imageInstruction.Argument(2).RawValue == 0, "actual LOGO ordinary image recipe");
        var imageResource = unchecked((int)imageInstruction.Argument(0).RawValue);
        StartupImages.Add(new ImageFact(imageResource, imageInstruction.Argument(1).RawValue, PackedKey, images.Prepare(imageResource, PackedKey, false, keys.Next())));
        if (!o.PrepareTitleImages) return;
        Require(o.FollowTitle && o.BootSoundPresent, "TITLE images require native startup Sound continuation");
        // TITLE label_819 authors local42=0-1 before each ordinary image load: same packed key as startup.
        foreach (var item in titleScript!.Instructions.Where(i => i.Opcode == 0x1f9))
        {
            var keyRecipe = titleScript.Instructions.Last(i => i.ByteOffset < item.ByteOffset);
            Require(keyRecipe.Opcode == 0x51 && keyRecipe.Arguments.Select(a => a.Type).SequenceEqual(new uint[] { 9, 0, 0 }) && keyRecipe.Arguments.Select(a => a.RawValue).SequenceEqual(new uint[] { 0x42, 0, 1 }), "TITLE authors local42=-1 immediately before image load");
            Require(item.ArgumentCount == 3 && item.Argument(0).Type == 0 && item.Argument(1).Type == 0 && item.Argument(2).Type == 9 && item.Argument(2).RawValue == 0x42, "authored TITLE literal ordinary image recipe with local42 key");
            var titleImage = unchecked((int)item.Argument(0).RawValue);
            StartupImages.Add(new ImageFact(titleImage, item.Argument(1).RawValue, PackedKey, images.Prepare(titleImage, PackedKey, false, keys.Next())));
        }
        // 544 (opt-in, FollowConfig): TITLE item3 -> CONFIG.BIN label_66 authors local0=0-1 then its one literal ordinary image load (0x1F9 17643 slot192 local0),
        // the same packed key as TITLE's; prepared cold in native load order (after TITLE's images, before any GAMESTART target). CONFIG1's other image loads
        // (DRAWBUILD/DRAWOBJ/DRAWCHALL/DRAWCHP) belong to items 5 and 12..15 and stay unprepared (fail closed if reached).
        if (o.FollowConfig)
        {
            var call = titleScript!.Instructions.Single(i => i.ByteOffset == Sys4CanonicalScriptClosure.TitleConfigCallOffset);
            Require(call.Opcode == 3 && call.ArgumentCount == 1 && call.Argument(0).Type == 0, "TITLE 0xF7C literal call-script");
            var configEntry = vfs.ResolveNumeric(unchecked((int)call.Argument(0).RawValue)); Require(configEntry.LogicalId == "CONFIG.BIN", "TITLE 0xF7C calls CONFIG.BIN");
            var config = Sys4ScriptParser.Parse(configEntry.ReadAllBytes()); var loads = config.Instructions.Where(i => i.Opcode == 0x1f9).ToArray();
            Require(loads.Length == 1, "CONFIG.BIN authors one image load");
            var load = loads[0]; var keyRecipe = config.Instructions.Last(i => i.ByteOffset < load.ByteOffset);
            Require(keyRecipe.Opcode == 0x51 && keyRecipe.Arguments.Select(a => a.Type).SequenceEqual(new uint[] { 9, 0, 0 }) && keyRecipe.Arguments.Select(a => a.RawValue).SequenceEqual(new uint[] { 0, 0, 1 })
                && load.ArgumentCount == 3 && load.Argument(0).Type == 0 && load.Argument(1).Type == 0 && load.Argument(2).Type == 9 && load.Argument(2).RawValue == 0, "CONFIG authors local0=-1 immediately before its literal ordinary image load");
            var configImage = unchecked((int)load.Argument(0).RawValue);
            StartupImages.Add(new ImageFact(configImage, load.Argument(1).RawValue, PackedKey, images.Prepare(configImage, PackedKey, false, keys.Next())));
        }
        Require(device != null, "GAMESTART targets require the canonical device stack");
        var targets = device!.Targets; var queueHost = device.QueueHost;
        // TITLE item0 -> GAMESTART.BIN prologue: authored kind2 targets1/2 (1024x576) under captured device464 and image17651 slot43 with local408=-1 key.
        var gameStart = Sys4ScriptParser.Parse(vfs.ResolveNumeric(GameStartResource).ReadAllBytes());
        foreach (var offset in new[] { 0x96C, 0xA30 })
        {
            var c = gameStart.Instructions.Single(i => i.ByteOffset == offset);
            Require(c.Opcode == 0x1f8 && c.Arguments.All(a => a.Type == 0) && c.Arguments.Skip(1).Select(a => a.RawValue).SequenceEqual(new uint[] { 1024, 576, 2 }), "GAMESTART authored kind2 target recipe");
            Target(device, raster, sprite, creator, (int)c.Argument(0).RawValue, 2, keys.Next(), GameStartTargetKeys);
        }
        targets.SelectCurrent(-1);
        var gsImage = gameStart.Instructions.Single(i => i.ByteOffset == 0x4C10); var gsKey = gameStart.Instructions.Last(i => i.ByteOffset < gsImage.ByteOffset);
        Require(gsImage.Opcode == 0x1f9 && gsImage.Argument(0).RawValue == 17651 && gsImage.Argument(1).RawValue == 43 && gsImage.Argument(2).Type == 9 && gsImage.Argument(2).RawValue == 0x408
            && gsKey.Opcode == 0x51 && gsKey.Arguments.Select(a => a.RawValue).SequenceEqual(new uint[] { 0x408, 0, 1 }), "GAMESTART authors local408=-1 before image17651");
        StartupImages.Add(new ImageFact(17651, 43u, PackedKey, images.Prepare(17651, PackedKey, false, keys.Next())));
        // GAMESTART Start path (word0x19BC, byte0x672C): authored kind2 target1 re-creation before native 0x24(1,80)@0x67AC, whose 0043A780 case3 creates scratch
        // source0x20 at min(region,target1)=1024x576 kind0 (00481FB0->0047D980).
        var gsStartCreate = gameStart.Instructions.Where(i => i.ByteOffset >= 0x672C && i.ByteOffset < 0x67AC && i.Opcode == 0x1f8).ToArray(); var gsFade = gameStart.Instructions.Single(i => i.ByteOffset == 0x67AC);
        Require(gsStartCreate.Length == 1 && gsStartCreate[0].Arguments.All(a => a.Type == 0) && gsStartCreate[0].Arguments.Select(a => a.RawValue).SequenceEqual(new uint[] { 1, 1024, 576, 2 })
            && gsFade.Opcode == 0x24 && gsFade.Arguments.All(a => a.Type == 0) && gsFade.Arguments.Select(a => a.RawValue).SequenceEqual(new uint[] { 1, 80 }), "GAMESTART Start path authors target1 re-creation then 0x24(1,80)");
        Target(device, raster, sprite, creator, 1, 2, keys.Next(), GameStartTargetKeys); targets.SelectCurrent(-1);
        creator.PrepareOccurrence32(Sys4NativeTargetTransition.FadeTarget, 1024, 576, 0, keys.Next(), false);
        // GAMESTART prologue hand-off after UNITECH: authored kind2 target1 re-creation at 0x6AE0 before the 0x20D/0x20E/0x20C capture and exit.
        {
            var c = gameStart.Instructions.Single(i => i.ByteOffset == 0x6AE0);
            Require(c.Opcode == 0x1f8 && c.Arguments.All(a => a.Type == 0) && c.Arguments.Select(a => a.RawValue).SequenceEqual(new uint[] { 1, 1024, 576, 2 }), "GAMESTART authors target1 re-creation at 0x6AE0");
            Target(device, raster, sprite, creator, 1, 2, keys.Next(), GameStartTargetKeys); targets.SelectCurrent(-1);
        }
        // SC0000: each authored literal 0x1F8 kind2 1024x576 target re-creation (slots1/2) consumes one fresh occurrence; one per site cold.
        // The variable-slot 0x85574 kind1 site is prepared from the SYSTEM4 slot table below; anything else fails closed if reached.
        var sc0000 = Sys4ScriptParser.Parse(vfs.ResolveNumeric(Sc0000Resource).ReadAllBytes());
        {
            var scTargets = sc0000.Instructions.Where(i => i.Opcode == 0x1f8 && i.Arguments.All(x => x.Type == 0)).ToArray();
            Require(scTargets.Length == 18 && scTargets.All(i => i.Arguments.Skip(1).Select(x => x.RawValue).SequenceEqual(new uint[] { 1024, 576, 2 }) && i.Argument(0).RawValue is 1 or 2), "SC0000 authors 18 literal kind2 1024x576 target1/2 re-creations");
            foreach (var c in scTargets) Target(device, raster, sprite, creator, (int)c.Argument(0).RawValue, 2, keys.Next(), ScenarioTargetKeys);
            // Background helper 0x85574: 0x1F8(ptr0,1024,576,1) where 0x12C@0x85548 points ptr0 at table12424[FD435*3+2]; SYSTEM4 0x1CF8.. and SC0000 0x83B58..
            // author the same eight literal rows, column2 = slots51..58. One fresh kind1 occurrence per authored slot (re-creation beyond that fails closed).
            var sys4Rows = system4.Instructions.Where(i => i.Opcode == 0x55 && i.ArgumentCount == 2 && i.Argument(0).Type == 3 && i.Argument(0).RawValue >= 12424 && i.Argument(0).RawValue < 12448 && i.Argument(1).Type == 0)
                .ToDictionary(i => (int)i.Argument(0).RawValue - 12424, i => unchecked((int)i.Argument(1).RawValue));
            var helperSite = sc0000.Instructions.Single(i => i.ByteOffset == 0x85574);
            Require(sys4Rows.Count == 24 && helperSite.Opcode == 0x1f8 && helperSite.Argument(0).Type == 12 && helperSite.Arguments.Skip(1).Select(x => x.RawValue).SequenceEqual(new uint[] { 1024, 576, 1 }), "SYSTEM4 authors 8 background-slot rows; SC0000 helper0x85574 creates a kind1 1024x576 target at the table slot");
            foreach (var slot in Enumerable.Range(0, 8).Select(row => sys4Rows[row * 3 + 2])) Target(device, raster, sprite, creator, slot, 1, keys.Next(), ScenarioTargetKeys);
            // 0x223@0x85650 (004862B0) finds the helper slot kind1 != reference slot36 kind2 and re-creates it via 0047D980(slot,1024,576,2): one kind2 occurrence per helper slot.
            if(queueHost.ShaderLevelB614<2)
                foreach (var slot in Enumerable.Range(0, 8).Select(row => sys4Rows[row * 3 + 2]))
                { var targetKey = keys.Next(); Target(device, raster, sprite, creator, slot, 2, targetKey, ScenarioTargetKeys); }
            // Shader2 scratch kind1 matches the authored helper surfaces; no native re-creation then occurs.
            if(queueHost.ShaderLevelB614>=2)
                foreach(var slot in new[]{1,2})
                    if(!creator.HasOccurrenceRecipe(slot,1024,576,1))Target(device,raster,sprite,creator,slot,1,keys.Next(),ScenarioTargetKeys);
            targets.SelectCurrent(-1);
        }
        // GAMESTART Start path after the 0x24 fade: authored local408=-1 then image17839 slot42 (0x1F9@0x6864).
        var gsNotice = gameStart.Instructions.Single(i => i.ByteOffset == 0x6864); var gsNoticeKey = gameStart.Instructions.Last(i => i.ByteOffset < gsNotice.ByteOffset);
        Require(gsNotice.Opcode == 0x1f9 && gsNotice.Argument(0).RawValue == 17839 && gsNotice.Argument(1).RawValue == 42 && gsNotice.Argument(2).Type == 9 && gsNotice.Argument(2).RawValue == 0x408
            && gsNoticeKey.Opcode == 0x51 && gsNoticeKey.Arguments.Select(a => a.RawValue).SequenceEqual(new uint[] { 0x408, 0, 1 }), "GAMESTART authors local408=-1 before image17839");
        StartupImages.Add(new ImageFact(17839, 42u, PackedKey, images.Prepare(17839, PackedKey, false, keys.Next())));
        // SC0000 picture routine: 0x1F9 global[FD41B],global[FD437],local0 at 0x84074/0x853F0 with authored local0=0-1. Cold preparation of every authored literal
        // FD41B image (opaque scenario imagery: hashes/dimensions only, never viewed).
        foreach (var site in new[] { 0x84074, 0x853F0 })
        {
            var s = sc0000.Instructions.Single(i => i.ByteOffset == site); var k = sc0000.Instructions.Last(i => i.ByteOffset < site);
            Require(s.Opcode == 0x1f9 && s.Argument(0).Type == 3 && s.Argument(0).RawValue == 0xFD41B && s.Argument(1).Type == 3 && s.Argument(1).RawValue == 0xFD437 && k.Opcode == 0x51
                && k.Arguments.Select(a => a.RawValue).SequenceEqual(new uint[] { 0, 0, 1 }), "SC0000 authors picture image global FD41B, slot FD437, key local0=-1");
        }
        ScenarioImageIds.AddRange(sc0000.Instructions.Where(i => i.Opcode == 0x55 && i.ArgumentCount == 2 && i.Argument(0).Type == 3 && i.Argument(0).RawValue == 0xFD41B && i.Argument(1).Type == 0)
            .Select(i => unchecked((int)i.Argument(1).RawValue)).Distinct().OrderBy(x => x));
        var watch = System.Diagnostics.Stopwatch.StartNew();
        if(images.Deferred963!=null)images.Deferred963.Planning=true; // from here on; the session ends it after its last picture plan
        foreach (var id in ScenarioImageIds)
        {
            // The isolated Gallery profile must not decode catalog CGs merely
            // because the shared first-battle cold profile lists them. Their
            // real metadata-backed black leases are prepared by its guard;
            // the default prologue profile remains unchanged.
            if(o.ExcludedPixelSource693?.Invoke(id)==true){QuarantinedScenarioImagesSkipped693++;continue;}
            ScenarioImages.Add(images.Prepare(id, PackedKey, false, keys.Next()));
        }
        ScenarioImageMilliseconds = watch.Elapsed.TotalMilliseconds;
    }
}

}
