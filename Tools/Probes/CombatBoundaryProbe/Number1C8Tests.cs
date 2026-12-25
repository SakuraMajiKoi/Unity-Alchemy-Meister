using System.Reflection;
using Kamidori.Runtime;
using Kamidori.Scripting;

// Opcode 0x1C8 (0042CB10): progress 5, "%d" of operand 2 into the string of operand 1, and the admission of such a
// text when 0x204 draws it later. The format bytes 25 64 00 are the data at 00577240 of the pinned image.
internal static class Number1C8Tests
{
    private const BindingFlags Any=BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public;
    internal static void Run()
    {
        int checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidDataException("Number1C8: "+why);}
        var vm=new Sys4Vm();var run=typeof(Sys4Vm).GetMethod("TryExecuteInstruction",Any)!;string Call(uint op,params Sys4Argument[] a){var call=new object?[]{null,new Sys4Instruction(60,op,"single",a),null,null};return(bool)run.Invoke(vm,call)!?"":call[3] as string??"no reason";}
        string Text(uint k)=>((System.Collections.IDictionary)typeof(Sys4Vm).GetField("_globalStrings",Any)!.GetValue(vm)!)[k] as string??"none";
        foreach(var(value,text)in new[]{(0,"0"),(5,"5"),(-1,"-1"),(1000,"1000"),(int.MaxValue,"2147483647"),(int.MinValue,"-2147483648")})
        {
            Check(Call(0x1C8,new(5,7),new(0,unchecked((uint)value)))==""&&Text(7)==text&&vm.EntryControlState.Progress==5,"literal "+value+" gives "+Text(7));
            vm.SetGlobalInteger(9,value);Check(Call(0x1C8,new(5,8),new(3,9))==""&&Text(8)==text,"variable "+value+" gives "+Text(8));
        }
        string before=Text(7);Check(Call(0x1C8,new(0,7),new(0,1))!=""&&Call(0x1C8,new Sys4Argument(5,7))!=""&&Text(7)==before,"a wrong destination or count is refused and writes nothing");
        const char Wide=Sys4CanonicalDirectText.IntegerSlot,Plain=Sys4CanonicalDirectText.PlainSlot965;var t=new Sys4PreparedNativeDirectText.PreparedNumericTemplates(new[]{"Cost +"+Plain,"x"+Wide+"y"+Plain},Wide,Plain);
        bool Fits(int n,string s)=>Sys4PreparedNativeDirectText.Matches(t.Parts[n],t.Plain965[n],0,s,0);string W(int n)=>Sys4NativeOperandText.IntegerText(n);
        foreach(string s in new[]{"Cost +5","Cost +0","Cost +-3","Cost +2147483647","Cost +-2147483648"})Check(Fits(0,s),"admits "+s);
        foreach(string s in new[]{"Cost +","Cost +05","Cost +-","Cost +-0","Cost +2147483648","Cost +5 ","Cost +"+W(5),"cost +5"})Check(!Fits(0,s),"refuses "+s);
        Check(Fits(1,"x"+W(12)+"y34")&&!Fits(1,"x12y34")&&!Fits(1,"x"+W(12)+"y"+W(34)),"both widths keep their own slot");
        Console.WriteLine("PASS965_NUMBER_TEXT checks="+checks);
    }
}
