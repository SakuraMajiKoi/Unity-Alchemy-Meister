// Numeric words and xrefs around a callback pointer table. No native strings are decoded.
//@category Kamidori

import java.io.File;
import java.io.PrintWriter;

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.symbol.Reference;
import ghidra.program.model.symbol.ReferenceIterator;

public class AuditNativeCallbackTable extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length != 3)
            throw new IllegalArgumentException("Usage: AuditNativeCallbackTable <start-address> <word-count> <output-file>");
        Address start = toAddr(args[0]);
        int count = Integer.parseInt(args[1]);
        if (count < 1 || count > 1024)
            throw new IllegalArgumentException("word-count must be 1..1024");
        File output = new File(args[2]);
        output.getParentFile().mkdirs();
        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            for (int i = 0; i < count; i++) {
                Address address = start.add(i * 4L);
                int value = currentProgram.getMemory().getInt(address);
                writer.printf("WORD address=%s value=0x%08X%n", address, value);
                ReferenceIterator references = currentProgram.getReferenceManager().getReferencesTo(address);
                while (references.hasNext()) {
                    Reference reference = references.next();
                    Function caller = getFunctionContaining(reference.getFromAddress());
                    writer.printf("REF target=%s from=%s type=%s caller=%s%n", address,
                        reference.getFromAddress(), reference.getReferenceType(),
                        caller == null ? "<none>" : caller.getEntryPoint().toString());
                }
            }
        }
        println("Callback table audit written: " + output.getAbsolutePath());
    }
}
