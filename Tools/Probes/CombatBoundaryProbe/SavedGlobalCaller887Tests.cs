using System.Text.Json;
using Kamidori.Scripting;
internal static class SavedGlobalCaller887Tests
{
    internal static void Run(string root,string output)
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Caller887: "+why);}
        void Refuse(Action a,string why){bool failed=false;try{a();}catch(InvalidOperationException){failed=true;}Check(failed,why);}
        var parent=Sys4ScriptParser.Parse(File.ReadAllBytes(Path.Combine(root,"Doc/Readable_BIN_Files/ALF_ORIGINAL/DATA1/SYSTEM4.BIN")));
        const int saved=0x13E0,child=10225;int reads=0;
        int? Read(uint index){reads++;Check(index==0x4F6,"actual source global target address");return child;}
        int expected=parent.Instructions.SkipWhile(i=>i.ByteOffset!=saved).Skip(1).First().ByteOffset;
        Check(Sys4Vm.SavedCallerContinuation887(parent,saved,child,3,Read)==expected&&reads==1,"actual dynamic caller resumes at decoded next source instruction");
        Refuse(()=>Sys4Vm.SavedCallerContinuation887(parent,saved,child,3,_=>null),"unknown global refuses");
        Refuse(()=>Sys4Vm.SavedCallerContinuation887(parent,saved,child,3,_=>child+1),"changed child target refuses");
        foreach(int progress in new[]{0,1,2,4})Refuse(()=>Sys4Vm.SavedCallerContinuation887(parent,saved,child,progress,_=>throw new Exception("mustnotread")),"wrong progress refuses before target read");
        Sys4Script Fixture(uint tag)=>new(parent.Header,new[]{new Sys4Instruction(60,3,"numeric-fixture",new[]{new Sys4Argument(tag,(uint)child)}),new Sys4Instruction(72,2,"end",Array.Empty<Sys4Argument>())},76);
        Check(Sys4Vm.SavedCallerContinuation887(Fixture(0),60,child,3,_=>throw new Exception("literal mustnotread"))==72,"existing literal form does not inspect global owner");
        Refuse(()=>Sys4Vm.SavedCallerContinuation887(Fixture(9),60,child,3,_=>throw new Exception("local mustnotread")),"unproved local/indirect forms stay refused");
        File.WriteAllText(Path.Combine(output,"saved-global-caller887.json"),JsonSerializer.Serialize(new{status="PASS_SOURCE_GLOBAL_CALLER_COMPONENT_ONLY",checks,
            scope="ActualSYSTEM4@13E0/argG4F6,next-instruction oracle and pure knownness/target/progress/form checks. Actual saved context staging/Title/Unity/gameplay/nativefull acceptance remain distinct."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS887 saved global child-call continuation/refusal/literal regression:{checks}checks");
    }
}
