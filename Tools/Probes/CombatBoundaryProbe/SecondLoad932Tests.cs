using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
internal static class SecondLoad932Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Second932: "+why);}
        string[] allowed={Sys4CanonicalSecondLoadRequest932.Flag,"--canonical-field-development","--canonical-title-development","--canonical-title-restore790-test","--canonical-title-restore836-startup-test","--canonical-original-workshop873","--canonical-diagnostic-quiet","--registered-scene-safety","--canonical-field-report","isolated-report-root"};
        Check(Sys4CanonicalSecondLoadRequest932.Read(allowed),"strict role accepted");
        Check(!Sys4CanonicalSecondLoadRequest932.Read(Array.Empty<string>()),"default unchanged");
        foreach(string required in allowed.Skip(1).Where(a=>a.StartsWith("--")))
        {bool refused=false;try{Sys4CanonicalSecondLoadRequest932.Read(allowed.Where(a=>a!=required).ToArray());}catch(ArgumentException){refused=true;}Check(refused,"missing required guard/profile refuses");}
        foreach(string forbidden in new[]{Sys4CanonicalRepeatedLoadRequest933.Flag,"--canonical-user-room-presentation700","--user-original-story-presentation899","--canonical-original-story897","--canonical-original-map837","--canonical-original-field855","--canonical-restore-preferences922","--canonical-restore-message-preference930","--canonical-workshop919-effects","--canonical-shared-title926-test","-batchmode","-nographics"})
        {bool refused=false;try{Sys4CanonicalSecondLoadRequest932.Read(allowed.Append(forbidden).ToArray());}catch(ArgumentException){refused=true;}Check(refused,"foreign role refuses");}
        Check(Sys4CanonicalSecondLoadRequest932.FirstSlot==32&&Sys4CanonicalSecondLoadRequest932.SecondSlot==5,"existing authenticated first/second corpus selections");
        var header=Sys4ScriptParser.Parse(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/HMODE.BIN"))).Header;
        var vm=new Sys4Vm();vm.SetGlobalInteger(7,123);vm.SetGlobalString(23,"synthetic-shared");
        var script=new Sys4Script(header,new[]{
            new Sys4Instruction(60,0x1A2,"synthetic shared integer store",new[]{new Sys4Argument(3,7)}),
            new Sys4Instruction(72,0x1A9,"synthetic shared string store",new[]{new Sys4Argument(5,23)}),
            new Sys4Instruction(84,2,"return",Array.Empty<Sys4Argument>())},88);
        vm.StartRootScript(script,"synthetic-shared932");Check(vm.StepFrame().StopReason==Sys4VmStopReason.Completed,"actual current-data stores execute");
        Sys4NativeSharedSnapshot762 Snapshot(int integer,uint key=7,string text="synthetic-shared")=>Sys4NativeSharedSnapshot762.Capture(new Dictionary<uint,int>{{key,integer}},new Dictionary<uint,string>{{23,text}},1024);
        Check(vm.MatchesNativeSharedSnapshot932(Snapshot(123)),"whole integer/string map matches");
        Check(!vm.MatchesNativeSharedSnapshot932(Snapshot(124)),"same-count changed integer fails");
        Check(!vm.MatchesNativeSharedSnapshot932(Snapshot(123,8)),"same-count changed key fails");
        Check(!vm.MatchesNativeSharedSnapshot932(Snapshot(123,text:"other")),"same-count changed string fails");
        Check(!vm.MatchesNativeSharedSnapshot932(null!),"absent snapshot fails");
        Check(vm.TryReadNativeSharedInteger762(7,out int value)&&value==123&&vm.TryReadNativeSharedString762(23,out var text)&&text=="synthetic-shared","comparison never mutates maps");
        File.WriteAllText(Path.Combine(output,"second-load932.json"),JsonSerializer.Serialize(new{status="PASS_GUARDED_SECOND_ROLE_AND_FULL_MAP_COMPARISON",checks,scope="Pure role/refusal and complete-map predicate falsification with actual synthetic1A2/1A9 stores. No second gameplay load/adoption/native/UI/lifetime/writer/restart acceptance; actual guarded Unity required separately."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS932 strict role/full-map comparison:{checks}checks;actual second load unverified");
    }
}
