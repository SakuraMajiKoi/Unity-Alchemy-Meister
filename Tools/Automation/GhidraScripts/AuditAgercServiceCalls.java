// Numeric-only plugin interface call audit. Does not decode plugin strings.
//@category Kamidori

import java.io.File;
import java.io.PrintWriter;
import java.util.regex.Pattern;

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.address.AddressIterator;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.listing.InstructionIterator;
import ghidra.program.model.symbol.Symbol;

public class AuditAgercServiceCalls extends GhidraScript {
    private static final Pattern SLOT = Pattern.compile("(?i)(?:\\+|-)0x20(?:\\]|\\b)|\\[.{0,30}0x20\\]");

    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length != 1)
            throw new IllegalArgumentException("Usage: AuditAgercServiceCalls <output-file>");
        File output = new File(args[0]);
        output.getParentFile().mkdirs();
        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            writer.printf("PROGRAM sha256=%s imageBase=%s%n",
                currentProgram.getExecutableSHA256(), currentProgram.getImageBase());
            AddressIterator exports = currentProgram.getSymbolTable().getExternalEntryPointIterator();
            while (exports.hasNext()) {
                Address address = exports.next();
                Symbol symbol = currentProgram.getSymbolTable().getPrimarySymbol(address);
                writer.printf("EXPORT address=%s name=%s%n", address,
                    symbol == null ? "<none>" : symbol.getName());
            }
            InstructionIterator instructions = currentProgram.getListing().getInstructions(true);
            while (instructions.hasNext()) {
                Instruction instruction = instructions.next();
                String mnemonic = instruction.getMnemonicString();
                if (!(mnemonic.equals("CALL") || mnemonic.equals("MOV") || mnemonic.equals("JMP")))
                    continue;
                String rendered = instruction.toString();
                if (!SLOT.matcher(rendered).find())
                    continue;
                Function function = getFunctionContaining(instruction.getAddress());
                writer.printf("SLOT20 address=%s function=%s instruction=%s%n",
                    instruction.getAddress(), function == null ? "<none>" : function.getEntryPoint(), rendered);
                Instruction next = instruction;
                for (int i = 0; i < 5; i++) {
                    next = next.getNext();
                    if (next == null || (function != null && getFunctionContaining(next.getAddress()) != function))
                        break;
                    writer.printf("  NEXT address=%s instruction=%s%n", next.getAddress(), next);
                }
            }
        }
        println("Plugin service call audit written: " + output.getAbsolutePath());
    }
}
