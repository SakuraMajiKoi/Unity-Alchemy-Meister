// Dumps only four known path-configuration literals, never script or scene text.
//@category Kamidori

import java.io.File;
import java.io.PrintWriter;

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.mem.Memory;

public class DumpNativePathConfigLiterals extends GhidraScript {
    private static final String[] ADDRESSES = {
        "00575ba8", "00575b98", "005756b4", "005756c4", "0057450c", "00575b8c", "0057f188"
    };

    @Override
    public void run() throws Exception {
        String[] arguments = getScriptArgs();
        if (arguments.length != 1) {
            throw new IllegalArgumentException("Usage: DumpNativePathConfigLiterals <output-file>");
        }
        File output = new File(arguments[0]);
        output.getParentFile().mkdirs();
        Memory memory = currentProgram.getMemory();
        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            for (String addressText : ADDRESSES) {
                Address address = toAddr(addressText);
                StringBuilder value = new StringBuilder();
                for (int index = 0; index < 80; index++) {
                    int byteValue = memory.getByte(address.add(index)) & 0xff;
                    if (byteValue == 0) {
                        break;
                    }
                    if (byteValue < 0x20 || byteValue > 0x7e) {
                        throw new IllegalStateException("Non-ASCII path config literal at " + addressText);
                    }
                    value.append((char) byteValue);
                }
                writer.println(addressText + "=" + value);
            }
        }
        println("Path config literals written: " + output.getAbsolutePath());
    }
}
