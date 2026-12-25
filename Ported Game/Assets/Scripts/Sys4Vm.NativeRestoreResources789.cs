#nullable enable
using System;
namespace Kamidori.Scripting
{
public sealed partial class Sys4Vm
{
    private bool nativeRestoreResourcesFaulted789;
    internal Sys4NativeInitializationResult718 RunNativeRestoreResources789(Sys4CanonicalSession session,int instructionLimit,int maximumEraseSpan,bool admitted=false)
    {
        if(!admitted)RunNativeSaveInitialization718(instructionLimit<0?instructionLimit:0);
        if(session==null||!ReferenceEquals(session.Core.Vm,this)||session.Device==null||session.Cold.Loader==null||
            !ReferenceEquals(session.Core.Registry,nativeSavedRecordGraph723?.Registry)||nativeRestoreResourcesFaulted789)
        {
            if(admitted)RunNativeSaveInitialization718(0);
            throw new InvalidOperationException("Restored resources require their exact live private canonical session.");
        }
        using var execution=EnterIntegerCaptureExecution();int executed=0;
        Sys4NativeInitializationResult718 Stop(Sys4NativeInitializationStop718 reason,uint op)=>new(reason,executed,_instructionPointer,op);
        while(executed<instructionLimit)
        {
            var prior=RunNativeRestoreLayouts788(instructionLimit-executed,maximumEraseSpan,true);executed+=prior.Executed;
            if(prior.Stop!=Sys4NativeInitializationStop718.UnadmittedOpcode)return Stop(prior.Stop,prior.Opcode);
            var at=_instructionsByOffset![_instructionPointer];
            int count=at.Opcode switch{0x1f4 or 0x1f5=>0,0x1fb=>8,0x203 or 0x231 or 0x217=>4,0x1f9 or 0x249 or 0x208=>3,0x1f8=>4,0x20b=>7,0x2bc=>11,0x1b1 or 0x75 or 0x76 or 0x77 or 0x78 or 0x2db or 0x2bd or 0x197 or 0x8b or 0xfe or 0x25a or 0x248 or 0x230=>1,
                0x79 or 0x1c1 or 0x213=>3,0x212 or 0x1a4 or 0x10b or 0x10c or 0x107 or 0x216 or 0x215 or 0x21d=>2,_=>-1};
            if(count<0)return Stop(prior.Stop,prior.Opcode);
            if(at.ArgumentCount!=count)return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            var values=new int[count];
            for(int i=count-1;i>=0;i--)
            {
                if((at.Opcode is 0x215 or 0x216&&i==0)||(at.Opcode==0x208&&i>0)){if(!KnownScalarDestination718(at.Argument(i)))return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);}
                else if(!KnownScalarRead718(at.Argument(i),out values[i]))return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            }
            int next=checked(at.ByteOffset+4+count*8);
            if(!_instructionsByOffset.ContainsKey(next))return Stop(Sys4NativeInitializationStop718.UnadmittedContinuation,at.Opcode);
            if(nativeAdvLayouts==null||!nativeAdvLayouts.FreshBlockOwnership||_nativeRangeRenderPass?.NativeRecordRegistry==null)
                return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,at.Opcode);
            // Reuse the ordinary raw-clock/nesting owner. Callback-bearing
            // initialization is outside this admitted, empty-queue profile.
            if(at.Opcode is 0x1f4 or 0x1f5&&(_nativeGraphicsWaitHost is not ISys4NativeGraphicsOwnerHost||
                !TimerState.NativeClockEnabled||NativeHostCallbackActive||NativeHostCallbackQueueCount!=0))
                return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,at.Opcode);
            if(at.Opcode==0x216&&((uint)values[1]>=Sys4NativeSurfaceGeometryRegistry.SourceCount||!session.Core.Registry.Surfaces.TryReadResourceIdentity(values[1],out _)))
                return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,at.Opcode);
            if(at.Opcode==0x1fb&&((uint)values[1]>=Sys4NativeSurfaceGeometryRegistry.SourceCount||
                !session.Core.Registry.Surfaces.TryReadMetrics(values[1],out _,out _)))
                return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,at.Opcode);
            if(at.Opcode==0x208&&((uint)values[0]>=Sys4NativeSurfaceGeometryRegistry.SourceCount||
                !session.Core.Registry.Surfaces.TryReadMetrics(values[0],out _,out _)))
                return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,at.Opcode);
            // The load's own interpreter raises no ManagedInstruction, so it asks for the picture of its command itself.
            if(at.Opcode is 0x1f9 or 0x249&&(uint)values[1]<Sys4NativeSurfaceGeometryRegistry.SourceCount)
                session.PreparePictureForCommand964(values[0],Sys4NativeImagePreparation701.PackKey(values[2]),at.Opcode==0x249);
            if(at.Opcode is 0x1f9 or 0x249&&((uint)values[1]>=Sys4NativeSurfaceGeometryRegistry.SourceCount||
                !session.Cold.Loader.HasVariant(values[0],Sys4NativeImagePreparation701.PackKey(values[2]),at.Opcode==0x249)))
                return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,at.Opcode);
            if(at.Opcode is 0x75 or 0x76 or 0x77 or 0x78 or 0x2db or 0x2bd or 0x197&&nativeFontCommands==null)
                return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,at.Opcode);
            if(at.Opcode==0x197&&values[0]!=TextState.SecondaryFontSize)
                return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,at.Opcode);
            if(at.Opcode==0xfe&&(uint)values[0]>=32||at.Opcode==0x107&&(uint)values[0]>=32)
                return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            if(at.Opcode is 0x10b or 0x10c)
            {
                if(_nativeInputHost is not ISys4NativeDeviceBindingHost {BindingsAvailable:true}||(uint)values[0]>=32||
                    (at.Opcode==0x10c?!Sys4NativeDeviceInput.TryNativeScanCode(values[1],out _):(uint)values[1]>=32))
                    return Stop(Sys4NativeInitializationStop718.UnadmittedOperand,at.Opcode);
            }
            if(at.Opcode==0x25a&&nativeDisplayBackground==null)return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,at.Opcode);
            if(at.Opcode==0x1f8&&!session.Creator.HasPreparedCreation799(values[0],values[1],values[2],values[3]))
                return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,at.Opcode);
            if(at.Opcode==0x20b&&(!session.Core.Registry.Surfaces.TryReadMetrics(values[0],out int width,out int height)||
                values[1]<0||values[2]<0||values[3]<0||values[4]<0||(long)values[1]+values[3]>width||(long)values[2]+values[4]>height))
                return Stop(Sys4NativeInitializationStop718.UnadmittedGraphics,at.Opcode);
            try
            {
                int? atomicNext=null;string? error;bool ok=at.Opcode switch
                {
                    0x1f4 or 0x1f5=>TryNativeAtomicInstruction(at,out atomicNext,out error),
                    0x215 or 0x230 or 0x231 or 0x1fb or 0x203 or 0x21d or 0x217=>TryNativeRawRecordInstruction(session.Core.Registry,_activeScript!,at,out error),
                    0x1f9 or 0x249 or 0x1f8 or 0x20b or 0x216 or 0x208=>TryNativeSurfaceGeometryInstruction(session.Core.Registry.Surfaces,at,out error),
                    0x75 or 0x76 or 0x77 or 0x78 or 0x2db or 0x2bd=>TryNativeFontInstruction(session.Core.Registry,at,out error),
                    0x197=>TryNativeSecondaryFontInstruction(session.Core.Registry,at,out error),
                    0x8b=>TryNativeLineSpacing794(at,out error),
                    0x1a4=>TryNativeRawRecordInstruction(session.Core.Registry,_activeScript!,at,out error),
                    0xfe=>TryInputCallbackInstruction(at,out _,out error),
                    0x10b or 0x10c=>TryNativeDeviceBinding(at,out error),
                    0x107=>TryConfigurationRuntimeInstruction(at,out error),
                    0x25a=>TryNativeDisplayBackground(at,out error),
                    0x248=>TryTiledSurfaceEdgeInstruction(at,out error),
                    0x2bc=>TryNativeAdvWaitIndicator(at,out error),
                    0x1b1=>TryNativeAdvIndicatorAnchor(at,out error),
                    0x79 or 0x1c1=>TryNativeAdvLayout(at,out error),
                    _=>TryNativeAdvRecordRange(at,out error)
                };
                if(!ok)throw new InvalidOperationException("Admitted restored resource handler refused: "+error);
                if(atomicNext.HasValue&&atomicNext.Value!=next)
                    throw new InvalidOperationException("Restored empty-queue atomic continuation diverged.");
                _instructionPointer=next;_nativeContexts[_nativeInputSlot].SavedResumeByte717=next;
                executed++;NativeInitializationInstructions718++;
            }
            catch{nativeRestoreResourcesFaulted789=true;FaultNativeRestoreConstruction790();throw;}
        }
        return Stop(Sys4NativeInitializationStop718.Budget,_instructionsByOffset!.TryGetValue(_instructionPointer,out var current)?current.Opcode:0);
    }
    private bool TryNativeLineSpacing794(Sys4Instruction instruction,out string? error)
    {
        error=null;
        if(instruction.ArgumentCount!=1){error="Native line-spacing operand count differs";return false;}
        EntryControlState.SetProgress(3);
        var value=Read(instruction.Argument(0),out error);if(error!=null)return false;
        TextState.SetNativeField564(value);return true;
    }
}
}
