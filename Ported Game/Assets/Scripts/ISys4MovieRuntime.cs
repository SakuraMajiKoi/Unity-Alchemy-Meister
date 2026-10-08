#nullable enable
namespace Kamidori.Scripting
{
public interface ISys4MovieHostWork
{
    bool HasPendingHostWork { get; }
}
public interface ISys4AuthoredMoviePass
{
    // Instruction-budget continuation is not an authored manager boundary.
    bool DeferInstructionContinuation { get; }
}
public interface ISys4PreparedMovieSourceIdentity
{
    // Identity of immutable bytes actually loaded by backend, not a later VFS read.
    string LoadedPayloadSha256(int resourceId, int surfaceId);
}
internal interface ISys4NativeMovieWaitRuntime
{
    bool QueryNativeGraphicsWaitPending();
}
internal interface ISys4NativeMovieEffectsRuntime : ISys4NativeMovieWaitRuntime
{
    bool NativeGraphicsWaitEnabled { get; }
    void BeginNativeEffectCompletion();
}
internal interface ISys4RecordedNativeMovieEffectsRuntime : ISys4NativeMovieEffectsRuntime {}
internal interface ISys4NativeDirectMovieRuntime:ISys4NativeModalMovieBank,ISys4NativeMovieWaitRuntime
{
    bool OwnsCanonicalDestination(Sys4Vm vm,Sys4NativeSurfaceGeometryRegistry? sources,int slot);
    void SubmitNativeDirectStart(int slot,int flags);
    bool CompleteNativeDirectStart();
}
// Native movie interfaces are supplied by host. VM retains operand/control order.
public interface ISys4MovieRuntime
{
    void Load(int resourceId, int surfaceId);
    void Configure(int surfaceId, int flags, Sys4AudioState audio);
    void Schedule(int surfaceId, int flags, int rawDelay);
    double QueryCurrentSeconds(int surfaceId);
    double QueryStopSeconds(int surfaceId);
    void Update(uint clock, bool startEligible);
}
}
