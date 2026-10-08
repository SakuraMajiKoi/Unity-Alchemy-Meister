// Numeric struct-displacement references only; never prints data/string contents.
//@category Kamidori
import java.io.File;
import java.io.PrintWriter;
import java.util.HashSet;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.listing.InstructionIterator;
import ghidra.program.model.scalar.Scalar;

public class DumpNativeFieldOffsets extends GhidraScript {
    public void run() throws Exception {
        String[] args=getScriptArgs();
        if(args.length<2)throw new IllegalArgumentException("Output path and numeric offsets required");
        HashSet<Long> offsets=new HashSet<>();
        for(int n=1;n<args.length;n++)offsets.add(Long.parseLong(args[n],16));
        File out=new File(args[0]);out.getParentFile().mkdirs();
        try(PrintWriter writer=new PrintWriter(out,"UTF-8")) {
            writer.println("program="+currentProgram.getName());
            InstructionIterator instructions=currentProgram.getListing().getInstructions(true);
            while(instructions.hasNext()) {
                Instruction instruction=instructions.next();
                for(int operand=0;operand<instruction.getNumOperands();operand++) {
                    boolean matched=false;
                    for(Object obj:instruction.getOpObjects(operand))
                        if(obj instanceof Scalar && offsets.contains(((Scalar)obj).getUnsignedValue()))matched=true;
                    if(matched) {
                        Function function=getFunctionContaining(instruction.getAddress());
                        writer.println(instruction.getAddress()+" caller="+(function==null?"<none>":function.getEntryPoint())+" "+instruction);
                    }
                }
            }
        }
        println("Numeric field references exported.");
    }
}
