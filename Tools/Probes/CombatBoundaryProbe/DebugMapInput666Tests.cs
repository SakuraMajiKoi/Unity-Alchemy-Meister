using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kamidori.Runtime;
using Kamidori.Scripting;
using Kamidori.Vfs;
// 666 Debug Field Map user-test fixes:
//  - configured view about its record pivot: FIELD's camera/zoom view (0x229 pivot=camera, 0x22A zoom, 0x22C 512-cam/288-cam) maps world cells exactly onto
//    FIELD's own hit-test origins (512+cell*zoom-cam*zoom/100); the former constant zero pivot is shown to disagree at zoom 80;
//  - 0x086/0x087 resource cursor state on synthetic scripts (fail-closed without a loadable CUR);
//  - the effective drag cursor 17475 decodes as the authored 32x32 CUR with hotspot (16,14);
//  - the FIELD map-effect movie plan on effective FIELD/CDINIT2 bytes.
internal static class DebugMapInput666Tests
{
    private static byte[] Script(params uint[] words)
    {
        var b=new byte[60+words.Length*4];Encoding.ASCII.GetBytes("SYS4433").CopyTo(b,0);
        void Put(int at,uint v)=>BitConverter.GetBytes(v).CopyTo(b,at);
        Put(0x20,0x1c);foreach(var at in new[]{0x28,0x30,0x38})Put(at,(uint)words.Length);
        for(var n=0;n<words.Length;n++)Put(60+n*4,words[n]);return b;
    }
    internal static void Run(string root,string output)
    {
        Directory.CreateDirectory(output);
        var checks=0;void Check(bool value,string why){checks++;if(!value)throw new Exception("DebugMapInput666: "+why);}
        uint Raw(float v)=>unchecked((uint)BitConverter.SingleToInt32Bits(v));float F(uint w)=>BitConverter.Int32BitsToSingle(unchecked((int)w));
        // 1. View pivot.
        (float X,float Y) Map(Func<Sys4NativeAdjustedPivot> pivotOf,out Sys4NativeConfiguredViewState view,float wx,float wy)
        {
            var manager=new Sys4NativeGraphicsWaitState();view=new Sys4NativeConfiguredViewState(manager);
            const int camX=850,camY=1450;
            view.SetPivot(camX,camY,0);view.SetScale(0.8f,0.8f,1);view.SetTranslation(512-camX,288-camY,0);view.SetRange(0,1);
            var identity=new uint[16];for(var n=0;n<16;n++)identity[n]=n%5==0?Raw(1):0;
            Sys4PreparedWindowPivotHost? window=null;var v=view;
            var host=new Sys4PreparedConfiguredViewHost(view,manager,identity,()=>pivotOf==null!?window!.AdjustConfiguredView():pivotOf());
            window=new Sys4PreparedWindowPivotHost(view,manager,()=>1,()=>-1,()=>Sys4CanonicalSessionCore.CanonicalWindowGeometry);
            manager.ObserveClock(100);manager.BeginManager(true);Check(host.Update(100),"view update");
            return (wx*F(host.MatrixWord(0))+wy*F(host.MatrixWord(4))+F(host.MatrixWord(12)),wx*F(host.MatrixWord(1))+wy*F(host.MatrixWord(5))+F(host.MatrixWord(13)));
        }
        var cases=new List<object>();
        foreach(var (cx,cy) in new[]{(7,13),(8,14),(9,15),(4,12),(12,3)})
        {
            var hitX=512+cx*80-850*80/100;var hitY=288+cy*80-1450*80/100; // FIELD 0x4198..0x41F3 origins at zoom 80
            var native=Map(null!,out _,cx*100,cy*100);
            Check(Math.Abs(native.X-hitX)<0.01&&Math.Abs(native.Y-hitY)<0.01,"pivot view maps cell ("+cx+","+cy+") onto FIELD's hit origin");
            var zero=Map(()=>new Sys4NativeAdjustedPivot(0,0,0),out _,cx*100,cy*100);
            Check(Math.Abs(zero.X-hitX)>100&&Math.Abs(zero.Y-hitY)>100,"former zero pivot disagrees at zoom 80");
            cases.Add(new{cell=new[]{cx,cy},hit=new[]{hitX,hitY},pivot=new[]{native.X,native.Y},zeroPivot=new[]{zero.X,zero.Y}});
        }
        // 2. 0x086 / 0x087.
        Sys4Vm last=null!;
        Sys4VmTrace RunCursor(Func<int,bool>? available,params uint[] words)
        {var vm=new Sys4Vm{ResourceCursorAvailable=available};vm.StartRootScript(Sys4ScriptParser.Parse(Script(words)),"OWNED.BIN");last=vm;return vm.StepFrame(100);}
        var t=RunCursor(null,0x86,0,17475,2);Check(t.StopReason!=Sys4VmStopReason.Completed&&last.InputState.ResourceCursorApplyCount==0,"0x086 without a cursor host fails closed");
        t=RunCursor(_=>false,0x86,0,17475,2);Check(t.StopReason!=Sys4VmStopReason.Completed&&last.InputState.ActiveResourceCursor==0,"unloadable cursor fails closed");
        t=RunCursor(id=>id==17475,0x86,0,17475,2);Check(t.StopReason==Sys4VmStopReason.Completed&&last.InputState.ActiveResourceCursor==17475&&last.InputState.ResourceCursorApplyCount==1,"0x086 publishes the active resource cursor");
        t=RunCursor(id=>id==17475,0x86,0,17475,0x87,2);Check(t.StopReason==Sys4VmStopReason.Completed&&last.InputState.ActiveResourceCursor==0&&last.InputState.ConfiguredCursorApplyCount==1,"0x087 restores the configured cursor");
        // 3. Effective drag cursor and FIELD movies.
        var plain=new LegacyGameVfs(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(root,"Ported Game/Mods"),Path.Combine(root,"Ported Game/Remaster"));
        var vfs=Sys4CanonicalRegisteredSources.Read(plain).Guard(plain);
        var cur=vfs.ResolveNumeric(17475);Check(cur.LogicalId.EndsWith(".CUR",StringComparison.OrdinalIgnoreCase),"17475 is a CUR");
        var decoded=Sys4CursorResource.Decode(cur.ReadAllBytes());
        Check(decoded.Width==32&&decoded.Height==32&&decoded.HotspotX==16&&decoded.HotspotY==14,"authored 32x32 cursor, hotspot (16,14)");
        var alpha=Enumerable.Range(0,32*32).Select(i=>decoded.Rgba[i*4+3]).ToArray();Check(alpha.Any(a=>a==0)&&alpha.Any(a=>a==255),"AND mask yields transparent and opaque pixels");
        var scripts=new Dictionary<int,Sys4ResolvedScript>();
        foreach(var id in new[]{17735,17684}){var e=vfs.ResolveNumeric(id);scripts[id]=new Sys4ResolvedScript(id,e.LogicalId,Sys4ScriptParser.Parse(e.ReadAllBytes()));}
        var plan=Sys4CanonicalFieldMovies.Inspect(scripts);
        var expected=Enumerable.Range(13650,14).Concat(Enumerable.Range(17516,6)).Concat(Enumerable.Range(17539,4)).OrderBy(x=>x).ToArray();
        Check(plan.Sources.Select(s=>s.ResourceId).SequenceEqual(expected)&&plan.Sources.All(s=>s.Width==120&&s.Height==120),"24 authored 120x120 FIELD movie sources");
        Check(plan.FieldLiterals.SetEquals(new[]{17518,17539,17540,17541,17542})&&plan.LocalTable.Contains(17518),"17518 is both a FIELD literal and a table entry");
        var kinds=plan.Sources.Select(s=>Path.GetExtension(vfs.ResolveNumeric(s.ResourceId).LogicalId).ToUpperInvariant()).Distinct().ToArray();
        Check(kinds.Length>0,"every FIELD movie source resolves");
        File.WriteAllText(Path.Combine(output,"debug-map-input666.json"),JsonSerializer.Serialize(new{status="PASS",checks,viewCases=cases,movieKinds=kinds,cursorSha256=Convert.ToHexString(SHA256.HashData(cur.ReadAllBytes())).ToLowerInvariant(),
            scope="Synthetic view/VM checks plus effective-byte plans; no Unity, presentation, movie decode or native execution."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" debug map input checks");
    }
}
