// Pointer tables and media GUIDs only; no game strings/assets.
//@category Kamidori
import java.io.File;
import java.io.PrintWriter;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.Function;
public class DumpMovieOwnerEvidence extends GhidraScript {
    public void run() throws Exception {
        String[] args = getScriptArgs();
        File output = new File(args[0]); output.getParentFile().mkdirs();
        try (PrintWriter writer = new PrintWriter(output,"UTF-8")) {
            for (String spec : new String[]{"0057de34:49","0057ddf4:15","0057d594:10","0057d554:15","0057d614:7","0057e420:11","00574a54:11","0057d484:11","0057ea34:11","0057e35c:11","0057e3b4:11"}) {
                String[] pair=spec.split(":");
                writer.println("table="+pair[0]);
                for (int index=0;index<Integer.parseInt(pair[1]);index++) {
                    int pointer=getInt(toAddr(pair[0]).add(index*4));
                    Function fn=getFunctionAt(toAddr(Integer.toUnsignedLong(pointer)));
                    writer.println(String.format("slot=%d offset=0x%X pointer=%08X function=%s",index,index*4,pointer,fn==null?"unknown":fn.getName()));
                }
            }
            for (String address : new String[]{"0059ea64","0059ea24","0059ea34","0059ea04","0059e9f4","0059ea44","0059ea54"}) {
                StringBuilder hex=new StringBuilder();
                for (byte value:getBytes(toAddr(address),16)) hex.append(String.format("%02X",value&255));
                writer.println(address+" guid_bytes="+hex);
            }
        }
    }
}
