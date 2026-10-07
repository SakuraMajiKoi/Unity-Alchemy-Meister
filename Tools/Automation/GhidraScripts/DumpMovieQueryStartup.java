// Numeric CRT startup instructions only. Never reads resource strings/media.
//@category Kamidori
import java.io.File;
import java.io.PrintWriter;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.listing.InstructionIterator;
public class DumpMovieQueryStartup extends GhidraScript {
    public void run() throws Exception {
        String[] args=getScriptArgs();if(args.length!=1)throw new IllegalArgumentException("Usage: output-file");
        File output=new File(args[0]);output.getParentFile().mkdirs();
        try(PrintWriter writer=new PrintWriter(output,"UTF-8")) {
            writer.println("selector_initial_int="+getInt(toAddr("005ce848")));
            writer.println("selector_import="+getSymbolAt(toAddr("00574164")));
            for(var reference:getReferencesTo(toAddr("0055cc72")))writer.println("initializer_reference="+reference.getFromAddress()+" "+reference.getReferenceType());
            InstructionIterator instructions=currentProgram.getListing().getInstructions(toAddr("0055cb00"),true);
            while(instructions.hasNext()) {
                Instruction instruction=instructions.next();if(instruction.getAddress().compareTo(toAddr("0055ccb0"))>0)break;
                writer.println(instruction.getAddress()+" "+instruction);
            }
        }
    }
}
