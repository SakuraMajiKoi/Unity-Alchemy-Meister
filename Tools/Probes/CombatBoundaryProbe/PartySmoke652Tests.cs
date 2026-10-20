using Kamidori.Runtime;
using Kamidori.Runtime.Fixtures;
using System.Text.Json;
internal static class PartySmoke652Tests
{
    internal static void Run(string output)
    {
        var checks=0;void Check(bool b,string why){checks++;if(!b)throw new Exception("PartySmoke652: "+why);}
        var cells=new Dictionary<uint,int>{{0,55},{1,3},{2,5},{3,7},{4,11}};
        const uint index=52,r=5+4*index;
        cells[0x195+index]=20;cells[0x1F9+index]=10;cells[r]=100;cells[r+1]=150;cells[r+2]=40;cells[r+3]=80;
        Check(CanonicalPartySmoke652.Point(i=>cells[i],52).SequenceEqual(new[]{141,61}),"asymmetric insets/offsets use exact native FELLOW rectangle contract");
        foreach(var invalid in new[]{-1,55}){var refused=false;try{CanonicalPartySmoke652.Point(i=>cells[i],invalid);}catch(InvalidOperationException){refused=true;}Check(refused,"out-of-table entry refused");}
        cells[r+1]=0;var empty=false;try{CanonicalPartySmoke652.Point(i=>cells[i],52);}catch(InvalidOperationException){empty=true;}Check(empty,"empty rectangle refused");
        foreach(var reference in new[]{false,true})foreach(var yield in new[]{false,true})foreach(var sleep in new[]{false,true})foreach(var shortSleep in new[]{false,true})
            Check(Sys4CanonicalDevelopmentTiming.CanObserveFieldBoundary(reference,yield,sleep,shortSleep)==(reference||!yield&&!sleep&&!shortSleep),"read-only reference observation versus idle live handoff");
        File.WriteAllText(Path.Combine(output,"party-smoke652.json"),JsonSerializer.Serialize(new{status="PASS",checks,scope="Synthetic authored-hit-table geometry and observation/handoff distinction; menu interactions require actual player proof"}));
        Console.WriteLine("PASS "+checks+" Party smoke geometry/reference admission checks");
    }
}
