using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
internal static class DevelopmentInput647Tests
{
    private sealed class Window:ISys4NativeDeviceInputHost
    {
        internal uint held,edges,raw;internal int drains;
        public uint ReadHeldActionMask()=>held;
        public uint ReadFlaggedActionMask(){var x=held|edges;edges=0;return x;}
        public uint ReadConsumingActionMask(){var x=edges;edges=0;return x;}
        public uint ReadRawMouseHeldMask()=>raw;
        public void ConsumeEdges(){drains++;edges=0;}
        public void SuppressNextMouseEvent(){}
    }
    internal static void Run(string root,string output)
    {
        var checks=0;void Check(bool b,string why){checks++;if(!b)throw new Exception("DevelopmentInput647: "+why);}
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);
        var original=Sys4ScriptParser.Parse(vfs.ResolveNumeric(17735).ReadAllBytes());
        var script=new Sys4Script(original.Header,new[]{new Sys4Instruction(60,2,"end",Array.Empty<Sys4Argument>())},64);
        var vm=new Sys4Vm();vm.StartRootScript(script,"FIELD.BIN");
        void Setup(){vm.SetLocalInteger(0,5);vm.SetLocalInteger(1,3);vm.SetLocalInteger(2,7);vm.SetLocalInteger(3,11);vm.SetLocalInteger(0x2EE4,15);vm.SetLocalInteger(0x2F57,0);
            for(uint i=13;i<=14;i++){vm.SetLocalInteger(4+i,20+(int)(i-13)*200);vm.SetLocalInteger(0x7D4+i,10);uint r=0xFA4+4*i;vm.SetLocalInteger(r,100);vm.SetLocalInteger(r+1,150);vm.SetLocalInteger(r+2,40);vm.SetLocalInteger(r+3,80);}}
        Setup();var device=new Sys4NativeDeviceInput(false,false);var input=new Sys4CanonicalDevelopmentInput(device);var window=new Window();input.AttachLive(window,vm,script);
        Sys4InputSnapshot P(int x,int y,bool down=false,bool swap=false)=>new(true,down&&!swap,down&&swap,swap,x,y);
        input.Observe(P(116,39));window.held=0x14;Check(input.ReadHeldActionMask()==0x14,"left outside inclusive inset boundary permits actions");
        input.Observe(P(117,39,true));window.raw=3;window.edges=0x14;
        Check(input.ReadHeldActionMask()==4,"Save inclusive inset boundary masks confirm preserves direction");
        Check(input.ReadFlaggedActionMask()==4&&window.edges==0,"flagged mask drains once");window.edges=0x14;
        Check(input.ReadConsumingActionMask()==4&&window.edges==0,"consuming mask drains once");Check(input.ReadRawMouseHeldMask()==0,"denied raw buttons unavailable");
        var hidden=input.Observe(P(800,300,true));Check(!hidden.PhysicalLeftButtonDown&&hidden.CursorX==Sys4InputState.UnavailableCoordinate,"drag remains denied and pointer hidden");
        window.held=0;window.edges=0x10;window.raw=0;input.Observe(P(800,300));Check(window.edges==0&&window.drains==1,"release edges consumed before rearm");
        window.held=0x10;Check(input.ReadHeldActionMask()==0x10,"new gesture outside denied entries admitted");
        window.held=0;input.Observe(P(317,39,true,true));window.raw=1;window.held=0x10;Check(input.ReadHeldActionMask()==0,"swapped physical right denied for Load");
        window.held=0;window.raw=0;input.Observe(P(800,300));vm.SetLocalInteger(0x2F57,14);window.held=0x12;Check(input.ReadHeldActionMask()==2,"keyboard Load confirm blocked while navigation preserved");
        vm.SetLocalInteger(0x2F57,10);Check(input.ReadHeldActionMask()==2,"focus movement cannot unlock held confirm");
        window.held=0;input.Observe(P(800,300));window.held=0x10;Check(input.ReadHeldActionMask()==0x10,"released keyboard confirm rearms");
        var child=new Sys4Script(original.Header,new[]{new Sys4Instruction(60,2,"end",Array.Empty<Sys4Argument>())},64);vm.StartRootScript(child,"FELLOW.BIN");
        input.Observe(P(117,39,true));Check(input.ReadHeldActionMask()==0x10,"child local bank never read as FIELD");
        Check(input.TryBindMouse(4,0,out _)&&device.MouseBinding(0)==4,"configuration remains same original device");
        // Native FIELD leaves bounds0..3 unwritten; previous synthetic setup
        // populated all four and therefore hid the actual live-click failure.
        var sparseVm=new Sys4Vm();sparseVm.StartRootScript(script,"FIELD.BIN");
        sparseVm.SetLocalInteger(0x2EE4,15);sparseVm.SetLocalInteger(0x2F57,10);
        for(uint i=13;i<=14;i++)
        {sparseVm.SetLocalInteger(4+i,20+(int)(i-13)*200);sparseVm.SetLocalInteger(0x7D4+i,10);uint r=0xFA4+4*i;sparseVm.SetLocalInteger(r,100);sparseVm.SetLocalInteger(r+1,150);sparseVm.SetLocalInteger(r+2,40);sparseVm.SetLocalInteger(r+3,80);}
        var sparseWindow=new Window();var sparse=new Sys4CanonicalDevelopmentInput(new Sys4NativeDeviceInput(false,false));
        sparse.EnableFieldGuard(sparseVm,script);
        Check(sparse.Observe(P(542,29,true)).PhysicalLeftButtonDown,"pre-handoff diagnostic uses same guard on actual FIELD geometry");
        sparse.AttachLive(sparseWindow,sparseVm,script);
        var foreignRefused=false;try{sparse.EnableFieldGuard(vm,script);}catch(InvalidOperationException){foreignRefused=true;}Check(foreignRefused,"guard owner cannot change at handoff");
        Check(Enumerable.Range(0,4).All(i=>!sparseVm.TryGetLocalInteger((uint)i,out _)),"authentic inset cells remain unwritten");
        var allowed=sparse.Observe(P(542,29,true));Check(allowed.PhysicalLeftButtonDown,"Party click with native unwritten-zero insets remains available");
        sparseWindow.held=0x10;Check(sparse.ReadHeldActionMask()==0x10,"Party held poll with sparse insets remains available");
        var denied=sparse.Observe(P(120,50,true));Check(!denied.PhysicalLeftButtonDown&&sparse.ReadHeldActionMask()==0,"Save click remains blocked with native zero insets");
        sparseWindow.held=0;sparse.Observe(P(800,300));
        denied=sparse.Observe(P(320,50,true));Check(!denied.PhysicalLeftButtonDown,"Load click remains blocked with native zero insets");
        var incompleteVm=new Sys4Vm();incompleteVm.StartRootScript(script,"FIELD.BIN");incompleteVm.SetLocalInteger(0x2EE4,15);
        var incomplete=new Sys4CanonicalDevelopmentInput(new Sys4NativeDeviceInput(false,false));incomplete.EnableFieldGuard(incompleteVm,script);
        var incompleteRefused=false;try{incomplete.Observe(P(542,29,true));}catch(InvalidOperationException){incompleteRefused=true;}Check(incompleteRefused,"missing non-inset geometry still fails closed");
        File.WriteAllText(Path.Combine(output,"development-input647.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Synthetic exact-script/inset/gesture/poll forwarding; no Unity window/input acceptance"}));
        Console.WriteLine("PASS "+checks+" development input guard checks");
    }
}
