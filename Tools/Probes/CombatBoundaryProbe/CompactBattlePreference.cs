using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CompactBattlePreference
{
    internal static void Configure(GameSession session,IReadOnlyVfs vfs,string output)
    {
        var configuration=session.StartConfiguration();
        Apply(configuration.Vm,vfs,output);
        session.ReturnToTitle();
    }
    internal static void Apply(Sys4Vm vm,IReadOnlyVfs vfs,string output)
    {
        // CONFIG1 authored bit0 setter and following current-data store. Apply
        // only their proven preference result to a disposable replay session.
        // Do not touch debug/test battle mode global1372DA or skip BTL opcodes.
        var bytes=vfs.ReadAllBytes("CONFIG1.BIN");var document=Sys4ScriptParser.Parse(bytes);
        var rows=document.Instructions;var index=Enumerable.Range(0,rows.Count).Single(n=>rows[n].Opcode==0x135&&rows[n].Arguments[0].Type==3&&rows[n].Arguments[0].RawValue==0x321D&&rows[n].Arguments[1].RawValue==0);
        var setting=rows[index];var store=rows[index+1];
        if(store.Opcode!=0x1A2||store.Arguments[0].Type!=3||store.Arguments[0].RawValue!=0x321D)throw new InvalidOperationException("Authored combat preference store differs");
        var before=vm.TryGetGlobalInteger(0x321D,out var value)?value:0;
        var clone=new Sys4Vm();clone.SetGlobalInteger(0x321D,before);
        var end=store.ByteOffset+4+store.Arguments.Count*8;
        var script=new Sys4Script(Sys4Header.Parse(bytes),new[]{setting,store,new Sys4Instruction(end,2,"synthetic-preference-fragment-terminal",Array.Empty<Sys4Argument>())},end+4);
        clone.StartRootScript(script,"isolated-authored-CONFIG1-preference");var trace=clone.StepFrame();
        if(trace.StopReason!=Sys4VmStopReason.Completed||!clone.TryGetGlobalInteger(0x321D,out var after)||after!=(before|1))throw new InvalidOperationException("Combat animation preference did not follow authored bit0 setter");
        vm.ApplyPreferenceGlobalDataSnapshot(clone.CapturePreferenceGlobalDataSnapshot());
        File.WriteAllText(Path.Combine(output,"compact-preference.json"),JsonSerializer.Serialize(new{scope="disposable-probe-only:authored-CONFIG1-bit0:not-shipping-default:not-debug-mode",before,after,sourceSha256=Convert.ToHexString(SHA256.HashData(bytes)),setter=$"0x{setting.ByteOffset:X}",store=$"0x{store.ByteOffset:X}"},new JsonSerializerOptions{WriteIndented=true}));
    }
}
