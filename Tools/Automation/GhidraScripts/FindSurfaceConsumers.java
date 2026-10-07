// Read-only native surface-bank consumer inventory. No asset/text decoding.
//@category Kamidori
import java.io.PrintWriter;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.listing.InstructionIterator;
public class FindSurfaceConsumers extends GhidraScript {
    public void run() throws Exception {
        try (PrintWriter writer = new PrintWriter(getScriptArgs()[0])) {
            InstructionIterator instructions = currentProgram.getListing().getInstructions(true);
            while (instructions.hasNext()) {
                Instruction instruction = instructions.next();
                if (!instruction.toString().toLowerCase().contains("0xa5a8")) continue;
                Function function = getFunctionContaining(instruction.getAddress());
                writer.println(instruction.getAddress() + " " + instruction + " function=" +
                    (function == null ? "unknown" : function.getEntryPoint()));
            }
        }
    }
}
