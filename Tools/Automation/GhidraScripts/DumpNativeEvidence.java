// Headless evidence dumper for a single native function. Output belongs in ignored Tools/Artifacts.
//@category Kamidori

import java.io.File;
import java.io.PrintWriter;

import ghidra.app.decompiler.DecompInterface;
import ghidra.app.decompiler.DecompileResults;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.listing.InstructionIterator;
import ghidra.program.model.symbol.Reference;
import ghidra.program.model.symbol.ReferenceIterator;

public class DumpNativeEvidence extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] arguments = getScriptArgs();
        if (arguments.length != 2 && arguments.length != 4) {
            throw new IllegalArgumentException("Usage: DumpNativeEvidence <address> <output-file> [instruction-start instruction-end]");
        }

        Address target = toAddr(arguments[0]);
        Function function = getFunctionContaining(target);
        if (function == null) {
            disassemble(target);
            createFunction(target, null);
            function = getFunctionContaining(target);
        }
        if (function == null) {
            throw new IllegalStateException("No function at " + target);
        }

        File output = new File(arguments[1]);
        output.getParentFile().mkdirs();
        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            writer.println("program=" + currentProgram.getName());
            writer.println("language=" + currentProgram.getLanguageID());
            writer.println("image_base=" + currentProgram.getImageBase());
            writer.println("target=" + target);
            writer.println("function=" + function.getName());
            writer.println("entry=" + function.getEntryPoint());
            writer.println("body=" + function.getBody());
            writer.println("parameters=" + function.getParameterCount());
            writer.println("calling_convention=" + function.getCallingConventionName());

            writer.println("\nREFERENCES_TO_ENTRY");
            ReferenceIterator references = currentProgram.getReferenceManager().getReferencesTo(function.getEntryPoint());
            while (references.hasNext()) {
                Reference reference = references.next();
                Function caller = getFunctionContaining(reference.getFromAddress());
                writer.println(reference.getFromAddress() + " type=" + reference.getReferenceType() +
                    " caller=" + (caller == null ? "<none>" : caller.getName() + "@" + caller.getEntryPoint()));
            }

            writer.println("\nDISASSEMBLY");
            InstructionIterator instructions = currentProgram.getListing().getInstructions(function.getBody(), true);
            Address instructionStart = arguments.length == 4 ? toAddr(arguments[2]) : null;
            Address instructionEnd = arguments.length == 4 ? toAddr(arguments[3]) : null;
            if (instructionStart != null && (instructionStart.compareTo(instructionEnd) > 0 ||
                !function.getBody().contains(instructionStart) || !function.getBody().contains(instructionEnd))) {
                throw new IllegalArgumentException("Instruction range must stay within recovered function body");
            }
            int count = 0;
            while (instructions.hasNext() && count < 500) {
                Instruction instruction = instructions.next();
                if (instructionStart != null && instruction.getAddress().compareTo(instructionStart) < 0) continue;
                if (instructionEnd != null && instruction.getAddress().compareTo(instructionEnd) > 0) break;
                count++;
                writer.println(instruction.getAddress() + "  " + instruction);
            }

            writer.println("\nDECOMPILATION");
            DecompInterface decompiler = new DecompInterface();
            decompiler.openProgram(currentProgram);
            DecompileResults results = decompiler.decompileFunction(function, 120, monitor);
            if (results.decompileCompleted()) {
                writer.println(results.getDecompiledFunction().getC());
            } else {
                writer.println("FAILED: " + results.getErrorMessage());
            }
            decompiler.dispose();
        }
        println("Native evidence written: " + output.getAbsolutePath());
    }
}
