#nullable enable
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    // Read-only equality evidence for a named development recipe. Never applied to a VM.
    internal SortedDictionary<string,string> WorkshopOutcome675()
    {
        string Hash(byte[] b){using var h=SHA256.Create();return BitConverter.ToString(h.ComputeHash(b)).Replace("-","").ToLowerInvariant();}
        var result=new SortedDictionary<string,string>(StringComparer.Ordinal);
        result.Add("saveCutoff709",NativeSaveBoundary709.Known?NativeSaveBoundary709.Cutoff.ToString(System.Globalization.CultureInfo.InvariantCulture):"unknown");
        // Explicit diagnostic budgets, not native defaults. Reject over-budget owners.
        var limits=new Sys4ValueOwnerCheckpoint.Limits(new(1<<24,1<<24,4096,1<<24),4096,4096,1<<24,1<<24,1<<28);
        using(var bytes=new MemoryStream())
        {using(var w=new BinaryWriter(bytes,Encoding.UTF8,true))WriteValueOwnerCheckpoint(w,limits);result.Add("valueOwners",Hash(bytes.ToArray()));}
        using var capture=EnterOwnerCapture();
        using(var bytes=new MemoryStream())
        {
            using(var w=new BinaryWriter(bytes,Encoding.UTF8,true))
            {
                w.Write(_namedBranchOffsets.Count);foreach(var p in _namedBranchOffsets.OrderBy(x=>x.Key,StringComparer.Ordinal)){w.Write(p.Key.Length);foreach(var c in p.Key)w.Write((ushort)c);w.Write(p.Value);}
                w.Write(_nativeHostCallbacks!=null);if(_nativeHostCallbacks!=null){w.Write(_nativeHostCallbacks.Count);foreach(var value in _nativeHostCallbacks)w.Write(value);}
                w.Write(_nativeInputCallbacks!=null);if(_nativeInputCallbacks!=null)
                {
                    w.Write(_nativeInputCallbacks.PendingMask);w.Write(_nativeInputCallbacks.NativeField71F1C);w.Write(_nativeInputCallbacks.NativeField71F28);
                    for(var context=0;context<Sys4NativeInputCallbacks.ContextCount;context++)
                    {w.Write(_nativeInputCallbacks.ScanIndex(context));w.Write(_nativeInputCallbacks.CountSnapshot(context));for(var action=0;action<Sys4NativeInputCallbacks.SlotsPerContext;action++)w.Write(_nativeInputCallbacks.Target(context,action));}
                }
            }
            result.Add("branchesAndCallbacks",Hash(bytes.ToArray()));
        }
        result.Add("executionControl",TbState+"/"+ControlTransferState.TransferFlags+"/"+ControlTransferState.SavedControlFlags+"/"+ControlTransferState.ResumeByteOffset+"/"+ControlTransferState.PendingScriptName+"/"+ControlTransferState.ContextResumePending+"/"+SceneControlState.NativeField9D73C+"/"+NativeHostFlagsA5198+"/"+NativeHostField635D8+"/"+NativeHostField635DC);
        using(var bytes=new MemoryStream())
        {
            using(var w=new BinaryWriter(bytes,Encoding.UTF8,true))
            {w.Write(_nativeIntegerQueues.Length);foreach(var q in _nativeIntegerQueues){w.Write(q!=null);if(q!=null){w.Write(q.Count);foreach(var v in q)w.Write(v);}}}
            result.Add("integerQueues",Hash(bytes.ToArray()));
        }
        if(NativeIndexedOwnerResets881>0)
        {
            using var bytes=new MemoryStream();
            using(var w=new BinaryWriter(bytes,Encoding.UTF8,true))
            {
                w.Write(nativeIndexedOwners881.Length);w.Write(nativeIndexedOwnersRetired881);
                foreach(var owner in nativeIndexedOwners881)
                {
                    w.Write(owner!=null);if(owner==null)continue;
                    w.Write(owner.Retired);if(owner.Retired)continue;
                    w.Write(owner.Bound4);w.Write(owner.Increment8);w.Write(owner.Top10);
                    for(int cell=0;cell<owner.Bound4;cell++){bool known=owner.TryReadBuffer(cell,out int value);w.Write(known);if(known)w.Write(value);}
                }
            }
            result.Add("indexedIntegerOwners881",Hash(bytes.ToArray()));
        }
        using(var bytes=new MemoryStream())
        {
            using(var w=new BinaryWriter(bytes,Encoding.UTF8,true))
            {
                w.Write(_currentDataIntegers.Count);foreach(var p in _currentDataIntegers.OrderBy(x=>x.Key)){w.Write(p.Key);w.Write(p.Value);}
                w.Write(_currentDataStrings.Count);foreach(var p in _currentDataStrings.OrderBy(x=>x.Key)){w.Write(p.Key);w.Write(p.Value==null?-1:p.Value.Length);if(p.Value!=null)foreach(var c in p.Value)w.Write((ushort)c);}
            }
            result.Add("currentData",Hash(bytes.ToArray()));
        }
        result.Add("rng",RandomState+"/"+RandomModuloCount+"/"+RandomPhase+"/"+LastRandomValue);
        string Entry(Sys4EntryControlState e)=>e.Progress+"/"+e.FirstTargetByteOffset+"/"+e.SecondTargetByteOffset;
        result.Add("active",_activeScriptId+"/"+_activeScriptName+"/"+_instructionPointer+"/"+ActiveNativeContextId+"/"+NativeInputSlot+"/"+Entry(EntryControlState));
        var n=0;foreach(var f in _externalFrames)result.Add("caller/"+n++,f.ScriptId+"/"+f.ScriptName+"/"+f.ResumeOffset+"/"+f.NativeContextId+"/"+f.IsNativeActivation+"/"+f.NativeInputSlot+"/"+f.IsNativeHostCallback+"/"+f.SavedNativeHostFlags+"/"+f.InteractiveMessageWaits+"/"+Entry(f.EntryControlState));
        foreach(var p in _nativeContexts.OrderBy(x=>x.Key))
        {var c=p.Value;result.Add("context/"+p.Key,c.Resolved.NumericId+"/"+c.NativePreloaded+"/"+c.NativeLoadParent57FEC+"/"+c.NativeRestoreFlag59524+"/"+c.NativeFirstHistory71F30+"/"+c.NativeLastHistory71FD0+"/"+Entry(c.EntryControlState));}
        // Detailed numerical evidence permits investigating a failed equality without scene text.
        foreach(var p in _globalIntegers.OrderBy(x=>x.Key))result.Add("globalInteger/"+p.Key.ToString("X8"),p.Value.ToString(System.Globalization.CultureInfo.InvariantCulture));
        return result;
    }
}
}
