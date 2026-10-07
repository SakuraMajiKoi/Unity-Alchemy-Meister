using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeDeviceSceneTests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool result,string name){checks++;if(!result)throw new InvalidOperationException("Native device scene: "+name);}
        foreach(var hresult in new[]{int.MinValue,-1,0,1,int.MaxValue})
        {
            var state=new Sys4NativeDeviceSceneState(0,0,73);var beginCalls=0;var endCalls=0;
            Check(state.Begin(()=>{beginCalls++;return hresult;})==(hresult>=0),"signed HRESULT begin success");
            Check(beginCalls==1&&state.Active458==(hresult>=0?1:0)&&state.Nesting45C==0&&state.Ended460==73,
                "begin updates only native active word");
            if(hresult<0)
            {
                Check(!state.End(()=>{endCalls++;return 0;})&&endCalls==0&&state.Ended460==73,
                    "failed begin has no end or ended write");
                var manager=new Sys4NativeGraphicsWaitState();manager.ObserveClock(123);manager.SetDelay(20);
                manager.RequestForceCompletion();manager.SetFlags(2);
                Check(!manager.BeginManager(state.Active458!=0)&&manager.ForceB578==1&&manager.DelayB584==0,
                    "failed device begin cannot reset manager force");
            }
            else
            {
                Check(state.Begin(()=>throw new Exception("Nested physical begin"))&&state.Nesting45C==1,
                    "first nested begin avoids D3D");
                Check(state.Begin(()=>throw new Exception("Nested physical begin"))&&state.Nesting45C==2,
                    "second nested begin avoids D3D");
                Check(state.End(()=>throw new Exception("Nested physical end"))&&state.Nesting45C==1&&state.Active458==1,
                    "nested end retains physical scene");
                Check(state.End(()=>throw new Exception("Nested physical end"))&&state.Nesting45C==0&&state.Ended460==73,
                    "last nested end does not publish ended");
                Check(state.End(()=>{endCalls++;Check(state.Active458==0,"active cleared before D3D end");return -1;})&&
                    endCalls==1&&state.Ended460==1,"negative physical end HRESULT is ignored natively");
                Check(!state.End(()=>throw new Exception("Duplicate physical end")),"unpaired end returns false");
            }
        }
        var wrapped=new Sys4NativeDeviceSceneState(7,int.MaxValue,9);
        Check(wrapped.Begin(()=>throw new Exception("Nonzero active physical begin"))&&wrapped.Nesting45C==int.MinValue,
            "native nesting increment wraps and nonzero active is sufficient");
        var wrappedEndCalls=0;
        Check(wrapped.End(()=>{wrappedEndCalls++;return 0;})&&wrappedEndCalls==1&&wrapped.Nesting45C==int.MinValue&&
            wrapped.Active458==0&&wrapped.Ended460==1,"negative nesting follows signed native outer-end branch");
        var orphan=new Sys4NativeDeviceSceneState(0,1,4);
        Check(orphan.End(()=>throw new Exception("Orphan physical end"))&&orphan.Nesting45C==0&&orphan.Ended460==4,
            "positive nesting branch precedes active query");
        var retry=new Sys4NativeDeviceSceneState(0,0,8);var attempts=0;
        Check(!retry.Begin(()=>{attempts++;return -1;})&&retry.Begin(()=>{attempts++;return 0;})&&attempts==2,
            "failed begin may retry without losing nesting");
        File.WriteAllText(Path.Combine(output,"native-device-scene-tests.json"),JsonSerializer.Serialize(
            new{status="PASS",checks,scope="Native retained scene/nesting/HRESULT state; not production device/journal integration"},
            new JsonSerializerOptions{WriteIndented=true}));
    }
}
