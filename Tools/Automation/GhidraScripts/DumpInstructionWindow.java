// Dumps a bounded disassembly window around one address into ignored evidence artifacts.
//@category Kamidori

import java.io.File;
import java.io.PrintWriter;

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;

public class DumpInstructionWindow extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length != 4) {
            throw new IllegalArgumentException(
                "Usage: DumpInstructionWindow <address> <before-count> <after-count> <output-file>");
        }

        Address target = toAddr(args[0]);
        int before = Integer.parseInt(args[1]);
        int after = Integer.parseInt(args[2]);
        Instruction current = getInstructionContaining(target);
        if (current == null) throw new IllegalStateException("No instruction at " + target);

        Instruction first = current;
        for (int index = 0; index < before; index++) {
            Instruction previous = first.getPrevious();
            if (previous == null) break;
            first = previous;
        }

        File output = new File(args[3]);
        output.getParentFile().mkdirs();
        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            Instruction instruction = first;
            int remaining = before + after + 1;
            while (instruction != null && remaining-- > 0) {
                Function function = getFunctionContaining(instruction.getAddress());
                writer.println(instruction.getAddress() + "  " + instruction + "  function=" +
                    (function == null ? "<none>" : function.getName() + "@" + function.getEntryPoint()));
                instruction = instruction.getNext();
            }
        }
        println("Instruction window written: " + output.getAbsolutePath());
    }
}
