using System.Text;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Runtime;
using Kamidori.Vfs;
internal static class NativeSoundPreferences726Tests
{
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);int checks=0;
        void Check(bool yes,string why){if(!yes)throw new InvalidDataException("Preferences726: "+why);checks++;}
        void Refuse(Action a,string why){try{a();}catch(Exception e)when(e is ArgumentException or InvalidOperationException or NotSupportedException or InvalidDataException){checks++;return;}throw new InvalidDataException("Expected refusal: "+why);}
        string[] keys={"Sound","UseDirectSound","UseDirectSoundEmuration","DirectSoundCooperativeLevel"};
        Sys4NativeSoundInput724 Input(int[] values,string? omit=null)
        {string text="[sound]\n"+string.Join("",keys.Select((key,n)=>key==omit?"":key+"="+values[n].ToString(System.Globalization.CultureInfo.InvariantCulture)+"\n"));return Sys4NativeSoundInput724.Read(Sys4NativeSettings710.Read(Encoding.ASCII.GetBytes(text)));}
        foreach(string key in keys)Refuse(()=>Sys4NativeSoundPreferences.FromCompleteStoredInput726(Input(new[]{1,1,1,1},key)),"no implicit first-run fallback");
        foreach(int value in new[]{int.MinValue,-1,0,1,2,int.MaxValue})for(int slot=0;slot<4;slot++)
        {
            int[] expected={1,1,1,1};expected[slot]=value;var got=Sys4NativeSoundPreferences.FromCompleteStoredInput726(Input(expected));
            Check(new[]{got.Sound,got.UseDirectSound,got.UseDirectSoundEmuration,got.CooperativeLevel}.SequenceEqual(expected),"exact signed registered preference, no normalization");
        }
        var legacy=Sys4NativeSoundPreferences.Resolve(_=>null);Check(legacy.Sound==1&&legacy.UseDirectSound==1&&legacy.UseDirectSoundEmuration==1&&legacy.CooperativeLevel==1,"registered defaults remain explicit legacy profile");
        var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));byte[] authored=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();
        foreach(string key in keys)Refuse(()=>new Sys4CanonicalSoundHost(vfs,authored,"unopened","unopened","unopened",IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,Input(new[]{1,1,1,1},key)),"host refuses incomplete input before native allocations/worker paths");
        foreach(int value in new[]{int.MinValue,-1,0,2,int.MaxValue})for(int slot=0;slot<4;slot++)
        {int[] tuple={1,1,1,1};tuple[slot]=value;Refuse(()=>new Sys4CanonicalSoundHost(vfs,authored,"unopened","unopened","unopened",IntPtr.Zero,true,true,Sys4NativePcmPrecision.Single24,Input(tuple)),"unsupported physical profile refused before fallback/allocation");}
        string physical=Path.Combine(output,"physical-original-preferences");Directory.CreateDirectory(physical);NativeSoundStartup725Tests.Run(root,physical,storedBoot726:true);
        File.WriteAllText(Path.Combine(output,"result.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED",checks,physicalResult="physical-original-preferences/result.json",scope="Explicit four-present boot preference input consumed by canonical Sound;native registered/default/authored/persisted order audited separately. Missing/unsupported physical profiles refused;no full configuration/fade/load adoption/readiness acceptance."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine($"PASS preferences726: {checks} pure/admission checks plus two actual muted original-preference Sound/PCM samples.");
    }
}
