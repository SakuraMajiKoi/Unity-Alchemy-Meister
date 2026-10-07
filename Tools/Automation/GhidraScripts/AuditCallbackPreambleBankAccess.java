// Audit actual dispatch handler entries, not decompiler label addresses.
//@category Kamidori

import java.io.File;
import java.io.PrintWriter;
import java.util.ArrayDeque;
import java.util.HashSet;

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.listing.InstructionIterator;
import ghidra.program.model.symbol.Reference;

public class AuditCallbackPreambleBankAccess extends GhidraScript {
    private static final String[] HANDLERS = {
        "0041ce30", "0041d250", "0041e2d0", "0041e350", "0041e310", "0041e550",
        "00416ce0", "0041d750", "004173a0", "0041d990", "0041eaa0", "004202a0",
        "00420e40", "00417d90"
    };

    private record Item(Function function, int depth) {}

    @Override
    public void run() throws Exception {
        String[] arguments = getScriptArgs();
        if (arguments.length < 1)
            throw new IllegalArgumentException("Usage: AuditCallbackPreambleBankAccess <output-file> [handler-entry...]");
        String[] handlers = HANDLERS;
        if (arguments.length > 1) {
            handlers = new String[arguments.length - 1];
            System.arraycopy(arguments, 1, handlers, 0, handlers.length);
        }
        File output = new File(arguments[0]);
        output.getParentFile().mkdirs();
        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            for (String handler : handlers) {
                Function root = getFunctionContaining(toAddr(handler));
                if (root == null || !root.getEntryPoint().equals(toAddr(handler)))
                    throw new IllegalStateException("Handler is not a function entry: " + handler);
                ArrayDeque<Item> queue = new ArrayDeque<>();
                HashSet<Address> seen = new HashSet<>();
                queue.add(new Item(root, 0));
                int bankRefs = 0;
                int keyRefs = 0;
                while (!queue.isEmpty()) {
                    Item item = queue.removeFirst();
                    Function function = item.function();
                    if (!seen.add(function.getEntryPoint())) continue;
                    InstructionIterator instructions = currentProgram.getListing().getInstructions(function.getBody(), true);
                    while (instructions.hasNext()) {
                        Instruction instruction = instructions.next();
                        String code = instruction.toString().toLowerCase();
                        if (code.contains("0x57f20")) {
                            bankRefs++;
                            writer.println("BANK root=" + handler + " depth=" + item.depth() +
                                " function=" + function.getEntryPoint() + " instruction=" + instruction.getAddress());
                        }
                        if (code.contains("0x593ac")) {
                            keyRefs++;
                            writer.println("KEY root=" + handler + " depth=" + item.depth() +
                                " function=" + function.getEntryPoint() + " instruction=" + instruction.getAddress());
                        }
                        if (code.contains("0x73d4c") || code.contains("0x73d50")) {
                            writer.println("QUEUE root=" + handler + " depth=" + item.depth() +
                                " function=" + function.getEntryPoint() + " instruction=" + instruction.getAddress() +
                                " code=" + code);
                        }
                        if (item.depth() >= 3) continue;
                        for (Reference reference : instruction.getReferencesFrom()) {
                            if (!reference.getReferenceType().isCall()) continue;
                            Function callee = getFunctionContaining(reference.getToAddress());
                            if (callee != null && !callee.isExternal() &&
                                !seen.contains(callee.getEntryPoint())) {
                                queue.addLast(new Item(callee, item.depth() + 1));
                            }
                        }
                    }
                }
                writer.println("ROOT handler=" + handler + " reachable_depth3=" + seen.size() +
                    " bank_refs=" + bankRefs + " key_refs=" + keyRefs);
            }
        }
        println("Native bank audit written: " + output.getAbsolutePath());
    }
}
