// Read-only x87 control sites and named CRT FPU service references.
//@category Kamidori
import java.io.File;
import java.io.PrintWriter;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.FunctionIterator;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.listing.InstructionIterator;
import ghidra.program.model.symbol.Reference;
import ghidra.program.model.symbol.ReferenceIterator;
public class DumpFpuOwnership extends GhidraScript {
    public void run() throws Exception {
        String[] args=getScriptArgs();if(args.length!=1)throw new IllegalArgumentException("Output path required");
        File file=new File(args[0]);file.getParentFile().mkdirs();
        try(PrintWriter writer=new PrintWriter(file,"UTF-8")) {
            writer.println("program="+currentProgram.getName());
            InstructionIterator instructions=currentProgram.getListing().getInstructions(true);
            while(instructions.hasNext()) {
                Instruction instruction=instructions.next();String mnemonic=instruction.getMnemonicString();
                if(!mnemonic.equals("FLDCW")&&!mnemonic.equals("FNSTCW")&&!mnemonic.equals("FINIT")&&!mnemonic.equals("FNINIT"))continue;
                Function owner=getFunctionContaining(instruction.getAddress());
                writer.println(instruction.getAddress()+" "+instruction+" owner="+(owner==null?"none":owner.getEntryPoint()));
            }
            FunctionIterator functions=currentProgram.getFunctionManager().getFunctions(true);
            while(functions.hasNext()) {
                Function function=functions.next();String name=function.getName().toLowerCase();
                if(!name.contains("controlfp")&&!name.contains("control87")&&!name.contains("fpreset")&&!name.contains("fpieee"))continue;
                writer.println("service="+name+" entry="+function.getEntryPoint());
                ReferenceIterator references=currentProgram.getReferenceManager().getReferencesTo(function.getEntryPoint());
                while(references.hasNext()) {
                    Reference reference=references.next();Function caller=getFunctionContaining(reference.getFromAddress());
                    writer.println("reference="+reference.getFromAddress()+" type="+reference.getReferenceType()+" caller="+(caller==null?"none":caller.getEntryPoint()));
                }
            }
        }
    }
}
