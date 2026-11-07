#if UNITY_5_3_OR_NEWER
#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Globalization;
using Kamidori.Scripting;
using Kamidori.Vfs;
using UnityEngine;

namespace Kamidori.Runtime
{
// Explicit batch/no-graphics codec fixture. No title/session/assets are started.
internal static class Sys4NativeStringUnity759
{
    internal static bool Requested=>Array.IndexOf(Environment.GetCommandLineArgs(),"--native-string759-test")>=0;
    [Serializable] private sealed class Result
    {
        public string status="FAIL",codec="",engine="";
        public int slots,prepared,protectedRefusals;
        public long checkedCells;
        public bool shippingLoad,shippingWrites;
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
    private static void Run()
    {
        if(!Requested)return;
        int exit=1;string? output=null;var result=new Result();
        try
        {
            string[] args=Environment.GetCommandLineArgs();int at=Array.IndexOf(args,"--native-string759-test");
            if(!Application.isBatchMode||SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null||
                Array.IndexOf(args,"--registered-scene-safety")<0||at+2>=args.Length||
                Array.IndexOf(args,"--canonical-field-development")>=0||Array.IndexOf(args,"--user-room-presentation700")>=0)
                throw new InvalidOperationException("Opaque string fixture requires isolated guarded batch/no-graphics profile.");
            string root=Path.GetFullPath(Directory.GetCurrentDirectory());
            if(!File.Exists(Path.Combine(root,".github/workspace.instructions.md")))throw new InvalidOperationException("Workspace root required.");
            string allowed=Path.GetFullPath(Path.Combine(root,"Tools/Artifacts/Save759"))+Path.DirectorySeparatorChar;
            string manifestPath=Path.GetFullPath(Path.Combine(root,args[at+1]));string proposedOutput=Path.GetFullPath(Path.Combine(root,args[at+2]));
            if(!manifestPath.StartsWith(allowed,StringComparison.OrdinalIgnoreCase)||!proposedOutput.StartsWith(allowed,StringComparison.OrdinalIgnoreCase)||Directory.Exists(proposedOutput)||File.Exists(proposedOutput))
                throw new InvalidOperationException("Fresh isolated string fixture output and pinned workspace reference required.");
            for(var parent=Directory.GetParent(proposedOutput);parent!=null;parent=parent.Parent)
                if(parent.Exists&&(parent.Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidOperationException("Reparse output parent refused.");
            for(var parent=Directory.GetParent(manifestPath);parent!=null;parent=parent.Parent)
                if(parent.Exists&&(parent.Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidOperationException("Reparse reference parent refused.");
            if((File.GetAttributes(manifestPath)&FileAttributes.ReparsePoint)!=0)throw new InvalidOperationException("Reparse reference refused.");
            output=proposedOutput;
            Directory.CreateDirectory(output);
            Sys4NativeStringLifetime759.Manifest manifest;
            using(var stream=new FileStream(manifestPath,FileMode.Open,FileAccess.Read,FileShare.Read))manifest=Sys4NativeStringLifetime759.ReadManifest(stream);
            if(manifest==null||manifest.slots.Length==0||manifest.slots.Length>1024)throw new InvalidDataException("Explicit finite string reference required.");
            const int Budget=64*1024*1024; // Host test budget, not a native capacity.
            var vfs=LegacyGameVfs.WithBuiltInAppends(Path.Combine(root,"Ported Game/Original Game"),Path.Combine(output,"NoMods"),Path.Combine(output,"NoRemaster"));
            byte[] index=vfs.Resolve("SYS4INI.BIN").ReadAllBytes();
            if(Sys4NativeStringLifetime759.Hash(index)!=manifest.sourceIndexSha256)throw new InvalidDataException("String reference source identity changed.");
            var admission=Sys4NativeGameAdmission711.FromIndex(index);var registered=Sys4CanonicalRegisteredSources.Read(vfs);
            int? Arity(uint opcode)=>Sys4StartupOpcodeCatalog.TryGet(opcode,out var definition)?definition.ArgumentCount:null;
            int count=checked((int)admission.RuntimeBound(2)+1);
            if(count!=manifest.runtimeStringCount||Sys4TextEncoding.ShiftJis.GetType().FullName!="I18N.CJK.CP932")throw new InvalidDataException("Actual Unity codec/bound differs.");
            result.codec=Sys4TextEncoding.ShiftJis.GetType().FullName!;result.engine=Application.unityVersion;
            foreach(var row in manifest.slots)
            {
                string path=Path.GetFullPath(Path.Combine(root,row.path));
                string[] roots={Path.Combine(root,"Ported Game/Saves/NativeImport710/InputsA/SAVE"),Path.Combine(root,"Original Save Games/神採りアルケミーマイスター/SAVE")};
                if(!roots.Any(r=>string.Equals(Path.GetDirectoryName(path),Path.GetFullPath(r),StringComparison.OrdinalIgnoreCase))||
                    !Regex.IsMatch(Path.GetFileName(path),@"^SAVE\d+\.DAT$",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant)||
                    (File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("Unadmitted string fixture path.");
                byte[] bytes=File.ReadAllBytes(path);if(Sys4NativeStringLifetime759.Hash(bytes)!=row.sha256)throw new InvalidDataException("Immutable string fixture identity changed.");
                var slot=Sys4NativeSaveSlot710.Read(Sys4NativeSaveContainer710.Read(bytes,Budget));result.slots++;
                bool blocked=slot.Frames.Any(f=>!registered.CanPrepareCold(unchecked((int)f.ScriptId))||vfs.GetNumericLogicalId(unchecked((int)f.ScriptId)).EndsWith("SC5300.BIN",StringComparison.OrdinalIgnoreCase));
                if(blocked!=row.refusedProtected)throw new InvalidDataException("Reference quarantine admission differs.");
                if(blocked){result.protectedRefusals++;continue;}
                if(row.savedStrings!=slot.BankCounts[2])throw new InvalidDataException("Saved string count differs.");
                string iniPath=Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(path)!)!,"SYS4REG.INI");byte[] ini=File.ReadAllBytes(iniPath);
                if(Sys4NativeStringLifetime759.Hash(ini)!=row.iniSha256)throw new InvalidDataException("String configuration input identity changed.");
                var candidate=Sys4NativeLoadPreparation733.PrepareSlot(vfs,slot,ini,Arity,Budget,Budget).Candidate;
                result.checkedCells+=Sys4NativeStringLifetime759.VerifyLifetime(candidate,()=>Sys4NativeLoadPreparation733.PrepareSlot(vfs,slot,ini,Arity,Budget,Budget).Candidate,slot,bytes,count,row.unicodeSha256);
                if(Sys4NativeStringLifetime759.Hash(File.ReadAllBytes(path))!=row.sha256)throw new InvalidDataException("String input file changed.");
                result.prepared++;
            }
            if(result.slots!=manifest.slots.Length||result.prepared==0)throw new InvalidDataException("String coverage incomplete.");
            result.status="PASS_SCOPED_UNITY_STRING_LIFETIMES";exit=0;
            Debug.Log("NATIVE_STRING759_RESULT slots="+result.slots+" prepared="+result.prepared+" protectedRefusals="+result.protectedRefusals+" cells="+result.checkedCells+" codec="+result.codec+" guarded=True shippingLoad=False shippingWrites=False");
        }
        catch(Exception error){Debug.LogError("NATIVE_STRING759_FAIL type="+error.GetType().Name);}
        finally
        {
            try
            {
                if(output!=null&&Directory.Exists(output))
                    using(var stream=new StreamWriter(new FileStream(Path.Combine(output,"result.json"),FileMode.CreateNew,FileAccess.Write)))stream.Write(ResultJson(result));
            }
            catch(Exception error){Debug.LogError("NATIVE_STRING759_OUTPUT_FAIL type="+error.GetType().Name);exit=1;}
            finally{Application.Quit(exit);}
        }
    }
    private static string Quote(string value)=>"\""+value.Replace("\\","\\\\").Replace("\"","\\\"").Replace("\r","\\r").Replace("\n","\\n")+"\"";
    private static string ResultJson(Result r)=>"{\"status\":"+Quote(r.status)+",\"codec\":"+Quote(r.codec)+",\"engine\":"+Quote(r.engine)+
        ",\"slots\":"+r.slots.ToString(CultureInfo.InvariantCulture)+",\"prepared\":"+r.prepared.ToString(CultureInfo.InvariantCulture)+
        ",\"protectedRefusals\":"+r.protectedRefusals.ToString(CultureInfo.InvariantCulture)+",\"checkedCells\":"+r.checkedCells.ToString(CultureInfo.InvariantCulture)+
        ",\"shippingLoad\":"+(r.shippingLoad?"true":"false")+",\"shippingWrites\":"+(r.shippingWrites?"true":"false")+"}";
}
}
#endif
