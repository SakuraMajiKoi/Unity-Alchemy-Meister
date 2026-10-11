using System;
using System.Runtime.InteropServices;

// Independent probe-side oracle for 4590D0 ruby extents: its own DPI-unaware DISPLAY information DC and font,
// GetTextExtentPoint32A cross-checked against GetTextExtentExPointA. Shares no code with Sys4PreparedNativeFont.
internal static class RubyExtentOracle
{
    internal static (int Cx,int Cy) Measure(byte[] logFont,byte[] ansi)
    {
        if(logFont.Length!=60)throw new ArgumentException("LOGFONTA is 60 bytes");
        var previousDpi=SetThreadDpiAwarenessContext(new IntPtr(-1));
        if(previousDpi==IntPtr.Zero)throw new InvalidOperationException("DPI-unaware context unavailable");
        var dc=IntPtr.Zero;var font=IntPtr.Zero;var old=IntPtr.Zero;
        try
        {
            dc=CreateICA("DISPLAY",IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);if(dc==IntPtr.Zero)throw new InvalidOperationException("CreateICA failed");
            font=CreateFontIndirectA(logFont);if(font==IntPtr.Zero)throw new InvalidOperationException("CreateFontIndirectA failed");
            old=SelectObject(dc,font);
            var size=new int[2];if(!GetTextExtentPoint32A(dc,ansi,ansi.Length,size))throw new InvalidOperationException("GetTextExtentPoint32A failed");
            var ex=new int[2];if(!GetTextExtentExPointA(dc,ansi,ansi.Length,0,IntPtr.Zero,IntPtr.Zero,ex))throw new InvalidOperationException("GetTextExtentExPointA failed");
            if(ex[0]!=size[0]||ex[1]!=size[1])throw new InvalidOperationException("GDI extent APIs disagree");
            return (size[0],size[1]);
        }
        finally
        {
            if(old!=IntPtr.Zero)SelectObject(dc,old);if(font!=IntPtr.Zero)DeleteObject(font);if(dc!=IntPtr.Zero)DeleteDC(dc);
            SetThreadDpiAwarenessContext(previousDpi);
        }
    }
    [DllImport("user32.dll")] private static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);
    [DllImport("gdi32.dll",CharSet=CharSet.Ansi)] private static extern IntPtr CreateICA(string driver,IntPtr device,IntPtr output,IntPtr init);
    [DllImport("gdi32.dll")] private static extern IntPtr CreateFontIndirectA(byte[] logFont);
    [DllImport("gdi32.dll")] private static extern IntPtr SelectObject(IntPtr dc,IntPtr obj);
    [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr obj);
    [DllImport("gdi32.dll")] private static extern bool DeleteDC(IntPtr dc);
    [DllImport("gdi32.dll")] private static extern bool GetTextExtentPoint32A(IntPtr dc,byte[] text,int count,[Out] int[] size);
    [DllImport("gdi32.dll")] private static extern bool GetTextExtentExPointA(IntPtr dc,byte[] text,int count,int maxExtent,IntPtr fit,IntPtr dx,[Out] int[] size);
}
