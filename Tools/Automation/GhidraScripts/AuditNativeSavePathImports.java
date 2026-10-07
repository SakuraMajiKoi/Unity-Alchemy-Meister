// Emits only save-path-related PE import names and numeric native call sites.
//@category Kamidori

import java.io.File;
import java.io.PrintWriter;
import java.util.regex.Pattern;

import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.Function;
import ghidra.program.model.symbol.Reference;
import ghidra.program.model.symbol.ReferenceIterator;
import ghidra.program.model.symbol.Symbol;
import ghidra.program.model.symbol.SymbolIterator;

public class AuditNativeSavePathImports extends GhidraScript {
    private static final Pattern PATH_API = Pattern.compile(
        "(?i).*(SHGetFolderPath|SHGetKnownFolderPath|GetEnvironmentVariable|ExpandEnvironmentStrings|GetUserProfileDirectory|GetTempPath|SHGetSpecialFolderPath).*"
    );

    @Override
    public void run() throws Exception {
        String[] arguments = getScriptArgs();
        if (arguments.length != 1) {
            throw new IllegalArgumentException("Usage: AuditNativeSavePathImports <output-file>");
        }
        File output = new File(arguments[0]);
        output.getParentFile().mkdirs();
        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            SymbolIterator symbols = currentProgram.getSymbolTable().getAllSymbols(true);
            while (symbols.hasNext() && !monitor.isCancelled()) {
                Symbol symbol = symbols.next();
                if (!symbol.isExternal() || !PATH_API.matcher(symbol.getName()).matches()) {
                    continue;
                }
                writer.println("IMPORT " + symbol.getName() + " address=" + symbol.getAddress());
                ReferenceIterator references = currentProgram.getReferenceManager().getReferencesTo(symbol.getAddress());
                while (references.hasNext()) {
                    Reference reference = references.next();
                    Function caller = getFunctionContaining(reference.getFromAddress());
                    writer.println("REF " + reference.getFromAddress() + " caller=" +
                        (caller == null ? "<none>" : caller.getEntryPoint()));
                }
            }
        }
        println("Save-path import audit written: " + output.getAbsolutePath());
    }
}
