using System.Text.Json;
using Kamidori.Scripting;
internal static class NativeLoadMouse886Tests
{
    internal static void Run(string output)
    {
        int checks=0;void Check(bool b,string why){checks++;if(!b)throw new InvalidDataException("MouseLoad886: "+why);}
        foreach(bool deferred in new[]{false,true})
        {
            var original=new Sys4MouseRegionState();original.TryRegister(new Sys4MouseRegion(0,0,10,10,-1,-1,-1),"OPAQUE_FIXTURE.BIN",out _);
            original.SetControl(1);original.BeginTracking(10000,0,0);
            if(deferred){original.Reset();original.Reset();}
            var snapshot=original.CaptureNativeLoadCaller886();var candidate=new Sys4MouseRegionState();candidate.ApplyNativeLoadReset886(snapshot);
            Check(candidate.Count==0&&candidate.ActiveRegionIndex==-1&&candidate.NativeRememberedRegion==-1&&!candidate.NativeEnterPending,"native loader clears live table/hover fields");
            Check(candidate.TrackingTimeoutMilliseconds==0&&!candidate.TrackingPending&&candidate.NativeLoadResetCount886==1,"native loader zeroesF00timeout/74A0pending once");
            Check(candidate.TrackingInitialized==original.TrackingInitialized&&candidate.LifecycleLatch==original.LifecycleLatch&&candidate.DeferredReset==original.DeferredReset,"74A4/C6D4/C6D0are retained,not guessed/reset by093branch");
            Check(candidate.ControlValue==original.ControlValue&&snapshot.Matches(original),"independent candidate keeps observed canonical control;caller untouched");
            candidate.TryRegister(new Sys4MouseRegion(0,0,10,10,-1,-1,-1),"NEW_FIXTURE.BIN",out _);
            Check(!candidate.TrackingInitialized,"90registration explicitly resets74A4");
            candidate.BeginTracking(10000,10,10);
            Check(candidate.ActiveRegionIndex==0&&candidate.HitTestCount==1,"94first tracking includes rectangle endpoint");
            candidate.BeginTracking(10000,100,100);Check(candidate.HitTestCount==1&&candidate.ActiveRegionIndex==0,"subsequent94refresh does not resample cursor");
            bool refused=false;try{candidate.ApplyNativeLoadReset886(snapshot);}catch(InvalidOperationException){refused=true;}Check(refused&&candidate.Count==1,"repeat reset refuses without clearing live state");
            Check(snapshot.Matches(original),"candidate tracking cannot mutate original owner");
        }
        //Explicit asymmetric signed fixture coordinates;no native constant claim.
        var callerInput=new Sys4InputState();callerInput.ApplyHostSnapshot(new Sys4InputSnapshot(true,true,true,true,7,-9,0x10,0x10,1));
        var pointer=new Sys4NativeRestorePointer886(callerInput);var candidateInput=new Sys4InputState();candidateInput.AdoptObservedPointer886(pointer);
        Check(pointer.Matches(candidateInput)&&candidateInput.CursorX==7&&candidateInput.CursorY==-9,"observed logical pointer copied without fabricated origin");
        Check(!candidateInput.PhysicalLeftButtonDown&&!candidateInput.PhysicalRightButtonDown&&candidateInput.HeldActionMask==0&&candidateInput.TriggeredActionMask==0&&candidateInput.PendingWheelDelta==0,"Titleclick/held/wheel do not become VM confirmation");
        Check(pointer.Matches(callerInput)&&callerInput.PhysicalLeftButtonDown&&callerInput.TriggeredActionMask==0x10,"caller pointer and edges unchanged");
        File.WriteAllText(Path.Combine(output,"native-load-mouse886.json"),JsonSerializer.Serialize(new{status="PASS_NATIVE_RESET_POINTER_COMPONENT_ONLY",checks,
            scope="Native reset vs093lifecycle separation,retained74A4/latches,90/94tracking and pointer-only import. Logical snapshot coordinates,not actualWin32window/time transformation or Unity/gameplay/nativefull acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS886 load mouse reset/retained fields/tracking/pointer/no confirmation leak:{checks}checks");
    }
}
