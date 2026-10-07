using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeTargetPixelBankTests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string label){checks++;if(!value)throw new InvalidOperationException("Native target publication: "+label);}
        var render=new Sys4RenderState();render.CreateTexture(70,2,2,1);
        var bank=new Sys4NativeTargetPixelBank(render);var first=bank.Acquire(70);var stale=bank.Acquire(70);
        Check(!bank.TryReadCurrent(70,out _)&&bank.IsCurrent(first),"new allocation has unknown pixels, valid lease");
        var unprepared=false;
        try{bank.PublishExplicitTransparentClear(first);}catch(InvalidOperationException){unprepared=true;}
        Check(unprepared&&bank.IsCurrent(first)&&!bank.TryReadCurrent(70,out _),"unprepared clear rejects without publishing");
        Check(bank.PrepareTransparentClear(first)&&bank.IsCurrent(first)&&!bank.TryReadCurrent(70,out _),"clear preparation does not invent target contents or consume lease");
        var revision=render.Revision;
        var bytes=new byte[]{1,2,3,0,4,5,6,128,7,8,9,255,10,11,12,64};
        Check(bank.Publish(first,bytes),"owned complete output publishes");
        Check(!bank.IsCurrent(first)&&!bank.IsCurrent(stale)&&!bank.Publish(stale,new byte[16]),"same-allocation content change rejects old writes");
        Check(bank.TryReadCurrent(70,out var initial)&&initial!.Width==2&&initial.Height==2&&initial.Bytes.SequenceEqual(bytes),"canonical RGBA top-down with straight alpha and zero-alpha RGB intact");
        bytes[0]=99;Check(initial!.Bytes[0]==1,"publication owns immutable source copy");
        Check(render.Revision==revision,"internal bank does not change render records");
        var next=bank.Acquire(70);var nextBytes=initial.Bytes.ToArray();nextBytes[4]=44;
        Check(bank.Publish(next,nextBytes)&&bank.TryReadCurrent(70,out var second)&&second!.Bytes[0]==1&&second.Bytes[4]==44,
            "incremental backend output retains untouched pixels");
        Check(initial.Bytes[4]==4,"previous snapshot survives later publication");
        var clear=bank.Acquire(70);var beforeClear=bank.Acquire(70);
        var clearPublished=bank.PublishExplicitTransparentClear(clear);
        var clearRead=bank.TryReadCurrent(70,out var cleared);
        Check(clearPublished&&clearRead&&cleared!.Bytes.ToArray().All(b=>b==0),"explicit native clear publishes transparent black");
        Check(!bank.Publish(beforeClear,new byte[16])&&bank.ExplicitClearCount==1,"clear invalidates pending write without target reload");
        bank.PublishExplicitTransparentClear(bank.Acquire(70));
        Check(bank.TryReadCurrent(70,out var repeatedClear)&&ReferenceEquals(cleared,repeatedClear)&&bank.ExplicitClearCount==2,
            "repeated clear reuses prepared immutable pixels with a new content version");
        var invalidSize=bank.Acquire(70);var rejected=false;
        try{bank.Publish(invalidSize,new byte[15]);}catch(ArgumentException){rejected=true;}
        Check(rejected&&bank.IsCurrent(invalidSize)&&bank.PublicationCount==2,"bad output size rejects without partial publication");
        var foreignBank=new Sys4NativeTargetPixelBank(render);
        Check(!foreignBank.Publish(invalidSize,new byte[16])&&!foreignBank.PublishExplicitTransparentClear(invalidSize),"foreign output owner rejected");
        render.Draw(500,70,0,0,1,1,0,0);render.InvalidateLayers(500,1);
        Check(bank.IsCurrent(invalidSize)&&bank.TryReadCurrent(70,out _),"temporary object retirement does not retire target contents");
        render.CreateTexture(70,2,2,1);
        Check(!bank.IsCurrent(invalidSize)&&!bank.Publish(invalidSize,new byte[16])&&!bank.TryReadCurrent(70,out _),"same-ID same-dimension recreation rejects old lifetime/output");
        var recreated=bank.Acquire(70);Check(recreated.Target.Generation!=first.Target.Generation&&!bank.TryReadCurrent(70,out _),"recreated target has new generation and unknown contents");
        render.ReleaseTexture(70);
        Check(!bank.IsCurrent(recreated)&&!bank.PublishExplicitTransparentClear(recreated),"retired allocation cannot publish clear");
        bank.RetireInvalidEntries();Check(!bank.TryReadCurrent(70,out _),"retired output removed from live bank");
        foreach(var (id,width,height,kind) in new[]{(71,2,2,0),(72,0,2,1),(73,2,-1,1)})
        {
            render.CreateTexture(id,width,height,kind);rejected=false;
            try{bank.Acquire(id);}catch(InvalidOperationException){rejected=true;}
            Check(rejected,"unreviewed allocation rejects "+id);
        }
        rejected=false;try{bank.Acquire(999);}catch(InvalidOperationException){rejected=true;}
        Check(rejected,"missing target rejects");
        render.CreateTexture(74,2,2,1);var fillLease=bank.Acquire(74);bank.Publish(fillLease,new byte[16]);
        var beforeFill=bank.Acquire(74);render.RecordOpaqueFullTextureFill(74,0,0,2,2,255,0xFFFFFF);
        Check(!bank.IsCurrent(beforeFill)&&!bank.TryReadCurrent(74,out _),"other retained texture write invalidates output snapshot");
        Check(initial.Bytes[0]==1&&initial.Bytes[4]==4,"retired target snapshots remain immutable owned evidence");
        File.WriteAllText(Path.Combine(output,"native-target-pixel-bank-tests.json"),JsonSerializer.Serialize(
            new{status="PASS",checks,scope="Unbound reviewed target output lifetime/generation/content version and immutable RGBA ownership; no backend allocation, queue/shader, Unity composition or production publication acceptance"},
            new JsonSerializerOptions{WriteIndented=true}));
    }
}
