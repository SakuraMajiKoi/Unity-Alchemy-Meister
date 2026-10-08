#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeResourceCursorTests
{
    private sealed class Handle : ISys4NativeResourceHandle
    {
        internal readonly List<string> Calls = new();
        internal uint Position = 99;
        internal uint ReadCount = 4;
        internal bool ReadStatus = true, CloseStatus = true, ThrowRead;
        internal uint? ForcedSeek;
        internal Action<string>? Observe;
        internal readonly byte[] Header = { 0x4f, 0x67, 0x67, 0x53 }; // Independent OggS format marker.
        private void Call(string value) { Calls.Add(value); Observe?.Invoke(value); }
        public uint Seek(int distance, int origin)
        {
            Call("seek:" + distance + ":" + origin);
            Position = origin == 0 ? unchecked((uint)distance) : unchecked(Position + (uint)distance);
            return ForcedSeek ?? Position;
        }
        public bool Read(byte[] destination, int count, out uint bytesRead)
        {
            Call("read:" + count);
            if (ThrowRead) throw new NotSupportedException("Unknown physical read.");
            bytesRead = ReadCount;
            Array.Copy(Header, destination, Math.Min(4, (int)ReadCount));
            Position = unchecked(Position + ReadCount);
            return ReadStatus;
        }
        public bool Close() { Call("close"); return CloseStatus; }
    }
    internal static void Run(string output)
    {
        var checks = 0;
        void Check(bool v, string why) { checks++; if (!v) throw new InvalidOperationException("Resource374: " + why); }
        var invalidClose = 0; var h = new Handle();
        var entry = new Sys4NativeResourceCursor(h, 8, () => invalidClose++);
        Check(entry.HandlePresent && entry.SavedPosition428 == 8 && entry.Active42C == 0, "explicit known inactive entry");
        h.Observe = call => { if (call == "seek:8:0") Check(entry.Active42C == 1, "Acquire marks active before seek"); };
        Check(ReferenceEquals(entry.Acquire(), h) && h.Position == 8, "Acquire returns same handle at retained position");
        h.Seek(13, 1);
        Check(entry.Release() == 1 && entry.SavedPosition428 == 21 && entry.Active42C == 0, "Release records raw current position and clears active");
        Check(string.Join(",", h.Calls) == "seek:8:0,seek:13:1,seek:0:1", "native cursor call order"); h.Calls.Clear(); h.Observe = null;
        Check(entry.ReadKnownHeader() == 0x5367674fu && entry.SavedPosition428 == 21 && entry.Active42C == 0,
            "header marker with preserved saved position");
        Check(string.Join(",", h.Calls) == "seek:21:0,read:4,seek:-4:1,seek:0:1", "header read rewind then release"); h.Calls.Clear();
        h.ReadStatus = false;
        Check(entry.ReadKnownHeader() == 0x5367674fu, "native ignores ReadFile BOOL when all bytes known"); h.Calls.Clear();
        h.ReadCount = 2;
        var rejected = false; try { entry.ReadKnownHeader(); } catch (NotSupportedException) { rejected = true; }
        Check(rejected && entry.SavedPosition428 == 19 && entry.Active42C == 0,
            "short read does not synthesize bytes and still performs native relative rewind/release");
        Check(string.Join(",", h.Calls) == "seek:21:0,read:4,seek:-4:1,seek:0:1", "short-read path retains cursor sequencing"); h.Calls.Clear();
        h.ReadCount = 4; h.ForcedSeek = uint.MaxValue;
        entry.Acquire();
        Check(entry.Active42C == 1, "seek failure does not abort Acquire");
        entry.Release();
        Check(entry.SavedPosition428 == uint.MaxValue && entry.Active42C == 0, "Release preserves failure DWORD without normalization");
        h.ForcedSeek = null; h.Calls.Clear(); entry.Acquire();
        Check(h.Calls[0] == "seek:-1:0", "raw position retained as signed LONG seek argument");
        h.CloseStatus = false;
        h.Observe = call => { if (call == "close") Check(entry.Active42C == 0 && entry.HandlePresent, "close occurs after release before invalidation"); };
        Check(entry.Close() == 1 && !entry.HandlePresent && entry.SavedPosition428 == 0, "close ignores failed API return then clears handle/position");
        Check(string.Join(",", h.Calls) == "seek:-1:0,seek:0:1,close", "active Close releases then closes");
        Check(entry.Close() == 0 && invalidClose == 1, "invalid close logs zero");
        rejected = false; try { entry.Acquire(); } catch (InvalidOperationException) { rejected = true; }
        Check(rejected, "invalid Acquire throws");
        rejected = false; try { entry.Release(); } catch (InvalidOperationException) { rejected = true; }
        Check(rejected, "invalid Release throws");
        var h2 = new Handle(); var e2 = new Sys4NativeResourceCursor(h2, 3, () => invalidClose++);
        Check(e2.Close() == 1 && string.Join(",", h2.Calls) == "close", "inactive Close does not add release seek");
        var h3 = new Handle(); var e3 = new Sys4NativeResourceCursor(h3, 4, () => invalidClose++);
        rejected = false; try { e3.Release(); } catch (NotSupportedException) { rejected = true; }
        Check(rejected && e3.SavedPosition428 == 4 && h3.Calls.Count == 0, "unknown gate release rejects before mutation");
        h3.ThrowRead = true;
        rejected = false; try { e3.ReadKnownHeader(); } catch (NotSupportedException) { rejected = true; }
        Check(rejected && e3.Active42C == 0, "owned read exception releases gate safely");
        h3.ThrowRead = false;
        Check(e3.ReadKnownHeader() == 0x5367674fu, "gate usable after rejected adapter read");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "native-resource-cursor374-tests.json"), JsonSerializer.Serialize(new {
            status = "PASS", checks, scope = "Identified resource entry acquire/release/close/header cursor protocol with explicit fake handles. No resource allocation/table, Win32/VFS/decoder/Unity audio, persistence or production acceptance."
        }));
        Console.WriteLine("PASS: native resource cursor374 checks=" + checks);
    }
}
