// Read-only numeric FPU/device ownership survey; no asset/string payload output.
//@category Kamidori
import java.io.File;
import java.io.PrintWriter;
import ghidra.app.script.GhidraScript;
import ghidra.program.model.listing.*;
import ghidra.program.model.symbol.*;
public class DumpQueuePrecisionEvidence extends GhidraScript {
 public void run() throws Exception {
  String[] args=getScriptArgs();if(args.length!=1)throw new IllegalArgumentException("Expected output path");
  File output=new File(args[0]);output.getParentFile().mkdirs();
  try(PrintWriter writer=new PrintWriter(output,"UTF-8")){
   InstructionIterator instructions=currentProgram.getListing().getInstructions(true);int count=0;
   while(instructions.hasNext()&&!monitor.isCancelled()){
    Instruction instruction=instructions.next();String mnemonic=instruction.getMnemonicString();
    if(!mnemonic.equalsIgnoreCase("FLDCW")&&!mnemonic.equalsIgnoreCase("FNSTCW")&&!mnemonic.equalsIgnoreCase("FSTCW")&&!mnemonic.equalsIgnoreCase("FINIT")&&!mnemonic.equalsIgnoreCase("FNINIT"))continue;
    Function function=getFunctionContaining(instruction.getAddress());
    writer.println(instruction.getAddress()+" "+instruction+" owner="+(function==null?"none":function.getEntryPoint()));
    if(++count>256)throw new IllegalStateException("FPU survey bound exceeded");
   }
   writer.println("fpuInstructionCount="+count);
   SymbolIterator symbols=currentProgram.getSymbolTable().getAllSymbols(true);
   while(symbols.hasNext()){
    Symbol symbol=symbols.next();String name=symbol.getName();
    if(!name.contains("Direct3DCreate9")&&!name.contains("controlfp")&&!name.contains("control87"))continue;
    writer.println("knownAPI="+name+" address="+symbol.getAddress());
    ReferenceIterator references=currentProgram.getReferenceManager().getReferencesTo(symbol.getAddress());int refs=0;
    while(references.hasNext()){
     Reference reference=references.next();Function owner=getFunctionContaining(reference.getFromAddress());
     writer.println("reference="+reference.getFromAddress()+" owner="+(owner==null?"none":owner.getEntryPoint()));
     if(++refs>256)throw new IllegalStateException("API survey bound exceeded");
    }
   }
  }
 }
}
