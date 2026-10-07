// Numeric read-only data ownership evidence. Never execute original code.
//@category Kamidori
import java.io.File;
import java.io.PrintWriter;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.address.Address;
import ghidra.program.model.listing.Function;
import ghidra.program.model.listing.Instruction;
import ghidra.program.model.symbol.Reference;
import ghidra.program.model.symbol.ReferenceIterator;
public class DumpNativeDataReferences extends GhidraScript {
 public void run() throws Exception {
  String[] args=getScriptArgs();if(args.length!=2)throw new IllegalArgumentException("Address and workspace output required");
  Address target=toAddr(args[0]);File output=new File(args[1]);output.getParentFile().mkdirs();
  try(PrintWriter writer=new PrintWriter(output,"UTF-8")){
   writer.println("program="+currentProgram.getName());writer.println("target="+target);
   writer.printf("initialWord=0x%08X%n",currentProgram.getMemory().getInt(target));
   ReferenceIterator refs=currentProgram.getReferenceManager().getReferencesTo(target);
   while(refs.hasNext()){
    Reference r=refs.next();Function owner=getFunctionContaining(r.getFromAddress());Instruction i=getInstructionAt(r.getFromAddress());
    writer.println(r.getFromAddress()+" type="+r.getReferenceType()+" caller="+(owner==null?"<none>":owner.getEntryPoint())+" instruction="+(i==null?"<data>":i.toString()));
   }
  }
 }
}
