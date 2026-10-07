// Enumerate calls not resolved to internal function entries in a bounded direct-call graph.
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

public class AuditNativeIndirectCalls extends GhidraScript {
    private record Item(Function function, int depth) {}

    @Override
    public void run() throws Exception {
        String[] arguments = getScriptArgs();
        if (arguments.length < 2)
            throw new IllegalArgumentException("Usage: AuditNativeIndirectCalls <output-file> <root-entry...>");
        File output = new File(arguments[0]);
        output.getParentFile().mkdirs();
        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            for (int rootIndex = 1; rootIndex < arguments.length; rootIndex++) {
                String rootAddress = arguments[rootIndex];
                Function root = getFunctionContaining(toAddr(rootAddress));
                if (root == null || !root.getEntryPoint().equals(toAddr(rootAddress)))
                    throw new IllegalStateException("Root is not a function entry: " + rootAddress);
                ArrayDeque<Item> queue = new ArrayDeque<>();
                HashSet<Address> seen = new HashSet<>();
                queue.add(new Item(root, 0));
                int unresolved = 0;
                while (!queue.isEmpty()) {
                    Item item = queue.removeFirst();
                    Function function = item.function();
                    if (!seen.add(function.getEntryPoint())) continue;
                    InstructionIterator instructions = currentProgram.getListing().getInstructions(function.getBody(), true);
                    while (instructions.hasNext()) {
                        Instruction instruction = instructions.next();
                        if (!instruction.getFlowType().isCall()) continue;
                        boolean resolvedInternal = false;
                        for (Reference reference : instruction.getReferencesFrom()) {
                            if (!reference.getReferenceType().isCall()) continue;
                            Function callee = getFunctionContaining(reference.getToAddress());
                            if (callee != null && !callee.isExternal()) {
                                resolvedInternal = true;
                                if (item.depth() < 3 && !seen.contains(callee.getEntryPoint()))
                                    queue.addLast(new Item(callee, item.depth() + 1));
                            }
                        }
                        if (!resolvedInternal) {
                            unresolved++;
                            writer.println("UNRESOLVED root=" + rootAddress + " depth=" + item.depth() +
                                " function=" + function.getEntryPoint() + " site=" + instruction.getAddress() +
                                " mnemonic=" + instruction.getMnemonicString() +
                                " operand=" + instruction.getDefaultOperandRepresentation(0));
                        }
                    }
                }
                writer.println("ROOT handler=" + rootAddress + " reachable_depth3=" + seen.size() +
                    " unresolved_call_sites=" + unresolved);
            }
        }
        println("Indirect-call audit written: " + output.getAbsolutePath());
    }
}
