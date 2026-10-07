using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeTargetSnapshotTests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool ok,string label){checks++;if(!ok)throw new InvalidOperationException("Native target snapshot: "+label);}
        var render=new Sys4RenderState();render.CreateTexture(197,2,1,1);render.CreateTexture(70,2,1,1);
        var bank=new Sys4NativeTargetPixelBank(render);var initial=bank.Acquire(197);var revision=render.Revision;
        Check(!bank.PublishToRenderer(initial)&&render.Revision==revision,"unknown contents cannot enter renderer");
        var original=new byte[]{10,20,30,255,40,50,60,128};
        Check(bank.Publish(initial,original),"completed output retained");
        var attach=bank.Acquire(197);
        Check(bank.PublishToRenderer(attach)&&!bank.IsCurrent(attach),"handoff replaces record and expires earlier leases");
        render.TryGetTexture(197,out var first);
        Check(first.NativeTargetPixels!.Bytes.SequenceEqual(original)&&render.Revision==revision+1,"handoff shares complete immutable pixels and invalidates presentation revision");
        Check(bank.TryReadCurrent(197,out var payload)&&ReferenceEquals(payload,first.NativeTargetPixels),"bank ownership follows handoff record");
        render.Draw(52134,197,0,0,2,1,0,0);render.BindRenderTarget(70);render.Present();
        var snapshot=render.RenderTargetSnapshots.Single();
        Check(ReferenceEquals(snapshot.Textures.Single(t=>t.Id==197),first),"snapshot retains exact immutable published record");
        Check(render.CommitRenderTargetToBackbuffer(70),"snapshot commits");
        Check(bank.Publish(bank.Acquire(197),new byte[]{1,2,3,255,4,5,6,255})&&bank.PublishToRenderer(bank.Acquire(197)),"new output published");
        render.TryGetTexture(197,out var second);
        Check(!ReferenceEquals(first,second)&&!ReferenceEquals(first.NativeTargetPixels,second.NativeTargetPixels),"content identity changes");
        Check(snapshot.Textures.Single(t=>t.Id==197).NativeTargetPixels!.Bytes.SequenceEqual(original),"old snapshot never sees later pixels");
        Check(ReferenceEquals(render.CommittedBackbufferSnapshot,snapshot),"committed snapshot survives live publication");
        Check(bank.PrepareTransparentClear(bank.Acquire(197))&&bank.PublishExplicitTransparentClear(bank.Acquire(197))&&bank.PublishToRenderer(bank.Acquire(197)),"executed clear enters renderer explicitly");
        Check(first.NativeTargetPixels.Bytes.SequenceEqual(original),"clear preserves older snapshot pixels");
        var stale=bank.Acquire(197);render.ReleaseTexture(197);render.CreateTexture(197,2,1,1);
        Check(!bank.PublishToRenderer(stale)&&!bank.TryReadCurrent(197,out _),"same-ID replacement rejects old output");
        Check(snapshot.Textures.Single(t=>t.Id==197).NativeTargetPixels!.Bytes.SequenceEqual(original),"retirement preserves captured pixels");
        render.TryGetTexture(197,out var fresh);Check(fresh.NativeTargetPixels==null,"new allocation stays unknown");
        File.WriteAllText(Path.Combine(output,"native-target-snapshot-tests.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Explicit internal bank/immutable record/snapshot/commit ownership; no production opcode activation"}));
    }
}
