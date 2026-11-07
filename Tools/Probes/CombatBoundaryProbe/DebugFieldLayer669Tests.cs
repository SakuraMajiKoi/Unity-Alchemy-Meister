using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 669B generated debug field layer (Tools/DebugField/debugfield.py output; Doc/DebugFieldGenerator.md milestone 1), headless:
// the layer mounts exactly as the player mounts it, the real native 0x143 queue runs every $n$AUTORUN (1..3 shipped, 4 generated),
// then base MPINIT/STINIT and the generated $4$ scripts run in FIELD's order (base, then 3D42C0/3D42E0[ns]) for the generated floor.
// The grid must equal the template's authored grid; objects, conditions and the debug entry descriptor are checked.
internal static class DebugFieldLayer669Tests
{
    internal static void Run(string root,string output,string layer)
    {
        var checks=0;var facts=new Dictionary<string,object?>();
        void Check(bool value,string name){checks++;if(!value)throw new InvalidOperationException("DebugFieldLayer669: "+name);}
        string data=Path.Combine(root,"Ported Game/Original Game"),mods=Path.Combine(root,"Ported Game/Mods"),remaster=Path.Combine(root,"Ported Game/Remaster");
        var layers=Sys4CanonicalDebugFieldEntry.GeneratedLayers(layer,out var mount);
        var vfs=LegacyGameVfs.WithBuiltInAppends(data,mods,remaster,layers);
        var entry=Sys4CanonicalDebugFieldEntry.ConfigureGenerated(layer);
        Check(vfs.MountedAppendNamespaces.SequenceEqual(new[]{1,2,3,4})&&mount.Namespace==4,"mounted namespaces 1..4");
        var header=Sys4Header.Parse(vfs.ReadAllBytes("BTL.BIN"));
        static Sys4Argument L(int value)=>new(0,unchecked((uint)value));
        static Sys4Argument G(uint value)=>new(3,value);
        int IdOf(string name){for(var id=0;id<30000;id++){try{if(vfs.GetNumericLogicalId(id).Equals(name,StringComparison.OrdinalIgnoreCase))return id;}catch(FileNotFoundException){break;}}throw new FileNotFoundException(name);}
        Sys4Script Root(params (int op,Sys4Argument[] args)[] code)
        {
            var list=new List<Sys4Instruction>();var at=60;
            foreach(var (op,args) in code){list.Add(new Sys4Instruction(at,(uint)op,"synthetic",args));at+=4+8*args.Length;}
            list.Add(new Sys4Instruction(at,2,"end",Array.Empty<Sys4Argument>()));return new Sys4Script(header,list,at+4);
        }
        var cache=new Dictionary<int,Sys4ResolvedScript>();
        Sys4ResolvedScript Resolve(int id){if(!cache.TryGetValue(id,out var r))cache[id]=r=Sys4CanonicalScriptClosure.ReadInput(id,vfs);return r;}
        Sys4Vm Make(Sys4Script script)
        {
            var vm=new Sys4Vm();vm.StartRootScript(script,"INIT2.BIN");
            var (_,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("unexpected sleep"));
            vm.TimerState.AttachNativeClock(clock.Bind(()=>0));
            vm.AttachNativeInputHost(clock.BindInput(()=>0,new Sys4NativeDeviceInput(false,false)));
            vm.ExternalScriptResolver=Resolve;vm.NativeMountedAppendNamespaces=()=>vfs.MountedAppendNamespaces;return vm;
        }
        Sys4VmTrace RunToEnd(Sys4Vm vm){Sys4VmTrace t;var n=0;do{t=vm.StepFrame(200000);n++;}while(t.StopReason==Sys4VmStopReason.StepLimit&&n<400);return t;}
        int Global(Sys4Vm vm,uint g)=>vm.TryGetGlobalInteger(g,out var v)?v:int.MinValue;
        int mpinit=IdOf("MPINIT.BIN"),stinit=IdOf("STINIT.BIN"),hainit=IdOf("HAINIT.BIN");
        // Autoruns through native 0x143, then FIELD's order for one stage: base MPINIT, base STINIT, then rows 3D42C0/3D42E0 of ns 1..4.
        Sys4Vm Stage(int labyrinth,int floor,int stage)
        {
            var code=new List<(int,Sys4Argument[])>{(3,new[]{L(hainit)}),(0x143,Array.Empty<Sys4Argument>()),(0x55,new[]{G(0x428E),L(labyrinth)}),(0x55,new[]{G(0x428F),L(floor)}),
                (0x55,new[]{G(0x378B),L(stage)}),(3,new[]{L(mpinit)}),(3,new[]{L(stinit)})};
            var vm=Make(Root(code.ToArray()));
            var t=RunToEnd(vm);Check(t.StopReason==Sys4VmStopReason.Completed,"autoruns and base scripts complete: "+t.StopReason+" "+t.StopLabel);
            return vm;
        }
        // The rows are read from a first run; a second root on fresh globals then calls them in FIELD's order.
        Sys4Vm FullStage(int labyrinth,int floor,int stage)
        {
            var probe=Stage(labyrinth,floor,stage);
            var code=new List<(int,Sys4Argument[])>{(3,new[]{L(hainit)}),(0x143,Array.Empty<Sys4Argument>()),(0x55,new[]{G(0x428E),L(labyrinth)}),(0x55,new[]{G(0x428F),L(floor)}),
                (0x55,new[]{G(0x378B),L(stage)}),(3,new[]{L(mpinit)})};
            for(var ns=1;ns<=4;ns++){var id=Global(probe,0x3D42C0+(uint)ns);if(id!=0&&id!=int.MinValue)code.Add((3,new[]{L(id)}));}
            code.Add((3,new[]{L(stinit)}));
            for(var ns=1;ns<=4;ns++){var id=Global(probe,0x3D42E0+(uint)ns);if(id!=0&&id!=int.MinValue)code.Add((3,new[]{L(id)}));}
            var vm=Make(Root(code.ToArray()));var t=RunToEnd(vm);
            Check(t.StopReason==Sys4VmStopReason.Completed,"stage scripts complete: "+t.StopReason+" "+t.StopLabel);
            return vm;
        }
        var gen=FullStage(entry.Labyrinth,entry.Floor,990);
        Check(Global(gen,0x141134+990)==entry.Labyrinth&&Global(gen,0x14151C+990)==entry.Floor,"$4$STINIT2 registers stage 990 on the generated labyrinth/floor");
        Check(Global(gen,0x3D42C4)==0x04000002&&Global(gen,0x3D42E4)==0x04000003,"$4$AUTORUN fills rows 18/19 for namespace 4");
        Check(Global(gen,0x3D4104)==0||Global(gen,0x3D4104)==int.MinValue,"STAGEREADY row of namespace 4 stays empty");
        Check(Global(gen,0x4287)==25&&Global(gen,0x4288)==25,"generated map is 25x25");
        var authored=FullStage(2,35,35);
        var cells=0;var differ=0;
        for(var r=0;r<50;r++)for(var c=0;c<53;c++){cells++;if(Global(gen,0x37C4+(uint)(r*53+c))!=Global(authored,0x37C4+(uint)(r*53+c)))differ++;}
        Check(differ==0,"generated grid equals stage 35's authored grid ("+differ+" of "+cells+" cells differ)");
        Check(Global(gen,0x140414)==Global(authored,0x140414)&&Global(gen,0x140415)==Global(authored,0x140415)&&Global(gen,0x140433)==Global(authored,0x140433)&&Global(gen,0x140417)==Global(authored,0x140417),"textures, layer 1 and BGM match the template");
        Check(Global(gen,0x1404AA+1)==1&&Global(gen,0x140446+1)==Global(authored,0x140446+1)&&Global(gen,0x140478+1)==Global(authored,0x140478+1),"slot 1: the template's Home Base row");
        // 669D: kept objects stay at their authored slots (records name owner slots); every kept row equals the template's.
        var manifest=JsonDocument.Parse(File.ReadAllText(Path.Combine(layer,"manifest.json"))).RootElement.GetProperty("layer").GetProperty("objects");
        var kept=manifest.GetProperty("keptObjectSlots").EnumerateObject().Select(p=>int.Parse(p.Name)).ToHashSet();
        var enemies=manifest.GetProperty("enemies").GetString();
        var objectsMode=manifest.TryGetProperty("objects",out var om)?om.GetString():"base";
        var tour=objectsMode=="tour"?manifest.GetProperty("tour").EnumerateObject().ToDictionary(p=>int.Parse(p.Name),p=>p.Value):new Dictionary<int,JsonElement>();
        Check(kept.Contains(1)&&kept.Contains(manifest.GetProperty("gateSlot").GetInt32()),"Home Base and gate slots kept");
        // 671E tour rows: kind, cell and every listed column at the listed slot (Tools/DebugField/build.py TOUR).
        Check(tour.All(t=>Global(gen,0x1404AA+(uint)t.Key)==t.Value.GetProperty("kind").GetInt32()&&Global(gen,0x140446+(uint)t.Key)==t.Value.GetProperty("cell")[0].GetInt32()
            &&Global(gen,0x140478+(uint)t.Key)==t.Value.GetProperty("cell")[1].GetInt32()&&t.Value.GetProperty("columns").EnumerateObject().All(c=>Global(gen,0x140446+0x32*uint.Parse(c.Name)+(uint)t.Key)==c.Value.GetInt32())),
            "tour rows ("+tour.Count+") written at their slots");
        var missionSlots=manifest.TryGetProperty("mission",out var ms0)&&ms0.ValueKind==JsonValueKind.Object?new[]{ms0.GetProperty("trigger")[0].GetInt32(),ms0.GetProperty("base")[0].GetInt32()}:Array.Empty<int>();
        Check(Enumerable.Range(1,49).All(k=>tour.ContainsKey(k)||missionSlots.Contains(k)||(kept.Contains(k)
            ?Enumerable.Range(0,9).All(c=>Global(gen,0x140446+0x32*(uint)c+(uint)k)==Global(authored,0x140446+0x32*(uint)c+(uint)k))
            :Global(gen,0x1404AA+(uint)k) is 0 or int.MinValue)),"kept object rows equal the template at the same slots; all other kinds empty");
        var recordCells=Enumerable.Range(0x14095A,0x140CC0-0x14095A);
        Check(enemies=="template"?recordCells.All(g=>Global(gen,(uint)g)==Global(authored,(uint)g))
            :enemies=="dormant"?recordCells.All(g=>g>=0x1409D2&&g<0x1409F0?Global(gen,(uint)g)==0:Global(gen,(uint)g)==Global(authored,(uint)g))
            :recordCells.All(g=>Global(gen,(uint)g) is 0 or int.MinValue),
            "spawn record storage "+(enemies=="template"?"equals stage 35's":enemies=="dormant"?"equals stage 35's except a zero difficulty mask":"is empty"));
        facts["enemies"]=enemies;facts["keptSlots"]=kept.OrderBy(x=>x).ToArray();
        var defeat=manifest.TryGetProperty("defeat",out var dm)?dm.GetString():"turn-limit";
        Check(Enumerable.Range(0x14041D,7).All(g=>Global(gen,(uint)g)==(g==0x14041D&&missionSlots.Length>0?missionSlots[1]:g==0x140422&&defeat is "home-base" or "all"?1:0)),"conditions 41D..423 match mission/defeat ("+defeat+")");
        Check(defeat=="none"?Global(gen,0x14041A)==0&&Global(gen,0x14041B)==0:Global(gen,0x14041A)==Global(authored,0x14041A)&&Global(gen,0x14041B)==Global(authored,0x14041B),"turn figures for defeat="+defeat);
        // 671E/671L withdraw=title: stage 990 starts cleared (FIELD quit entry 21 enabled), the default-condition copy is gated off, and $4$SCJUMP is
        // registered; executing it resets the engine only on world-map/town arrival (contexts 1/10) from the generated labyrinth/floor.
        var withdraw=manifest.TryGetProperty("withdraw",out var wm)?wm.GetString():"native";
        if(withdraw=="title")
        {
            // 671L: the authored scenario-stage exit flag G537F8 (quit entry 21 enabled, exits via SCJUMP contexts 14/16); no cleared-stage state.
            Check(Global(gen,0x537F8)==1&&Global(gen,0x4A6D+990) is 0 or int.MinValue&&Global(gen,0x140CD4+1)==Global(authored,0x140CD4+1),
                "withdraw=title: G537F8=1, stage 990 not marked cleared, forced unit kept");
            Check(Global(gen,0x3D4184)==0x04000005,"$4$AUTORUN registers $4$SCJUMP in row 8 (G3D4184)");
            (bool reset,bool dig) Resets(int context,int labyrinth,int floor,int mode)
            {
                var vm=Make(Root((0x55,new[]{G(0x3070),L(context)}),(0x55,new[]{G(0),L(mode)}),(0x55,new[]{G(0x428E),L(labyrinth)}),(0x55,new[]{G(0x428F),L(floor)}),(3,new[]{L(0x04000005)})));
                var dig=new Sys4ResolvedScript(17561,"stub17561",Root((0x55,new[]{G(0x7FF030),L(1)})));
                vm.ExternalScriptResolver=id=>id==17561?dig:Resolve(id);
                RunToEnd(vm);return (vm.EngineResetRequested,Global(vm,0x7FF030)==1);
            }
            Check(Resets(14,entry.Labyrinth,entry.Floor,4)==(true,true),"withdraw exit (context 14, FIELD mode): DIG (drops) then the engine reset");
            Check(Resets(16,entry.Labyrinth,entry.Floor,4)==(true,false),"victory exit (context 16): the engine reset after FIELD's own STAGECLEAR/DIG");
            Check(Resets(1,entry.Labyrinth,entry.Floor,4)==(false,false)&&Resets(5,entry.Labyrinth,entry.Floor,4)==(false,false)&&Resets(14,entry.Labyrinth,entry.Floor,2)==(false,false)
                &&Resets(14,entry.Labyrinth,1,4)==(false,false)&&Resets(16,24,entry.Floor,4)==(false,false),"no reset for other contexts (incl. FIELD's stale context 1), modes, floors and labyrinths");
            // 671M: $4$STAGECLOSE (row 5, FIELD 0xC77D) composes the authored exit scripts and resets; stubs record the call order.
            Check(manifest.TryGetProperty("stageclose",out var sc)&&Global(gen,0x3D4124)==(0x04000000|sc.GetInt32()),"$4$AUTORUN registers $4$STAGECLOSE in row 5 (G3D4124)");
            (bool reset,int order) Close(int result,int labyrinth,int floor,int mode,int flag)
            {
                var vm=Make(Root((0x55,new[]{G(0x2A2DDF),L(result)}),(0x55,new[]{G(0),L(mode)}),(0x55,new[]{G(0x428E),L(labyrinth)}),(0x55,new[]{G(0x428F),L(floor)}),(0x55,new[]{G(0x537F8),L(flag)}),
                    (3,new[]{L(0x04000000|sc.GetInt32())})));
                // each stub appends its digit: order = 10*order + id (1 STAGECLEAR, 2 DIG)
                Sys4ResolvedScript Stub(int id,int digit)=>new(id,"stub"+id,Root((0x52,new[]{G(0x7FF040),G(0x7FF040),L(10)}),(0x50,new[]{G(0x7FF040),G(0x7FF040),L(digit)})));
                var clear=Stub(17560,1);var dig=Stub(17561,2);
                vm.ExternalScriptResolver=id=>id==17560?clear:id==17561?dig:Resolve(id);
                RunToEnd(vm);return (vm.EngineResetRequested,Global(vm,0x7FF040));
            }
            Check(Close(1,entry.Labyrinth,entry.Floor,4,1)==(true,12),"victory: STAGECLEAR, DIG, then the engine reset");
            Check(Close(2,entry.Labyrinth,entry.Floor,4,1)==(true,2),"withdraw (result 2): DIG (drops), then the engine reset");
            var guards=new[]{Close(2,entry.Labyrinth,1,4,1),Close(2,24,entry.Floor,4,1),Close(2,entry.Labyrinth,entry.Floor,1,1),Close(2,entry.Labyrinth,entry.Floor,4,0)};
            Check(guards.All(g=>!g.reset&&g.order is 0 or int.MinValue),"no effect on other floors/labyrinths, outside FIELD mode or without G537F8: "+string.Join(",",guards));
            facts["withdraw"]="title";
        }
        facts["objects"]=objectsMode;facts["tourSlots"]=tour.Keys.OrderBy(x=>x).ToArray();
        // 671 numeric template admission (the FIELD 0x8957 message the kind 32/33 handlers compose): fixed parts joined by canonical operand integer text only.
        {
            var m=typeof(Sys4PreparedNativeDirectText).GetMethod("Matches",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static)!;
            bool Admit(string text,params string[] parts)=>(bool)m.Invoke(null,new object[]{parts,0,text,0})!;
            string I(int v)=>Sys4NativeOperandText.IntegerText(v);
            Check(Admit("Materials x"+I(7)+" collected!","Materials x"," collected!")&&Admit("Materials x"+I(-12)+" collected!","Materials x"," collected!")&&Admit(I(5)+I(30),"","","")
                &&Admit("a"+I(int.MinValue)+"b","a","b"),"numeric template admits canonical integer text");
            Check(!Admit("Materials x"+I(0)+I(7)+" collected!","Materials x"," collected!")&&!Admit("Materials x7 collected!","Materials x"," collected!")&&!Admit("Materials x collected!","Materials x"," collected!")
                &&!Admit("Materials x"+I(7)+" collected","Materials x"," collected!"),"numeric template refuses leading zeros, ASCII digits, an empty slot and other text");
        }
        // 671I mission hidden-base: trigger/base rows, the victory target, the objective lines (both six-line blocks) and the $4$SCJUMP context-5
        // branch, executed with recording stubs for RESETLAND 11601 / ADDEN 11558 / RENDERMAP 11559 (rendering is not headless): first use of
        // the trigger only, in FIELD mode, on the generated floor, with the authored parameter globals.
        if(manifest.TryGetProperty("mission",out var mi)&&mi.ValueKind==JsonValueKind.Object)
        {
            int[] Ints(string n)=>mi.GetProperty(n).EnumerateArray().Select(e=>e.ValueKind==JsonValueKind.Array?-1:e.GetInt32()).ToArray();
            var trig=mi.GetProperty("trigger");var bas=mi.GetProperty("base");
            int tSlot=trig[0].GetInt32(),bSlot=bas[0].GetInt32();
            Check(Global(gen,0x1404AA+(uint)tSlot)==9&&Global(gen,0x140446+(uint)tSlot)==trig[2][0].GetInt32()&&Global(gen,0x140478+(uint)tSlot)==trig[2][1].GetInt32()
                &&Global(gen,0x1404AA+(uint)bSlot)==1&&Global(gen,0x140446+(uint)bSlot)==bas[2][0].GetInt32()&&Global(gen,0x140478+(uint)bSlot)==bas[2][1].GetInt32(),"mission trigger (kind 9) and base (kind 1) rows");
            Check(Global(gen,0x14041D)==bSlot&&Enumerable.Range(0x14041E,6).All(g=>Global(gen,(uint)g)==0),"victory target G14041D = base slot; no other condition");
            Check(Enumerable.Range(0,12).All(k=>gen.TryGetGlobalString(0x249F+(uint)k,out var line)&&line.Length>0)&&gen.TryGetGlobalString(0x249F,out var l0)&&gen.TryGetGlobalString(0x24A5,out var l6)&&l0==l6&&l0.StartsWith("Mission"),
                "objective lines written in both blocks (FIELD 0x5F2 copies block clear|repeat)");
            var room=Ints("room");var guard=Ints("guardCell");var record=mi.GetProperty("guardRecord").GetInt32();
            (bool called,int[] args) Trigger(int context,int mode,int slot,int uses)
            {
                var stubs=new Dictionary<int,Sys4ResolvedScript>();
                Sys4ResolvedScript Stub(int id,uint marker)=>new(id,"stub"+id,Root((0x50,new[]{G(marker),G(marker),L(1)}),(0x55,new[]{G(marker+1),G(0xFEC0C)}),(0x55,new[]{G(marker+2),G(0xFEC0D)}),(0x55,new[]{G(marker+3),G(0xFEC0E)}),(0x55,new[]{G(marker+4),G(0xFEC0F)}),(0x55,new[]{G(marker+5),G(0x2A9B8A)})));
                stubs[11601]=Stub(11601,0x7FF000);stubs[11558]=Stub(11558,0x7FF010);stubs[11559]=Stub(11559,0x7FF020);
                var vm=new Sys4Vm();vm.StartRootScript(Root((0x55,new[]{G(0x3070),L(context)}),(0x55,new[]{G(0),L(mode)}),(0x55,new[]{G(0x428E),L(entry.Labyrinth)}),(0x55,new[]{G(0x428F),L(entry.Floor)}),
                    (0x55,new[]{G(0x4FDC5),L(slot)}),(0x55,new[]{G(0x37305+990*50+(uint)tSlot),L(uses)}),(3,new[]{L(0x04000005)})),"INIT2.BIN");
                var (_,clock)=WorkspaceHostClockJournal.Record(0,0,()=>1000u,_=>throw new Exception("unexpected sleep"));
                vm.TimerState.AttachNativeClock(clock.Bind(()=>0));vm.AttachNativeInputHost(clock.BindInput(()=>0,new Sys4NativeDeviceInput(false,false)));
                vm.ExternalScriptResolver=id=>stubs.TryGetValue(id,out var st)?st:Resolve(id);vm.NativeMountedAppendNamespaces=()=>vfs.MountedAppendNamespaces;
                var t=RunToEnd(vm);Check(t.StopReason==Sys4VmStopReason.Completed,"mission SCJUMP completes: "+t.StopReason+" "+t.StopLabel);
                return (Global(vm,0x7FF000)==1&&Global(vm,0x7FF010)==1&&Global(vm,0x7FF020)==1,
                    new[]{Global(vm,0x7FF001),Global(vm,0x7FF002),Global(vm,0x7FF003),Global(vm,0x7FF004),Global(vm,0x7FF011),Global(vm,0x7FF012),Global(vm,0x7FF015)});
            }
            var fired=Trigger(5,4,tSlot,1);
            Check(fired.called&&fired.args.SequenceEqual(new[]{room[0],room[1],room[2],room[3],guard[0],guard[1],record}),"first trigger use: RESETLAND(room), ADDEN(record at guard cell), RENDERMAP: "+string.Join(",",fired.args));
            Check(!Trigger(5,4,tSlot,2).called&&!Trigger(5,4,tSlot-1,1).called&&!Trigger(4,4,tSlot,1).called&&!Trigger(5,2,tSlot,1).called,"no reveal on a later use, another object, another context or outside FIELD");
            facts["mission"]="hidden-base";
        }
        // 671H per-turn map script: $4$STAGEROUND (the authored APPEND03 labyrinth-36 Earth block) registered in row 6 and applied by rank.
        if(manifest.TryGetProperty("stageround",out var sr)&&sr.TryGetProperty("mode",out var srMode)&&srMode.GetString()=="class-erosion")
        {
            Check(Global(gen,0x3D4144)==0x04000006,"$4$AUTORUN registers $4$STAGEROUND in row 6 (G3D4144)");
            // 671K APPEND02 rule. participant: (id, active, y, unit, column-6 rank, definition class, hp, sp); maxima 500/100.
            int[] Round(int labyrinth,int floor,int mean)
            {
                var code=new List<(int,Sys4Argument[])>{(0x55,new[]{G(0x428E),L(labyrinth)}),(0x55,new[]{G(0x428F),L(floor)}),(0x55,new[]{G(0x4F9A7),L(mean)}),
                    (0x55,new[]{G(0x2A2DA4),L(1)}),(0x55,new[]{G(0x2A2DA5),L(0)})};
                foreach(var (id,active,y,unit,rank,cls,h,sp) in new[]{(1,1,2,101,5,0,500,100),(2,1,12,102,5,0,500,100),(3,1,3,103,9,0,500,100),(4,1,4,104,5,8,500,100),
                    (5,1,5,44,5,0,500,100),(6,0,1,106,5,0,500,100),(7,1,9,107,0,0,30,20)})
                {
                    code.Add((0x55,new[]{G(0x53C16+(uint)id),L(active)}));code.Add((0x55,new[]{G(0x60D12+(uint)id),L(y)}));code.Add((0x55,new[]{G(0x53BB2+(uint)id),L(unit)}));
                    code.Add((0x55,new[]{G(0x53D42+(uint)id*8+6),L(rank)}));code.Add((0x55,new[]{G(0x2B5EDC+(uint)unit),L(cls)}));
                    code.Add((0x55,new[]{G(0x545DA+(uint)id*3),L(h)}));code.Add((0x55,new[]{G(0x545DA+(uint)id*3+1),L(sp)}));
                    code.Add((0x55,new[]{G(0x54062+(uint)id*14+10),L(500)}));code.Add((0x55,new[]{G(0x54062+(uint)id*14+11),L(100)}));
                }
                code.Add((3,new[]{L(0x04000006)}));
                var vm=Make(Root(code.ToArray()));var t=RunToEnd(vm);Check(t.StopReason==Sys4VmStopReason.Completed,"$4$STAGEROUND completes: "+t.StopReason+" "+t.StopLabel);
                return Enumerable.Range(1,7).SelectMany(id=>Enumerable.Range(0,2).Select(c=>Global(vm,0x545DA+(uint)(id*3+c)))).ToArray();
            }
            var low=Round(entry.Labyrinth,entry.Floor,89);
            Check(low.SequenceEqual(new[]{460,60, 500,100, 500,100, 500,100, 500,100, 500,100, 1,0}),
                "rows y<10 lose 40 HP/40 SP (floors 1/0); y>=10, column-6 rank 9, class 8, unit 44 and inactive spared: "+string.Join(",",low));
            var high=Round(entry.Labyrinth,entry.Floor,90);
            Check(high.SequenceEqual(new[]{450,50, 500,100, 500,100, 500,100, 500,100, 500,100, 1,0}),"party mean >= 90 costs 50: "+string.Join(",",high));
            var off=Round(entry.Labyrinth,1,89);
            Check(off.SequenceEqual(new[]{500,100, 500,100, 500,100, 500,100, 500,100, 500,100, 30,20}),"no effect on other floors: "+string.Join(",",off));
            facts["stageround"]="class-erosion:"+sr.GetProperty("instructions").GetInt32();
        }
        else if(manifest.TryGetProperty("stageround",out sr)&&sr.TryGetProperty("mode",out var srMode2)&&srMode2.GetString()=="lightning")
        {
            Check(Global(gen,0x3D4144)==0x04000006,"$4$AUTORUN registers $4$STAGEROUND in row 6 (G3D4144)");
            // 672 APPEND03 lightning. Two passes with the same RNG seed: the first records the three strike cells through a LOOK stub (G2A2DE0/1),
            // the second places participants on two struck cells (one with low gauges) and one elsewhere. RENDERMAP is stubbed (no rendering headless).
            (int[] cells,int[] gauges) Strike(int labyrinth,int floor,uint seed,(int id,int x,int y,int h,int sp,int fs)[] units)
            {
                var code=new List<(int,Sys4Argument[])>{(0x55,new[]{G(0x428E),L(labyrinth)}),(0x55,new[]{G(0x428F),L(floor)}),(0x55,new[]{G(0x2A2DA4),L(1)}),(0x55,new[]{G(0x2A2DA5),L(0)}),(0x55,new[]{G(0x2A2DA6),L(0)}),
                    (0x55,new[]{G(0x14041A),L(10)}),(0x55,new[]{G(0x429B),L(3)})};
                foreach(var u in units)
                {
                    code.Add((0x55,new[]{G(0x53C16+(uint)u.id),L(1)}));code.Add((0x55,new[]{G(0x60CE0+(uint)u.id),L(u.x)}));code.Add((0x55,new[]{G(0x60D12+(uint)u.id),L(u.y)}));
                    code.Add((0x55,new[]{G(0x545DA+(uint)u.id*3),L(u.h)}));code.Add((0x55,new[]{G(0x545DA+(uint)u.id*3+1),L(u.sp)}));code.Add((0x55,new[]{G(0x545DA+(uint)u.id*3+2),L(u.fs)}));
                    code.Add((0x55,new[]{G(0x54062+(uint)u.id*14+10),L(500)}));code.Add((0x55,new[]{G(0x54062+(uint)u.id*14+11),L(100)}));code.Add((0x55,new[]{G(0x54062+(uint)u.id*14+12),L(100)}));
                }
                code.Add((3,new[]{L(0x04000006)}));
                var vm=Make(Root(code.ToArray()));vm.SetRandomSeed(seed);
                // LOOK stub: G7FF100[n] = x*100+y, n = G7FF0FF++ (local-ptr 0 bound by 0x61; operand tag 12 = local integer pointer).
                var P0=new Sys4Argument(12,0);
                var look=new Sys4ResolvedScript(11547,"stub11547",Root((0x52,new[]{G(0x7FF0FE),G(0x2A2DE0),L(100)}),(0x50,new[]{G(0x7FF0FE),G(0x7FF0FE),G(0x2A2DE1)}),
                    (0x61,new[]{P0,G(0x7FF100),G(0x7FF0FF)}),(0x55,new[]{P0,G(0x7FF0FE)}),(0x50,new[]{G(0x7FF0FF),G(0x7FF0FF),L(1)})));
                var render=new Sys4ResolvedScript(11559,"stub11559",Root((0x55,new[]{G(0x7FF0FC),L(1)})));
                var cells=new List<int>();
                vm.ExternalScriptResolver=id=>id==11547?look:id==11559?render:Resolve(id);
                Sys4VmTrace t;var n=0;do{t=vm.StepFrame(200000);n++;}while(t.StopReason!=Sys4VmStopReason.Completed&&n<4000);
                for(var k=0;k<Math.Max(0,Global(vm,0x7FF0FF));k++)cells.Add(Global(vm,0x7FF100+(uint)k));
                Check(t.StopReason==Sys4VmStopReason.Completed,"$4$STAGEROUND lightning completes: "+t.StopReason+" "+t.StopLabel);
                return (cells.ToArray(),units.SelectMany(u=>Enumerable.Range(0,3).Select(c=>Global(vm,0x545DA+(uint)(u.id*3+c)))).ToArray());
            }
            var probe=Strike(entry.Labyrinth,entry.Floor,12345,Array.Empty<(int,int,int,int,int,int)>());
            Check(probe.cells.Length==3&&probe.cells.All(c=>c/100<15&&c%100<20),"three strikes per phase at cells x<15, y<20: "+string.Join(",",probe.cells));
            int X(int c)=>c/100;int Y(int c)=>c%100;
            var free=Enumerable.Range(0,15*20).Select(i=>(i/20)*100+i%20).First(c=>!probe.cells.Contains(c));
            var hit=Strike(entry.Labyrinth,entry.Floor,12345,new[]{(1,X(probe.cells[0]),Y(probe.cells[0]),500,100,100),(2,X(probe.cells[1]),Y(probe.cells[1]),3,0,2),(3,X(free),Y(free),500,100,100)});
            Check(hit.cells.SequenceEqual(probe.cells),"same seed, same strike cells (participants do not change the rolls)");
            Check(hit.gauges.SequenceEqual(new[]{1,0,0, 1,0,0, 500,100,100}),"struck units set to HP/SP/FS 1/0/0 (floors), others untouched: "+string.Join(",",hit.gauges));
            var off=Strike(entry.Labyrinth,1,12345,new[]{(1,X(probe.cells[0]),Y(probe.cells[0]),500,100,100)});
            Check(off.cells.Length==0&&off.gauges.SequenceEqual(new[]{500,100,100}),"no strikes on other floors");
            facts["stageround"]="lightning:"+sr.GetProperty("instructions").GetInt32();
        }
        else if(manifest.TryGetProperty("stageround",out sr))
        {
            Check(Global(gen,0x3D4144)==0x04000006,"$4$AUTORUN registers $4$STAGEROUND in row 6 (G3D4144)");
            (int[] hp,bool reset) Round(int labyrinth,int floor)
            {
                var code=new List<(int,Sys4Argument[])>{(0x55,new[]{G(0x428E),L(labyrinth)}),(0x55,new[]{G(0x428F),L(floor)}),(0x55,new[]{G(0x279F),L(1)}),
                    (0x55,new[]{G(0x2A2DA4),L(1)}),(0x55,new[]{G(0x2A2DA5),L(0)}),(0x55,new[]{G(0x2A2DA6),L(0)})};
                // participant: (id, active, earth rank, hp, sp, fs); maxima 500/100/100
                foreach(var (id,active,rank,h,sp,fs) in new[]{(1,1,5,500,100,100),(2,1,9,500,100,100),(3,0,0,500,100,100),(4,1,7,50,10,100)})
                {
                    code.Add((0x55,new[]{G(0x53C16+(uint)id),L(active)}));code.Add((0x55,new[]{G(0x53D42+(uint)id*8+2),L(rank)}));
                    code.Add((0x55,new[]{G(0x545DA+(uint)id*3),L(h)}));code.Add((0x55,new[]{G(0x545DA+(uint)id*3+1),L(sp)}));code.Add((0x55,new[]{G(0x545DA+(uint)id*3+2),L(fs)}));
                    code.Add((0x55,new[]{G(0x54062+(uint)id*14+10),L(500)}));code.Add((0x55,new[]{G(0x54062+(uint)id*14+11),L(100)}));code.Add((0x55,new[]{G(0x54062+(uint)id*14+12),L(100)}));
                }
                code.Add((3,new[]{L(0x04000006)}));
                var vm=Make(Root(code.ToArray()));var t=RunToEnd(vm);Check(t.StopReason==Sys4VmStopReason.Completed,"$4$STAGEROUND completes: "+t.StopReason+" "+t.StopLabel);
                return (Enumerable.Range(1,4).SelectMany(id=>Enumerable.Range(0,3).Select(c=>Global(vm,0x545DA+(uint)(id*3+c)))).ToArray(),vm.EngineResetRequested);
            }
            var on=Round(entry.Labyrinth,entry.Floor).hp;
            Check(on.SequenceEqual(new[]{430,70,70, 500,100,100, 500,100,100, 1,0,70}),"Earth rank < 8 costs 70 HP / 30 SP / 30 FS with floors 1/0/0; rank 9 and inactive spared: "+string.Join(",",on));
            var off=Round(entry.Labyrinth,1).hp;
            Check(off.SequenceEqual(new[]{500,100,100, 500,100,100, 500,100,100, 50,10,100}),"no effect on other floors: "+string.Join(",",off));
            facts["stageround"]=sr.GetProperty("instructions").GetInt32();
        }
        // 669C room decorations: every HAINIT record of the template floor reappears (same picture/position/conditions) on the generated floor.
        int Hall(Sys4Vm vm,uint column,int i,int width=1,int sub=0)=>Global(vm,column+(uint)(i*width+sub));
        var templateHalls=Enumerable.Range(1,999).Where(i=>Hall(authored,0x2A457B,i)==2&&Hall(authored,0x2A4963,i)==35).ToArray();
        var generatedHalls=Enumerable.Range(1,999).Where(i=>Hall(gen,0x2A457B,i)==entry.Labyrinth&&Hall(gen,0x2A4963,i)==entry.Floor).ToArray();
        Check(templateHalls.Length>0&&templateHalls.Length==generatedHalls.Length,"room decoration count "+templateHalls.Length+"/"+generatedHalls.Length);
        Check(templateHalls.Zip(generatedHalls).All(p=>new uint[]{0x2A4193,0x2A4D4B,0x2A5133}.All(c=>Hall(authored,c,p.First)==Hall(gen,c,p.Second))
            &&Enumerable.Range(0,2).All(s=>Hall(authored,0x2A551B,p.First,2,s)==Hall(gen,0x2A551B,p.Second,2,s)&&Hall(authored,0x2A5CEB,p.First,2,s)==Hall(gen,0x2A5CEB,p.Second,2,s))),
            "room decorations keep picture, position and flag conditions");
        Check(Enumerable.Range(0,10).All(k=>Global(gen,0x140CC0+(uint)k)==Global(authored,0x140CC0+(uint)k)&&Global(gen,0x140CCA+(uint)k)==Global(authored,0x140CCA+(uint)k)),"Home Base unit placement spots match the template");
        facts["roomDecorations"]=generatedHalls;
        var debugBytes=vfs.ResolveNumeric(Sys4CanonicalDebugFieldEntry.DebugMap).ReadAllBytes();
        Check(Convert.ToHexString(SHA256.HashData(debugBytes)).Equals(File.ReadAllLines(Path.Combine(layer,"layer.txt")).Single(l=>l.StartsWith("debugmapSha256=")).Substring(15),StringComparison.OrdinalIgnoreCase),"ordinal 17742 resolves to the generated DEBUGMAP override");
        var title=Sys4CanonicalScriptClosure.ReadInput(Sys4CanonicalDebugFieldEntry.Title,vfs);
        Sys4CanonicalDebugFieldEntry.ValidateSource(title,Sys4CanonicalScriptClosure.ReadInput(Sys4CanonicalDebugFieldEntry.DebugMap,vfs),Sys4CanonicalDebugFieldEntry.Variant.Generated);checks++;
        // 669I battle movie planning (effective BTL/BTANINIT bytes): BTL's two cut-in sites and their prologue tables, live-row families incl. BTANINIT2 row 25
        // column 5 = family 901 (13627 280x352), append $n$BTANINIT families.
        {
            var btl=Sys4ScriptParser.Parse(vfs.ReadAllBytes("BTL.BIN"));
            var anims=new[]{"BTANINIT.BIN"}.Concat(vfs.MountedAppendNamespaces.Select(n=>"$"+n+"$BTANINIT.BIN")).Where(n=>{try{vfs.ReadAllBytes(n);return true;}catch(FileNotFoundException){return false;}})
                .Select(n=>Sys4ScriptParser.Parse(vfs.ReadAllBytes(n))).ToArray();
            var catalog=new Kamidori.Runtime.Sys4BattleMovieCatalog(anims,btl);
            Check(catalog.CutInSiteCount==2,"BTL authors two cut-in movie sites ("+catalog.CutInSiteCount+")");
            var probe=new Sys4Vm();probe.SetGlobalInteger(0xF29C8,7);probe.SetGlobalInteger(0xF29C9,9);probe.SetGlobalInteger(0x53D10+9,3);
            var cut=catalog.CurrentUnitSources(probe).Select(s=>(s.ResourceId,s.Width,s.Height)).ToHashSet();
            Check(new[]{(13346,512,200),(13353,512,288),(13348,512,200),(13355,512,288)}.All(cut.Contains),"cut-in sources for both participants (index 0 unwritten, index 3): "+string.Join(",",cut));
            probe.SetGlobalInteger(0x3B2BAD,1);
            var exact=catalog.CutInCreates.SelectMany(c=>catalog.CutInSourceAt(probe,c)).Select(s=>(s.ResourceId,s.Width,s.Height)).ToArray();
            Check(exact.SequenceEqual(new[]{(13348,512,200),(13355,512,288)}),"exact cut-in source at each load point follows G[3B2BAD] (side 1, index 3): "+string.Join(",",exact));
            probe.SetGlobalInteger(0x3B3B61,25);probe.SetGlobalInteger(0x3B3B63+25*6+5,901);
            Check(catalog.CurrentRowSources(probe).Any(s=>s.ResourceId==13627&&s.Width==280&&s.Height==352),"row 25 column 5 family 901 plans 13627 280x352");
            facts["battleAnimScripts"]=anims.Length;
        }
        facts["labyrinth"]=entry.Labyrinth;facts["floor"]=entry.Floor;facts["gridCells"]=cells;facts["scriptsExecuted"]=cache.Count;
        facts["home"]=new[]{Global(gen,0x140446+1),Global(gen,0x140478+1)};
        File.WriteAllText(Path.Combine(output,"debugfield669.json"),JsonSerializer.Serialize(new{status="PASS",checks,facts,layer,
            scope="Headless: generated layer mount, real native 0x143 autorun queue (ns 1..4), base+generated MPINIT/STINIT in FIELD order for one stage, debug entry contract. No Unity, no FIELD/DEBUGMAP execution, no rendering."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("debugfield669 PASS checks="+checks+" "+JsonSerializer.Serialize(facts));
    }
}
