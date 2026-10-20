using System.Text.Json;
using Kamidori.Scripting;
// 664: development font selection building blocks on real GDI fonts (installed MS Mincho plus a second catalog face):
// graph extension (only from sealed, append-only, reseal), family-history growth, closure over an extension, and the session's
// missing-transition hook (retry once; without a hook a miss still fails). No Unity, VM script execution or drawing.
internal static class FontSelection664Tests
{
    internal static void Run(string output)
    {
        var checks=0;void Check(bool value,string why){checks++;if(!value)throw new Exception("FontSelection664: "+why);}
        bool Refused(Action a){try{a();return false;}catch(InvalidOperationException){return true;}}
        var vm=new Sys4Vm();var manager=new Sys4NativeGraphicsWaitState(vm.TransitionState);
        var registry=new Sys4NativeRecordRegistry(manager);var sources=registry.Surfaces;sources.InitializeFreshNativeOwnership();
        const string face="ＭＳ 明朝";var faceBytes=Sys4TextEncoding.ShiftJis.GetBytes(face);
        var bootstrap=Sys4PreparedNativeFontBootstrap.Prepare(new byte[60],faceBytes);
        var p=bootstrap.CopyRecord(0);var catalog=Sys4PreparedNativeFontCatalog.Prepare(p,1,Array.Empty<byte[]>(),Array.Empty<uint>());
        var index=catalog.FindAnsi(faceBytes,faceBytes.Length);Check(index>=0,"installed MS Mincho in the enumerated catalog");
        string? other=null;
        for(var i=0;i<catalog.Count&&other==null;i++){var raw=catalog.CopyFace(i);var n=Array.IndexOf(raw,(byte)0);var name=Sys4TextEncoding.ShiftJis.GetString(raw,0,n);if(name!=face)other=name;}
        Check(other!=null,"a second catalog face exists");
        var layout=Sys4PreparedNativeFontLayout.Prepare(p,bootstrap.CopyRecord(2),24,false,1,1,1,0,0,0,index,catalog.Pitch(index));
        var gdi=Sys4PreparedNativeFontRebuild.Prepare(0,Enumerable.Range(0,4).Select(layout.CopyRecord).ToArray(),layout);
        var root=new Sys4PreparedNativeFontNode(layout,gdi,Sys4PreparedNativeFontFamilyHistory.PrepareBootstrap(faceBytes),face,24,0,0,index,catalog.Pitch(index));
        var graph=new Sys4PreparedNativeFontGraph(root,catalog,1,1,1,0);
        // Startup-like closure: sizes {22,24}, weights {0,700}, the configured face only.
        Sys4CanonicalFonts.CloseOver(graph,new[]{0},new[]{22,24},new[]{0,700},Array.Empty<int>(),new[]{face});graph.Seal();
        var startup=graph.Count;var rootLayout=Enumerable.Range(0,356).Select(b=>graph.Node(0).Layout.ReadByte(b)).ToArray();
        Check(Refused(()=>graph.PrepareTransition(0,2,24,0,0,other!)),"sealed graph refuses new transitions");
        vm.TextState.SetFontSize(24);vm.TextState.SetFontFace(face);vm.TextState.SetFontWeightEnabled(0);vm.TextState.SetNativeField313D0(0);vm.TextState.SetNativeField55C(1);
        var shared=new Sys4PreparedNativeDirectTextState(vm,sources,Array.Empty<Sys4PreparedNativeDirectGlyph>(),new byte[20],0,0,5);
        var session=new Sys4PreparedNativeFontSession(vm,sources,shared,graph);
        // Without a hook, a face change to an unprepared family fails exactly as before.
        Check(!session.SelectFaceAndRebuild(other!)&&session.CurrentNode==0&&vm.TextState.FontFace==face,"miss without hook fails, state unchanged");
        // Extension: only from sealed; appended ids; existing nodes untouched.
        var begin=graph.BeginExtension();Check(begin==startup&&!graph.IsSealed,"extension starts at the current count");
        Check(Refused(()=>graph.BeginExtension()),"cannot begin an extension twice");
        var next=graph.PrepareCanonicalTransition(0,2,24,0,0,other!);graph.Seal();
        Check(next>=startup&&graph.TryNext(new Sys4NativeFontTransitionKey(0,2,24,0,0,other!),out var found)&&found==next,"appended face edge");
        Check(Enumerable.Range(0,356).All(b=>graph.Node(0).Layout.ReadByte(b)==rootLayout[b]),"existing node unchanged");
        var otherBytes=Sys4TextEncoding.ShiftJis.GetBytes(other!);
        Check(graph.Node(next).History.FindPrimary(otherBytes)>0&&graph.Node(next).History.FindPrimary(faceBytes)>0,"history appends the selected face and keeps the boot face");
        // Closure over the new region: back to the boot face is a new node (history differs), all appended.
        var before=graph.Count;begin=graph.BeginExtension();
        var region=Sys4CanonicalFonts.CloseOver(graph,new[]{next},new[]{22,24},new[]{0,700},Array.Empty<int>(),new[]{face,other!});graph.Seal();
        Check(graph.TryNext(new Sys4NativeFontTransitionKey(next,2,24,0,0,face),out var back)&&back>=startup&&back!=0,"returning to the boot face after a selection is a new region node");
        Check(region.All(n=>n>=startup)&&graph.Count>before,"region closure appends only new nodes");
        // Session hook: a miss calls the hook, which extends, and the change then succeeds; without extension the hook's false keeps failing.
        var calls=0;string? third=null;
        for(var i=0;i<catalog.Count&&third==null;i++){var raw=catalog.CopyFace(i);var n=Array.IndexOf(raw,(byte)0);var name=Sys4TextEncoding.ShiftJis.GetString(raw,0,n);if(name!=face&&name!=other)third=name;}
        session.MissingTransition=_=>{calls++;return false;};
        if(third!=null)Check(!session.SelectFaceAndRebuild(third)&&calls==1&&session.CurrentNode==0,"hook returning false keeps the miss");
        session.MissingTransition=key=>{calls++;graph.BeginExtension();try{graph.PrepareCanonicalTransition(key.From,key.Kind,key.Size,key.Weight,key.Aspect,key.Face);}finally{graph.Seal();}return true;};
        Check(session.SelectFaceAndRebuild(other!)&&session.CurrentNode==next&&vm.TextState.FontFace==other,"prepared edge selects without calling the hook");
        if(third!=null)
        {
            var c=calls;Check(session.SelectFaceAndRebuild(third)&&calls==c+1&&vm.TextState.FontFace==third&&session.CurrentNode>=startup,"miss calls the hook once, then selects the extended node");
        }
        // Profile table growth requires sealed profiles and graph.
        Check(Refused(()=>session.BeginProfileExtension()),"profile extension requires sealed profiles");
        session.SealTextProfiles();session.BeginProfileExtension();session.SealTextProfiles();checks++;
        File.WriteAllText(Path.Combine(output,"font-selection664.json"),JsonSerializer.Serialize(new{status="PASS",checks,startupNodes=startup,finalNodes=graph.Count,extensions=graph.ExtensionCount,scope="Real GDI fonts on synthetic graph inputs: extension, history growth, region closure, session miss hook, profile table growth. No VM script execution, drawing, direct/ADV text or Unity."},new JsonSerializerOptions{WriteIndented=true}));
        Console.WriteLine("PASS "+checks+" font selection checks");
    }
}
