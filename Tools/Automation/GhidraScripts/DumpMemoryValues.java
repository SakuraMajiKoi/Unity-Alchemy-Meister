// Dumps exact bytes plus little-endian float/double interpretations at requested addresses.
//@category Kamidori

import java.io.File;
import java.io.PrintWriter;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;

public class DumpMemoryValues extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length < 2) {
            throw new IllegalArgumentException("Usage: DumpMemoryValues <output-file> <address> [...]");
        }
        File output = new File(args[0]);
        File parent = output.getParentFile();
        if (parent != null) parent.mkdirs();
        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            writer.println("program=" + currentProgram.getName());
            writer.println("language=" + currentProgram.getLanguageID());
            for (int index = 1; index < args.length; index++) {
                Address address = toAddr(args[index]);
                byte[] bytes = new byte[8];
                currentProgram.getMemory().getBytes(address, bytes);
                ByteBuffer buffer = ByteBuffer.wrap(bytes).order(ByteOrder.LITTLE_ENDIAN);
                writer.printf("address=%s bytes=", address);
                for (byte value : bytes) writer.printf("%02X", value & 0xFF);
                writer.printf(" float=%s double=%s%n",
                    Float.toHexString(buffer.getFloat(0)), Double.toHexString(buffer.getDouble(0)));
            }
        }
        println("Memory values written: " + output.getAbsolutePath());
    }
}
