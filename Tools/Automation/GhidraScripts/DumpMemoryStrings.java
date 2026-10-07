// Dumps zero-terminated native strings at requested addresses.
//@category Kamidori

import java.io.ByteArrayOutputStream;
import java.io.File;
import java.io.PrintWriter;
import java.nio.charset.Charset;

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;

public class DumpMemoryStrings extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] arguments = getScriptArgs();
        if (arguments.length < 2) {
            throw new IllegalArgumentException("Usage: DumpMemoryStrings <output-file> <address> [...]");
        }
        File output = new File(arguments[0]);
        output.getParentFile().mkdirs();
        Charset shiftJis = Charset.forName("windows-31j");
        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            for (int argument = 1; argument < arguments.length; argument++) {
                Address address = toAddr(arguments[argument]);
                ByteArrayOutputStream bytes = new ByteArrayOutputStream();
                for (int index = 0; index < 1024; index++) {
                    byte value = currentProgram.getMemory().getByte(address.add(index));
                    if (value == 0) {
                        break;
                    }
                    bytes.write(value);
                }
                byte[] raw = bytes.toByteArray();
                StringBuilder hex = new StringBuilder();
                for (byte value : raw) {
                    hex.append(String.format("%02X", value & 0xff));
                }
                writer.println("address=" + address);
                writer.println("hex=" + hex);
                writer.println("shift_jis=" + new String(raw, shiftJis));
            }
        }
    }
}
