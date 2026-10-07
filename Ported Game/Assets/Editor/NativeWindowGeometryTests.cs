using System;
using System.IO;
using Kamidori.Scripting;
internal static class NativeWindowGeometryTests
{
    private static bool SnapshotValue(uint retained,float value)
    {
        // Disabled/unknown-mode fixtures retain arbitrary raw words, including
        // signaling NaNs. Mono may quiet them on a float-field copy. Raw32-word
        // retention remains exact; pivot arithmetic rejects either NaN form.
        if((retained&0x7f800000u)==0x7f800000u&&(retained&0x7fffffu)!=0)return float.IsNaN(value);
        return unchecked((uint)BitConverter.SingleToInt32Bits(value))==retained;
    }
    internal static void Run(string fixture,string output,Sys4NativeWindowPrecision precision=Sys4NativeWindowPrecision.Single24)
    {
        var input=File.ReadAllBytes(Path.Combine(fixture,"input.bin"));
        var oracle=File.ReadAllBytes(Path.Combine(fixture,precision==Sys4NativeWindowPrecision.Double53?"repeat-53-0.bin":"repeat-0.bin"));
        var count=BitConverter.ToInt32(input,0);var checks=0;
        if(count<1||input.Length!=4+136*count||oracle.Length!=4+128*count||BitConverter.ToInt32(oracle,0)!=count)
            throw new InvalidOperationException("Incomplete retained geometry oracle.");
        void Check(bool ok,string message){checks++;if(!ok)throw new InvalidOperationException("Native geometry: "+message);}
        var retained=new uint[32];
        for(var row=0;row<count;row++)
        {
            var at=4+136*row;
            for(var n=0;n<32;n++)retained[n]=BitConverter.ToUInt32(input,at+4*n);
            var state=new Sys4NativeWindowState(retained,precision);
            state.Update(BitConverter.ToInt32(input,at+128),BitConverter.ToInt32(input,at+132));
            for(var n=0;n<32;n++)Check(state.Word(n)==BitConverter.ToUInt32(oracle,4+128*row+4*n),"retained word"+n+" row"+row);
            var window=state.Snapshot();
            Check(window.Offset490==unchecked((int)state.Word(10))&&window.Offset494==unchecked((int)state.Word(11))&&
                window.Mode48C==unchecked((int)state.Word(9))&&window.Flag488==unchecked((int)state.Word(8))&&
                SnapshotValue(state.Word(14),window.Factor4E0)&&SnapshotValue(state.Word(15),window.Factor4E4),"single retained geometry snapshot");
        }
        retained=new uint[32];retained[0]=1024;retained[1]=576;retained[4]=1;retained[9]=2;
        var active=new Sys4NativeWindowState(retained,precision);active.Update(1440,900);
        var rejected=false;try{active.Update(0,900);}catch(NotSupportedException){rejected=true;}
        Check(rejected&&active.Word(5)==1440&&active.Word(6)==900,"unproved size rejects before mutation");
        rejected=false;try{active.Update(16777217,900);}catch(NotSupportedException){rejected=true;}
        Check(rejected&&active.Word(5)==1440,"unproved integer conversion domain rejects");
        retained[0]=3;Check(active.Word(0)==1024,"caller retained words cloned");
        // Exercise repeated live updates and snapshot publication, not fixture setup.
        for(var n=0;n<1000;n++){active.Update(1440,900);active.Snapshot();}
        var allocated=GC.GetAllocatedBytesForCurrentThread();
        for(var n=0;n<10000;n++){active.Update(1440,900);active.Snapshot();}
        allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;Check(allocated==0,"prewarmed update/snapshot allocation");
        File.WriteAllText(Path.Combine(output,precision==Sys4NativeWindowPrecision.Double53?"native-window-geometry-53-tests.json":"native-window-geometry-tests.json"),"{\"status\":\"PASS\",\"checks\":"+checks+",\"cases\":"+count+",\"allocationBytes\":"+allocated+",\"scope\":\"Shared retained numeric geometry all modes; no physical window/settings/native-video/FPS acceptance\"}");
    }
}
