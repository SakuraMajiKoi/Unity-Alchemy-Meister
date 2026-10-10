using System.Runtime.InteropServices;
using System.Text;

internal static class Worker474
{
    // Owned transport IDs and bounds; not SYS4 opcodes or native timing constants.
    const int Magic = 0x474F4747, Version = 1, Maximum = 1024 * 1024;
    [DllImport("kernel32.dll")] static extern uint SetErrorMode(uint mode);
    static string Root = "";
    static string OwnedPath(string value)
    {
        string path = Path.GetFullPath(value);
        if (!path.StartsWith(Root, StringComparison.OrdinalIgnoreCase)) throw new NotSupportedException("Fixture path outside owned artifact root.");
        return path;
    }
    static int Main(string[] args)
    {
        SetErrorMode(0x8003);
        try
        {
            if (args.Length != 3 || IntPtr.Size != 4) return 2;
            Root = Path.GetFullPath(args[2]).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
            var codec = new CandidateOggCodec382(args[0], int.Parse(args[1]), _ => { });
            using var input = new BinaryReader(Console.OpenStandardInput(), Encoding.UTF8);
            using var output = new BinaryWriter(Console.OpenStandardOutput(), Encoding.UTF8);
            int sequence = 0;
            while (true)
            {
                if (input.ReadInt32() != Magic || input.ReadInt32() != Version || input.ReadInt32() != ++sequence) return 3;
                int operation = input.ReadInt32(), argument = input.ReadInt32(), length = input.ReadInt32();
                if (length < 0 || length > Maximum) return 3;
                byte[] bytes = input.ReadBytes(length); if (bytes.Length != length) return 3;
                using var payload = new BinaryReader(new MemoryStream(bytes), Encoding.UTF8);
                using var response = new MemoryStream(); using var result = new BinaryWriter(response, Encoding.UTF8, true);
                int status = 0; bool released = false;
                try
                {
                    int value = 0;
                    switch (operation)
                    {
                        case 0: value = IntPtr.Size; break;
                        case 1: codec.InitializeSync(); break;
                        case 2: reserved = codec.ReserveInput4096(); break;
                        case 3:
                            if (argument < 0 || argument > 4096 || bytes.Length != argument) throw new NotSupportedException("Input transfer bound.");
                            // Candidate retains the actual reserve token; no new reservation here.
                            if (reserved == null) throw new InvalidOperationException("Input has no reservation.");
                            Buffer.BlockCopy(bytes, 0, reserved, 0, bytes.Length); codec.CommitInput((uint)argument); break;
                        case 4: value = codec.PageOut(); break;
                        case 5: value = codec.PageSerial(); break;
                        case 6: codec.InitializeStream(argument); break;
                        case 7: codec.InitializeInfo(); break;
                        case 8: codec.InitializeComments(); break;
                        case 9: value = codec.PageIn(); break;
                        case 10: value = codec.PacketOut(); break;
                        case 11: value = codec.HeaderIn(); break;
                        case 12: value = codec.Channels; break;
                        case 13: value = unchecked((int)codec.Rate); break;
                        case 14: codec.InitializeSynthesis(); break;
                        case 15: codec.InitializeBlock(); break;
                        case 16: codec.ClearStream(); break;
                        case 17: codec.ClearBlock(); break;
                        case 18: codec.ClearSynthesis(); break;
                        case 19: codec.ClearComments(); break;
                        case 20: codec.ClearInfo(); break;
                        case 21: codec.ResetSync(); break;
                        case 22: codec.ClearSyncStorage(); break;
                        case 23: codec.ConsumeFrames(argument); break;
                        case 24:
                            value = codec.PcmOut(out var samples); result.Write(value); result.Write(samples.Length);
                            foreach (var channel in samples) { result.Write(channel.Length); foreach (float sample in channel) result.Write(sample); }
                            break;
                        case 25: value = codec.Synthesis(); break;
                        case 26: codec.BlockIn(); break;
                        case 27: value = codec.PageEof(); break;
                        case 28: codec.SetOwnedPrecision(argument); break;
                        case 29: value = unchecked((int)codec.ReadWord()); break;
                        case 30: value = unchecked((int)codec.LiveFlags); break;
                        case 31: value = codec.OwnerCount; break;
                        case 32: value = codec.ReadPcmChannel(argument) == IntPtr.Zero ? 0 : 1; break;
                        case 33: value = codec.WriteOwnedFixture(OwnedPath(payload.ReadString())); break;
                        case 34: value = codec.WriteOwnedSignal(OwnedPath(payload.ReadString())); break;
                        case 35: value = codec.WriteSignalReference(OwnedPath(payload.ReadString()), OwnedPath(payload.ReadString()), payload.ReadInt32(), payload.ReadInt32()); break;
                        case 36: value = codec.SignalStateCount; break;
                        case 40: codec.Dispose(); value = codec.RetiredOwnerCount!.Value; released = true; break;
                        default: throw new NotSupportedException("Unknown owned transport operation.");
                    }
                    if (operation != 24) result.Write(value);
                }
                catch (NotSupportedException) { status = 2; response.SetLength(0); }
                catch (InvalidOperationException) { status = 1; response.SetLength(0); }
                if (response.Length > Maximum) return 3;
                output.Write(Magic); output.Write(Version); output.Write(sequence); output.Write(status); output.Write((int)response.Length); output.Write(response.ToArray()); output.Flush();
                if (released) return 0;
            }
        }
        catch { return 4; } // Quiet owned-process failure; never WER dialog or vendor text.
    }
    static byte[]? reserved;
}
