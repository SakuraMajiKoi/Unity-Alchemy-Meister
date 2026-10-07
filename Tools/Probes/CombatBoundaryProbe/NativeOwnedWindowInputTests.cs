using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;

internal static class NativeOwnedWindowInputTests
{
    private sealed class WindowApi : ISys4OwnedWindowApi
    {
        internal bool Owned=true,Focused=true,Swapped;
        internal IntPtr Current=new(1234);
        internal int Replacements,Forwards,Closes,KeyReads;
        internal Func<IntPtr,IntPtr>? Replace;
        internal readonly Dictionary<int,short> Keys=new();
        public bool IsCurrentProcessWindow(IntPtr window)=>Owned;
        public bool IsFocused(IntPtr window)=>Focused;
        public bool SwapMouseButtons=>Swapped;
        public short KeyState(int key){KeyReads++;return Keys.GetValueOrDefault(key);}
        public IntPtr Procedure(IntPtr window)=>Current;
        public IntPtr SetProcedure(IntPtr window,IntPtr procedure){Replacements++;if(Replace!=null)return Replace(procedure);var previous=Current;Current=procedure;return previous;}
        public IntPtr CallProcedure(IntPtr procedure,IntPtr window,uint message,IntPtr word,IntPtr longWord){Forwards++;return new IntPtr(77);}
        public void PostClose(IntPtr window)=>Closes++;
    }
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("Owned window input: "+name);}
        foreach(var release in new[]{false,true})foreach(var swap in new[]{false,true})
        {
            var api=new WindowApi{Swapped=swap};var device=new Sys4NativeDeviceInput(release,false);
            device.BindVirtualKey(0x5A,4);device.BindMouse(1,3);
            var pointer=new IntPtr(100+(release?2:0)+(swap?1:0));
            using(var capture=new Sys4NativeWindowInput(pointer,api,device))
            {
                Check(api.Replacements==1&&api.Current!=new IntPtr(1234),"install only supplied owned window");
                capture.CaptureMessage(0x100,new IntPtr(0x5A),IntPtr.Zero);
                capture.CaptureMessage(0x100,new IntPtr(0x5A),new IntPtr(1L<<30));
                Check(capture.ReadConsumingActionMask()==16&&capture.ReadConsumingActionMask()==0,"WM key-down once; autorepeat ignored");
                capture.CaptureMessage(0x101,new IntPtr(0x5A),IntPtr.Zero);
                Check(capture.ReadConsumingActionMask()==0,"WM key-up does not create keyboard edge");
                capture.CaptureMessage(0x201,IntPtr.Zero,IntPtr.Zero);capture.CaptureMessage(0x202,IntPtr.Zero,IntPtr.Zero);
                Check(capture.ReadConsumingActionMask()==16,"configured mouse phase queues left event once");
                capture.CaptureMessage(0x204,IntPtr.Zero,IntPtr.Zero);capture.CaptureMessage(0x205,IntPtr.Zero,IntPtr.Zero);
                Check(capture.ReadConsumingActionMask()==128,"WM right identity uses logical binding without second swap");
                api.Keys[0x5A]=0x100;api.Keys[1]=unchecked((short)0x8000);api.Keys[2]=1;
                Check(capture.ReadHeldActionMask()==(swap?144u:16u),"FF00 includes0100 and excludes low transient bit; physical mouse applies one swap");
                Check(capture.ReadRawMouseHeldMask()==(swap?2u:1u),"raw held mask excludes keyboard and action mapping");
                capture.CaptureMessage(0x100,new IntPtr(0x26),IntPtr.Zero);
                capture.CaptureMessage(release?0x205u:0x204u,IntPtr.Zero,IntPtr.Zero);
                Check(capture.ReadFlaggedActionMask()==144u&&device.QueuedKeyboardEdges==1,
                    "flagged live levels consume mouse edge but preserve keyboard queue");
                Check(capture.ReadConsumingActionMask()==1,"later full edge poll consumes preserved keyboard queue");
                api.Focused=false;var reads=api.KeyReads;
                Check(capture.ReadHeldActionMask()==0&&capture.ReadRawMouseHeldMask()==0&&api.KeyReads==reads,
                    "unfocused game window never samples another application's keyboard/mouse");
                api.Focused=true;device.KeyboardMouseEnabled=false;reads=api.KeyReads;
                Check(capture.ReadHeldActionMask()==0&&capture.ReadRawMouseHeldMask()==0&&api.KeyReads==reads,
                    "disabled keyboard/mouse performs no physical key reads");
                device.KeyboardMouseEnabled=true;capture.SuppressNextMouseEvent();
                capture.CaptureMessage(release?0x201u:0x202u,IntPtr.Zero,IntPtr.Zero);
                Check(device.SuppressNextMouseEvent,"wrong selected mouse phase retains suppression");
                capture.CaptureMessage(release?0x202u:0x201u,IntPtr.Zero,IntPtr.Zero);
                Check(!device.SuppressNextMouseEvent&&capture.ReadConsumingActionMask()==0,"one selected event suppressed");
                capture.CaptureMessage(0x100,new IntPtr(0x1B),IntPtr.Zero);
                Check(api.Closes==1&&capture.ReadConsumingActionMask()==0,"Escape posts close only to supplied owned window");
                try{using var duplicate=new Sys4NativeWindowInput(pointer,api,device);throw new Exception("duplicate accepted");}
                catch(InvalidOperationException){checks++;}
            }
            Check(api.Replacements==2&&api.Current==new IntPtr(1234),"dispose restores exact previous window procedure");
        }
        foreach(var pointer in new[]{IntPtr.Zero,new IntPtr(200)})
        {
            var api=new WindowApi{Owned=false};
            try{using var foreign=new Sys4NativeWindowInput(pointer,api,new Sys4NativeDeviceInput(false,false));throw new Exception("foreign window accepted");}
            catch(InvalidOperationException){checks++;}
            Check(api.Replacements==0,"foreign or zero window rejected before installation");
        }
        {
            var api=new WindowApi();var capture=new Sys4NativeWindowInput(new IntPtr(300),api,new Sys4NativeDeviceInput(false,false));
            var installed=api.Current;api.Current=new IntPtr(5678);
            try{capture.Dispose();throw new Exception("later owner clobbered");}catch(InvalidOperationException){checks++;}
            Check(api.Current==new IntPtr(5678)&&api.Replacements==1,"later hook owner retained without unsafe callback release");
            api.Current=installed;capture.Dispose();Check(api.Current==new IntPtr(1234),"restoration possible when our procedure owns head again");
            try{capture.ReadHeldActionMask();throw new Exception("disposed read accepted");}catch(ObjectDisposedException){checks++;}
        }
        foreach(var rollbackFails in new[]{false,true})
        {
            var pointer=new IntPtr(400+(rollbackFails?1:0));var api=new WindowApi();
            var displaced=new IntPtr(6789);IntPtr installed=IntPtr.Zero;
            api.Replace=target=>
            {
                if(api.Replacements==1){installed=target;api.Current=target;return displaced;}
                if(rollbackFails)throw new InvalidOperationException("fake rollback failure");
                var old=api.Current;api.Current=target;return old;
            };
            try{using var failed=new Sys4NativeWindowInput(pointer,api,new Sys4NativeDeviceInput(false,false));throw new Exception("changed procedure accepted");}
            catch(InvalidOperationException){checks++;}
            Check(api.Current==(rollbackFails?installed:displaced),"installation race restores actual displaced owner or retains reachable callback");
            if(rollbackFails)
            {
                try{using var duplicate=new Sys4NativeWindowInput(pointer,api,new Sys4NativeDeviceInput(false,false));throw new Exception("failed callback root lost");}
                catch(InvalidOperationException){checks++;}
                // Invoke only the retained fake-window delegate. Destruction is
                // forwarded to the actual displaced owner, then releases rooting.
                var callback=System.Runtime.InteropServices.Marshal.GetDelegateForFunctionPointer<Sys4OwnedWindowProcedure>(installed);
                Check(callback(pointer,0x82,IntPtr.Zero,IntPtr.Zero)==new IntPtr(77)&&api.Forwards==1,"failed rollback callback survives until owned window destruction");
            }
            api.Replace=null;api.Current=displaced;
            using(var recovered=new Sys4NativeWindowInput(pointer,api,new Sys4NativeDeviceInput(false,false))){}
            Check(api.Current==displaced,"ownership reusable after safe rollback or destruction");
        }
        File.WriteAllText(Path.Combine(output,"native-owned-window-input-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,productionActivated=false,physicalWindowHookExecuted=false,
            scope="fake game-owned Win32 procedure installation/restoration, WM phase/autorepeat, nativeFF00 held sampling, swap, focus isolation and one-event suppression",
            remaining="physical manual focus/hardware evidence, wheel and host-control routing, atomic GameSession/save activation"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
