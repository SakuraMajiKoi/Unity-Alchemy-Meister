using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CanonicalGameSession555Tests
{
    private sealed class Vfs : IReadOnlyVfs
    {
        internal int Reads;
        public VfsEntry ResolveNumeric(int id){Reads++;throw new InvalidOperationException("Unexpected legacy resource resolution");}
        public VfsEntry Resolve(string id){Reads++;throw new InvalidOperationException("Unexpected legacy resource resolution");}
        public bool TryResolve(string id,out VfsEntry entry){Reads++;entry=null!;return false;}
        public byte[] ReadAllBytes(string id){Reads++;throw new InvalidOperationException("Unexpected legacy resource read");}
    }
    private sealed class Owner : ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs{get;} public Sys4Vm Vm{get;}
        internal int Applied,Steps,Frames,Retirements;internal bool Released,FailRetirement;
        internal Owner(IReadOnlyVfs vfs,Sys4Vm vm){Vfs=vfs;Vm=vm;}
        public void ApplyInput(Sys4InputSnapshot input){if(Released)throw new ObjectDisposedException("owner");Applied++;Vm.InputState.ApplyHostSnapshot(input);}
        public Sys4VmTrace StepFrame(int budget){if(Released)throw new ObjectDisposedException("owner");Steps++;return Vm.StepFrame(budget);}
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame(){if(Released)throw new ObjectDisposedException("owner");Frames++;return null;}
        public void Dispose(){if(!Released){Released=true;Retirements++;}if(FailRetirement)throw new InvalidOperationException("supplied retirement failure");}
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool c,string name){checks++;if(!c)throw new InvalidOperationException("CanonicalGameSession555: "+name);}
        void Reject(Action a,string name){var yes=false;try{a();}catch(InvalidOperationException){yes=true;}Check(yes,name);}
        Sys4Vm NewVm(){var bytes=new byte[Sys4Header.Size];System.Text.Encoding.ASCII.GetBytes("SYS4433").CopyTo(bytes,0);System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(0x20,4),0x1c);
            var script=new Sys4Script(Sys4Header.Parse(bytes),new[]{new Sys4Instruction(60,0x55,"numeric move",new[]{new Sys4Argument(3,7),new Sys4Argument(0,42)}),new Sys4Instruction(80,2,"end",Array.Empty<Sys4Argument>())},84);
            var vm=new Sys4Vm();vm.StartRootScript(script,"SYSTEM4.BIN");vm.TimerState.AdvanceHostTime(1234);vm.SetGlobalInteger(77,123);return vm;}
        var vfs=new Vfs();var vm=NewVm();var random=vm.RandomState;var game=new GameSession(vfs,999){InstructionLimitPerFrame=1};var owner=new Owner(vfs,vm);
        game.AttachCanonicalOwner(owner);
        Check(game.HasCanonicalSession&&game.Screen==GameScreen.Canonical&&ReferenceEquals(game.ActiveVm,vm),"adopts exact canonical VM instance");
        Check(game.Prologue==null&&vfs.Reads==0,"no legacy bootstrap/scene resolution or fake prologue carrier");
        Check(vm.TryGetGlobalInteger(77,out var retained)&&retained==123&&vm.RandomState==random&&vm.TimerState.VirtualTimeMilliseconds==1234,"adoption does not seed/transplant/advance state");
        var input=new Sys4InputSnapshot(true,false,false,false,11,13);var first=game.Tick(input);
        Check(first.Status==GameTickStatus.Advanced&&owner.Applied==1&&owner.Steps==1,"existing Tick forwards one input and one canonical pass");
        Check(vm.TryGetGlobalInteger(7,out var value)&&value==42,"canonical VM actually executes via GameSession");
        Check(game.RecordedInputs.Count==1&&game.NativeInputOrdinal==1,"existing input journal and production ordinal reused");
        Check(vm.TimerState.VirtualTimeMilliseconds==1234&&vm.RandomState==random,"no legacy clock tick or RNG injection");
        Reject(()=>game.PresentCanonicalFrame(),"execution budget cannot publish a partial canonical frame");
        Check(owner.Frames==0&&owner.Steps==1,"partial publication did not reach frame owner");
        Reject(game.ValidateNativeSavePolicy,"unversioned canonical save rejected before file output");
        Reject(()=>game.StartNewGame(),"legacy new-game transplant blocked");Reject(()=>game.StartConfiguration(),"legacy configuration entry blocked");Reject(()=>game.StartEushullyRoom(),"legacy collection entry blocked before VFS");
        Reject(()=>game.AttachMovieRuntime(null!),"legacy movie replacement blocked");Reject(()=>game.ApplyHostEvent(WorkspaceHostEventKind.ToggleAutoMessage),"legacy host event does not mutate canonical state");
        var rejected=new Owner(vfs,NewVm());Reject(()=>game.AttachCanonicalOwner(rejected),"second owner rejected");Check(rejected.Retirements==0,"rejected ownership stays with caller");
        var second=game.Tick(default);Check(second.Status==GameTickStatus.Terminal&&second.Trace.StopReason==Sys4VmStopReason.Completed,"canonical root completion does not invoke legacy scheduler");
        Check(vfs.Reads==0&&owner.Applied==1&&owner.Steps==2,"no hidden legacy read/continuation/input dispatch");
        game.PresentCanonicalFrame();Check(owner.Frames==1&&owner.Steps==2,"complete publication after continuation without another VM pass");
        game.ReturnToTitle();Check(!game.HasCanonicalSession&&game.ActiveVm==null&&owner.Retirements==1&&game.Screen==GameScreen.Title,"return retires canonical lease once");
        game.EndCanonicalSession();Check(owner.Retirements==1,"repeated end does not retire twice");
        Reject(()=>game.PresentCanonicalFrame(),"cannot publish a detached canonical frame");
        Reject(()=>game.AttachCanonicalOwner(new Owner(vfs,NewVm())),"used input epoch cannot silently adopt a fresh canonical graph");
        var otherVfs=new Vfs();var foreign=new Owner(otherVfs,NewVm());var fresh=new GameSession(vfs,1);Reject(()=>fresh.AttachCanonicalOwner(foreign),"foreign VFS rejected");Check(foreign.Retirements==0,"foreign owner lifetime untouched");
        var limited=new GameSession(vfs,1){InstructionLimitPerFrame=1,FrameLimit=1};var limitedOwner=new Owner(vfs,NewVm());limited.AttachCanonicalOwner(limitedOwner);limited.Tick(default);var budget=limited.Tick(default);
        Check(budget.Status==GameTickStatus.FrameLimitReached&&limitedOwner.Steps==1&&limited.RecordedInputs.Count==1,"host budget returns established status without consuming another input/pass");limited.EndCanonicalSession();
        var broken=new GameSession(vfs,1);var brokenOwner=new Owner(vfs,NewVm()){FailRetirement=true};broken.AttachCanonicalOwner(brokenOwner);Reject(broken.EndCanonicalSession,"retirement failure propagated");Check(broken.HasCanonicalSession,"failed retirement is not falsely detached/accepted");
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="GameSession adopts a numeric canonical VM by identity and reuses Tick/input recording/frame delegate; no bootstrap/global/time/RNG transplant, legacy entry, hidden scheduler or unsafe save. Supplied owner tests retirement failure/budgets/VFS. No real GPU/audio/input/frontend or canonical owner-graph integration proof; focused Unity client still required."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} canonical GameSession adoption checks");
    }
}
