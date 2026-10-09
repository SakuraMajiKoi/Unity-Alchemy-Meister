#nullable enable
using System;
using System.IO;
using System.Runtime.InteropServices;
using Kamidori.Scripting;

// Explicit x86 public codec candidate, probe only. Not an installed producer.
internal sealed class CandidateOggCodec382 : ISys4NativeOggDecodeCodec, IDisposable
{
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate IntPtr Create(int precision);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int Release(IntPtr owner);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int Call(IntPtr owner, int operation, int argument);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate IntPtr Input(IntPtr owner);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate IntPtr Channel(IntPtr owner,int channel);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int Fixture([MarshalAs(UnmanagedType.LPStr)]string path);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate uint Word();
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int Owners();
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate uint Flags(IntPtr owner);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int Precision(IntPtr owner,int bits);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate int Reference([MarshalAs(UnmanagedType.LPStr)]string input,[MarshalAs(UnmanagedType.LPStr)]string output,int initBits,int decodeBits);
    private readonly IntPtr library;
    private IntPtr owner;
    private readonly Call call;
    private readonly Release release;
    private readonly Input input;
    private readonly Channel channel;
    private readonly Fixture fixture;
    private readonly Word word;
    private readonly Owners owners;
    private readonly Flags flags;
    private readonly Action<string> diagnostic;
    private Sys4NativePcmPrecision precision;
    private readonly Precision setPrecision;
    private readonly Fixture signalFixture;
    private readonly Reference signalReference;
    private readonly Owners signalStates;
    private readonly byte[] scratch = new byte[4096];
    internal CandidateOggCodec382(string path, int bits, Action<string> diagnostic)
    {
        if(IntPtr.Size!=4 || (bits!=24&&bits!=53))throw new NotSupportedException("Candidate requires explicit x86 codec precision.");
        this.diagnostic=diagnostic??throw new ArgumentNullException(nameof(diagnostic));
        precision=bits==24?Sys4NativePcmPrecision.Single24:Sys4NativePcmPrecision.Double53;
        library=NativeLibrary.Load(Path.GetFullPath(path));
        try{
            T Export<T>(string name) where T:Delegate => Marshal.GetDelegateForFunctionPointer<T>(NativeLibrary.GetExport(library,name));
            call=Export<Call>("kc_call");release=Export<Release>("kc_release");input=Export<Input>("kc_input");channel=Export<Channel>("kc_pcm_channel");
            fixture=Export<Fixture>("kc_fixture");word=Export<Word>("kc_word");owners=Export<Owners>("kc_owners");flags=Export<Flags>("kc_flags");
            setPrecision=Export<Precision>("kc_precision");signalFixture=Export<Fixture>("kc_signal_fixture");signalReference=Export<Reference>("kc_signal_reference");
            signalStates=Export<Owners>("kc_signal_states");
            owner=Export<Create>("kc_create")(bits);if(owner==IntPtr.Zero)throw new InvalidOperationException("Candidate owner allocation failed.");
        }catch{NativeLibrary.Free(library);throw;}
    }
    private void RequireAlive(){if(owner==IntPtr.Zero)throw new ObjectDisposedException(nameof(CandidateOggCodec382));}
    private int Invoke(int operation,int argument=0){RequireAlive();int value=call(owner,operation,argument);if(value==-20000)throw new NotSupportedException("Candidate codec capability/phase uncaptured.");return value;}
    internal int? RetiredOwnerCount {get;private set;}
    internal uint ReadWord(){RequireAlive();return word();}
    internal uint LiveFlags{get{RequireAlive();return flags(owner);}}
    internal int OwnerCount{get{RequireAlive();return owners();}}
    internal int WriteOwnedFixture(string path){RequireAlive();return fixture(Path.GetFullPath(path));}
    internal IntPtr ReadPcmChannel(int index){RequireAlive();return channel(owner,index);}
    internal void SetOwnedPrecision(int bits){RequireAlive();if(setPrecision(owner,bits)!=1)throw new NotSupportedException("Candidate requires explicit24/53 precision.");precision=bits==24?Sys4NativePcmPrecision.Single24:Sys4NativePcmPrecision.Double53;}
    internal int WriteOwnedSignal(string path){RequireAlive();return signalFixture(Path.GetFullPath(path));}
    internal int WriteSignalReference(string source,string output,int initBits,int decodeBits){RequireAlive();return signalReference(Path.GetFullPath(source),Path.GetFullPath(output),initBits,decodeBits);}
    internal int SignalStateCount{get{RequireAlive();return signalStates();}}
    public void InitializeSync(){Invoke(1);}
    public byte[] ReserveInput4096(){Invoke(2);return scratch;}
    public void CommitInput(uint bytes){RequireAlive();if(bytes>4096)throw new NotSupportedException("Candidate input allocation exceeded.");var target=input(owner);if(target==IntPtr.Zero)throw new InvalidOperationException("Candidate input not reserved.");Marshal.Copy(scratch,0,target,(int)bytes);Invoke(3,(int)bytes);}
    public int PageOut()=>Invoke(4);
    public int PageSerial()=>Invoke(5);
    public void InitializeStream(int serial){Invoke(6,serial);}
    public void InitializeInfo(){Invoke(7);}
    public void InitializeComments(){Invoke(8);}
    public int PageIn()=>Invoke(9);
    public int PacketOut()=>Invoke(10);
    public int HeaderIn()=>Invoke(11);
    public int Channels=>Invoke(12);
    public uint Rate=>unchecked((uint)Invoke(13));
    public void InitializeSynthesis(){Invoke(14);}
    public void InitializeBlock(){Invoke(15);}
    public void ClearStream(){Invoke(16);}
    public void ClearBlock(){Invoke(17);}
    public void ClearSynthesis(){Invoke(18);}
    public void ClearComments(){Invoke(19);}
    public void ClearInfo(){Invoke(20);}
    public void ResetSync(){Invoke(21);}
    public void ClearSyncStorage(){Invoke(22);}
    public void ConsumeFrames(int frames){Invoke(23,frames);}
    public int PcmOut(out float[][] samples)
    {
        int count=Invoke(24);samples=Array.Empty<float[]>();
        if(count<=0)return count;
        int n=Channels;if(n<=0||n>4096)throw new NotSupportedException("Candidate sample allocation unknown.");
        int frames=Math.Min(count,4096/n);samples=new float[n][];
        for(int i=0;i<n;i++){samples[i]=new float[frames];var pointer=ReadPcmChannel(i);if(pointer==IntPtr.Zero&&frames>0)throw new NotSupportedException("Candidate PCM pointer unknown.");if(frames>0)Marshal.Copy(pointer,samples[i],0,frames);}
        return count;
    }
    public int Synthesis()=>Invoke(25);
    public void BlockIn(){Invoke(26);}
    public int PageEof()=>Invoke(27);
    public Sys4NativePcmPrecision ReadKnownPrecision()=>precision; // Explicit owned-call context; not original inference.
    public void EmitInfoDiagnostics()=>diagnostic("info");
    public void EmitCleanupDiagnostic()=>diagnostic("cleanup");
    public void ReportHeaderFailure(int branch)=>diagnostic("header:"+branch.ToString("X8"));
    public void ReportCorruptPage()=>diagnostic("corrupt");
    public void ReportClipping()=>diagnostic("clip");
    public void Dispose(){if(owner==IntPtr.Zero)return;if(release(owner)!=1)throw new InvalidOperationException("Candidate owner has live codec storage; execute recovered cleanup first.");owner=IntPtr.Zero;RetiredOwnerCount=owners();NativeLibrary.Free(library);}
}
