using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

internal static class CompatibilityRecipes641Tests
{
    internal static int Validate(string root,IReadOnlyVfs vfs,Sys4CompatibilitySourceCapture capture,Sys4CompatibilitySourceProvenance provenance)
    {
        var checks=0;void Check(bool ok,string why){checks++;if(!ok)throw new InvalidOperationException("CompatibilityRecipes641: "+why);}
        var bytes=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeSourcePreparation312Division/repeat-0/native-reached-source-preparation312.json"));
        Check(Convert.ToHexString(SHA256.HashData(bytes))=="872A215BB29B00B3F948241762425FC75C1E55D45FC1AF1900E3ADF94DF8ECE5","independent312recipe identity");
        using var document=JsonDocument.Parse(bytes);var expected=document.RootElement;
        var recipes=new Sys4CompatibilitySourceRecipes(capture,provenance);
        Check(recipes.ImageLoads.Count==144&&recipes.Creations.Count==294,"retain every chronological load and allocation occurrence");
        var variants=recipes.ImageLoads.Select(i=>(i.Resource,i.PackedKey,i.Divided)).ToHashSet();
        var expectedVariants=expected.GetProperty("imageVariants").EnumerateArray().Select(e=>(e.GetProperty("resource").GetInt32(),e.GetProperty("packedKey").GetUInt32(),e.GetProperty("divided").GetBoolean())).ToHashSet();
        Check(variants.SetEquals(expectedVariants)&&variants.Count==51,"same51immutable preparation variants as independently pinned312");
        var created=recipes.Creations.Select(c=>(c.Slot,c.Width,c.Height,c.Kind)).ToHashSet();
        var expectedCreated=expected.GetProperty("created").EnumerateArray().Select(c=>(c.GetProperty("slot").GetInt32(),c.GetProperty("width").GetInt32(),c.GetProperty("height").GetInt32(),c.GetProperty("kind").GetInt32())).ToHashSet();
        Check(created.SetEquals(expectedCreated)&&created.Count==11,"same11creation shapes without collapsing294lifetimes");
        var divisions=recipes.ImageLoads.Where(i=>i.Divided).Select(i=>(i.Resource,i.PackedKey,i.DivisionEdge)).ToHashSet();
        var expectedDivisions=expected.GetProperty("divisionRecipes").EnumerateArray().Select(i=>(i.GetProperty("resource").GetInt32(),i.GetProperty("packedKey").GetUInt32(),i.GetProperty("edge").GetInt32())).ToHashSet();
        Check(divisions.SetEquals(expectedDivisions),"current-profile reached division recipes equal existing312physical preparation inputs");
        // Only the already reviewed ordinary-prefix image ID set is read. Bytes
        // stay opaque: no decode, screen capture, text extraction or viewing.
        foreach(var image in expected.GetProperty("imageVariants").EnumerateArray())
        {
            var id=image.GetProperty("resource").GetInt32();var payload=vfs.ResolveNumeric(id).ReadAllBytes();
            Check(Convert.ToHexString(SHA256.HashData(payload))==image.GetProperty("payloadSha256").GetString(),"effective ordinary-prefix image payload remains independently pinned");
        }
        var emptyVm=new Sys4Vm();using(var active=new Sys4CompatibilitySourceCapture(emptyVm,1))
        {
            var refused=false;try{new Sys4CompatibilitySourceRecipes(active,provenance);}catch(InvalidOperationException){refused=true;}Check(refused,"active observation cannot be prepared as a completed prefix");
        }
        return checks;
    }
}
