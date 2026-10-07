using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class ForecastCancelTests
{
    public static object Run(GameSession session, IReadOnlyVfs vfs, string output)
    {
        var vm = session.Prologue!.Vm;
        var before = vm.CaptureGlobalDataSnapshot().Integers;
        var rng = vm.RandomState;
        var draws = vm.RandomModuloCount;
        var soundRequests = new List<uint>();
        vm.AfterInstruction += item => {
            if(item.Instruction.Opcode==0xB4 && item.Instruction.Arguments[0].Type==0)
                soundRequests.Add(item.Instruction.Arguments[0].RawValue);
        };
        var stages = new List<object>();
        object Snapshot(string name)
        {
            var trace = session.Prologue.VmTrace;
            var globals = vm.CaptureGlobalDataSnapshot().Integers;
            var changes = before.Keys.Union(globals.Keys).OrderBy(index => index)
                .Where(index => before.GetValueOrDefault(index) != globals.GetValueOrDefault(index))
                .Select(index => new { cell = $"0x{index:X}", before = before.GetValueOrDefault(index), after = globals.GetValueOrDefault(index) }).ToArray();
            var addedZeroCells = globals.Keys.Where(index=>!before.ContainsKey(index) && globals[index]==0)
                .OrderBy(index=>index).Select(index=>$"0x{index:X}").ToArray();
            var text = vm.RenderState.TextDrawCommands.Select(command => new {
                command.LayerId, command.X, command.Y, length = command.Text.Length,
                sha256 = Convert.ToHexString(SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(command.Text))),
                command.FontSize, command.FontFace }).ToArray();
            vm.TryGetLocalInteger(0x416, out var actionCount);
            var actions = Enumerable.Range(0,actionCount).Select(index => {
                vm.TryGetLocalInteger(0x40Du + (uint)index, out var id);
                vm.TryGetLocalInteger(0x41Cu + (uint)id, out var enabled);
                return new {index,id,enabled};
            }).ToArray();
            vm.TryGetLocalInteger(0x3F8,out var hover);
            return new { name, script = trace.ActiveScriptName, offset = $"0x{trace.StopByteOffset:X}",
                stop = trace.StopReason.ToString(), rng = vm.RandomState, draws = vm.RandomModuloCount,
                clock = vm.TimerState.VirtualTimeMilliseconds, callbacks = trace.TimerCallbackDispatchCount,
                layers = vm.RenderState.Layers.Select(layer => new { layer.LayerId, layer.TextureId,
                    layer.OffsetX, layer.OffsetY, layer.Width, layer.Height, layer.NativeField30,
                    argb = $"0x{layer.PresentationArgb:X8}" }).ToArray(), text, actions, hover, changes, addedZeroCells,
                soundRequests = soundRequests.Select(resource=>$"0x{resource:X}").ToArray() };
        }
        stages.Add(Snapshot("forecast"));
        // SELACT authors a 0x32 (50 ms) mouse callback and commits RMB on release.
        GameTickResult tick = default;
        for (var frame = 0; frame < 80; frame++)
        {
            tick = session.Tick(new Sys4InputSnapshot(true, false, false, false, 455,250));
            if (tick.Status == GameTickStatus.Terminal) throw new InvalidOperationException(tick.Reason);
        }
        stages.Add(Snapshot("hover-idle"));
        // Row one is action 21, disabled by the authored availability bank on
        // this checkpoint; row two is available ordinary action 0. Neither is Engage.
        foreach (var (y,name) in new[] {(312,"disabled-action-click"),(332,"ordinary-action-click")})
        {
            for(var frame=0;frame<70;frame++)
                tick=session.Tick(new Sys4InputSnapshot(true,true,false,false,650,y));
            for(var frame=0;frame<200;frame++)
            {
                tick=session.Tick(new Sys4InputSnapshot(true,false,false,false,650,y));
                if(tick.Status==GameTickStatus.Terminal) throw new InvalidOperationException(tick.Reason);
            }
            stages.Add(Snapshot(name));
            if(tick.Trace.ActiveScriptName!="SELACT.BIN" || tick.Trace.StopReason!=Sys4VmStopReason.Waiting)
                throw new InvalidOperationException("Action click left forecast.");
            var expectedRequest=y==312 ? 0x3446u : 0x3445u;
            if(soundRequests.Count==0 || soundRequests[^1]!=expectedRequest)
                throw new InvalidOperationException("Action click did not execute authored rejection/selection branch.");
        }
        // Authored row boxes: local 0x196/0x1FA, row x=0x276; y=0x12E/0x142.
        // Interior points avoid Engage's distinct x=0x198 region.
        foreach (var (x,y,name) in new[] { (650,312,"action-row-1-hover"), (650,332,"action-row-2-hover"), (455,250,"map-hover") })
        {
            for (var frame=0;frame<80;frame++)
            {
                tick=session.Tick(new Sys4InputSnapshot(true,false,false,false,x,y));
                if(tick.Status==GameTickStatus.Terminal) throw new InvalidOperationException(tick.Reason);
            }
            stages.Add(Snapshot(name));
        }
        for (var frame = 0; frame < 70; frame++)
        {
            tick = session.Tick(new Sys4InputSnapshot(true, false, true, false, 455,250));
            if (tick.Status == GameTickStatus.Terminal) throw new InvalidOperationException(tick.Reason);
        }
        stages.Add(Snapshot("right-held"));
        var releaseTicks = 0;
        for (; releaseTicks < 2000; releaseTicks++)
        {
            tick = session.Tick(new Sys4InputSnapshot(true, false, false, false, 455,250));
            if (tick.Status == GameTickStatus.Terminal) break;
            if (tick.Trace.ActiveScriptName == "FIELD.BIN" && tick.Trace.StopReason == Sys4VmStopReason.Waiting) break;
        }
        stages.Add(Snapshot("right-released"));
        File.WriteAllText(Path.Combine(output,"cancel-stages.json"), JsonSerializer.Serialize(stages, new JsonSerializerOptions { WriteIndented=true }));
        if (tick.Trace.ActiveScriptName != "FIELD.BIN" || tick.Trace.StopReason != Sys4VmStopReason.Waiting)
            throw new InvalidOperationException($"Cancel frontier {tick.Trace.ActiveScriptName}:0x{tick.Trace.StopOpcode:X}:0x{tick.Trace.StopByteOffset:X}:{tick.Trace.StopReason}");
        if (vm.RandomState != rng || vm.RandomModuloCount != draws) throw new InvalidOperationException("Cancel consumed RNG.");
        var after=vm.CaptureGlobalDataSnapshot().Integers;
        if (stages.Count != 9 || before.Keys.Union(after.Keys).Any(index=>before.GetValueOrDefault(index)!=after.GetValueOrDefault(index)))
            throw new InvalidOperationException("Hover/cancel changed integer globals.");
        var final = vm.CaptureGlobalDataSnapshot().Integers.OrderBy(pair => pair.Key).ToArray();
        var defaultsEntry=vfs.Resolve("INITCONFIG.BIN");
        var defaultsVm=new Sys4Vm();
        var defaultsTrace=defaultsVm.Run(Sys4ScriptParser.Parse(defaultsEntry.ReadAllBytes()));
        defaultsVm.TryGetGlobalString(0x27A,out var authoredGameFont);
        vm.TryGetGlobalString(0x27A,out var currentGameFont);
        File.WriteAllText(Path.Combine(output,"config-font-defaults.json"),JsonSerializer.Serialize(new {
            source=defaultsEntry.Provenance, sourceSha256=Convert.ToHexString(SHA256.HashData(defaultsEntry.ReadAllBytes())),
            defaultsStop=defaultsTrace.StopReason.ToString(),authoredGameFont,currentGameFont,
            appliedToGameplay=!string.IsNullOrWhiteSpace(currentGameFont) },new JsonSerializerOptions{WriteIndented=true}));
        var path = Path.Combine(WorkspaceSaveService.SaveDirectory,$"CANCELPROBE-{Guid.NewGuid():N}.KPS");
        try
        {
            WorkspaceSaveService.Save(session,vfs,path);
            var restored = new GameSession(vfs) { InstructionLimitPerFrame=500, InteractiveMessageWaits=true };
            WorkspaceSaveService.Load(restored,vfs,path);
            if (!final.SequenceEqual(restored.Prologue!.Vm.CaptureGlobalDataSnapshot().Integers.OrderBy(pair=>pair.Key)))
                throw new InvalidOperationException("Cancel save roundtrip differs.");
        }
        finally { if (File.Exists(path)) File.Delete(path); }
        return new { cancel="PASS", save="PASS", releaseTicks, rng, draws, stages };
    }
}
