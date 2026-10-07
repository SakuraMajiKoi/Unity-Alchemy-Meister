using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class EngageBoundaryTrace
{
    public static object Run(GameSession session, IReadOnlyVfs vfs, int? fieldScriptId, string output,bool compact=false)
    {
        var vm = session.Prologue!.Vm;
        var integrated = compact || vm.MovieRuntime != null;
        var initialTrace = session.Prologue.VmTrace;
        if(compact && (!vm.TryGetGlobalInteger(0x321D,out var graphicsFlags) || (graphicsFlags&1)==0))
            throw new InvalidOperationException("Compact battle preference was not restored through configuration ownership.");
        if(integrated && vm.TextState.ReadTextSkipEnabled)
            session.ApplyHostEvent(WorkspaceHostEventKind.ToggleSkipAllText);
        if(integrated && vm.TextState.AutoMessageEnabled)
            session.ApplyHostEvent(WorkspaceHostEventKind.ToggleAutoMessage);
        var readinessReview = integrated?null:new MovieReadinessPlacementReview(vm,vfs,initialTrace);
        var exchangeReview = integrated?null:new ExchangeCalculationTrace();
        var rangeReview=new NativeRangePresentationReview(vfs,output);
        var before = vm.CaptureGlobalDataSnapshot().Integers;
        var initialRng = vm.RandomState;
        var initialDraws = vm.RandomModuloCount;
        var sources = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        var owners = new Dictionary<Sys4Instruction, string>();
        if(integrated)
        {
            var scene = session.Prologue.FirstBattleTutorialScene;
            if(vfs.ResolveNumeric(0x2E1A).LogicalId != scene.LogicalId)
                throw new InvalidOperationException("SC4500 self resource differs from effective VFS.");
            foreach(var instruction in session.Prologue.FirstBattleTutorialSceneDocument.Instructions)
                owners[instruction] = scene.LogicalId;
        }
        var fieldSource = vfs.Resolve("FIELD.BIN");
        var fieldInstructions = Sys4ScriptParser.Parse(fieldSource.ReadAllBytes()).Instructions
            .ToDictionary(instruction => instruction.ByteOffset);
        sources[fieldSource.LogicalId] = new { resource = fieldScriptId, fieldSource.LogicalId, fieldSource.SourceKind,
            sha256 = Convert.ToHexString(SHA256.HashData(fieldSource.ReadAllBytes())) };
        var failedResolutions = new List<object>();
        var resolver = vm.ExternalScriptResolver!;
        var nativeResolver = vm.NativeContextResolver;
        if(integrated && nativeResolver!=null)vm.NativeContextResolver = context =>
        {
            var resolved = nativeResolver(context);
            foreach(var instruction in resolved.Script.Instructions)owners[instruction]=resolved.LogicalId;
            var source=vfs.ResolveNumeric(resolved.NumericId);
            sources[resolved.LogicalId]=new{resource=resolved.NumericId,source.LogicalId,source.SourceKind,
                sha256=Convert.ToHexString(SHA256.HashData(source.ReadAllBytes()))};
            return resolved;
        };
        var priorYieldPredicate = vm.YieldAfterExternalCallPredicate;
        if(integrated)vm.YieldAfterExternalCallPredicate = resource =>
            priorYieldPredicate?.Invoke(resource)==true ||
            System.Text.RegularExpressions.Regex.IsMatch(vfs.ResolveNumeric(resource).LogicalId,
                @"^SC[0-9]+\.BIN$",System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        Sys4ResolvedScript Resolve(int resource)
        {
            var source = vfs.ResolveNumeric(resource);
            if (!sources.ContainsKey(source.LogicalId))
            {
                sources[source.LogicalId] = new { resource, source.LogicalId, source.SourceKind,
                    sha256 = Convert.ToHexString(SHA256.HashData(source.ReadAllBytes())) };
            }
            Sys4ResolvedScript resolved;
            try { resolved = resolver(resource); }
            catch (Exception exception)
            {
                failedResolutions.Add(new { resource, source.LogicalId, exception = exception.GetType().Name, exception.Message });
                throw;
            }
            foreach (var instruction in resolved.Script.Instructions) owners[instruction] = resolved.LogicalId;
            return resolved;
        }
        if (fieldScriptId is int field) Resolve(field);
        Resolve(initialTrace.ActiveScriptId!.Value);
        if(integrated && vm.NativeContextResolver!=null)
            foreach(var context in new[]{29,30,31})vm.NativeContextResolver(context);
        vm.ExternalScriptResolver = Resolve;
        var stages = new List<object>();
        var random = new List<object>();
        var counts = new SortedDictionary<string, int>();
        var recent = new Queue<object>();
        var writers = new List<object>();
        var audioEvents = new List<object>();
        object? movieEntry = null;
        (int,int,int,int) previousAudio = (vm.AudioState.PlayCount,vm.AudioState.RestartCount,
            vm.AudioState.DelayedChannels.ScheduleCount,vm.AudioState.DelayedChannels.DispatchCount);
        void AudioObservation(Sys4VmInstructionEvent item,string boundary)
        {
            var audio = vm.AudioState;
            var current = (audio.PlayCount,audio.RestartCount,audio.DelayedChannels.ScheduleCount,audio.DelayedChannels.DispatchCount);
            if(current==previousAudio) return;
            previousAudio=current;
            audioEvents.Add(new{boundary,script=owners[item.Instruction],offset=$"0x{item.Instruction.ByteOffset:X}",
                virtualMs=vm.TimerState.VirtualTimeMilliseconds,audio.PlayCount,audio.RestartCount,
                audio.DelayedChannels.ScheduleCount,audio.DelayedChannels.DispatchCount,
                channels=Enumerable.Range(0,13).Where(channel=>audio.TryGetChannel(channel,out _)).Select(channel=>{
                    audio.TryGetChannel(channel,out var state);
                    return new{channel,state.SoundId,state.IsPlaying,state.LoopMode}; }).ToArray()});
        }
        // Observed pre-entry changes from the first trace; track exact writer
        // rather than assigning battle semantics from the final values.
        var watched = new uint[] { 0x306C, 0x3070, 0x428A, 0x4291, 0x4FDC4, 0x5331B,
            0x53C17, 0x545DD, 0x545DE, 0x545DF, 0x545F8, 0x545F9, 0x545FA, 0x60CE1, 0xFD42D };
        var lastValues = watched.ToDictionary(cell => cell, cell => before.GetValueOrDefault(cell));
        var priorOwner = "";
        uint rngBefore = 0;
        int drawsBefore = 0;
        var engageAccepted = false;
        object Operand(Sys4Argument argument)
        {
            var read = MovieEntryReview.Integer(vm, argument);
            return new { argument.Type, raw = $"0x{argument.RawValue:X}", value = read.Value, address = read.Address };
        }
        object GlobalsDiff() => before.Keys.Union(vm.CaptureGlobalDataSnapshot().Integers.Keys)
            .OrderBy(index => index).Select(index => {
                vm.TryGetGlobalInteger(index, out var value);
                return new { cell = $"0x{index:X}", before = before.GetValueOrDefault(index), after = value };
            }).Where(cell => cell.before != cell.after).ToArray();
        object Participants()
        {
            vm.TryGetGlobalInteger(0x538C2, out var actor);
            vm.TryGetGlobalInteger(0x538C3, out var target);
            object Unit(int unit) => new {
                unit,
                tables = new[] { (0x53C16u,1), (0x53BB2u,1), (0x53BE4u,1), (0x53C48u,3),
                    (0x54062u,14), (0x545DAu,3), (0x546A2u,11), (0x60CAEu,1), (0x60C4Au,1) }
                    .Select(table => new { baseCell = $"0x{table.Item1:X}", stride = table.Item2,
                        cells = Enumerable.Range(0, table.Item2).Select(column => {
                            var address = table.Item1 + unchecked((uint)(unit * table.Item2 + column));
                            vm.TryGetGlobalInteger(address, out var value);
                            return new { cell = $"0x{address:X}", value };
                        }).ToArray() }).ToArray()
            };
            return new { actor = Unit(actor), target = Unit(target) };
        }
        var initialParticipants = Participants();
        object Controls() => new[] { 0x428Au,0x428Bu,0x538C2u,0x538C3u,0xF29C8u,0xF29C9u,0x2A9B89u,0x3B2BACu }
            .Select(index => { vm.TryGetGlobalInteger(index,out var value); return new { cell=$"0x{index:X}", value }; }).ToArray();
        void OnBefore(Sys4VmInstructionEvent item)
        {
            var owner = owners.GetValueOrDefault(item.Instruction, "unmapped");
            // FIELD is a retained root context with no numeric ActiveScriptId.
            // Identify its instructions by complete operand/offset/opcode match
            // against the effective VFS document, never by a helper's last trace.
            if (owner == "unmapped" && fieldInstructions.TryGetValue(item.Instruction.ByteOffset, out var fieldInstruction) &&
                fieldInstruction.Opcode == item.Instruction.Opcode &&
                fieldInstruction.Arguments.Select(argument => (argument.Type, argument.RawValue))
                    .SequenceEqual(item.Instruction.Arguments.Select(argument => (argument.Type, argument.RawValue))))
            { owner = fieldSource.LogicalId; owners[item.Instruction] = owner; }
            if (owner == "unmapped")
            {
                File.WriteAllText(Path.Combine(output,"unmapped-instruction.json"),JsonSerializer.Serialize(new {
                    offset=$"0x{item.Instruction.ByteOffset:X}",opcode=$"0x{item.Instruction.Opcode:X}",
                    args=item.Instruction.Arguments.Select(a=>new{a.Type,raw=$"0x{a.RawValue:X}"}),
                    lastTrace=session.Prologue.VmTrace.ActiveScriptName,recent,stages
                },new JsonSerializerOptions{WriteIndented=true}));
                throw new InvalidOperationException($"Unproved instruction owner in Engage trace: 0x{item.Instruction.Opcode:X}@0x{item.Instruction.ByteOffset:X}.");
            }
            exchangeReview?.Before(vm,owner,item);
            rangeReview.Before(vm,owner,item);
            if (owner == "BTL.BIN" && item.Instruction.Opcode == 0x236)
                movieEntry = MovieEntryReview.Capture(vm, vfs, item.Instruction);
            AudioObservation(item,"before-instruction");
            var key = $"{owner}:0x{item.Instruction.Opcode:X}";
            counts[key] = counts.GetValueOrDefault(key) + 1;
            if (owner != priorOwner)
            {
                stages.Add(new { script = owner, offset = $"0x{item.Instruction.ByteOffset:X}",
                    executed = item.ExecutedInstructionCount, vm.RandomState, vm.RandomModuloCount,
                    controls = Controls(), participants = Participants(), changes = GlobalsDiff() });
                priorOwner = owner;
            }
            recent.Enqueue(new { script = owner, offset = $"0x{item.Instruction.ByteOffset:X}",
                opcode = $"0x{item.Instruction.Opcode:X}", operands = item.Instruction.Arguments.Select(Operand).ToArray() });
            if (recent.Count > 64) recent.Dequeue();
            rngBefore = vm.RandomState;
            drawsBefore = vm.RandomModuloCount;
        }
        void OnAfter(Sys4VmInstructionEvent item)
        {
            exchangeReview?.After(vm,owners.GetValueOrDefault(item.Instruction,"unmapped"),item);
            readinessReview?.Observe(owners.GetValueOrDefault(item.Instruction,"unmapped"),item);
            AudioObservation(item,"after-instruction");
            foreach (var cell in watched)
            {
                vm.TryGetGlobalInteger(cell, out var value);
                if (value == lastValues[cell]) continue;
                writers.Add(new { script = owners[item.Instruction], offset = $"0x{item.Instruction.ByteOffset:X}",
                    opcode = $"0x{item.Instruction.Opcode:X}", cell = $"0x{cell:X}", before = lastValues[cell], after = value });
                lastValues[cell] = value;
            }
            if (owners.GetValueOrDefault(item.Instruction) == "SELACT.BIN" && item.Instruction.Opcode == 0x55 &&
                item.Instruction.Arguments[0].Type == 9 && item.Instruction.Arguments[0].RawValue == 0x3F5 &&
                vm.TryGetLocalInteger(0x3F5, out var accepted) && accepted == 1)
                engageAccepted = true;
            if (vm.RandomModuloCount != drawsBefore)
                random.Add(new { script = owners.GetValueOrDefault(item.Instruction, "unmapped"),
                    offset = $"0x{item.Instruction.ByteOffset:X}", opcode = $"0x{item.Instruction.Opcode:X}",
                    rngBefore, rngAfter = vm.RandomState, vm.RandomModuloCount, vm.RandomPhase, vm.LastRandomValue });
        }
        vm.BeforeInstruction += OnBefore;
        vm.AfterInstruction += OnAfter;
        GameTickResult result = default;
        var ticks = 0;
        var rewardTicks = 0;
        var scenarioTicks = 0;
        var messageAcknowledgements = 0;
        var immediateTicks = 0;var maximumImmediateTicks = 0;var maximumImmediateOwner = "";
        try
        {
            // SELACT local rectangle row zero: x=0x198,y=0x1AC,w=0xD1,h=0x3A.
            // Use its interior, retain physical press for a complete 50ms callback.
            while (ticks < 10000)
            {
                var rewardOwnsInput = session.Prologue.VmTrace.ActiveScriptName == "REWARD.BIN";
                if (rewardOwnsInput) rewardTicks++;
                var scenarioOwnsInput = session.Prologue.VmTrace.ActiveScriptName == "SC4500.BIN";
                if(scenarioOwnsInput)scenarioTicks++;
                var acknowledge = scenarioOwnsInput && vm.TextState.MessageAcknowledgementPending &&
                    scenarioTicks % 80 == 0;
                if(acknowledge)messageAcknowledgements++;
                // REWARD's authored timer samples physical RMB then commits its
                // release in 0xCF4. No result writer or UI skip substitutes for it.
                var input = new Sys4InputSnapshot(true, ticks is >= 80 and < 150 || acknowledge,
                    rewardOwnsInput && rewardTicks is >= 80 and < 150, false, 500, 450,
                    triggeredActionMask: acknowledge ? 1u<<4 : 0);
                result = session.Tick(input);
                if(result.Trace.StopReason==Sys4VmStopReason.StepLimit)
                {
                    immediateTicks++;
                    if(immediateTicks>maximumImmediateTicks)
                    {maximumImmediateTicks=immediateTicks;maximumImmediateOwner=result.Trace.ActiveScriptName;}
                }
                else immediateTicks=0;
                ticks++;
                if (result.Status == GameTickStatus.Terminal ||
                    result.Trace.StopLabel.StartsWith("external-call-yield:", StringComparison.Ordinal)) break;
                if (ticks > 150 && result.Trace.ActiveScriptName == "FIELD.BIN" &&
                    result.Trace.StopReason == Sys4VmStopReason.Waiting &&
                    (!integrated || result.Trace.StopOpcode is 0xC8 or 0xCD) &&
                    counts.Keys.Any(key=>key.StartsWith("BTL.BIN:"))) break;
            }
        }
        finally
        {
            vm.BeforeInstruction -= OnBefore;
            vm.AfterInstruction -= OnAfter;
            vm.ExternalScriptResolver = resolver;
            vm.NativeContextResolver = nativeResolver;
            vm.YieldAfterExternalCallPredicate = priorYieldPredicate;
        }
        if (ticks == 10000)
        {
            File.WriteAllText(Path.Combine(output,"engage-stall.json"),JsonSerializer.Serialize(new {
                ticks, result.Trace, virtualMs=vm.TimerState.VirtualTimeMilliseconds,
                engageAccepted, participants=Participants(), stages, counts, recent,
                writers, random, audioEvents
            },new JsonSerializerOptions{WriteIndented=true}));
            throw new InvalidOperationException($"Engage trace did not reach a bounded outcome: {result.Trace.ActiveScriptName}/{result.Trace.StopReason}/{result.Trace.StopLabel}.");
        }
        if (!engageAccepted)
            throw new InvalidOperationException($"Authored Engage acceptance was not reached: {result.Trace.ActiveScriptName}/{result.Trace.StopReason}.");
        if(integrated)
        {
            if(result.Status!=GameTickStatus.Advanced || result.Trace.ActiveScriptName!="FIELD.BIN" ||
                result.Trace.StopOpcode!=0xC8 || result.Trace.StopByteOffset!=0x5284 ||
                result.Trace.ExternalScriptDepth!=0 || vm.ActiveNativeContextId!=null ||
                messageAcknowledgements==0 || !counts.Keys.Any(key=>key.StartsWith("SC4500.BIN:")))
                throw new InvalidOperationException("Compact battle did not acknowledge tutorial and restore FIELD input ownership.");
            var globals=vm.CaptureGlobalDataSnapshot().Integers;
            var save=Path.Combine(WorkspaceSaveService.SaveDirectory,$"COMPACTBATTLE-{Guid.NewGuid():N}.KPS");
            try
            {
                WorkspaceSaveService.Save(session,vfs,save);
                var restored=new GameSession(vfs){InstructionLimitPerFrame=500,InteractiveMessageWaits=true};
                WorkspaceSaveService.Load(restored,vfs,save);
                var copy=restored.Prologue!;
                if(copy.VmTrace.ActiveScriptName!=result.Trace.ActiveScriptName ||
                    copy.VmTrace.StopByteOffset!=result.Trace.StopByteOffset ||
                    copy.Vm.RandomState!=vm.RandomState || copy.Vm.RandomModuloCount!=vm.RandomModuloCount ||
                    !globals.OrderBy(p=>p.Key).SequenceEqual(copy.Vm.CaptureGlobalDataSnapshot().Integers.OrderBy(p=>p.Key)))
                    throw new InvalidOperationException("Post-battle replay diverged in fresh unconfigured session.");
                File.WriteAllText(Path.Combine(output,"compact-save.txt"),$"PASS: disposable savev4 post-battle replay; movie observations={session.MovieJournal.Count}; fresh unconfigured session; initial CONFIG ownership restored; all integer cells/RNG/owner/wait.\n");
            }
            finally{if(File.Exists(save))File.Delete(save);}
        }
        if(!integrated)MovieDurationTimelineReview.Run(vm,vfs,output);
        readinessReview?.Finish(output);
        exchangeReview?.Finish(vm,vfs,output);
        var callbackBank = Enumerable.Range(0,32).Select(index => {
            vm.TryGetGlobalInteger(0x3D41A0u+(uint)index,out var resource);
            return new { cell=$"0x{0x3D41A0u+(uint)index:X}", resource };
        }).ToArray();
        var final = new {
            initialRng, initialDraws, initialParticipants, logicalTicks = ticks, engageAccepted,
            messageAcknowledgements,
            maximumImmediateTicks,maximumImmediateOwner,
            enteredBTL = counts.Keys.Any(key => key.StartsWith("BTL.BIN:")), failedResolutions,
            stop = new { result.Trace.ActiveScriptName, opcode=$"0x{result.Trace.StopOpcode:X}",
                offset=$"0x{result.Trace.StopByteOffset:X}", reason=result.Trace.StopReason.ToString(), result.Trace.StopLabel,
                status=result.Status.ToString(), hostReason=result.Reason },
            vm.RandomState, vm.RandomModuloCount, vm.RandomPhase, vm.LastRandomValue,
            participants = Participants(), changes = GlobalsDiff(), callbackBank,
            sources = sources.OrderBy(pair=>pair.Key).Select(pair=>pair.Value), stages, writers, random, audioEvents, movieEntry, counts, recent,
            delayedChannels=vm.AudioState.DelayedChannels.CaptureSlots(),vm.AudioState.DelayedChannels.HasPendingWork
        };
        File.WriteAllText(Path.Combine(output,"engage-boundary.json"),JsonSerializer.Serialize(final,new JsonSerializerOptions{WriteIndented=true}));
        rangeReview.Write(output,integrated&&!compact);
        return final;
    }
}
