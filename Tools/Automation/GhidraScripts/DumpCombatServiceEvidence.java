// Numeric-only service evidence; no resource strings or game content decoded.
//@category Kamidori
import java.io.File;
import java.io.PrintWriter;
import ghidra.app.script.GhidraScript;
public class DumpCombatServiceEvidence extends GhidraScript {
    public void run() throws Exception {
        String[] arguments = getScriptArgs();
        if (arguments.length != 1) throw new IllegalArgumentException("Usage: <output-file>");
        File output = new File(arguments[0]);
        output.getParentFile().mkdirs();
        try (PrintWriter writer = new PrintWriter(output, "UTF-8")) {
            writer.println("program=" + currentProgram.getName());
            for (String address : new String[]{"00576cd0", "00576618", "0057d608", "0057d600", "0057d5f8", "0057e218", "00580148"}) {
                long bits = getLong(toAddr(address));
                writer.println(address + " bits=0x" + Long.toHexString(bits) + " double=" + Double.longBitsToDouble(bits));
            }
            for (String address : new String[]{"0057e43c", "005782d0"})
                writer.println(address + " function=0x" + Integer.toHexString(getInt(toAddr(address))));
            for (String address : new String[]{"00574690"}) {
                int bits = getInt(toAddr(address));
                writer.println(address + " bits=0x" + Integer.toHexString(bits) + " float=" + Float.intBitsToFloat(bits));
            }
            for (String address : new String[]{"0059e974", "0059e994", "0059e964"}) {
                byte[] bytes = getBytes(toAddr(address), 16);
                StringBuilder hex = new StringBuilder();
                for (byte value : bytes) hex.append(String.format("%02X", value & 255));
                writer.println(address + " guid_bytes=" + hex);
            }
        }
    }
}
