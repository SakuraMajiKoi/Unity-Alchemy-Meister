using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class StartupSurfaceTests
{
    public static void Run(LegacyGameVfs vfs, string output)
    {
        var bytes = vfs.ReadAllBytes("SYSTEM4.BIN");
        var vm = new Sys4Vm();
        vm.SetGlobalInteger(0, 123);
        var rng = vm.RandomState;
        AuthoredStartupSurface.Initialize(vm, bytes);
        var state = vm.RenderState;
        if(state.TiledSurfaceEdgeLength!=128)throw new InvalidOperationException("Authored248 startup division differs.");
        if (!state.TryGetTexture(3, out var canvas) || canvas.Width != 1024 || canvas.Height != 576 ||
            canvas.Kind != 0 || canvas.SolidArgb != 0xFFFFFFFF || !canvas.PersistentAcrossScenarioHandoff ||
            vm.RandomState != rng || !vm.TryGetGlobalInteger(0, out var sentinel) || sentinel != 123)
            throw new InvalidOperationException("Authored shared-canvas initialization differs.");
        state.PrepareScenarioSceneHandoff();
        if (!state.TryGetTexture(3, out var retained) || retained != canvas)
            throw new InvalidOperationException("Scenario handoff retired shared startup canvas.");
        if (!state.RestoreScenarioFieldContext() || !state.TryGetTexture(3, out retained) || retained != canvas)
            throw new InvalidOperationException("FIELD restore lost shared startup canvas.");
        state.CreateTexture(90, 4, 3, 0);
        state.RecordOpaqueFullTextureFill(90,0,0,4,3,255,0x123456);
        state.TryGetTexture(90,out var painted);
        if (painted.SolidArgb != 0xFF123456) throw new InvalidOperationException("Uniform RGB fill differs.");
        state.RecordOpaqueFullTextureFill(90,0,0,4,3,256,0xABCDEF);
        state.TryGetTexture(90,out painted);
        if (painted.SolidArgb != 0xFFABCDEF) throw new InvalidOperationException("Native alpha upper clamp differs.");
        state.RecordOpaqueFullTextureFill(90,0,0,4,3,254,0);
        state.RecordOpaqueFullTextureFill(90,1,0,3,3,255,0);
        state.TryGetTexture(90,out painted);
        if (painted.SolidArgb != 0xFFABCDEF) throw new InvalidOperationException("Partial/translucent fill collapsed to uniform storage.");
        state.CreateTexture(90,4,3,0);
        state.TryGetTexture(90,out var recreated);
        if (recreated.SolidArgb != null) throw new InvalidOperationException("Replacement inherited retired pixels.");
        var changed = (byte[])bytes.Clone();
        changed[0x85C] ^= 1;
        try { AuthoredStartupSurface.Initialize(new Sys4Vm(), changed); throw new InvalidOperationException("Edited opcode accepted."); }
        catch (InvalidDataException) { }
        File.WriteAllText(Path.Combine(output,"startup-surface-contracts.json"), JsonSerializer.Serialize(new {
            result="PASS", source="SYSTEM4.BIN", sourceSha256=Convert.ToHexString(SHA256.HashData(bytes)),
            createOffset="0x85C", fillOffset="0x880", divisionOffset="0x814",state.TiledSurfaceEdgeLength, canvas.Width,canvas.Height,
            argb=$"0x{canvas.SolidArgb:X8}", sourceEditRejected=true, contextRetention=true, replacementRetiresFill=true
        },new JsonSerializerOptions { WriteIndented=true }));
    }
}
