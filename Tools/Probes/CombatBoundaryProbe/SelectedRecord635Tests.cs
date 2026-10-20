using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Device-independent subset of 331. No raster, source decode, clock aging or
// authority transfer: this isolates a reusable resume prerequisite from D3D.
internal static class SelectedRecord635Tests
{
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);
        var save=Path.Combine(root,"Ported Game/Saves/QUICKSAVE.KPS");
        var before=SHA256.HashData(File.ReadAllBytes(save));
        if(Convert.ToHexString(before)!="00E2E487EC7F848852DD70E0958ED84624AED21071D4CA55BE6861EDBDA156C2")
            throw new InvalidOperationException("Selected FIELD fixture changed");
        var path=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativePrefixOwnership300Targets/repeat-0/native-prefix-ownership-inventory.json");
        var bytes=File.ReadAllBytes(path);
        if(Convert.ToHexString(SHA256.HashData(bytes))!="B560E4DA99FE9EE75F95A9CDD05EAF1B222E03839022ADC542260D09FBCB6736")
            throw new InvalidOperationException("Pinned ownership inventory changed");
        using var inventory=JsonDocument.Parse(bytes);
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vm=new Sys4Vm();var rng=vm.RandomState;
        var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);
        var records=new Sys4NativeRecordRegistry(manager);
        var view=new Sys4NativeConfiguredViewState(manager);
        var prior=TitleAssetResolver.WorkspaceRoot;var watch=Stopwatch.StartNew();
        try
        {
            var binding=new NativeJoinedRawBinding(root,vfs,inventory.RootElement.GetProperty("events").EnumerateArray().ToArray(),vm,records,true,view,true);
            var digest=binding.Finish();
            if(vm.RandomState!=rng||!SHA256.HashData(File.ReadAllBytes(save)).SequenceEqual(before))
                throw new InvalidOperationException("Cold reconstruction changed RNG or selected fixture");
            File.WriteAllText(Path.Combine(output,"selected-record635.json"),JsonSerializer.Serialize(new{
                status="PASS",binding.Checks,binding.CommandCount,binding.ControlCommands,binding.ViewCommands,
                records=records.Count,recordSha256=digest,viewSha256=binding.ViewSha256,
                elapsedMilliseconds=watch.Elapsed.TotalMilliseconds,
                scope="Device-independent 331 record/view/control reconstruction, independent raw299/control330 inventories and separate full-VM dispatch. Cold/unaged only; distinct diagnostic VM, no source/pixel reconstruction, native-clock history, gameplay authority transfer, live input, Unity or user acceptance. Selected checkpoint unchanged."}));
            Console.WriteLine($"PASS {binding.Checks} cold selected-record checks; {binding.CommandCount} commands, {records.Count} records");
        }
        finally{TitleAssetResolver.WorkspaceRoot=prior;}
    }
}
