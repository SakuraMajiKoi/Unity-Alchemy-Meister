using System.Runtime.InteropServices;

internal static class ProbeProcessSafety
{
    [DllImport("kernel32.dll")]
    private static extern uint SetErrorMode(uint mode);
    [DllImport("kernel32.dll")]
    private static extern uint GetErrorMode();
    internal static uint CurrentMode=>GetErrorMode();
    internal static void Initialize()
    {
        if(RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            SetErrorMode(0x8003); // Current process: no critical/open-file/GP-fault dialogs.
    }
}
