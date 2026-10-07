using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;

internal static class TargetDeviceCreationTests
{
    internal static void DescribeFailure(string output)
    {
        var process=Process.GetCurrentProcess();
        var modules=process.Modules.Cast<ProcessModule>()
            .Where(m=>m.ModuleName.Contains("d3d",StringComparison.OrdinalIgnoreCase)||m.ModuleName.Contains("sys4_target",StringComparison.OrdinalIgnoreCase))
            .Select(m=>new {path=m.FileName,sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(m.FileName)))}).ToArray();
        File.WriteAllText(Path.Combine(output,"device-failure-context.json"),JsonSerializer.Serialize(new{
            architecture=RuntimeInformation.ProcessArchitecture.ToString(),apartment=Thread.CurrentThread.GetApartmentState().ToString(),
            session=process.SessionId,modules},new JsonSerializerOptions{WriteIndented=true}));
    }
    internal static void RunAfterOracle(string root,string oracle)
    {
        var packet=File.ReadAllBytes(Path.Combine(oracle,"selected-clocks.bin"));var count=packet.Length/20;
        var states=File.ReadAllBytes(Path.Combine(oracle,"x86/repeat-0/states.bin"));
        var expected=Enumerable.Range(0,3).Select(l=>File.ReadAllBytes(Path.Combine(oracle,$"x86/repeat-0/level-{l}.rgba"))).ToArray();
        if(packet.Length%20!=0||count!=1258||states.Length!=count*20||expected.Any(e=>e.Length!=count*1024))throw new InvalidOperationException("Incomplete worker oracle");
        RunPrepared(Path.Combine(root,"Ported Game/Assets/Plugins/x86_64/sys4_target_raster.dll"),false);
        GC.KeepAlive(expected);GC.KeepAlive(states);GC.KeepAlive(packet);
    }
    internal static void RunPrepared(string path,bool preload)
    {
        var library=preload?NativeLibrary.Load(Path.GetFullPath(path)):IntPtr.Zero;
        var result="PASS";var flags=0;
        try
        {
            using var raster=new Sys4PreparedTargetRaster();flags=raster.CreationFlags;
        }
        catch(Exception error){result=error.Message;Environment.ExitCode=2;}
        finally
        {
            var modules=Process.GetCurrentProcess().Modules.Cast<ProcessModule>()
                .Where(m=>m.ModuleName.Contains("d3d",StringComparison.OrdinalIgnoreCase)||m.ModuleName.Contains("sys4_target",StringComparison.OrdinalIgnoreCase))
                .Select(m=>new {path=m.FileName,sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(m.FileName)))}).ToArray();
            Console.WriteLine(JsonSerializer.Serialize(new{result,flags,preload,architecture=RuntimeInformation.ProcessArchitecture.ToString(),
                apartment=Thread.CurrentThread.GetApartmentState().ToString(),session=Process.GetCurrentProcess().SessionId,modules},new JsonSerializerOptions{WriteIndented=true}));
            if(library!=IntPtr.Zero)NativeLibrary.Free(library);
        }
    }
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int Create(out IntPtr context);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int Stage();
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int Flags(IntPtr context);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate void Destroy(IntPtr context);
    internal static void Run(string path)
    {
        var library=NativeLibrary.Load(Path.GetFullPath(path));
        IntPtr context=IntPtr.Zero;
        Destroy? destroy=null;
        try
        {
            var create=Marshal.GetDelegateForFunctionPointer<Create>(NativeLibrary.GetExport(library,"sys4_target_create"));
            var stage=Marshal.GetDelegateForFunctionPointer<Stage>(NativeLibrary.GetExport(library,"sys4_target_initialization_stage"));
            var flags=Marshal.GetDelegateForFunctionPointer<Flags>(NativeLibrary.GetExport(library,"sys4_target_device_flags"));
            destroy=Marshal.GetDelegateForFunctionPointer<Destroy>(NativeLibrary.GetExport(library,"sys4_target_destroy"));
            var result=create(out context);
            var modules=Process.GetCurrentProcess().Modules.Cast<ProcessModule>()
                .Where(m=>m.ModuleName.Contains("d3d",StringComparison.OrdinalIgnoreCase)||m.ModuleName.Contains("sys4_target",StringComparison.OrdinalIgnoreCase))
                .Select(m=>new {path=m.FileName,sha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(m.FileName)))}).ToArray();
            Console.WriteLine(JsonSerializer.Serialize(new {result=$"0x{unchecked((uint)result):X8}",stage=stage(),flags=flags(context),architecture=RuntimeInformation.ProcessArchitecture.ToString(),apartment=Thread.CurrentThread.GetApartmentState().ToString(),modules},new JsonSerializerOptions {WriteIndented=true}));
            if(context!=IntPtr.Zero){destroy(context);context=IntPtr.Zero;}
            Environment.ExitCode=result<0?2:0;
        }
        finally
        {
            if(context!=IntPtr.Zero)destroy?.Invoke(context);
            NativeLibrary.Free(library);
        }
    }
}
