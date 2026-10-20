using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class GameplayEquipment622Tests
{
    private sealed class Owner : ICanonicalGameSessionOwner
    {
        public IReadOnlyVfs Vfs {get;} public Sys4Vm Vm {get;}
        internal Owner(IReadOnlyVfs vfs,Sys4Vm vm){Vfs=vfs;Vm=vm;}
        public void ApplyInput(Sys4InputSnapshot input)=>throw new InvalidOperationException("No equipment fixture input");
        public Sys4VmTrace StepFrame(int budget)=>Vm.StepFrame(budget);
        public Sys4CanonicalFrameHost.GatedResult? PresentFrame()=>throw new InvalidOperationException("No equipment fixture rendering");
        public void Dispose() { }
    }
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);var checks=0;
        void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException("GameplayEquipment622: "+name);}
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
        var stockBytes=vfs.ReadAllBytes("ADDSTOCK.BIN");var fellowBytes=vfs.ReadAllBytes("FELLOW.BIN");var assignmentsBytes=vfs.ReadAllBytes("SETEQUIP.BIN");
        Check(Hash(stockBytes)=="9ea33af436c6238a07fc4cd5505bf5e05c71eb2629c09d6ad798c5f19816fa56","effective stock source");
        Check(Hash(fellowBytes)=="e8ef8a64f4f3d8d1c71dfd3ff8ee0ccd7ccfe6a4a9b3e2a90dc84ea0dd2d3000","effective menu source");
        Check(Hash(assignmentsBytes)=="8d66738b3a86fa7c22864d833f65d3ff6a037119bb1df8a89ea6d94b4e06f51f","effective assignment source");
        foreach(var source in new[]{("ENG_Patched/patch/ADDSTOCK.BIN",stockBytes),("ENG_Patched/patch/FELLOW.BIN",fellowBytes),("ALF_ORIGINAL/DATA1/SETEQUIP.BIN",assignmentsBytes)})Check(Hash(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files",source.Item1)))==Hash(source.Item2),"effective/Readable identity");
        var stock=Sys4ScriptParser.Parse(stockBytes);var fellow=Sys4ScriptParser.Parse(fellowBytes);var assignments=Sys4ScriptParser.Parse(assignmentsBytes);
        var rows=new List<object>();
        foreach(var roster in new[]{1,99})foreach(var slot in new[]{0,1,2})foreach(var oldId in new[]{0,625})foreach(var available in new[]{1,2})
        {
            var vm=new Sys4Vm();
            for(uint i=0;i<2000;i++){vm.SetGlobalInteger(0x2DD428+i,0);vm.SetGlobalInteger(0x7F9EF+i,0);vm.SetGlobalInteger(0x318D48+i,0);}
            for(uint row=1;row<100;row++){vm.SetGlobalInteger(0x63BC1+row,row==roster?11:0);for(uint col=0;col<3;col++)vm.SetGlobalInteger(0x63905+row*3+col,row==roster&&col==slot?oldId:0);}
            vm.SetGlobalInteger(0x7EA4F+624,available);vm.SetGlobalInteger(0x7EA4F+625,998);
            vm.SetGlobalInteger(0x318D48+625,oldId==0?0:1);vm.SetGlobalInteger(0x2D2843,roster);vm.SetGlobalInteger(0x2D2846,oldId);vm.SetGlobalInteger(0x2D2847,1);
            vm.SetGlobalInteger(0x137131,73);vm.SetGlobalInteger(0x7EA39,947);vm.SetGlobalInteger(0x7F21F+624,0);vm.SetGlobalInteger(0x50D+9000+624,0);
            var returnedOld=0;
            vm.ExternalScriptResolver=id=>
            {
                if(id!=17481)throw new InvalidOperationException("Modal/UI branch is outside this fixture; no replacement child allowed");
                returnedOld++;return new Sys4ResolvedScript(id,"ADDSTOCK.BIN",stock);
            };
            var game=new GameSession(vfs,1);game.AttachCanonicalOwner(new Owner(vfs,vm));var random=vm.RandomState;
            void Execute(Sys4Script source,string name,Action? afterStart=null)
            {
                vm.StartRootScript(source,name);afterStart?.Invoke();var trace=game.StepFrame(1000);var passes=1;
                while(trace.StopReason==Sys4VmStopReason.StepLimit&&passes<1000){trace=game.StepFrame(1000);passes++;}
                Check(trace.StopReason==Sys4VmStopReason.Completed,"bounded numeric phase completes: "+name+":"+trace.StopLabel);
            }
            Execute(assignments,"SETEQUIP.BIN");
            Check(game.TryReadCanonicalItemAssignmentCount(625,out var initialCount)&&initialCount==(oldId==0?0:1),"initial assignment count comes from authoritative rebuild");
            // Exact source instructions, isolated at the proven numeric commit.
            // The stop replaces the following presentation branch, not a game
            // instruction within this region. This is not a whole-menu proof.
            var begin=oldId==0?0x44A8:0x43F8;const int end=0x4590;
            var body=fellow.Instructions.Where(i=>i.ByteOffset>=begin&&i.ByteOffset<end).ToList();
            Check(body.All(i=>i.Opcode is 0x61 or 0x12C or 0x50 or 0x51 or 0x55 or 3 or 5 or 0x5C or 0xA0),"region includes only numeric control and the actual stock-return call");
            body.Add(new Sys4Instruction(end,2,"owned isolated numeric end",Array.Empty<Sys4Argument>()));
            var commit=new Sys4Script(fellow.Header,body,end+4);
            Execute(commit,"isolated-FELLOW-commit",()=>{vm.SetLocalInteger(0x1C5A,624);vm.SetLocalInteger(0x2066,slot);});
            Check(returnedOld==(oldId==0?0:1),"actual parent calls whole ADDSTOCK only for old item");
            if(oldId!=0)Check(vm.TryGetGlobalInteger(0x137131,out var response)&&response==0,"nonoverflow return response survives actual nested call");
            Check(game.TryReadCanonicalItemQuantity(624,out var newStock)&&newStock==available-1,"selected available stock consumed once");
            Check(game.TryReadCanonicalItemQuantity(625,out var oldStock)&&oldStock==998+(oldId==0?0:1),"previous item returned without overflow");
            var hasNewAssigned=game.TryReadCanonicalItemAssignmentCount(624,out var newAssigned);var hasOldAssigned=game.TryReadCanonicalItemAssignmentCount(625,out var oldAssigned);
            Check(hasNewAssigned&&newAssigned==1&&hasOldAssigned&&oldAssigned==0,"assignment ownership transferred once");
            Check(newStock+newAssigned==available&&oldStock+oldAssigned==998+(oldId==0?0:1),"per-item free-plus-assigned conservation");
            Check(vm.TryGetGlobalInteger(0x63905u+(uint)(roster*3+slot),out var selected)&&selected==624,"persistent roster slot uses selected ID");
            for(var col=0;col<3;col++)if(col!=slot)Check(vm.TryGetGlobalInteger(0x63905u+(uint)(roster*3+col),out var untouched)&&untouched==0,"other equipment slots unchanged");
            Execute(assignments,"SETEQUIP.BIN");
            var hasRebuiltNew=game.TryReadCanonicalItemAssignmentCount(624,out var rebuiltNew);var hasRebuiltOld=game.TryReadCanonicalItemAssignmentCount(625,out var rebuiltOld);
            Check(hasRebuiltNew&&rebuiltNew==newAssigned&&hasRebuiltOld&&rebuiltOld==oldAssigned,"authoritative rebuild agrees with incremental menu commit");
            Check(vm.TryGetGlobalInteger(0x7EA39,out var balance)&&balance==947&&vm.CurrentDataStoreCount==0&&vm.RandomState==random&&vm.RandomModuloCount==0,"no conversion/discovery/current-data/RNG effects on nonoverflow branch");
            Check(vm.TryGetGlobalInteger(0x7F21F+624,out var acquisition)&&acquisition==0&&vm.TryGetGlobalInteger(0x50D+9000+624,out var flag)&&flag==0,"equipment transfer does not imitate a new item grant");
            var saveRefused=false;try{game.ValidateNativeSavePolicy();}catch(InvalidOperationException){saveRefused=true;}Check(saveRefused,"canonical saving remains disabled");
            rows.Add(new{roster,slot,oldId,available,newStock,oldStock,newAssigned,oldAssigned,rebuiltNew,rebuiltOld});game.EndCanonicalSession();
        }
        File.WriteAllText(Path.Combine(output,"gameplay-equipment622.json"),JsonSerializer.Serialize(new{status="PASS",checks,stockSha256=Hash(stockBytes),fellowSha256=Hash(fellowBytes),assignmentSha256=Hash(assignmentsBytes),rows,
            scope="Same canonical VM numeric composition: entire ADDSTOCK nonoverflow path, exact FELLOW commit fragment with explicit locals/owned stop, entire SETEQUIP rebuild. Synthetic prevalidated state, no UI/eligibility/refund overflow/cancel/derived revision/startup/native/Unity/atomic transaction or save acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS {checks} equipment ownership composition checks");
    }
}
