using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeJoystickInputTests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Native joystick input: "+name);}
        uint now=0;var reads=0;
        var position=new Sys4NativeJoystickInput.Position(150,150,0);
        Sys4NativeJoystickInput Make(int count,int[] bindings)=>new(count,bindings,100,200,100,200,
            ()=>now,old=>{reads++;return position;});
        var inactive=Make(0,new[]{0});now=100;
        Check(inactive.ReadHeldActionMask()==0&&inactive.ReadEdgeActionMask()==0&&reads==0,
            "zero native hardware button count suppresses axes and all host polling");
        now=20;var cached=Make(7,new[]{0});
        Check(cached.ReadHeldActionMask()==9&&cached.ReadEdgeActionMask()==9&&reads==0,
            "exact20ms retains native zero initialized snapshots, including directions");
        now=21;
        Check(cached.ReadHeldActionMask()==0&&reads==1&&cached.ReadEdgeActionMask()==0&&reads==2,
            "strict21ms refresh with independent held and edge snapshots");
        position=new(50,250,1);now=41;
        Check(cached.ReadHeldActionMask()==0&&cached.ReadEdgeActionMask()==0&&reads==2,
            "20ms since separate previous refresh is still cached");
        now=42;
        Check(cached.ReadHeldActionMask()==28&&cached.ReadEdgeActionMask()==28&&reads==4,
            "21ms refresh maps axes and button independently");
        Check(cached.ReadEdgeActionMask()==0&&reads==4,"same snapshot edge consumed once");
        position=new(250,50,1);now=63;
        Check(cached.ReadEdgeActionMask()==3&&cached.Latch==31,"direct opposite retains both axis direction latches");
        position=new(50,250,1);now=84;
        Check(cached.ReadEdgeActionMask()==0,"opposite to original without neutral does not rearm original");
        position=new(100,200,0);now=105;
        Check(cached.ReadEdgeActionMask()==0&&cached.Latch==0,"inclusive thresholds are neutral and clear axis/button latches");
        position=new(50,250,1);now=126;
        Check(cached.ReadEdgeActionMask()==28,"neutral rearms each direction and button");
        now=uint.MaxValue-10;position=new(150,150,0);cached.ReadHeldActionMask();
        var before=cached.HeldRefreshCount;now=9;
        cached.ReadHeldActionMask();Check(cached.HeldRefreshCount==before,"unsigned wrap equality20 remains cached");
        now=10;cached.ReadHeldActionMask();Check(cached.HeldRefreshCount==before+1,"unsigned wrap21 refreshes");
        foreach(var binding in new[]{-1,0,1,7,31,32,255})
        foreach(var buttons in new[]{0u,1u,2u,128u,0x80000000u,uint.MaxValue})
        {
            now=100;position=new(150,150,buttons);var bank=new[]{binding};var device=Make(7,bank);
            bank[0]=binding+1;
            var expected=(buttons&(1u<<(binding&31)))==0?0u:16u;
            Check(device.ReadHeldActionMask()==expected&&device.ReadEdgeActionMask()==expected,
                "native shift wrapping and owned binding copy");
        }
        foreach(var bound in new[]{0u,1u,65535u,0x7FFFFFFFu,0x80000000u,uint.MaxValue})
        foreach(var initial in new[]{0u,1u,32767u,0x7FFFFFFFu,0x80000000u,uint.MaxValue})
        {
            var sum=unchecked((int)unchecked(bound+initial));
            var expected=unchecked((uint)(sum/2));
            Check(Sys4NativeJoystickInput.CalibrationMidpoint(bound,initial)==expected,
                "signed wrapped calibration midpoint, truncation toward zero");
        }
        File.WriteAllText(Path.Combine(output,"native-joystick-input-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,platformPollingIntegrated=false,
            nativeEvidence="NativeInputQueues141/00465CC0,NativeWaitDevices118/00465DC0,NativeJoystickInitialization142/004658E0",
            scope="one native device slot, supplied initialization/binding state, independent caches, unsigned20ms threshold, axis/button latch, signed calibration",
            remaining="device init/platform calls, authored controller bindings, complete session ownership and recorded activation"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
