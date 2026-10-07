// Finds instruction text across a program. Output belongs in ignored Tools/Artifacts.
//@category Kamidori

import java.io.File;
import java.io.PrintWriter;

import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.listing.InstructionIterator;

public class FindInstructionText extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] arguments = getScriptArgs();
        if (arguments.length != 2) {
            throw new IllegalArgumentException("Usage: FindInstructionText <lowercase-substring> <output-file>");
        }
        String needle = arguments[0].toLowerCase();
        File output = new File(arguments[1]);
        output.getParentFile().mkdirs();
        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            InstructionIterator instructions = currentProgram.getListing().getInstructions(true);
            while (instructions.hasNext() && !monitor.isCancelled()) {
                Instruction instruction = instructions.next();
                String text = instruction.toString();
                if (!text.toLowerCase().contains(needle)) {
                    continue;
                }
                Function function = getFunctionContaining(instruction.getAddress());
                writer.println(instruction.getAddress() + "  " + text + "  function=" +
                    (function == null ? "<none>" : function.getName() + "@" + function.getEntryPoint()));
            }
        }
        println("Instruction search written: " + output.getAbsolutePath());
    }
}
