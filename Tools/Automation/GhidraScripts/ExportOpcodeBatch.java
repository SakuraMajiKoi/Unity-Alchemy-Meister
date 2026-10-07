// Exports dispatch mappings and per-handler native evidence for many opcodes in one headless run.
//@category Kamidori

import java.io.File;
import java.io.PrintWriter;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.listing.InstructionIterator;

public class ExportOpcodeBatch extends GhidraScript {
    private static final Pattern SLOT_ASSIGNMENT = Pattern.compile(
        "\\[ESI \\+ 0x([0-9a-f]+)\\],0x([0-9a-f]+)", Pattern.CASE_INSENSITIVE);

    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length < 4) {
            throw new IllegalArgumentException(
                "Usage: ExportOpcodeBatch <dispatcher-address> <slot-base-hex> <output-dir> <opcode-hex> [...]");
        }
        Address dispatcherAddress = toAddr(args[0]);
        long slotBase = Long.parseLong(args[1].replaceFirst("^0[xX]", ""), 16);
        File outputDir = new File(args[2]);
        outputDir.mkdirs();

        List<Integer> requested = new ArrayList<>();
        for (int index = 3; index < args.length; index++) {
            requested.add(Integer.parseInt(args[index].replaceFirst("^0[xX]", ""), 16));
        }
        Function dispatcher = getFunctionContaining(dispatcherAddress);
        if (dispatcher == null) throw new IllegalStateException("Dispatcher not found: " + dispatcherAddress);

        Map<Integer, Address> handlers = new HashMap<>();
        InstructionIterator assignments = currentProgram.getListing().getInstructions(dispatcher.getBody(), true);
        while (assignments.hasNext()) {
            Instruction instruction = assignments.next();
            Matcher matcher = SLOT_ASSIGNMENT.matcher(instruction.toString());
            if (!matcher.find()) continue;
            long displacement = Long.parseLong(matcher.group(1), 16);
            long delta = displacement - slotBase;
            if (delta < 0 || (delta & 3) != 0) continue;
            int opcode = (int)(delta / 4);
            if (requested.contains(opcode)) {
                handlers.put(opcode, toAddr(matcher.group(2)));
            }
        }

        DecompInterface decompiler = new DecompInterface();
        decompiler.openProgram(currentProgram);
        File summaryFile = new File(outputDir, "summary.csv");
        try (PrintWriter summary = new PrintWriter(summaryFile, "UTF-8")) {
            summary.println("opcode,slot_offset,handler_address,function,instruction_count,decompile_complete");
            for (int opcode : requested) {
                Address handlerAddress = handlers.get(opcode);
                if (handlerAddress == null) {
                    summary.printf("0x%X,0x%X,<missing>,<missing>,0,false%n", opcode, slotBase + opcode * 4L);
                    continue;
                }
                Function handler = getFunctionContaining(handlerAddress);
                if (handler == null) {
                    disassemble(handlerAddress);
                    createFunction(handlerAddress, null);
                    handler = getFunctionContaining(handlerAddress);
                }
                if (handler == null) throw new IllegalStateException("Handler not found: " + handlerAddress);

                List<String> disassembly = new ArrayList<>();
                InstructionIterator instructions = currentProgram.getListing().getInstructions(handler.getBody(), true);
                while (instructions.hasNext() && disassembly.size() < 500) {
                    Instruction instruction = instructions.next();
                    disassembly.add(instruction.getAddress() + "  " + instruction);
                }
                DecompileResults result = decompiler.decompileFunction(handler, 120, monitor);
                File evidenceFile = new File(outputDir, String.format("opcode-%03X.txt", opcode));
                try (PrintWriter evidence = new PrintWriter(evidenceFile, "UTF-8")) {
                    evidence.println("opcode=0x" + Integer.toHexString(opcode).toUpperCase());
                    evidence.println("slot_offset=0x" + Long.toHexString(slotBase + opcode * 4L).toUpperCase());
                    evidence.println("handler=" + handlerAddress);
                    evidence.println("function=" + handler.getName());
                    evidence.println("\nDISASSEMBLY");
                    for (String line : disassembly) evidence.println(line);
                    evidence.println("\nDECOMPILATION");
                    evidence.println(result.decompileCompleted() ? result.getDecompiledFunction().getC() :
                        "FAILED: " + result.getErrorMessage());
                }
                summary.printf("0x%X,0x%X,%s,%s,%d,%s%n", opcode, slotBase + opcode * 4L,
                    handlerAddress, handler.getName(), disassembly.size(), result.decompileCompleted());
            }
        }
        decompiler.dispose();
        println("Opcode batch exported: " + outputDir.getAbsolutePath());
    }
}
