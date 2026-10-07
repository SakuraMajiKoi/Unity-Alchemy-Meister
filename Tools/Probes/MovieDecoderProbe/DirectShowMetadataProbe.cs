using System.Runtime.InteropServices;
using Kamidori.Runtime;
using Kamidori.Vfs;

// Independent platform metadata comparison, not original SYS4433 execution.
// Graph remains stopped. No Run/Pause call, decoded image, sound or window show.
internal static class DirectShowMetadataProbe
{
    [DllImport("ole32.dll")] private static extern int CoInitializeEx(IntPtr reserved,uint mode);
    [DllImport("ole32.dll")] private static extern void CoUninitialize();
    [DllImport("ole32.dll")] private static extern int CoCreateInstance(ref Guid clsid,IntPtr outer,uint context,ref Guid iid,out IntPtr instance);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int RenderFile(IntPtr self,IntPtr bstr);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int GetDouble(IntPtr self,out double value);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int PutLong(IntPtr self,int value);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int GetLong(IntPtr self,out int value);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] private delegate int GetState(IntPtr self,int timeout,out int value);
    private static T Method<T>(IntPtr pointer,int slot) where T : Delegate =>
        Marshal.GetDelegateForFunctionPointer<T>(Marshal.ReadIntPtr(Marshal.ReadIntPtr(pointer),slot*IntPtr.Size));
    private static void Require(int result) { if (result < 0) Marshal.ThrowExceptionForHR(result); }
    internal static object Read(VfsEntry entry,string output)
    {
        IntPtr control=IntPtr.Zero,position=IntPtr.Zero,window=IntPtr.Zero,bstr=IntPtr.Zero;
        var initialized = CoInitializeEx(IntPtr.Zero,0);
        try
        {
            Require(initialized);
            var clsid = new Guid("e436ebb3-524f-11ce-9f53-0020af0ba770");
            var controlId = new Guid("56a868b1-0ad4-11ce-b03a-0020af0ba770");
            Require(CoCreateInstance(ref clsid,IntPtr.Zero,1,ref controlId,out control));
            var windowId = new Guid("56a868b4-0ad4-11ce-b03a-0020af0ba770");
            Require(Marshal.QueryInterface(control,ref windowId,out window));
            Method<PutLong>(window,13)(window,0); // Before connection: NOT_CONNECTED is expected.
            var path = VfsMediaCache.Materialize(entry,Path.Combine(output,"MetadataCache"));
            bstr = Marshal.StringToBSTR(path);
            Require(Method<RenderFile>(control,11)(control,bstr));
            Require(Method<PutLong>(window,13)(window,0));
            Require(Method<GetLong>(window,20)(window,out var visible));
            Require(Method<GetState>(control,10)(control,0,out var state));
            if (visible != 0 || state != 0) throw new InvalidOperationException("Metadata graph must remain stopped and invisible.");
            var positionId = new Guid("56a868b2-0ad4-11ce-b03a-0020af0ba770");
            Require(Marshal.QueryInterface(control,ref positionId,out position));
            Require(Method<GetDouble>(position,7)(position,out var duration));
            Require(Method<GetDouble>(position,9)(position,out var current));
            Require(Method<GetDouble>(position,10)(position,out var stop));
            return new {status="available",durationSeconds=duration,currentSeconds=current,stopSeconds=stop,state,visible,
                scope="standalone-x64-default-DirectShow-graph:not-SYS4433-custom-source:no-run:no-pause:no-capture"};
        }
        catch(Exception exception) { return new {status="unavailable",error=exception.Message,scope="metadata-only"}; }
        finally
        {
            if (bstr != IntPtr.Zero) Marshal.FreeBSTR(bstr);
            if (window != IntPtr.Zero) Marshal.Release(window);
            if (position != IntPtr.Zero) Marshal.Release(position);
            if (control != IntPtr.Zero) Marshal.Release(control);
            if (initialized >= 0) CoUninitialize();
        }
    }
}
