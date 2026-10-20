using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class InteractiveSession632Tests
{
    private sealed class Vfs:IReadOnlyVfs
    {
        public VfsEntry ResolveNumeric(int id)=>throw new InvalidOperationException("No fixture asset reads");
        public VfsEntry Resolve(string id)=>throw new InvalidOperationException("No fixture asset reads");
        public bool TryResolve(string id,out VfsEntry entry){entry=null!;return false;}
        public byte[] ReadAllBytes(string id)=>throw new InvalidOperationException("No fixture asset reads");
    }
    private sealed class Owner:ICanonicalGameSessionOwner
    {
        private readonly CanonicalStartup583Tests.Harness harness=new();
        public IReadOnlyVfs Vfs{get;}public Sys4Vm Vm=>harness.Vm;
        internal int Steps,Applied,Retired;
        internal Owner(IReadOnlyVfs vfs){Vfs=vfs;}
        public void ApplyInput(Sys4InputSnapshot input){Applied++;Vm.InputState.ApplyHostSnapshot(input);}
        public Sys4VmTrace StepFrame(int budget){Steps++;return harness.Trace("FIELD.BIN",0x5284);}
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame()=>null;
        public void Dispose(){Retired++;}
    }
    internal static void Run(string output)
    {
        Directory.CreateDirectory(output);int checks=0;
        void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("Interactive632: "+why);}
        void Reject(Action action,string why){bool refused=false;try{action();}catch(InvalidOperationException){refused=true;}Check(refused,why);}
        var vfs=new Vfs();var absent=new GameSession(vfs,1);Reject(absent.UseInteractiveCanonicalLifetime,"no owner cannot enable interactive lifetime");
        var bounded=new GameSession(vfs,1){FrameLimit=1};var first=new Owner(vfs);bounded.AttachCanonicalOwner(first);
        Check(!bounded.CanonicalInteractiveLifetime&&bounded.Tick(default).Status==GameTickStatus.Advanced,"automated profile remains bounded by default");
        Check(bounded.Tick(default).Status==GameTickStatus.FrameLimitReached&&first.Steps==1,"unchanged diagnostic cap stops before another owner pass");
        Reject(bounded.UseInteractiveCanonicalLifetime,"cannot hide exhausted diagnostic by switching lifetime");bounded.EndCanonicalSession();
        var live=new GameSession(vfs,1){FrameLimit=1};var owner=new Owner(vfs);live.AttachCanonicalOwner(owner);live.UseInteractiveCanonicalLifetime();
        for(int n=0;n<1000;n++)Check(live.Tick(Sys4InputSnapshot.AvailableIdle).Status==GameTickStatus.Advanced,"interactive owner continues beyond diagnostic cap");
        Check(owner.Steps==1000&&owner.Applied==1000&&live.NativeInputOrdinal==1000&&ReferenceEquals(live.ActiveVm,owner.Vm)&&live.Prologue==null,"same canonical owner/input epoch, no legacy graph or hidden replay");
        Reject(live.UseInteractiveCanonicalLifetime,"lifetime cannot be changed after execution starts");Reject(live.ValidateNativeSavePolicy,"interactive mode does not enable saving");
        live.EndCanonicalSession();Check(!live.CanonicalInteractiveLifetime&&owner.Retired==1,"ordinary retirement resets lifetime and retires once");
        var pointer=new Sys4CanonicalPointerBuffer();var empty=pointer.Capture();Check(!empty.IsAvailable&&empty.CursorX==Sys4InputState.UnavailableCoordinate,"no invented initial pointer");
        pointer.Observe(new(true,true,false,false,17,29,wheelDelta:120));
        pointer.Observe(new(true,false,true,true,31,43,wheelDelta:240));
        var captured=pointer.Capture();Check(captured.CursorX==31&&captured.CursorY==43&&!captured.PhysicalLeftButtonDown&&captured.PhysicalRightButtonDown&&captured.SwapMouseButtons&&captured.WheelDelta==360,"latest levels/pointer with wheel accumulated through budget chunks");
        Check(pointer.Capture().WheelDelta==0,"wheel consumed exactly once per eligible capture");
        pointer.Observe(new(true,false,false,false,31,43,wheelDelta:120));Reject(()=>pointer.Observe(new(true,false,false,false,0,0,1,0,240)),"legacy action injection rejected before state mutation");
        Check(pointer.Capture().WheelDelta==120,"refusal preserves prior pending wheel");
        pointer.Observe(new(false,false,false,false,Sys4InputState.UnavailableCoordinate,Sys4InputState.UnavailableCoordinate));Check(!pointer.Capture().IsAvailable,"unfocused/unavailable state preserved");
        var window=Path.Combine(output,"OwnedWindow");Directory.CreateDirectory(window);NativeOwnedWindowInputTests.Run(window);
        var flags=Path.Combine(output,"NativeFlags");Directory.CreateDirectory(flags);NativeFlaggedInputTests.Run(flags);
        var game=Path.Combine(output,"GameSession");Directory.CreateDirectory(game);CanonicalGameSession555Tests.Run(game);
        File.WriteAllText(Path.Combine(output,"interactive632.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Synthetic canonical lifetime/pointer buffering and established native owned-window/flag/session fixtures. No physical window hook, original images, checkpoint adoption, live gameplay or user/native/performance acceptance."}));
        Console.WriteLine($"PASS {checks} interactive lifetime/pointer checks plus owned input/session regressions");
    }
}
