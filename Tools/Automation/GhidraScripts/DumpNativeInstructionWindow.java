// Numeric instruction/reference window only. No execution or program mutation.
//@category Kamidori
import java.io.File;
import java.io.PrintWriter;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.listing.InstructionIterator;
import ghidra.program.model.symbol.Reference;
import ghidra.program.model.symbol.ReferenceIterator;

public class DumpNativeInstructionWindow extends GhidraScript {
    public void run() throws Exception {
        String[] args=getScriptArgs();
        if(args.length!=3)throw new IllegalArgumentException("Start/end/owned output required");
        Address start=toAddr(args[0]),end=toAddr(args[1]);
        if(start.compareTo(end)>0||end.subtract(start)>512)throw new IllegalArgumentException("Bounded window required");
        File output=new File(args[2]);output.getParentFile().mkdirs();
        try(PrintWriter writer=new PrintWriter(output,"UTF-8")){
            writer.println("program="+currentProgram.getName());writer.println("start="+start);writer.println("end="+end);
            writer.println("DISASSEMBLY");
            InstructionIterator iterator=currentProgram.getListing().getInstructions(start,true);
            int count=0;
            while(iterator.hasNext()){
                Instruction instruction=iterator.next();
                if(instruction.getAddress().compareTo(end)>0)break;
                if(++count>256)throw new IllegalStateException("Instruction limit");
                writer.println(instruction.getAddress()+"  "+instruction);
                ReferenceIterator references=currentProgram.getReferenceManager().getReferencesTo(instruction.getAddress());
                while(references.hasNext()){
                    Reference reference=references.next();
                    writer.println("reference="+reference.getFromAddress()+" target="+instruction.getAddress()+" type="+reference.getReferenceType());
                }
            }
            writer.println("instructionCount="+count);
        }
    }
}
