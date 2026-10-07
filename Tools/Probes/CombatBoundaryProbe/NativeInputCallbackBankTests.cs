using System.Text.Json;
using Kamidori.Scripting;

internal static class NativeInputCallbackBankTests
{
    internal static void Run(string output)
    {
        var checks=0;
        void Check(bool value,string name)
        {checks++;if(!value)throw new InvalidOperationException("Native callback bank: "+name);}
        var bank=new Sys4NativeInputCallbacks();
        for(var context=0;context<40;context++)
        {
            for(var action=0;action<33;action++)Check(bank.Target(context,action)==-1,"initial absent targets");
            for(var action=0;action<32;action++)
                Check(bank.Register(context,action,context*100+action),"all valid registrations");
            Check(!bank.Register(context,-1,7)&&!bank.Register(context,32,7),"invalid slot cannot change bank");
        }
        for(var context=0;context<40;context++)
        for(var count=0;count<32;count++)
        {
            bank.Begin(context,count,0);
            Check(bank.Select(context,count,out var action,out var target,out var resume)&&
                action==count&&target==context*100+count&&!resume&&bank.ScanIndex(context)==0,
                "neutral selects live count and resumes after dispatch");
            // Changing FE after FF affects the dispatch bound, not the saved FF field.
            var changed=(count+1)%32;
            Check(bank.Select(context,changed,out action,out target,out resume)&&action==changed&&
                target==context*100+changed&&!resume&&bank.CountSnapshot(context)==count,
                "neutral uses live count rather than FF snapshot");
            bank.Begin(context,count,uint.MaxValue);
            for(var bit=0;bit<count;bit++)
                Check(bank.Select(context,count,out action,out target,out resume)&&action==bit&&
                    target==context*100+bit&&resume&&bank.ScanIndex(context)==bit+1,
                    "positive callbacks ascend and resume dispatch opcode");
            Check(!bank.Select(context,count,out _,out _,out resume)&&resume,
                "higher bits do not produce neutral input");
        }
        bank.DisposeContext(29);
        for(var action=0;action<33;action++)Check(bank.Target(29,action)==-1,"disposed bank absent");
        Check(bank.Target(28,7)==2807&&bank.Target(30,7)==3007,"dispose preserves other banks");
        bank.Begin(29,10,(1u<<2)|(1u<<7));bank.Register(29,7,88);
        Check(bank.Select(29,10,out var first,out var missing,out var again)&&first==2&&missing==-1&&again&&
            bank.ScanIndex(29)==3,"missing first target selected alone");
        Check(bank.Select(29,10,out first,out missing,out again)&&first==7&&missing==88&&again,
            "later target requires separate dispatch invocation");
        bank.Begin(28,10,1u<<31);
        Check(!bank.Select(28,10,out _,out _,out _)&&bank.ScanIndex(28)==0,
            "exhausted search does not publish local scan increments");
        bank.Begin(28,10,1u<<3);bank.Select(28,10,out _,out _,out _);
        bank.Begin(30,10,1u<<7);
        Check(bank.ScanIndex(28)==4&&bank.ScanIndex(30)==0,"scan ownership per context, mask global");
        bank.ClearPendingMask();
        Check(bank.Select(28,10,out first,out missing,out again)&&first==10&&!again,
            "flush clears global pending mask without resetting scan");
        bank.ResetAllTargets();
        for(var context=0;context<40;context++)
        for(var action=0;action<33;action++)Check(bank.Target(context,action)==-1,"global reset clears every bank");
        foreach(var invalid in new[]{-1,40,int.MinValue,int.MaxValue})
        {
            var rejected=false;try{bank.DisposeContext(invalid);}catch(ArgumentOutOfRangeException){rejected=true;}
            Check(rejected,"invalid context rejects without aliases");
        }
        File.WriteAllText(Path.Combine(output,"native-input-callback-bank-tests.json"),JsonSerializer.Serialize(new{
            status="PASS",checks,contexts=40,slots=33,productionActivated=false,
            vmDispatchIntegrated=false,nativeEvidence="NativeInputBank139/NativeInputBankLifecycle139",
            remaining="actual context-slot allocation, held/edge journal and VM stack/PC binding"
        },new JsonSerializerOptions{WriteIndented=true}));
    }
}
