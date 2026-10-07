using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeFrameRenderGateTests
{
    internal static void Run(string output)
    {
        var checks=0;void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Native frame gate: "+label);}
        var records=new Sys4RenderState();var manager=new Sys4NativeGraphicsWaitState();var gate=new Sys4NativeFrameRenderGate(manager,records);
        // Independent branch-form transcription of native signed/bit predicates.
        foreach(var device in new[]{-1,0,1,2})foreach(var copy in new[]{-1,0,1})foreach(var view in new[]{-1,0,1})
        foreach(var flags in new uint[]{0,0x400,0x2000,0x2400,0x1000000,0x1000400,0x1002000,uint.MaxValue})
        foreach(var host in new[]{-1,0,1})foreach(var interlock in new[]{false,true})foreach(var picture in new[]{false,true})
        {
            manager.ObserveClock(123);
            var prepared=gate.Prepare(456,device,copy,view,flags,host,interlock,picture,out var draw);
            var expectedPrepared=false;var expectedDraw=false;
            if(device==1)
                if(copy==0)
                    if(view!=0||(flags&0x2400)!=0)
                    {
                        expectedPrepared=true;
                        if((flags&0x1000000)==0)
                            if(!interlock)
                                if(host==0||(flags&0x400)!=0)expectedDraw=picture;
                    }
            Check(prepared==expectedPrepared&&draw==expectedDraw&&manager.ClockB56C==(expectedPrepared?456u:123u),"native full-frame gating truth table and retained clock");
            if(prepared)Check(gate.PreviousClockB570==123,"previous manager clock retained only on permitted capture");
        }
        manager.MarkCommandCreated();
        Check(gate.Prepare(789,1,0,1,0,0,false,false,out var dirty)&&dirty,"dirty manager triggers frame without new movie picture");
        manager.BeginManager(true);manager.EndManager();
        records.CreateTexture(50,1,1,0);records.Draw(77,50,0,0,1,1,0,0);
        var ambient=records.Layers[0];ambient.NativeFlags=0x10004;
        Check(gate.Prepare(790,1,0,1,0,0,false,false,out var drawAmbient)&&drawAmbient,"inactive suppressed ambient record still triggers native dirty query");
        ambient.NativeFlags=0x10000;
        Check(gate.Prepare(791,1,0,1,0,0,false,false,out var quiet)&&!quiet,"quiet inactive record does not invent rendering");
        File.WriteAllText(Path.Combine(output,"native-frame-render-gate-tests.json"),JsonSerializer.Serialize(new{status="PASS",checks,
            scope="Native00411A40 device/copy/view/host/interlock/dirty/new-picture predicate and retained clock; no production device/view/new-picture providers or gameplay acceptance"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
