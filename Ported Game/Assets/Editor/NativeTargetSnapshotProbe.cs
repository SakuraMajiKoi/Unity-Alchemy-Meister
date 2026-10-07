using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using Kamidori.Legacy;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Editor
{
// Owned Editor composition fixture. Only previously approved gauge RGBA is read.
public static class NativeTargetSnapshotProbe
{
    private sealed class NoAssets : IReadOnlyVfs
    {
        public bool TryResolve(string id,out VfsEntry entry){throw new InvalidOperationException("Unexpected asset lookup");}
        public VfsEntry Resolve(string id)=>throw new InvalidOperationException("Unexpected asset lookup");
        public VfsEntry ResolveNumeric(int id)=>throw new InvalidOperationException("Unexpected asset lookup");
        public byte[] ReadAllBytes(string id)=>throw new InvalidOperationException("Unexpected asset lookup");
    }
    private const BindingFlags Internal=BindingFlags.Instance|BindingFlags.NonPublic;
    private static readonly Type Bank=typeof(Sys4RenderState).Assembly.GetType("Kamidori.Scripting.Sys4NativeTargetPixelBank",true);
    private static object CreateBank(Sys4RenderState render)=>Activator.CreateInstance(Bank,Internal,null,new object[]{render},null);
    private static object Call(object bank,string method,params object[] args)=>Bank.GetMethods(Internal).Single(m=>
        m.Name==method&&m.GetParameters().Length==args.Length&&m.GetParameters().Select((p,i)=>p.ParameterType.IsInstanceOfType(args[i])).All(b=>b)).Invoke(bank,args);
    private static void Publish(object bank,byte[] rgba)
    {
        if(!(bool)Call(bank,"Publish",Call(bank,"Acquire",197),rgba)||
            !(bool)Call(bank,"PublishToRenderer",Call(bank,"Acquire",197)))throw new InvalidOperationException("Fixture publication failed");
    }
    private static string Hash(byte[] bytes){using var sha=SHA256.Create();return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","");}
    [Serializable] private sealed class Report
    {
        public string status="PASS",scope="Unity Editor actual Compose/Texture2D upload with retained native gauge outputs; not gameplay FPS, native video timing, queue/shader/session activation";
        public int frames=97,compositions,pixelComparisons,checks;
        public string[] sourceOutputHashes;
    }
    private static void Compare(Sys4RenderState render,byte[] source,int width,int height,int[][] crops,Color32 background,Report report,Sys4FieldRenderState field=null)
    {
        var inherited=Enumerable.Repeat(background,width*height).ToArray();
        var expected=inherited.ToArray();
        foreach(var crop in crops)for(var y=0;y<crop[3];y++)for(var x=0;x<crop[2];x++)
        {
            var sx=crop[0]+x;var sy=crop[1]+y;var dx=crop[4]+x;var dy=crop[5]+y;
            if(sx<0||sx>=64||sy<0||sy>=512||dx<0||dx>=width||dy<0||dy>=height)continue;
            var si=(sy*64+sx)*4;var di=(height-1-dy)*width+dx;var a=source[si+3];var old=expected[di];
            expected[di]=new Color32((byte)((source[si]*a+old.r*(255-a))/255),
                (byte)((source[si+1]*a+old.g*(255-a))/255),(byte)((source[si+2]*a+old.b*(255-a))/255),255);
        }
        var result=Sys4RenderPreview.Compose(new NoAssets(),render,width,height,inheritedBackbuffer:inherited,fieldState:field);
        try
        {
            var actual=result.Texture.GetPixels32();
            if(result.MissingLayerCount!=0||!actual.SequenceEqual(expected))throw new InvalidOperationException("Unity target composition/orientation/crop differs");
            report.compositions++;report.pixelComparisons+=actual.Length;
        }
        finally{UnityEngine.Object.DestroyImmediate(result.Texture);}
    }
    public static void Run()
    {
        var root=Directory.GetParent(Application.dataPath).Parent.FullName;
        var args=Environment.GetCommandLineArgs();var at=Array.IndexOf(args,"-targetSnapshotArtifacts");
        if(at<0||at+1>=args.Length)throw new ArgumentException("Missing owned artifact path");
        var output=Path.GetFullPath(args[at+1]);
        if(!output.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new ArgumentException("Artifacts outside workspace");
        Directory.CreateDirectory(output);
        var native=Path.Combine(root,"Tools/Artifacts/CombatC3Animated/NativeIncrementalTargets183Physical/x86/repeat-0");
        var report=new Report{sourceOutputHashes=new string[97]};
        var render=new Sys4RenderState();render.CreateTexture(197,64,512,1);var bank=CreateBank(render);
        // Effective patched BTL1FB@9D34/9D94/9DF4/9E54, numeric-only reference.
        var crops=new[]{new[]{8,8,56,112,16,448},new[]{0,136,56,112,73,448},new[]{8,264,56,112,895,448},new[]{0,392,56,112,952,448}};
        for(var frame=0;frame<97;frame++)
        {
            var rgba=File.ReadAllBytes(Path.Combine(native,$"range-native-{frame}.rgba"));
            if(rgba.Length!=64*512*4)throw new InvalidOperationException("Retained target dimensions differ");
            report.sourceOutputHashes[frame]=Hash(rgba);Publish(bank,rgba);
            render.InvalidateLayers(52134,4);
            for(var i=0;i<4;i++){var c=crops[i];render.Draw(52134+i,197,c[0],c[1],c[2],c[3],c[4],c[5]);}
            Compare(render,rgba,1024,600,crops,new Color32(17,31,47,255),report);
        }
        var last=File.ReadAllBytes(Path.Combine(native,"range-native-96.rgba"));
        render.InvalidateLayers(52134,4);render.Draw(52134,197,0,0,64,512,-3,-7);
        Compare(render,last,67,515,new[]{new[]{0,0,64,512,-3,-7}},new Color32(17,31,47,255),report);
        if(!last.Where((b,i)=>i%4==3).Any(b=>b!=0))throw new InvalidOperationException("Gauge fixture has no visible source pixels");
        // Controlled host output makes replacement detectable even though all97 static gauge captures match.
        var changed=new byte[64*512*4];changed[0]=255;changed[3]=255;changed[(511*64+63)*4+2]=255;changed[(511*64+63)*4+3]=128;
        Publish(bank,changed);render.Draw(52134,197,0,0,64,512,0,0);
        Compare(render,changed,64,512,new[]{new[]{0,0,64,512,0,0}},new Color32(17,31,47,255),report);
        Publish(bank,new byte[64*512*4]);
        Compare(render,new byte[64*512*4],64,512,new[]{new[]{0,0,64,512,0,0}},new Color32(17,31,47,255),report);
        // Snapshot/commit retains first pixels after a later publication and retirement.
        var frozen=new Sys4RenderState();frozen.CreateTexture(197,64,512,1);frozen.CreateTexture(70,64,512,1);
        var frozenBank=CreateBank(frozen);var first=File.ReadAllBytes(Path.Combine(native,"range-native-0.rgba"));
        Publish(frozenBank,first);frozen.Draw(52134,197,0,0,64,512,0,0);frozen.BindRenderTarget(70);frozen.Present();
        frozen.InvalidateLayers(52134,1);frozen.CommitRenderTargetToBackbuffer(70);Publish(frozenBank,new byte[64*512*4]);frozen.ReleaseTexture(197);
        Compare(frozen,first,64,512,new[]{new[]{0,0,64,512,0,0}},new Color32(0,0,0,255),report);
        var fieldRender=new Sys4RenderState();fieldRender.CreateTexture(197,64,512,1);fieldRender.CreateTexture(70,64,512,1);
        var fieldBank=CreateBank(fieldRender);var field=new Sys4FieldRenderState();
        field.LoadTexture(42,197,-1); // Existing FIELD association must not replace owned native pixels or resolve assets.
        field.SubmitRectangle(70,0,0,64,512,255,0x111f2f);field.SubmitBlit(197,70,0,0,64,512,0,0);
        fieldRender.Draw(52134,70,0,0,64,512,0,0);
        foreach(var pixels in new[]{first,changed,new byte[64*512*4]})
        {
            Publish(fieldBank,pixels);
            Compare(fieldRender,pixels,64,512,new[]{new[]{0,0,64,512,0,0}},new Color32(17,31,47,255),report,field);
        }
        report.checks=7; // Authored crops, clipping, nonempty source, changed pixels, transparent replacement, frozen commit, FIELD cache invalidation.
        File.WriteAllText(Path.Combine(output,"unity-target-snapshot.json"),JsonUtility.ToJson(report,true));
        Debug.Log($"PASS: target snapshot compositions{report.compositions}, pixels{report.pixelComparisons}");
    }
}
}
