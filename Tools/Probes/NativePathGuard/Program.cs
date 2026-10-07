using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

// Numeric-only guard. Debugger stops the disposable game before its first save-file open.
internal static class Program
{
    private const uint DebugOnlyThisProcess = 0x00000002;
    private const uint CreateNoWindow = 0x08000000;
    private const uint StartfUseShowWindow = 0x00000001;
    private const uint DbgContinue = 0x00010002;
    private const uint DbgExceptionNotHandled = 0x80010001;
    private const uint PageExecuteReadWrite = 0x40;
    private const int ExceptionDebugEvent = 1;
    private const int CreateProcessDebugEvent = 3;
    private const int ExitProcessDebugEvent = 5;
    private const uint BreakpointException = 0x80000003;
    private const uint Wow64BreakpointException = 0x4000001F;
    private const uint Wow64ContextFull = 0x00010007;
    private const uint CreateFileCallRva = 0x0000B8BF; // age.exe 0x0040B8BF minus image base 0x00400000
    private const int Wow64EbpOffset = 180;
    private const int Wow64EipOffset = 184;
    private const int PathLocalOffset = 0x310; // [EBP-0x310] before CreateFileA

    private static int Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--self-test")
        {
            string console = Path.GetFullPath(Path.Combine(Environment.SystemDirectory, "..", "SysWOW64", "cmd.exe"));
            byte[] image = File.ReadAllBytes(console);
            int peOffset = BitConverter.ToInt32(image, 0x3C);
            uint entryRva = BitConverter.ToUInt32(image, peOffset + 24 + 16);
            return Run(console, Environment.CurrentDirectory, false, entryRva);
        }
        if (args.Length != 3 || args[0] != "--game" || args[2] != "--check-path")
        {
            Console.Error.WriteLine("Usage: NativePathGuard --game <disposable-game-dir> --check-path");
            return 2;
        }
        string game = Path.GetFullPath(args[1]);
        string workspace = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", ".."));
        string expected = Path.Combine(workspace, "Tools", "Artifacts", "NativeTraceSandbox", "Game");
        if (!string.Equals(game.TrimEnd('\\'), expected.TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine("FAIL game directory is not disposable workspace copy");
            return 2;
        }
        string source = Path.Combine(workspace, "Ported Game", "Original Game", "age.exe");
        string target = Path.Combine(game, "age.exe");
        if (!File.Exists(target) || !File.Exists(source) ||
            !SHA256.HashData(File.ReadAllBytes(target)).SequenceEqual(SHA256.HashData(File.ReadAllBytes(source))))
        {
            Console.Error.WriteLine("FAIL disposable executable does not match source");
            return 2;
        }
        if (!string.Equals(Environment.UserName, "CodexSandboxOffline", StringComparison.OrdinalIgnoreCase))
        {
            Console.Error.WriteLine("FAIL wrong Windows account; native process not started");
            return 2;
        }
        return Run(target, game, true, CreateFileCallRva);
    }

    private static int Run(string executable, string workingDirectory, bool guardPath, uint targetRva)
    {
        var startup = new StartupInfo { cb = (uint)Marshal.SizeOf<StartupInfo>(), dwFlags = StartfUseShowWindow, wShowWindow = 0 };
        string command = $"\"{Path.GetFullPath(executable)}\"";
        if (!guardPath) command += " /c exit";
        var commandBuffer = new StringBuilder(command);
        if (!CreateProcessW(Path.GetFullPath(executable), commandBuffer, IntPtr.Zero, IntPtr.Zero,
                false, DebugOnlyThisProcess | CreateNoWindow, IntPtr.Zero, workingDirectory,
                ref startup, out var process))
        {
            throw new Win32Exception(Marshal.GetLastWin32Error(), "CreateProcessW failed");
        }

        IntPtr debugEvent = Marshal.AllocHGlobal(192);
        Stopwatch timer = Stopwatch.StartNew();
        bool armed = false;
        ulong breakpoint = 0;
        try
        {
            while (timer.Elapsed < TimeSpan.FromSeconds(90))
            {
                if (!WaitForDebugEvent(debugEvent, 1000)) continue;
                int kind = Marshal.ReadInt32(debugEvent, 0);
                uint pid = unchecked((uint)Marshal.ReadInt32(debugEvent, 4));
                uint tid = unchecked((uint)Marshal.ReadInt32(debugEvent, 8));
                uint continuation = DbgContinue;
                if (kind == CreateProcessDebugEvent)
                {
                    // DEBUG_EVENT union starts at byte 16 on a 64-bit debugger.
                    ulong imageBase = unchecked((ulong)Marshal.ReadInt64(debugEvent, 40));
                    breakpoint = imageBase + targetRva;
                    byte original = Read(process.hProcess, breakpoint, 1)[0];
                    if (guardPath && original != 0xFF) throw new InvalidOperationException("Unexpected save-path call-site byte");
                    if (original == 0xCC) throw new InvalidOperationException("Target already contains breakpoint");
                    PatchBreakpoint(process.hProcess, breakpoint);
                    armed = true;
                }
                else if (kind == ExceptionDebugEvent)
                {
                    uint exceptionCode = unchecked((uint)Marshal.ReadInt32(debugEvent, 16));
                    ulong exceptionAddress = unchecked((ulong)Marshal.ReadInt64(debugEvent, 32));
                    bool isBreakpoint = exceptionCode == BreakpointException || exceptionCode == Wow64BreakpointException;
                    if (armed && isBreakpoint && exceptionAddress == breakpoint)
                    {
                        uint ebp = GetWow64Register(tid, Wow64EbpOffset);
                        uint eip = GetWow64Register(tid, Wow64EipOffset);
                        if (eip != breakpoint + 1 || (guardPath && ebp < PathLocalOffset))
                            throw new InvalidOperationException("Unexpected breakpoint context");
                        if (!guardPath)
                        {
                            Console.WriteLine("PASS 32-bit breakpoint/context at image entry");
                            return 0;
                        }
                        string savePath = ReadAnsiPath(process.hProcess, ebp - PathLocalOffset);
                        string resolved = Path.GetFullPath(savePath, workingDirectory);
                        string root = Path.GetFullPath(workingDirectory).TrimEnd('\\') + "\\";
                        if (!resolved.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                        {
                            Console.Error.WriteLine("FAIL native save path outside disposable game; file open prevented");
                            return 1;
                        }
                        Console.WriteLine("PASS native save path inside disposable game: " + Path.GetRelativePath(workingDirectory, resolved));
                        return 0;
                    }
                    if (!isBreakpoint) continuation = DbgExceptionNotHandled;
                }
                else if (kind == ExitProcessDebugEvent)
                {
                    Console.Error.WriteLine("FAIL process exited before save-path guard");
                    return 1;
                }
                if (!ContinueDebugEvent(pid, tid, continuation))
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "ContinueDebugEvent failed");
            }
            Console.Error.WriteLine("FAIL timeout before save-path guard");
            return 1;
        }
        finally
        {
            TerminateProcess(process.hProcess, 0);
            Marshal.FreeHGlobal(debugEvent);
            CloseHandle(process.hThread);
            CloseHandle(process.hProcess);
        }
    }

    private static string ReadAnsiPath(IntPtr process, ulong address)
    {
        byte[] bytes = Read(process, address, 256);
        int end = Array.IndexOf(bytes, (byte)0);
        if (end <= 0) throw new InvalidOperationException("Missing save path at call site");
        return Encoding.Default.GetString(bytes, 0, end);
    }

    private static byte[] Read(IntPtr process, ulong address, int count)
    {
        byte[] bytes = new byte[count];
        if (!ReadProcessMemory(process, new IntPtr(unchecked((long)address)), bytes, (nuint)count, out nuint got) || got != (nuint)count)
            throw new Win32Exception(Marshal.GetLastWin32Error(), "ReadProcessMemory failed");
        return bytes;
    }

    private static uint GetWow64Register(uint tid, int offset)
    {
        IntPtr thread = OpenThread(0x001F03FF, false, tid);
        if (thread == IntPtr.Zero) throw new Win32Exception(Marshal.GetLastWin32Error(), "OpenThread failed");
        IntPtr context = Marshal.AllocHGlobal(716);
        try
        {
            Marshal.WriteInt32(context, 0, unchecked((int)Wow64ContextFull));
            if (!Wow64GetThreadContext(thread, context))
                throw new Win32Exception(Marshal.GetLastWin32Error(), "Wow64GetThreadContext failed");
            return unchecked((uint)Marshal.ReadInt32(context, offset));
        }
        finally { Marshal.FreeHGlobal(context); CloseHandle(thread); }
    }

    private static void PatchBreakpoint(IntPtr process, ulong address)
    {
        IntPtr location = new(unchecked((long)address));
        if (!VirtualProtectEx(process, location, 1, PageExecuteReadWrite, out uint oldProtection))
            throw new Win32Exception(Marshal.GetLastWin32Error(), "VirtualProtectEx failed");
        try
        {
            if (!WriteProcessMemory(process, location, [0xCC], 1, out nuint written) || written != 1)
                throw new Win32Exception(Marshal.GetLastWin32Error(), "WriteProcessMemory failed");
            FlushInstructionCache(process, location, 1);
        }
        finally { VirtualProtectEx(process, location, 1, oldProtection, out _); }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct StartupInfo
    {
        public uint cb;
        public string? lpReserved;
        public string? lpDesktop;
        public string? lpTitle;
        public uint dwX, dwY, dwXSize, dwYSize, dwXCountChars, dwYCountChars, dwFillAttribute, dwFlags;
        public ushort wShowWindow, cbReserved2;
        public IntPtr lpReserved2, hStdInput, hStdOutput, hStdError;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ProcessInfo
    {
        public IntPtr hProcess, hThread;
        public uint dwProcessId, dwThreadId;
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CreateProcessW(string applicationName, StringBuilder commandLine, IntPtr processAttributes,
        IntPtr threadAttributes, bool inheritHandles, uint creationFlags, IntPtr environment, string currentDirectory,
        ref StartupInfo startupInfo, out ProcessInfo processInformation);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool WaitForDebugEvent(IntPtr debugEvent, uint milliseconds);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool ContinueDebugEvent(uint processId, uint threadId, uint continueStatus);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool ReadProcessMemory(IntPtr process, IntPtr address, [Out] byte[] buffer, nuint size, out nuint bytesRead);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool WriteProcessMemory(IntPtr process, IntPtr address, byte[] buffer, nuint size, out nuint bytesWritten);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool VirtualProtectEx(IntPtr process, IntPtr address, nuint size, uint newProtection, out uint oldProtection);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool FlushInstructionCache(IntPtr process, IntPtr address, nuint size);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern IntPtr OpenThread(uint desiredAccess, bool inheritHandle, uint threadId);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool Wow64GetThreadContext(IntPtr thread, IntPtr context);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool TerminateProcess(IntPtr process, uint exitCode);
    [DllImport("kernel32.dll", SetLastError = true)] private static extern bool CloseHandle(IntPtr handle);
}
