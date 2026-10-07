// Hash bounded zero-terminated pointer data without displaying unknown text.
//@category Kamidori

import java.io.File;
import java.io.PrintWriter;
import java.security.MessageDigest;

import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;

public class AuditAgercPointerHashes extends GhidraScript {
    @Override
    public void run() throws Exception {
        String[] args = getScriptArgs();
        if (args.length < 2)
            throw new IllegalArgumentException("Usage: AuditAgercPointerHashes <output-file> <address>...");
        File output = new File(args[0]);
        output.getParentFile().mkdirs();
        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            for (int i = 1; i < args.length; i++) {
                Address address = toAddr(args[i]);
                MessageDigest digest = MessageDigest.getInstance("SHA-256");
                int length = 0;
                for (; length < 256; length++) {
                    int value = currentProgram.getMemory().getByte(address.add(length)) & 0xff;
                    if (value == 0) break;
                    digest.update((byte) value);
                }
                if (length == 256) throw new IllegalStateException("No terminator within 256 bytes at " + address);
                StringBuilder hex = new StringBuilder();
                for (byte value : digest.digest()) hex.append(String.format("%02x", value & 0xff));
                writer.printf("POINTER address=%s length=%d sha256=%s%n", address, length, hex);
            }
        }
        println("Pointer hashes written: " + output.getAbsolutePath());
    }
}
