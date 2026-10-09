#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeSoundBankLoadTests
{
    private sealed class Handle : ISys4NativeResourceHandle
    {
        internal readonly List<string> Calls;
        internal uint Signature = 0x5367674f;
        private uint position = 8;
        internal Handle(List<string> calls) { Calls = calls; }
        public uint Seek(int distance, int origin) { Calls.Add("resource:seek:" + distance + ":" + origin); position = origin == 0 ? (uint)distance : unchecked(position + (uint)distance); return position; }
        public bool Read(byte[] destination, int count, out uint bytesRead) { Calls.Add("resource:read:" + count); for (var i = 0; i < 4; i++) destination[i] = (byte)(Signature >> (i * 8)); bytesRead = 4; position += 4; return true; }
        public bool Close() { Calls.Add("resource:close"); return true; }
    }
    private sealed class Channel : ISys4NativeSoundLoadChannel
    {
        internal readonly List<string> Calls;
        private readonly string name;
        internal Action<string>? Observe;
        internal int PrepareResult = 1;
        internal ISys4NativeSoundLoadDecoder? Decoder;
        internal Channel(List<string> calls, string name) { Calls = calls; this.name = name; }
        private void Call(string value) { Calls.Add(name + ":" + value); Observe?.Invoke(value); }
        public int Playing2460 => 0;
        public int Start(int mode) => throw new NotSupportedException();
        public int Stop() => throw new NotSupportedException();
        public int Resume() => throw new NotSupportedException();
        public void SeekTime(int milliseconds) => throw new NotSupportedException();
        public int Refill(int notification) => throw new NotSupportedException();
        public void Destroy() { Call("destroy"); }
        public void AdoptDecoder(ISys4NativeSoundLoadDecoder? decoder) { Call("decoder"); Decoder = decoder; }
        public int PrepareBuffer(object format) { Call("prepare"); return PrepareResult; }
    }
    private sealed class Decoder : ISys4NativeSoundLoadDecoder
    {
        internal readonly List<string> Calls;
        internal object? Format = new object();
        internal Action? Observe;
        internal Decoder(List<string> calls) { Calls = calls; }
        public object? Initialize(Sys4NativeResourceCursor resource) { Calls.Add("decoder:init"); Observe?.Invoke(); return Format; }
    }
    private sealed class Factory : ISys4NativeSoundLoadFactory
    {
        internal readonly List<string> Calls;
        internal readonly Channel New;
        internal readonly Decoder Decoder;
        internal bool NullChannel, NullDecoder;
        internal int PrimaryResult;
        internal Action? ObservePrimary;
        internal Sys4NativeSoundBankGate? Gate;
        internal Factory(List<string> calls) { Calls = calls; New = new Channel(calls, "new"); Decoder = new Decoder(calls); }
        public ISys4NativeSoundLoadChannel? CreateChannel(int channel, Sys4NativeSoundBankGate gate) { Calls.Add("new:create"); Gate = gate; return NullChannel ? null : New; }
        public ISys4NativeSoundLoadDecoder? CreateDecoder(uint signature) { Calls.Add("decoder:create:" + signature.ToString("X8")); return NullDecoder ? null : Decoder; }
        public int SetPrimaryFormat(object format) { Calls.Add("primary:format"); ObservePrimary?.Invoke(); return PrimaryResult; }
        public void ReportPrimaryFormatFailure(int result) { Calls.Add("primary:error:" + result); }
        public void ReportUnknownHeader(uint signature) { Calls.Add("header:error:" + signature.ToString("X8")); }
        public void ReportDecoderFailure() { Calls.Add("decoder:error"); }
    }
    internal static void Run(string output)
    {
        var checks = 0;
        void Check(bool v, string why) { checks++; if (!v) throw new InvalidOperationException("Sound375: " + why); }
        var calls = new List<string>();
        Sys4NativeSoundBankGate? observedGate = null;
        var bank = new Sys4NativeSoundBankProtocol((c, s) => calls.Add("index:error:" + c),
            (c, m) => calls.Add("control:error:" + c),
            (c, v) => { calls.Add("gain:" + c + ":" + v); Check(observedGate != null && observedGate.Counter == 0 && !System.Threading.Monitor.IsEntered(observedGate.Sync), "success gain after counter/gate release"); return -9; });
        // Gain observer is bound to the exact bank gate below, never a second counter.
        observedGate = bank.ReadGate(11);
        var handle = new Handle(calls); var resource = new Sys4NativeResourceCursor(handle, 8, () => calls.Add("resource:invalid"));
        var f = new Factory(calls); var old = new Channel(calls, "old"); bank.AdoptKnownChannel(11, old);
        bank.Disabled538 = 1;
        Check(bank.Load(-1, resource, f) == 1 && !resource.HandlePresent && string.Join(",", calls) == "resource:close", "suppression closes before index/control/channel use"); calls.Clear();
        Check(bank.Load(13, resource, f) == 1 && string.Join(",", calls) == "resource:invalid", "suppressed close result ignored"); calls.Clear();
        bank.Disabled538 = 0;
        handle = new Handle(calls);
        resource = new Sys4NativeResourceCursor(handle, 8, () => calls.Add("resource:invalid"));
        Check(bank.Load(13, resource, f) == 0 && string.Join(",", calls) == "index:error:13" && resource.HandlePresent, "invalid channel retains resource"); calls.Clear();
        Check(bank.Load(11, resource, f) == 0 && string.Join(",", calls) == "control:error:11" && resource.HandlePresent, "unready control leaves existing owners untouched"); calls.Clear();
        var rejected = false; try { bank.Load(-1, resource, f); } catch (NotSupportedException) { rejected = true; }
        Check(rejected && calls.Count == 0, "uncaptured signed negative load rejects before mutation");
        bank.Control408Present = true; f.PrimaryResult = -8;
        old.Observe = value => Check(bank.ReadCounter(11) == 1, "old destructor inside bank gate/counter");
        f.Decoder.Observe = () => Check(bank.ReadCounter(11) == 1 && ReferenceEquals(f.New.Decoder, f.Decoder), "decoder retained before init");
        f.ObservePrimary = () => Check(bank.PrimaryFormatSet414 == 1 && bank.ReadCounter(11) == 1, "primary marker before API call");
        Check(bank.Load(11, resource, f) == 1 && bank.ReadCounter(11) == 0 && resource.SavedPosition428 == 8,
            "successful load ignores primary and gain failures");
        Check(string.Join(",", calls) == "old:destroy,new:create,resource:seek:8:0,resource:read:4,resource:seek:-4:1,resource:seek:0:1,decoder:create:5367674F,new:decoder,decoder:init,primary:format,primary:error:-8,new:prepare,gain:11:10000",
            "literal native replacement/header/format/buffer/gain order");
        Check(ReferenceEquals(f.Gate, bank.ReadGate(11)) && bank.Query(11) == 0, "new channel gets identical gate, load is not playing");
        foreach (var signature in new uint[] { 0x46464952, 0x47474f41 })
        {
            calls.Clear(); handle.Signature = signature; f = new Factory(calls);
            Check(bank.Load(11, resource, f) == 1 && calls.Contains("decoder:create:" + signature.ToString("X8")) && !calls.Contains("primary:format"),
                "remaining native decoder family dispatch, primary once");
        }
        calls.Clear(); handle.Signature = 0x12345678; f = new Factory(calls);
        f.New.Observe = value => { if (value == "destroy") Check(bank.ReadCounter(11) == 1, "failure unload reacquires gate/counter"); };
        Check(bank.Load(11, resource, f) == 0 && bank.Query(11) == 0 && bank.ReadCounter(11) == 0 && resource.HandlePresent,
            "unknown header failure clears channel without inventing resource close");
        Check(string.Join(",", calls).EndsWith("header:error:12345678,new:destroy") && !calls.Contains("decoder:init"), "unknown header then native unload");
        calls.Clear(); handle.Signature = 0x5367674f; f = new Factory(calls); f.Decoder.Format = null;
        Check(bank.Load(11, resource, f) == 0 && calls.Contains("decoder:error") && calls[calls.Count - 1] == "new:destroy" && !calls.Contains("new:prepare"),
            "failed decoder init logs then unloads after gate release");
        calls.Clear(); f = new Factory(calls); f.New.PrepareResult = 0;
        Check(bank.Load(11, resource, f) == 0 && calls.Contains("new:prepare") && calls[calls.Count - 1] == "new:destroy" && !calls.Contains("gain:11:10000"),
            "failed buffer setup unloads, no gain");
        calls.Clear(); f = new Factory(calls); f.New.PrepareResult = -7;
        Check(bank.Load(11, resource, f) == 1 && calls[calls.Count - 1] == "gain:11:10000", "nonzero buffer result means native success, return normalized1");
        calls.Clear(); f = new Factory(calls); f.NullChannel = true;
        rejected = false; try { bank.Load(11, resource, f); } catch (NotSupportedException) { rejected = true; }
        Check(rejected && bank.ReadCounter(11) == 0 && bank.Query(11) == 0 && calls.Contains("decoder:create:5367674F"),
            "null channel allocation stored before header/decoder, uncaptured dereference rejects");
        calls.Clear(); handle.Signature = 0x12345678; f = new Factory(calls); f.NullChannel = true;
        Check(bank.Load(11, resource, f) == 0 && bank.ReadCounter(11) == 0 && bank.Query(11) == 0 &&
            string.Join(",", calls) == "new:create,resource:seek:8:0,resource:read:4,resource:seek:-4:1,resource:seek:0:1,header:error:12345678",
            "null replacement with unknown header follows diagnosed cleanup, no decoder dereference or destruction");
        handle.Signature = 0x5367674f;
        calls.Clear(); f = new Factory(calls); f.NullDecoder = true;
        rejected = false; try { bank.Load(11, resource, f); } catch (NotSupportedException) { rejected = true; }
        Check(rejected && bank.ReadCounter(11) == 0 && calls[calls.Count - 1] == "new:decoder" && f.New.Decoder == null,
            "null decoder retained before uncaptured init dereference rejects");
        // A failed first format still marks the primary setup attempted once.
        var freshCalls = new List<string>(); var fresh = new Sys4NativeSoundBankProtocol((c, s) => {}, (c, m) => {}, (c, v) => 1);
        fresh.Control408Present = true; var freshFactory = new Factory(freshCalls); freshFactory.New.PrepareResult = 0;
        Check(fresh.Load(0, resource, freshFactory) == 0 && fresh.PrimaryFormatSet414 == 1 && fresh.Query(0) == 0,
            "first format marker survives failed secondary setup");
        Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output, "native-sound-load375-tests.json"), JsonSerializer.Serialize(new {
            status = "PASS", checks, scope = "Native shared bank replacement/header/decoder/first format/setup/failure cleanup protocol with explicit fake factory/format/handle/gain owners. No actual codec/physical audio/VFS allocation/persistence/production acceptance."
        }));
        Console.WriteLine("PASS: native Sound load375 checks=" + checks);
    }
}
