using System.Security.Cryptography;
using System.Text.Json;
using Kamidori.Scripting;
using Kamidori.Vfs;

// Owned offscreen verification. Original image bytes never published or viewed.
internal static class NativeReachedSourcePhysicalPreparation
{
    internal static void Run(string workspace, string destination)
    {
        var root=Path.GetFullPath(workspace);var output=Path.GetFullPath(destination);
        if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||Directory.Exists(output))throw new ArgumentException("Fresh workspace physical evidence required");
        Directory.CreateDirectory(output);
        var recipeBytes=File.ReadAllBytes(Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeSourcePreparation312Division/repeat-0/native-reached-source-preparation312.json"));
        var recipeSha=Convert.ToHexString(SHA256.HashData(recipeBytes));
        if(recipeSha!="872A215BB29B00B3F948241762425FC75C1E55D45FC1AF1900E3ADF94DF8ECE5")throw new InvalidOperationException("Reached recipe identity changed");
        using var recipes=JsonDocument.Parse(recipeBytes);
        var vfs=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vm=new Sys4Vm();var rng=vm.RandomState;var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);
        var registry=new Sys4NativeRecordRegistry(manager);registry.Surfaces.InitializeFreshNativeOwnership();
        var identity=new uint[16];for(var n=0;n<16;n++)identity[n]=n%5==0?0x3f800000u:0;
        var view=new Sys4PreparedConfiguredViewHost(new Sys4NativeConfiguredViewState(manager),manager,identity,()=>new Sys4NativeAdjustedPivot(0,0,0));
        using var raster=new Sys4PreparedTargetRaster();raster.PrepareTarget(1,32,32);
        var sprite=new Sys4PreparedSpriteRasterHost(raster,1,raster.PreparedTarget(1),identity,16,10,identity);
        var facts=new Sys4NativeSpriteDrawFacts(1,0,0,0,false,false,new Sys4NativeWindowGeometry(1,0,0,0,1,1),identity,identity,identity,identity);
        var host=new Sys4PreparedRecordRasterHost(registry,manager,view,sprite,_=>facts);
        var loader=new Sys4PreparedCachedImageLoader(registry.Surfaces,host);registry.Surfaces.PrepareLoader(loader);
        var preparation=new Sys4PreparedNativeImagePreparation(vfs,raster,host,loader,32,128);
        var payloads=new Dictionary<(int,uint,bool),(ulong Key,int Width,int Height)>();
        var hashes=new List<object>();long pixels=0;var checks=0;var children=0;
        void Check(bool value,string message){checks++;if(!value)throw new InvalidOperationException("Reached physical images: "+message);}
        foreach(var recipe in recipes.RootElement.GetProperty("imageVariants").EnumerateArray())
        {
            var id=recipe.GetProperty("resource").GetInt32();var packedKey=recipe.GetProperty("packedKey").GetUInt32();var divided=recipe.GetProperty("divided").GetBoolean();var key=20000ul+(ulong)payloads.Count;
            var image=preparation.Prepare(id,packedKey,divided,key);var expected=image.WithColorKey(packedKey);var observed=new byte[expected.Length];
            var token=raster.PreparedSource(key);raster.ReadSource(key,token,observed);
            Check(image.Width==recipe.GetProperty("width").GetInt32()&&image.Height==recipe.GetProperty("height").GetInt32()&&image.SourceSha256==recipe.GetProperty("payloadSha256").GetString(),"decoded dimensions/immutable source identity");
            var sha=Convert.ToHexString(SHA256.HashData(observed));Check(sha==recipe.GetProperty("keyedPixelSha256").GetString(),"whole logical physical readback identity");
            for(var n=0;n<expected.Length;n++)Check(observed[n]==expected[n],"logical channel byte");
            pixels+=(long)image.Width*image.Height;children+=divided?((image.Width+127)/128)*((image.Height+127)/128):1;
            hashes.Add(new{resource=id,packedKey,divided,sha256=sha});payloads.Add((id,packedKey,divided),(key,image.Width,image.Height));
        }
        var uploads=raster.SourcePreparationCount;var grids=host.PreparedPayloadCount;
        // Exercise canonical native load/retirement with each prepared recipe.
        // Slot900 is an owned fixture; this is not the complete original prefix.
        Sys4NativeSurfaceGeometry? previous=null;var loads=0;
        foreach(var pair in payloads)
        {
            var image=registry.Surfaces.ResolveImageForCommand(pair.Key.Item1)!;
            try{Check(registry.Surfaces.LoadForCommand(image,900,pair.Key.Item2,pair.Key.Item3),"canonical prepared load");}
            finally{registry.Surfaces.ReleaseResolvedImage(image);}
            Check(registry.Surfaces.TryReadTextSource(900,out var geometry)&&geometry!=null,"current source geometry");
            Check(geometry!.Width==pair.Value.Width&&geometry.Height==pair.Value.Height&&geometry.NativeKind418==(pair.Key.Item3?3:0),"native logical metrics/kind");
            Check(registry.Surfaces.TryReadResourceIdentity(900,out var resource)&&resource==(pair.Key.Item3?-1:pair.Key.Item1),"resource718 ordinary versus divided");
            Check(registry.Surfaces.TryReadColorKey71C(900,out var color)&&color==pair.Key.Item2&&registry.Surfaces.TryReadCreatedFlag728(900,out var created)&&created==0,"key71C and created728");
            var physical=host.RequireCurrentSourceForRead(900,geometry);Check(physical.Key==pair.Value.Key,"same-table current payload");
            if(previous!=null)Check(!registry.Surfaces.IsCurrent(900,previous),"preceding source epoch retired");
            previous=geometry;loads++;
        }
        Check(raster.SourcePreparationCount==uploads&&host.PreparedPayloadCount==grids,"canonical load has no physical upload/grid preparation");
        Check(vm.RandomState==rng,"RNG unchanged");
        Check(registry.Surfaces.ReleaseForCommand(900)&&!registry.Surfaces.IsCurrent(900,previous!),"final native retirement");
        var rejected=false;try{host.RequireCurrentSourceForRead(900,previous!);}catch(InvalidOperationException){rejected=true;}Check(rejected,"retired source read rejected");
        File.WriteAllText(Path.Combine(output,"native-reached-source-physical313.json"),JsonSerializer.Serialize(new{status="PASS_SCOPED_PHYSICAL_RECIPES",recipeSha256=recipeSha,checks,pixels,variants=payloads.Count,children,loads,activeUploadDelta=raster.SourcePreparationCount-uploads,activeGridDelta=host.PreparedPayloadCount-grids,hashes,scope="All reached logical32-bit image/key/mode payloads uploaded and read back internally; canonical51 load/replacement/retirement bindings in owned slot900. Explicit128 division and32-bit fixture. No unknown media presentation, original settings/code/process execution, complete source/font/clock history, native allocation-padding parity, save/factory/native-video/gameplay acceptance."}));
    }
}
