// Exports complete SYS4 opcode-slot initialization without decompiling handlers.
//@category Kamidori

import java.io.File;
import java.io.PrintWriter;
import java.util.Map;
import java.util.TreeMap;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.listing.InstructionIterator;

public class ExportOpcodeDispatch extends GhidraScript {
    private static final Pattern SLOT_ASSIGNMENT = Pattern.compile(
        "\\[ESI \\+ 0x([0-9a-f]+)\\],0x([0-9a-f]+)", Pattern.CASE_INSENSITIVE);

    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length != 4) {
            throw new IllegalArgumentException(
                "Usage: ExportOpcodeDispatch <constructor-address> <slot-base-hex> <max-opcode-hex> <output-csv>");
        }
        Address constructorAddress = toAddr(args[0]);
        long slotBase = parseHex(args[1]);
        int maxOpcode = (int)parseHex(args[2]);
        File output = new File(args[3]);
        File parent = output.getParentFile();
        if (parent != null) parent.mkdirs();

        Function constructor = getFunctionContaining(constructorAddress);
        if (constructor == null) throw new IllegalStateException("Constructor not found: " + constructorAddress);
        Map<Integer, Address> handlers = new TreeMap<>();
        InstructionIterator instructions = currentProgram.getListing().getInstructions(constructor.getBody(), true);
        while (instructions.hasNext()) {
            Instruction instruction = instructions.next();
            Matcher matcher = SLOT_ASSIGNMENT.matcher(instruction.toString());
            if (!matcher.find()) continue;
            long displacement = Long.parseLong(matcher.group(1), 16);
            long delta = displacement - slotBase;
            if (delta < 0 || (delta & 3) != 0) continue;
            int opcode = (int)(delta / 4);
            if (opcode > maxOpcode) continue;
            handlers.put(opcode, toAddr(matcher.group(2)));
        }

        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            writer.println("opcode,slot_offset,handler_address,function");
            for (Map.Entry<Integer, Address> entry : handlers.entrySet()) {
                int opcode = entry.getKey();
                Address handler = entry.getValue();
                Function function = getFunctionContaining(handler);
                writer.printf("0x%X,0x%X,%s,%s%n", opcode, slotBase + opcode * 4L,
                    handler, function == null ? "<undefined>" : function.getName());
            }
        }
        println("Opcode dispatch exported: " + output.getAbsolutePath() + " rows=" + handlers.size());
    }

    private static long parseHex(String value) {
        return Long.parseLong(value.replaceFirst("^0[xX]", ""), 16);
    }
}
