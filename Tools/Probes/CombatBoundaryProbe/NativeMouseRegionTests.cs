using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeMouseRegionTests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Native mouse region: "+name);}
        var regions=new Sys4MouseRegionState();regions.Reset();
        regions.TryRegister(new(10,20,30,40,101,102,103),"OWNER.BIN",out _);
        regions.TryRegister(new(30,20,50,40,201,202,203),"OWNER.BIN",out _);
        regions.TryRegister(new(60,20,80,40,-1,-1,303),"OWNER.BIN",out _);
        foreach(var point in new[]{(10,20),(30,40),(20,30)})
        {
            regions.UpdateNativeLogicalHover(point.Item1,point.Item2);
            Check(regions.ActiveRegionIndex==0&&regions.ReadNativeClickTarget()==103,"inclusive rectangle and first overlapping region; click uses third target");
        }
        Check(regions.PollNativeHoverTarget()==101&&regions.PollNativeHoverTarget()==-1,"initial enter once, stable hover no callback");
        regions.UpdateNativeLogicalHover(40,30);
        Check(regions.PollNativeHoverTarget()==102&&regions.NativeEnterPending&&regions.NativeRememberedRegion==1,"old leave selected before new enter");
        regions.UpdateNativeLogicalHover(70,30);
        Check(regions.PollNativeHoverTarget()==201&&!regions.NativeEnterPending,"pending enter uses remembered region despite newer live hit");
        Check(regions.PollNativeHoverTarget()==202&&regions.NativeEnterPending,"next poll leaves remembered second region");
        Check(regions.PollNativeHoverTarget()==-1&&!regions.NativeEnterPending&&regions.NativeRememberedRegion==2,"missing enter target still completes phase");
        regions.UpdateNativeLogicalHover(90,30);
        Check(regions.PollNativeHoverTarget()==-1&&regions.NativeEnterPending,"missing leave target still schedules pending phase");
        Check(regions.PollNativeHoverTarget()==-1&&!regions.NativeEnterPending&&regions.ReadNativeClickTarget()==-1,"exit outside clears phase without invalid index");
        foreach(var point in new[]{(9,30),(31,41),(20,19),(20,41),(-100000,-100000)})
        {
            regions.UpdateNativeLogicalHover(point.Item1,point.Item2);
            Check(regions.ReadNativeClickTarget()==-1,"outside rectangle has no click target");
        }
        foreach(var key in new[]{0,4,31,32,36,63,int.MaxValue})
        {
            regions.UpdateFirstExactRectangle(10,20,30,40,key);
            regions.UpdateFirstExactRectangle(30,20,50,40,key);
            Check(regions.SelectNativeKeyTarget(1u<<key)==103,"nonnegative native shift count wraps; first matching region wins");
            Check(regions.SelectNativeKeyTarget(~(1u<<key))==-1,"unmatched bit selects no region");
        }
        regions.UpdateFirstExactRectangle(10,20,30,40,-2);
        Check(regions.SelectNativeKeyTarget(uint.MaxValue)==203,"negative binding disabled before wrapped shift");
        regions.UpdateFirstExactRectangle(30,20,50,40,-1);
        Check(regions.SelectNativeKeyTarget(uint.MaxValue)==-1,"all negative bindings disabled");
        regions.UpdateNativeLogicalHover(20,30);regions.PollNativeHoverTarget();
        regions.ClearNativeHoverSelection();
        Check(regions.ActiveRegionIndex==-1&&regions.NativeRememberedRegion==0&&!regions.NativeEnterPending,"selection clear preserves remembered hover");
        Check(regions.PollNativeHoverTarget()==102,"later hover leave still belongs to remembered region");
        regions.TryRegister(new(100,100,110,110,401,402,403),"OWNER.BIN",out _);
        Check(!regions.NativeEnterPending&&regions.ActiveRegionIndex==-1,"registration resets live hit and pending enter");
        regions.Reset();
        Check(regions.Count==0&&regions.ActiveRegionIndex==-1&&regions.NativeRememberedRegion==-1&&!regions.NativeEnterPending,
            "native reset clears region count, live/remembered hover and phase");
        Check(regions.PollNativeHoverTarget()==-1&&regions.ReadNativeClickTarget()==-1&&regions.SelectNativeKeyTarget(uint.MaxValue)==-1,
            "empty reset owner produces no callbacks");
        File.WriteAllText(Path.Combine(output,"native-mouse-region-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,
            scope="native00403D20/00403E20/00404CC0 selection, wrapped key masks, enter/leave/click identity and reset/registration ownership",
            remaining="recorded physical position/mapping, post-instruction and message-manager VM binding with caret ownership"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
